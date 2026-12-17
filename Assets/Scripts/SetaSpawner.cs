
using UnityEngine;
using System.Collections.Generic;

public class SetaSpawner : MonoBehaviour
{
    public Terrain terreno;

    public GameObject[] prefabsSetas;

    public int cantidadSetas = 5000;
    public float distanciaMinima = 2f;
    public int intentosPorSeta = 30;

    [Header("Zonas donde no generar setas")]
    public BoxCollider[] zonasProhibidas;

    private List<Vector3> posicionesOcupadas = new List<Vector3>();

    private void Start()
    {
        GenerarSetas();
    }

    public void GenerarSetas()
    {
        posicionesOcupadas.Clear();

        int generadas = 0;

        for (int i = 0; i < cantidadSetas; i++)
        {
            for (int intento = 0; intento < intentosPorSeta; intento++)
            {
                Vector3 posicion = ObtenerPosicionAleatoria();

                if (EsPosicionValida(posicion))
                {
                    CrearSeta(posicion);
                    posicionesOcupadas.Add(posicion);

                    generadas++;
                    break;
                }
            }
        }

        Debug.Log("Setas generadas: " + generadas);
    }

    private Vector3 ObtenerPosicionAleatoria()
    {
        Vector3 posicionTerreno = terreno.transform.position;
        Vector3 tamanoTerreno = terreno.terrainData.size;

        float x = Random.Range(0f, tamanoTerreno.x);
        float z = Random.Range(0f, tamanoTerreno.z);

        Vector3 posicion = new Vector3(
            posicionTerreno.x + x,
            0f,
            posicionTerreno.z + z
        );

        posicion.y = terreno.SampleHeight(posicion) + posicionTerreno.y;

        return posicion;
    }

    private bool EsPosicionValida(Vector3 posicion)
    {
        // Comprobar primero las zonas prohibidas
        if (EstaEnZonaProhibida(posicion))
            return false;

        // Comprobar distancia con otras setas
        foreach (Vector3 ocupada in posicionesOcupadas)
        {
            float distancia = Vector2.Distance(
                new Vector2(posicion.x, posicion.z),
                new Vector2(ocupada.x, ocupada.z)
            );

            if (distancia < distanciaMinima)
                return false;
        }

        return true;
    }

    private bool EstaEnZonaProhibida(Vector3 posicion)
    {
        foreach (BoxCollider zona in zonasProhibidas)
        {
            if (zona == null) continue;

            Vector3 puntoLocal = zona.transform.InverseTransformPoint(posicion);

            if (puntoLocal.x >= zona.center.x - zona.size.x / 2 &&
                puntoLocal.x <= zona.center.x + zona.size.x / 2 &&
                puntoLocal.y >= zona.center.y - zona.size.y / 2 &&
                puntoLocal.y <= zona.center.y + zona.size.y / 2 &&
                puntoLocal.z >= zona.center.z - zona.size.z / 2 &&
                puntoLocal.z <= zona.center.z + zona.size.z / 2)
            {
                return true;
            }
        }

        return false;
    }

    private void CrearSeta(Vector3 posicion)
    {
        int indice = Random.Range(0, prefabsSetas.Length);

        GameObject prefab = prefabsSetas[indice];

        Quaternion rotacion = Quaternion.Euler(
            0f,
            Random.Range(0f, 360f),
            0f
        );

        Instantiate(prefab, posicion, rotacion);
    }
}
