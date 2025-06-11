using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VidaEnemigo : MonoBehaviour
{
    public enum TipoEnemigo { Orco, Zombie }
    public TipoEnemigo tipoEnemigo;

    public int vidaActual;
    public Dictionary<string, int> tablaDeDaños = new Dictionary<string, int>
    {
        { "Arrow", 10 },      
        { "Rock", 50 },  
        { "CannonBall", 80 } 
    };

    private void Start()
    {

        switch (tipoEnemigo)
        {
            case TipoEnemigo.Orco:
                vidaActual = 50;
                break;
            case TipoEnemigo.Zombie:
                vidaActual = 30;
                break;
        }

    }

    public void RecibirDaño(int cantidadDaño)
    {
        vidaActual -= cantidadDaño;
        

        if (vidaActual <= 0)
        {
         
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Enemigo") && tablaDeDaños.ContainsKey(otro.gameObject.tag))
        {
            Debug.Log(otro.gameObject.tag);
            RecibirDaño(tablaDeDaños[otro.gameObject.tag]);
            Destroy(otro.gameObject);
        }
    }

    
}