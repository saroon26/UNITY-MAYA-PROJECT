using UnityEngine;

public class Animation : MonoBehaviour
{
    private PlayerControl player;
    private Animator mAnimator;

    void Start()
    {
        mAnimator = GetComponent<Animator>();
        player = GetComponent<PlayerControl>();
    }


    void Update()
    {
        bool Jump = Input.GetKey(KeyCode.Space);
        bool w = Input.GetKey("w");
        bool s = Input.GetKey("s");
        bool a = Input.GetKey("a");
        bool d = Input.GetKey("d");

        
        // Forward
        mAnimator.SetBool("forward", w);
        mAnimator.SetBool("forwardright", d && w);
        mAnimator.SetBool("forwardleft", a && w);

        // Backward
        mAnimator.SetBool("backward", s);
        mAnimator.SetBool("backright", d && s);
        mAnimator.SetBool("backleft", a && s);

        // Right
        mAnimator.SetBool("right", d);
       
        // Left
        mAnimator.SetBool("left", a);

        //Jump
        mAnimator.SetBool("jump", Jump);

        if (player.isGrounded == false)
        {
            mAnimator.SetBool("fall", true);
        }

        if (player.isGrounded == true)
        {
            mAnimator.SetBool("fall", false);
        }
    }
}
