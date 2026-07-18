using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovimientoDelJugador : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    // Define la velocidad constante de desplazamiento horizontal en unidades por segundo.
    public float velocidad = 5f;
    // Valor de la aceleración gravitatoria aplicada al personaje (valor estándar: -9.81f).
    public float gravedad = -9.81f;
    // Fuerza aplicada en el eje Y al ejecutar la acción de salto.
    // Define la altura/potencia del salto ajustable desde el Inspector.
    public float fuerzaSalto = 5f; 

    // Referencia al componente CharacterController para gestionar movimientos precisos del personaje.        
    private CharacterController controller;

    // Almacena la velocidad actual en el eje Y (gravedad y salto)
    private Vector3 velocidadVertical;

    void Start()
    {
        // Obtiene y almacena la referencia al componente CharacterController del GameObject actual.
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // --- MOVIMIENTO HORIZONTAL ---
        float movX = Input.GetAxis("Horizontal");
        float movZ = Input.GetAxis("Vertical");
        Vector3 direccion = transform.right * movX + transform.forward * movZ;
        controller.Move(direccion * velocidad * Time.deltaTime);

        // --- LÓGICA DE SALTO Y GRAVEDAD ---
        if (controller.isGrounded)
        {
            // Si estamos en el suelo y la velocidad es negativa, la reseteamos
            if (velocidadVertical.y < 0)
            {
                velocidadVertical.y = -2f;
            }

            // Detectar salto (Espacio por defecto)
            if (Input.GetButtonDown("Jump"))
            {
                // Fórmula física: v = raíz(altura * -2 * gravedad)
                // O simplemente aplicar una fuerza directa:
                velocidadVertical.y = fuerzaSalto;
            }
        }

        // Aplicar gravedad constante
        velocidadVertical.y += gravedad * Time.deltaTime;
        
        // Mover verticalmente
        controller.Move(velocidadVertical * Time.deltaTime);
    }
}