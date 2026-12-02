
using UnityEngine;

public class ColorArboles : MonoBehaviour
{
    [Header("Color de las hojas")]
    public Color verdePrincipal = new Color(0.28f, 0.48f, 0.16f);

    [Header("Variacion de color")]
    [Range(0f, 0.3f)]
    public float variacion = 0.08f;

    [ContextMenu("Aplicar color a los arboles")]
    public void AplicarColor()
    {
        Renderer[] renderers =
            GetComponentsInChildren<Renderer>(true);

        foreach (Renderer r in renderers)
        {
            Material[] materiales = r.materials;

            foreach (Material mat in materiales)
            {
                if (mat == null) continue;

                if (mat.HasProperty("_BaseColor"))
                {
                    Color color = verdePrincipal;
                    float cambio = Random.Range(-variacion, variacion);
                    color *= (1f + cambio);
                    mat.SetColor("_BaseColor", color);
                }
                else if (mat.HasProperty("_Color"))
                {
                    mat.color = verdePrincipal;
                }
            }
        }
    }
}
