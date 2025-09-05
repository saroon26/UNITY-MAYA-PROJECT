using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RagdollStateController : MonoBehaviour
{
    [Header("Core")]
    [Tooltip("Animator that drives the bones (usually lives on the Rig object).")]
    public Animator animator;

    [Tooltip("Optional: the root rigidbody used for character movement (if any).")]
    public Rigidbody rootRigidbody;

    [Tooltip("Optional: pelvis/hips bone. Used to place the player back on wake.")]
    public Transform pelvis;

    [Header("Normal State Components (will be disabled during ragdoll)")]
    [Tooltip("Movement scripts, input handlers, camera rigs, IK scripts, etc.")]
    public Behaviour[] normalBehaviours;
    [Tooltip("Root level colliders/character controller capsule(s) used in normal state.")]
    public Collider[] rootColliders;

    [Header("Blend Settings")]
    [Tooltip("Seconds to blend from ragdoll pose back to Animator pose.")]
    public float blendTime = 0.5f;

    [Header("Events (optional)")]
    public UnityEvent OnEnterRagdoll;
    public UnityEvent OnExitRagdoll;

    // Auto-discovered ragdoll parts
    Rigidbody[] boneBodies;
    Collider[] boneColliders;
    ConfigurableJoint[] joints;

    bool isRagdoll;
    public bool IsRagdoll => isRagdoll;

    // caches
    bool cachedRootKinematic;

    // --- Blend state ---
    List<Transform> bones;
    List<Quaternion> savedPose;
    bool isBlending;
    float blendT;

    void Reset()
    {
        animator = GetComponentInChildren<Animator>();
        rootRigidbody = GetComponent<Rigidbody>();

        if (!pelvis && animator)
        {
            pelvis = animator.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name.ToLower().Contains("pelvis") || t.name.ToLower().Contains("hips"));
        }

        rootColliders = GetComponents<Collider>();
    }

    void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();
        if (!rootRigidbody) rootRigidbody = GetComponent<Rigidbody>();
        if (!pelvis && animator)
        {
            pelvis = animator.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name.ToLower().Contains("pelvis") || t.name.ToLower().Contains("hips"));
        }

        // Ragdoll parts (exclude player root)
        boneBodies = GetComponentsInChildren<Rigidbody>(true)
                    .Where(rb => rb.transform != transform).ToArray();

        boneColliders = boneBodies.Select(rb => rb.GetComponent<Collider>())
                                  .Where(c => c != null).ToArray();

        // Stability defaults for joints/bodies
        joints = GetComponentsInChildren<ConfigurableJoint>(true);
        foreach (var j in joints)
        {
            j.projectionMode = JointProjectionMode.PositionAndRotation;
            j.projectionDistance = 0.1f;
            j.projectionAngle = 10f;
        }
        foreach (var rb in boneBodies)
        {
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.solverIterations = 12;
            rb.solverVelocityIterations = 12;
        }

        // Prepare bone list for blending
        bones = new List<Transform>(animator.GetComponentsInChildren<Transform>(true));
        savedPose = new List<Quaternion>(bones.Count);
        for (int i = 0; i < bones.Count; i++) savedPose.Add(Quaternion.identity);

        EnterNormalState(immediate: true);
    }

    public void EnterRagdoll()
    {
        if (isRagdoll) return;
        isRagdoll = true;
        isBlending = false; // cancel any in-progress blend

        if (animator) animator.enabled = false;

        SetBehavioursEnabled(false);
        SetRootCollidersEnabled(false);

        if (rootRigidbody)
        {
            cachedRootKinematic = rootRigidbody.isKinematic;

            // zero velocity first if not already kinematic
            if (!rootRigidbody.isKinematic)
            {
                rootRigidbody.linearVelocity = Vector3.zero;
                rootRigidbody.angularVelocity = Vector3.zero;
            }

            rootRigidbody.isKinematic = true;
        }

        foreach (var rb in boneBodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        SetBoneCollidersEnabled(true);

        OnEnterRagdoll?.Invoke();
    }

    public void ExitRagdoll()
    {
        if (!isRagdoll) return;
        StartCoroutine(ExitRagdollRoutine());
    }

    public void ToggleRagdoll()
    {
        if (isRagdoll) ExitRagdoll();
        else EnterRagdoll();
    }

    System.Collections.IEnumerator ExitRagdollRoutine()
    {
        Vector3 targetPos = transform.position;
        Vector3 flatFwd = transform.forward;

        if (pelvis)
        {
            targetPos = pelvis.position;
            Vector3 fwd = Vector3.ProjectOnPlane(pelvis.forward, Vector3.up);
            flatFwd = (fwd.sqrMagnitude > 1e-4f) ? fwd.normalized : transform.forward;
        }

        // Stop bone simulation
        foreach (var rb in boneBodies)
        {
            // zero velocity first if not already kinematic
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            rb.isKinematic = true;
            rb.useGravity = false;
        }

        SetBoneCollidersEnabled(false);

        // Restore root rigidbody & colliders
        if (rootRigidbody) rootRigidbody.isKinematic = cachedRootKinematic;
        SetRootCollidersEnabled(true);

        // Place the root on ground
        Vector3 place = targetPos;
        if (Physics.Raycast(targetPos + Vector3.up * 0.5f, Vector3.down, out var hit, 3f, ~0, QueryTriggerInteraction.Ignore))
            place = hit.point + Vector3.up * 0.02f;

        transform.position = place;
        if (flatFwd.sqrMagnitude > 1e-4f)
            transform.rotation = Quaternion.LookRotation(flatFwd, Vector3.up);

        // Let transforms settle a frame
        yield return null;

        // --- SIMPLE BLEND BACK TO ANIMATOR POSE ---
        // 1) Capture current ragdoll pose (local rotations) BEFORE animator writes
        for (int i = 0; i < bones.Count; i++)
            savedPose[i] = bones[i].localRotation;

        // 2) Enable animator and keep gameplay OFF while blending
        if (animator) animator.enabled = true;
        SetBehavioursEnabled(false);

        // 3) Start blend
        isBlending = true;
        blendT = 0f;

        // 4) Wait until blend finishes
        float safety = 0f;
        while (isBlending && safety < blendTime + 2f)
        {
            safety += Time.deltaTime;
            yield return null;
        }

        // Back to normal gameplay
        SetBehavioursEnabled(true);
        isRagdoll = false;
        OnExitRagdoll?.Invoke();
    }

    void LateUpdate()
    {
        // Perform the blend (pull Animator pose toward saved ragdoll pose)
        if (!isBlending) return;

        blendT += Time.deltaTime / Mathf.Max(0.01f, blendTime);
        float a = Mathf.Clamp01(blendT);

        for (int i = 0; i < bones.Count; i++)
        {
            bones[i].localRotation = Quaternion.Slerp(savedPose[i], bones[i].localRotation, a);
        }

        if (a >= 1f) isBlending = false;
    }

    void EnterNormalState(bool immediate)
    {
        isRagdoll = false;
        isBlending = false;

        if (animator) animator.enabled = true;
        SetBehavioursEnabled(true);
        SetRootCollidersEnabled(true);

        if (rootRigidbody) rootRigidbody.isKinematic = false;

        foreach (var rb in boneBodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
        SetBoneCollidersEnabled(false);
    }

    void SetBehavioursEnabled(bool on)
    {
        if (normalBehaviours == null) return;
        foreach (var b in normalBehaviours) if (b) b.enabled = on;
    }

    void SetRootCollidersEnabled(bool on)
    {
        if (rootColliders == null) return;
        foreach (var c in rootColliders) if (c) c.enabled = on;
    }

    void SetBoneCollidersEnabled(bool on)
    {
        if (boneColliders == null) return;
        foreach (var c in boneColliders) if (c) c.enabled = on;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) EnterRagdoll();
        if (Input.GetKeyDown(KeyCode.J)) ExitRagdoll();
    }
}
