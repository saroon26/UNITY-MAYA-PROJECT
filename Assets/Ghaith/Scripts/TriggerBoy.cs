using System;
using Unity.VisualScripting;
using UnityEngine;

public class TriggerBoy : MonoBehaviour
{

    public EnemyEncounter encounter;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))  
            encounter.TriggerEncounter();
    }
}
