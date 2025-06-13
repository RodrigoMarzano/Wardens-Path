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

        //Debug.Log($"Enemigo inicializado: {tipoEnemigo}, Vida: {vidaActual}");
    }

    public void RecibirDaño(int cantidadDaño)
    {
        //Debug.Log($"Recibiendo daño: {cantidadDaño}, Vida antes del golpe: {vidaActual}");
        vidaActual -= cantidadDaño;

        if (vidaActual <= 0)
        {
            //Debug.Log($"Enemigo {tipoEnemigo} ha sido destruido");
            Destroy(gameObject);
            EnemySpawner.onEnemyDestroy.Invoke();
        }
        else
        {
            //Debug.Log($"Vida restante del enemigo {tipoEnemigo}: {vidaActual}");
        }
    }

    private void OnTriggerEnter(Collider otro)
    {
       // Debug.Log($"Colisión detectada con: {otro.gameObject.name}, Tag: {otro.gameObject.tag}");

        if (tablaDeDaños.ContainsKey(otro.gameObject.tag))
        {
           // Debug.Log($"Objeto dañino detectado: {otro.gameObject.tag}, Daño infligido: {tablaDeDaños[otro.gameObject.tag]}");
            RecibirDaño(tablaDeDaños[otro.gameObject.tag]);
            //Destroy(otro.gameObject);
        }
        else
        {
           // Debug.Log("El objeto que colisionó no está en la tabla de daños.");
        }
    }
}