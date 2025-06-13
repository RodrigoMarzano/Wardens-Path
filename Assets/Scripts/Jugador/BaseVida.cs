using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseVida : MonoBehaviour
{

    [SerializeField] private float vida;

    private void Update()
    {
        //Debug.Log("vida = " + vida);
    }
    public void PerderVida(float danio)
    {
        vida -= danio;
        EnemySpawner.onEnemyDestroy.Invoke();
        if (vida <= 0) 
            vida = 0;
    }
}
