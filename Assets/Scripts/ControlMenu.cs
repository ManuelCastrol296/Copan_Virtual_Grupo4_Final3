
using UnityEngine;

public class ControlMenu : MonoBehaviour
{
    [Header("Panel de control")]
    public GameObject paneldeControl;

    private bool menuVisible = true;

    void Start()
    {
        if (paneldeControl == null)
        {
            Debug.LogError("Debes asignar PaneldeControl en el Inspector.");
            return;
        }

        MostrarPanel();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (menuVisible)
                ContinuarJuego();
            else
                MostrarPanel();
        }
    }

    // BOTON INICIAR
    public void Iniciar()
    {
        Debug.Log("INICIAR PRESIONADO");
        ContinuarJuego();
    }

    // BOTON PAUSA
    public void Pausar()
    {
        Debug.Log("PAUSA PRESIONADA");
        MostrarPanel();
    }

    // BOTON SALIR
    public void Salir()
    {
        Debug.Log("SALIR PRESIONADO");

        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // MOSTRAR PANEL Y PAUSAR
    public void MostrarPanel()
    {
        if (paneldeControl == null) return;

        menuVisible = true;
        paneldeControl.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // OCULTAR PANEL Y CONTINUAR
    public void ContinuarJuego()
    {
        if (paneldeControl == null) return;

        menuVisible = false;
        paneldeControl.SetActive(false);

        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
