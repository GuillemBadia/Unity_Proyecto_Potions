using UnityEngine;
using System.Collections;

public class HuertoController : MonoBehaviour
{
    [Header("Setas")]
    public GameObject prefabNormal;
    public GameObject prefabDoble;

    [Header("Spawner")]
    public Transform[] puntosCultivo;


    public float tiempoCrecimiento = 300f;
    [Range(0f, 100f)]
    public float probabilidadDoble = 30f;

    private GameObject[] setasPlantadas;

    private void Start()
    {
        setasPlantadas = new GameObject[puntosCultivo.Length];

        StartCoroutine(CicloCrecimiento());
    }

    private IEnumerator CicloCrecimiento()
    {

        ComprobarCultivo();

        while (true)
        {
            yield return new WaitForSecondsRealtime(tiempoCrecimiento);

            ComprobarCultivo();
        }
    }

    private void ComprobarCultivo()
    {
        for (int i = 0; i < puntosCultivo.Length; i++)
        {
            if (setasPlantadas[i] == null)
            {
                CrearSeta(i);
            }
        }
    }

    private void CrearSeta(int indice)
    {
        GameObject prefabElegido = prefabNormal;


        if (Random.Range(0f, 100f) < probabilidadDoble)
        {
            prefabElegido = prefabDoble;
        }

        if (prefabElegido == null || puntosCultivo[indice] == null) return;

        Transform punto = puntosCultivo[indice];

        GameObject nuevaSeta = Instantiate(prefabElegido, punto.position, punto.rotation,transform);

        setasPlantadas[indice] = nuevaSeta;
    }
}
