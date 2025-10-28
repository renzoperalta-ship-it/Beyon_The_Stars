using UnityEngine;

public class Enemy : Entity
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("BalaJugador"))
        {
            Morir();
        }
    }






}

