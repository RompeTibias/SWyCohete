using UnityEngine;

public class Cohete : MonoBehaviour
{
    [SerializeField] private float peso = 1f; // Peso del cohete en kg
    [SerializeField] private float fuerza = 10f; // Empuje del cohete en Newtons
    public bool despegue = false; // Indica si el cohete ha despegado
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = peso; // Establecer la masa del cohete según el peso especificado
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (despegue)
        {
            // Aplicar la fuerza de empuje al cohete
            rb.AddForce(Vector3.up * fuerza, ForceMode.Force);
        }
    }
}

