using UnityEngine;

public class Planeta : MonoBehaviour
{
    float gravedad = 4f; // Gravedad del planeta en m/s^2
    float masa = 5.972e24f; // Masa del planeta en kg
    float masaPersona; // Masa de la persona en kg
    [SerializeField] GameObject persona; // Referencia al objeto de la persona
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>(); // Obtener el Rigidbody del planeta
    }
    void Start()
    {
        masa = rb.mass; // Establecer la masa del planeta según el Rigidbody del objeto
        masaPersona = persona.GetComponent<Rigidbody>().mass; // Obtener la masa de la persona desde su Rigidbody
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        // Calcular la fuerza gravitatoria entre el planeta y la persona
        float distancia = Vector3.Distance(transform.position, persona.transform.position); // Distancia entre el planeta y la persona
        float fuerzaGravitatoria = (gravedad * masa * masaPersona) / (distancia * distancia); // Fórmula de la gravedad: F = G * (m1 * m2) / r^2
        // Aplicar la fuerza gravitatoria a la persona
        Vector3 direccion = (transform.position - persona.transform.position).normalized; // Dirección desde la persona hacia el planeta
        persona.GetComponent<Rigidbody>().AddForce(direccion * fuerzaGravitatoria, ForceMode.Force); // Aplicar la fuerza a la persona
    }
}
