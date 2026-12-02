
using UnityEngine;

public class CicloDiaAtardecer : MonoBehaviour
{
    [Header("Luz solar")]
    public Light sol;

    [Header("Duracion del ciclo")]
    public float duracionMinutos = 2f;

    [Header("Intensidad solar")]
    public float luzDia = 1.2f;
    public float luzNoche = 0.015f;

    [Header("Skybox")]
    [Range(0.01f, 1f)]
    public float exposicionNoche = 0.18f;

    [Header("Color nocturno")]
    public Color tinteNoche =
        new Color(0.30f, 0.38f, 0.65f);

    private float tiempo;

    private Material skyboxOriginal;
    private Material skyboxInstancia;

    private float exposicionDia = 1f;
    private Color tinteDia = Color.white;

    private bool tieneExposicion;
    private bool tieneTint;

    void Start()
    {
        if (sol == null)
            sol = RenderSettings.sun;

        // Conservar el Skybox original
        if (RenderSettings.skybox != null)
        {
            skyboxOriginal = RenderSettings.skybox;
            skyboxInstancia = new Material(skyboxOriginal);

            RenderSettings.skybox = skyboxInstancia;

            tieneExposicion =
                skyboxInstancia.HasProperty("_Exposure");

            tieneTint =
                skyboxInstancia.HasProperty("_Tint");

            if (!tieneTint &&
                skyboxInstancia.HasProperty("_SkyTint"))
            {
                tieneTint = true;
                tinteDia =
                    skyboxInstancia.GetColor("_SkyTint");
            }
            else if (tieneTint)
            {
                tinteDia =
                    skyboxInstancia.GetColor("_Tint");
            }

            if (tieneExposicion)
            {
                exposicionDia =
                    skyboxInstancia.GetFloat("_Exposure");
            }
        }
    }

    void Update()
    {
        if (sol == null) return;

        // Dos minutos para cada transición
        float duracion =
            Mathf.Max(1f, duracionMinutos * 60f);

        tiempo += Time.deltaTime;

        // 0 = día / 1 = noche
        float progreso = Mathf.PingPong(
            tiempo / duracion, 1f
        );

        // Transicion suave
        float cambio = Mathf.SmoothStep(
            0f, 1f, progreso
        );

        // Movimiento solar
        float angulo = Mathf.Lerp(
            35f, 180f, cambio
        );

        sol.transform.rotation =
            Quaternion.Euler(angulo, 170f, 0f);

        // Intensidad solar
        sol.intensity = Mathf.Lerp(
            luzDia, luzNoche, cambio
        );

        // Color solar
        sol.color = Color.Lerp(
            Color.white,
            new Color(0.25f, 0.30f, 0.55f),
            cambio
        );

        // Oscurecer Skybox sin reemplazar su textura
        if (skyboxInstancia != null)
        {
            if (tieneExposicion)
            {
                float exposicion = Mathf.Lerp(
                    exposicionDia,
                    exposicionNoche,
                    cambio
                );

                skyboxInstancia.SetFloat(
                    "_Exposure", exposicion
                );
            }

            if (tieneTint)
            {
                Color tinte = Color.Lerp(
                    tinteDia,
                    tinteNoche,
                    cambio
                );

                string propiedad =
                    skyboxInstancia.HasProperty("_Tint")
                    ? "_Tint" : "_SkyTint";

                skyboxInstancia.SetColor(
                    propiedad, tinte
                );
            }
        }

        // Iluminacion ambiental
        RenderSettings.ambientMode =
            UnityEngine.Rendering.AmbientMode.Flat;

        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.65f, 0.72f, 0.85f),
            new Color(0.008f, 0.012f, 0.035f),
            cambio
        );
    }

    void OnDestroy()
    {
        if (skyboxOriginal != null)
            RenderSettings.skybox = skyboxOriginal;

        if (skyboxInstancia != null)
            Destroy(skyboxInstancia);
    }
}
