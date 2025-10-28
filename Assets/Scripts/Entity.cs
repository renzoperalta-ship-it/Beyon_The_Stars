using UnityEngine;

public abstract class Entity : MonoBehaviour
{

    
    [SerializeField] protected float Speed = 14f;
    [SerializeField] protected float Attack = 10f;
    
    [SerializeField] protected float Defensa = 10f;
    
    

   

  


    public void Morir()
    {

        Debug.Log("ha muerto");
        Destroy(gameObject);
    }

}