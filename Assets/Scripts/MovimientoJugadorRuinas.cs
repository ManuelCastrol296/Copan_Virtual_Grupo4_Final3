
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    public float gravedad = -15f;

    private CharacterController controlador;
    private Vector3 velocidadVertical;

    void Start()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.LeftArrow))
            horizontal = -1f;

        if (Input.GetKey(KeyCode.RightArrow))
            horizontal = 1f;

        if (Input.GetKey(KeyCode.UpArrow))
            vertical = 1f;

        if (Input.GetKey(KeyCode.DownArrow))
            vertical = -1f;

        Vector3 movimiento = new Vector3(horizontal, 0f, vertical);
        movimiento = Vector3.ClampMagnitude(movimiento, 1f);

        controlador.Move(movimiento * velocidad * Time.deltaTime);

        if (controlador.isGrounded && velocidadVertical.y < 0)
            velocidadVertical.y = -2f;

        velocidadVertical.y += gravedad * Time.deltaTime;

        controlador.Move(velocidadVertical * Time.deltaTime);
    }
}
