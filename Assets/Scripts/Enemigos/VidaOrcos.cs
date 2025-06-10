using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VidaOrcos : MonoBehaviour
{
    public int currentHelth;

    public int vidaMaxima;


    private void Start()
    {
        currentHelth = vidaMaxima;
    }

    public void TakeDamage(int damageAmount)
    {
        int temportalHelth = currentHelth - damageAmount;

        if(temportalHelth < 0)
        {
            currentHelth = 0;
        }
        else
        {
            currentHelth = temportalHelth;
        }

        if(currentHelth <= 0)
        {
            currentHelth = 0;
        }
        
       
    }


    private void OnCollisionEnter(Collision collision)

    {
        
       
        if (CompareTag("Arrow"))
        {
            TakeDamage(1);
        }
        else if (CompareTag("IronArrow"))
        {
            TakeDamage(2);
        }
        else if (CompareTag("GoldenArrow"))
        {
            TakeDamage(3);
        }
        else if (CompareTag("Rock"))
        {
            TakeDamage(2);
        }
    }

}
