
using UnityEngine;
using System.Collections.Generic;

public class GenerateTree : MonoBehaviour
{

    public Terrain terreno;


    public GameObject[] prefabsArboles;


    public int cantidadArboles = 200;
    public float distanciaMinima = 5f;
    public int intentosPorArbol = 30;


    public float escalaMinima = 0.8f;
    public float escalaMaxima = 1.3f;


    public Transform contenedor;

    [Header("Zonas donde no generar árboles")]
    public BoxCollider[] zonasProhibidas;

    private List<Vector3> posicionesOcupadas = new List<Vector3>();

    private void Start()
    {
        GenerarArboles();
    }

    public void GenerarArboles()
    {
        if (terreno == null || prefabsArboles.Length == 0)
        {
            Debug.LogWarning("Falta asignar el terreno o los prefabs.");
            return;
        }

        posicionesOcupadas.Clear();

        int generados = 0;

        for (int i = 0; i < cantidadArboles; i++)
        {
            bool posicionEncontrada = false;

            for (int intento = 0; intento < intentosPorArbol; intento++)
            {
                Vector3 posicion = ObtenerPosicionAleatoria();

                if (EsPosicionValida(posicion))
                {
                    CrearArbol(posicion);
                    posicionesOcupadas.Add(posicion);

                    generados++;
                    posicionEncontrada = true;
                    break;
                }
            }

            if (!posicionEncontrada)
            {
                Debug.LogWarning("No se encontro espacio para mas arboles.");
                break;
            }
        }

        Debug.Log("Arboles generados: " + generados);
    }

    private Vector3 ObtenerPosicionAleatoria()
    {
        Vector3 posicionTerreno = terreno.transform.position;
        Vector3 tamanoTerreno = terreno.terrainData.size;

        float x = Random.Range(0f, tamanoTerreno.x);
        float z = Random.Range(0f, tamanoTerreno.z);

        Vector3 posicion = new Vector3(posicionTerreno.x + x, 0f, posicionTerreno.z + z);

        posicion.y = terreno.SampleHeight(posicion) + posicionTerreno.y;

        return posicion;
    }

    private bool EsPosicionValida(Vector3 posicion)
    {
        foreach (Vector3 ocupada in posicionesOcupadas)
        {
            if (EstaEnZonaProhibida(posicion))
                return false;

            float distancia = Vector2.Distance( new Vector2(posicion.x, posicion.z), new Vector2(ocupada.x, ocupada.z));

            if (distancia < distanciaMinima)
                return false;
        }

        return true;
    }

    private void CrearArbol(Vector3 posicion)
    {
        int indice = Random.Range(0, prefabsArboles.Length);

        GameObject prefab = prefabsArboles[indice];

        float escala = Random.Range(escalaMinima, escalaMaxima);

        Quaternion rotacion = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        GameObject arbol = Instantiate(prefab,posicion,rotacion,contenedor);

        arbol.transform.localScale = prefab.transform.localScale * escala;
    }

    private bool EstaEnZonaProhibida(Vector3 posicion)
    {
        foreach (BoxCollider zona in zonasProhibidas)
        {
            if (zona == null) continue;

            // Comprueba si la posición está dentro del collider.
            Vector3 puntoLocal = zona.transform.InverseTransformPoint(posicion);

            if (zona.center.x - zona.size.x / 2 <= puntoLocal.x &&
                zona.center.x + zona.size.x / 2 >= puntoLocal.x &&
                zona.center.y - zona.size.y / 2 <= puntoLocal.y &&
                zona.center.y + zona.size.y / 2 >= puntoLocal.y &&
                zona.center.z - zona.size.z / 2 <= puntoLocal.z &&
                zona.center.z + zona.size.z / 2 >= puntoLocal.z)
            {
                return true;
            }
        }

        return false;
    }
}
