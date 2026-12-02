
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoFPS : MonoBehaviour
{
    [Header("Movimiento del jugador")]
    public CharacterController controlador;
    public float velocidad = 6f;
    public float gravedad = -9.81f;
    public float alturaSalto = 1.5f;

    [Header("Camara FPS")]
    public Transform camara;
    public float sensibilidadMouse = 2f;
    public float alturaOjos = 0.8f;
    public float limiteMiradaVertical = 85f;

    [Header("Camara orbital / encima")]
    public float alturaAerea = 22f;
    public float suavidadCamara = 8f;

    [Header("Colisiones")]
    public string mensajeChoque = "CHOQUE DE ESCULTURA";
    public float duracionMensaje = 2f;

    private float rotacionX = 0f;
    private float velocidadVerticalY = 0f;
    private bool modoAereo = true;

    private bool mostrarMensaje = false;
    private float tiempoMensaje = 0f;

    void Start()
    {
        if (controlador == null)
            controlador = GetComponent<CharacterController>();

        AplicarEstadoCursor();
    }

    void Update()
    {
        // SI EL JUEGO ESTA PAUSADO
        // Permitir utilizar los botones del menu
        if (Time.timeScale == 0f)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // CAMBIAR CAMARA CON V
        if (Input.GetKeyDown(KeyCode.V))
        {
            modoAereo = !modoAereo;

            if (!modoAereo)
                rotacionX = 0f;

            AplicarEstadoCursor();
        }

        // BLOQUEAR CURSOR PARA CONTROLAR CAMARA FPS
        if (!modoAereo &&
            Input.GetMouseButtonDown(0) &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        MovimientoJugador();

        if (!modoAereo)
            MovimientoMouse();

        // CONTROL DEL MENSAJE
        if (mostrarMensaje)
        {
            tiempoMensaje -= Time.deltaTime;

            if (tiempoMensaje <= 0f)
                mostrarMensaje = false;
        }
    }

    void LateUpdate()
    {
        if (camara == null) return;

        if (modoAereo)
        {
            Vector3 posicionDeseada =
                transform.position + Vector3.up * alturaAerea;

            camara.position = Vector3.Lerp(
                camara.position,
                posicionDeseada,
                suavidadCamara * Time.deltaTime
            );

            Vector3 direccionHaciaJugador =
                transform.position - camara.position;

            if (direccionHaciaJugador.sqrMagnitude > 0.0001f)
            {
                Quaternion rotacionDeseada =
                    Quaternion.LookRotation(direccionHaciaJugador);

                camara.rotation = Quaternion.Slerp(
                    camara.rotation,
                    rotacionDeseada,
                    suavidadCamara * Time.deltaTime
                );
            }
        }
        else
        {
            // CAMARA FPS
            camara.position = transform.position
                + Vector3.up * alturaOjos;

            camara.rotation = Quaternion.Euler(
                rotacionX,
                transform.eulerAngles.y,
                0f
            );
        }
    }

    void AplicarEstadoCursor()
    {
        if (Time.timeScale == 0f)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (modoAereo)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void MovimientoMouse()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        float mouseX = delta.x * sensibilidadMouse * 0.02f;
        float mouseY = delta.y * sensibilidadMouse * 0.02f;

        transform.Rotate(Vector3.up * mouseX, Space.World);

        rotacionX -= mouseY;

        rotacionX = Mathf.Clamp(
            rotacionX,
            -limiteMiradaVertical,
            limiteMiradaVertical
        );
    }

    void MovimientoJugador()
    {
        if (controlador == null) return;

        bool estaEnSuelo = controlador.isGrounded;

        if (estaEnSuelo && velocidadVerticalY < 0f)
        {
            velocidadVerticalY = -2f;
        }

        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A)) x -= 1f;

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D)) x += 1f;

        if (Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.W)) z += 1f;

        if (Input.GetKey(KeyCode.DownArrow) ||
            Input.GetKey(KeyCode.S)) z -= 1f;

        Vector3 derecha = modoAereo ?
            Vector3.right : transform.right;

        Vector3 adelante = modoAereo ?
            Vector3.forward : transform.forward;

        Vector3 movimientoHorizontal =
            derecha * x + adelante * z;

        movimientoHorizontal =
            Vector3.ClampMagnitude(movimientoHorizontal, 1f)
            * velocidad;

        if (estaEnSuelo && Input.GetKeyDown(KeyCode.Space))
        {
            velocidadVerticalY =
                Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }

        velocidadVerticalY += gravedad * Time.deltaTime;

        Vector3 desplazamiento =
            movimientoHorizontal + Vector3.up * velocidadVerticalY;

        CollisionFlags colisiones = controlador.Move(
            desplazamiento * Time.deltaTime
        );

        if ((colisiones & CollisionFlags.Sides) != 0)
        {
            Debug.Log("CHOQUE CON PARED o Escultura");
        }
    }

    // DETECTAR COLISIONES CON OBJETOS
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("COLISION DETECTADA CON: " + hit.collider.name);

        Transform objeto = hit.collider.transform;

        while (objeto != null)
        {
            if (objeto.CompareTag("Estela") ||
                objeto.CompareTag("Museo") ||
                objeto.CompareTag("Campo maya") ||
                objeto.CompareTag("Escalinata"))
            {
                mostrarMensaje = true;
                tiempoMensaje = duracionMensaje;
                break;
            }

            objeto = objeto.parent;
        }
    }

    // MOSTRAR MENSAJE EN PANTALLA
    void OnGUI()
    {
        if (mostrarMensaje)
        {
            GUIStyle estilo = new GUIStyle();

            estilo.fontSize = 28;
            estilo.fontStyle = FontStyle.Bold;
            estilo.alignment = TextAnchor.MiddleCenter;
            estilo.normal.textColor = Color.white;

            GUI.color = Color.red;

            GUI.Label(
                new Rect(
                    0,
                    Screen.height * 0.15f,
                    Screen.width,
                    50
                ),
                mensajeChoque,
                estilo
            );

            GUI.color = Color.white;
        }
    }
}
