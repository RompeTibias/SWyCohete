using UnityEngine;
using UnityEngine.InputSystem;
public class ManagerCohetes : MonoBehaviour
{
    [SerializeField] private Cohete[] cohetes; // Array de cohetes a gestionar
    InputAction despe; // Variable para manejar las acciones de entrada 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        despe = new InputAction("Despegue", binding: "<Keyboard>/space"); // Asignar la tecla de espacio para el despegue
        despe.Enable(); // Habilitar la acción de entrada
    }

    // Update is called once per frame
    void Update()
    {
        if(despe.WasPressedThisFrame()) // Verificar si la tecla de espacio fue presionada en este frame
        {
            foreach (Cohete cohete in cohetes) // Iterar sobre cada cohete en el array
            {
                cohete.despegue = true; // Establecer la propiedad de despegue a true para cada cohete
            }
        }
    }


}
