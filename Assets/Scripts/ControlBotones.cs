
using UnityEngine;

public class ControlBotones : MonoBehaviour
{
    public GameObject paneldeControl;

    private bool menuVisible = true;

    void Start()
    {
        if (paneldeControl == null)
        {
            Debug.LogError("Asigna PaneldeControl en el Inspector.");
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

    public void Iniciar()
    {
        ContinuarJuego();
    }

    public void Pausar()
    {
        MostrarPanel();
    }

    public void MostrarPanel()
    {
        if (paneldeControl == null) return;

        menuVisible = true;
        paneldeControl.SetActive(true);

        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ContinuarJuego()
    {
        if (paneldeControl == null) return;

        menuVisible = false;
        paneldeControl.SetActive(false);

        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Salir()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
