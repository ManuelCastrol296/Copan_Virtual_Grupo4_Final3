
using UnityEngine;

public class LimiteDelMapa : MonoBehaviour
{
    [Header("TERRENO")]
    public Terrain terreno;

    [Header("CONFIGURACION DE PAREDES")]
    public float grosor = 2f;
    public float alturaExtra = 15f;

    [Header("MENSAJES")]
    public bool mostrarMensajesConsola = true;

    [ContextMenu("CONFIGURAR LIMITES DEL MAPA")]
    public void ConfigurarParedes()
    {
        if (terreno == null)
        {
            Debug.LogError("ERROR: Debes asignar TerrenoRC.");
            return;
        }

        Vector3 pos = terreno.transform.position;
        Vector3 size = terreno.terrainData.size;

        float altura = size.y + alturaExtra;
        float centroY = pos.y + altura / 2f;

        Configurar("Norte",
            new Vector3(pos.x + size.x / 2f,
                        centroY,
                        pos.z + size.z + grosor / 2f),
            new Vector3(size.x + grosor * 2f,
                        altura, grosor));

        Configurar("Sur",
            new Vector3(pos.x + size.x / 2f,
                        centroY,
                        pos.z - grosor / 2f),
            new Vector3(size.x + grosor * 2f,
                        altura, grosor));

        Configurar("Este",
            new Vector3(pos.x + size.x + grosor / 2f,
                        centroY,
                        pos.z + size.z / 2f),
            new Vector3(grosor,
                        altura, size.z + grosor * 2f));

        Configurar("Oeste",
            new Vector3(pos.x - grosor / 2f,
                        centroY,
                        pos.z + size.z / 2f),
            new Vector3(grosor,
                        altura, size.z + grosor * 2f));

        Debug.Log("LIMITES DEL MAPA CONFIGURADOS");
        Debug.Log("Pared Norte: OK");
        Debug.Log("Pared Sur: OK");
        Debug.Log("Pared Este: OK");
        Debug.Log("Pared Oeste: OK");
        Debug.Log("Dimensiones: " + size.x + " x " + size.z);
   
    }

    private void Configurar(
        string nombre,
        Vector3 posicion,
        Vector3 dimensiones)
    {
        Transform pared = transform.Find(nombre);

        if (pared == null)
        {
            Debug.LogError("No se encontro la pared: " + nombre);
            return;
        }

        pared.position = posicion;
        pared.rotation = Quaternion.identity;
        pared.localScale = Vector3.one;
        BoxCollider col = pared.GetComponent<BoxCollider>();

        //No se pierde la barreara
        if (col == null)
            col = pared.gameObject.AddComponent<BoxCollider>();

        col.center = Vector3.zero;
        col.size = dimensiones;
        col.isTrigger = false;
        col.enabled = true;

        MeshRenderer visual =
            pared.GetComponent<MeshRenderer>();

        if (visual != null)
            visual.enabled = false;

        if (mostrarMensajesConsola)
            Debug.Log("Pared " + nombre +
                      " configurada e invisible.");
    }
}
