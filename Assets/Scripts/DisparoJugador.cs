using UnityEngine;

public class DisparoJugador : MonoBehaviour
{
    public GameObject balaPrefab;
    public float velocidadBala = 70f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Disparar();
            Debug.Log("pium 🗣");
        }
    }

    void Disparar()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        Vector3 direccion = (mousePos - transform.position).normalized;

        GameObject bala = Instantiate(balaPrefab, transform.position, Quaternion.identity);

        bala.GetComponent<Rigidbody2D>().linearVelocity = direccion * velocidadBala;
    }
}
