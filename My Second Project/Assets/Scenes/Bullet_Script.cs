using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_Script : MonoBehaviour
{

    float BulletSpeed = 40f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += BulletSpeed * transform.forward * Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        print("Ouch");
        Health_Script possibleVictim = collision.transform.GetComponent<Health_Script>();
        if (possibleVictim)
            possibleVictim.takeDamage(10);
    }
}
