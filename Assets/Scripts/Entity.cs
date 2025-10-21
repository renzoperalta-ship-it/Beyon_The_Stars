using UnityEngine;

public abstract class Entity : MonoBehaviour
{

    
    [SerializeField] protected float Speed = 14f;
    [SerializeField] protected float Attack = 10f;
    [SerializeField] protected float EscudoDefensa = 100;
    [SerializeField] protected float Defensa = 10f;
    [SerializeField] protected float EmbestidaDamage = 50f;
    

   

  


    public void Morir()
    {

        Debug.Log("ha muerto");
        Destroy(gameObject);
    }

}