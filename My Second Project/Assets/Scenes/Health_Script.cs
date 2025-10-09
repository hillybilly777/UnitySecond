using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health_Script : MonoBehaviour
{

    int MHP = 100;
    int CHP = 100;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    internal void takeDamage(int HowMuchDamage) 
    {
        CHP -= HowMuchDamage;
        if (CHP <= 0) 
        {
            Destroy(gameObject);
        }
    }
}
