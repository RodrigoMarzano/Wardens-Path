using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public int vida = 150;
    private float tiempoDeVida = 5f;

    private void Start()
    {
        // Destruir la bola de cañón después de 5 segundos
        Destroy(gameObject, tiempoDeVida);
    }

    private void OnTriggerEnter(Collider otro)
    {
        //Debug.Log($"Colisión detectada con: {otro.gameObject.name}, Tag: {otro.gameObject.tag}");

        VidaEnemigo enemigo = otro.GetComponent<VidaEnemigo>();
        if (enemigo != null && enemigo.tablaDeDaños.ContainsKey("CannonBall"))
        {
            int dañoInfligido = enemigo.tablaDeDaños["CannonBall"];
            vida -= dañoInfligido;

            //Debug.Log($"CannonBall recibió {dañoInfligido} de daño, vida restante: {vida}");

            if (vida <= 0)
            {
                //Debug.Log("CannonBall ha sido destruida.");
                Destroy(gameObject);
            }
        }
    }
}