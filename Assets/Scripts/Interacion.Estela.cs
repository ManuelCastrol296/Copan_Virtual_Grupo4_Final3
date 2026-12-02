
using UnityEngine;

public class InteraccionEstela : MonoBehaviour
{
    [Header("Configuración")]
    public Camera camara;
    public float distanciaInteraccion = 3f;

    [Header("Tecla de interacción")]
    public KeyCode teclaInteraccion = KeyCode.E;

    private bool mostrandoInfo = false;
    private bool mirandoObjeto = false;

    private string nombreObjeto = "";
    private string textoEstela = "";

    void Start()
    {
        if (camara == null)
            camara = Camera.main;
    }

    void Update()
    {
        if (camara == null) return;

        Ray ray = new Ray(
            camara.transform.position,
            camara.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteraccion))
        {
            Transform objeto = hit.collider.transform;
            bool esInteractuable = false;

            // Buscar la etiqueta en el objeto y sus padres
            while (objeto != null)
            {
                if (objeto.CompareTag("Estela") ||
                    objeto.CompareTag("Museo") ||
                    objeto.CompareTag("Campo maya") ||
                    objeto.CompareTag("Escalinata"))
                {
                    esInteractuable = true;
                    nombreObjeto = objeto.name;
                    break;
                }

                objeto = objeto.parent;
            }

            if (esInteractuable)
            {
                mirandoObjeto = true;

                textoEstela = "Estructura histórica: " +
                    nombreObjeto +
                    "\n\nTenemos la siguiente informacion.";

                if (Input.GetKeyDown(teclaInteraccion))
                {
                    mostrandoInfo = !mostrandoInfo;
                }
            }
            else
            {
                mirandoObjeto = false;
                mostrandoInfo = false;
            }
        }
        else
        {
            mirandoObjeto = false;
            mostrandoInfo = false;
        }
    }

    void OnGUI()
    {
        if (mirandoObjeto && !mostrandoInfo)
        {
            GUI.Box(
                new Rect(
                    Screen.width / 2 - 180,
                    Screen.height - 100,
                    360,
                    50
                ),
                "Presiona E para obtener información"
            );
        }

        if (mostrandoInfo)
        {
            GUI.Box(
                new Rect(
                    Screen.width / 2 - 250,
                    Screen.height / 2 - 150,
                    500,
                    300
                ),
                ""
            );

            GUIStyle titulo = new GUIStyle();
            titulo.fontSize = 23;
            titulo.fontStyle = FontStyle.Bold;
            titulo.alignment = TextAnchor.MiddleCenter;
            titulo.normal.textColor = Color.white;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 220,
                    Screen.height / 2 - 120,
                    440,
                    45
                ),
                nombreObjeto,
                titulo
            );

            GUIStyle descripcion = new GUIStyle();
            descripcion.fontSize = 18;
            descripcion.wordWrap = true;
            descripcion.alignment = TextAnchor.MiddleCenter;
            descripcion.normal.textColor = Color.white;

            GUI.Label(
                new Rect(
                    Screen.width / 2 - 220,
                    Screen.height / 2 - 60,
                    440,
                    130
                ),
                textoEstela,
                descripcion
            );

            if (GUI.Button(
                new Rect(
                    Screen.width / 2 - 70,
                    Screen.height / 2 + 105,
                    140,
                    30
                ),
                "Cerrar"
            ))
            {
                mostrandoInfo = false;
            }
        }
    }
}
