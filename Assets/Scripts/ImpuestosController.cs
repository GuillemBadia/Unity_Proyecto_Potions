
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static IngredientesTipos;
using TMPro;
using System.Text;

[System.Serializable]
public class PocionRequerida
{
    public PocionesType tipo;
    public int cantidad;
}

public class ImpuestosController : MonoBehaviour
{
    [Header("Tiempo entre cuotas")]
    public float tiempoEntreCuotas = 180f;

    public List<PocionRequerida> cuotaActual = new List<PocionRequerida>();

    private int numeroCuota = 0;

    public InventarioPociones inventarioPociones;
    public GameObject PantallaDerrota;

    private float tiempoRestante;
    private bool partidaPerdida = false;
    private bool cuotaPagada = false;

    public TMP_Text TituloCuota;
    public TMP_Text TextoCuota;

    private void Start()
    {
        GenerarCuota();
        StartCoroutine(CicloCuotas());
    }

    private IEnumerator CicloCuotas()
    {
        while (!partidaPerdida)
        {
            tiempoRestante = tiempoEntreCuotas;

            while (tiempoRestante > 0)
            {
                tiempoRestante -= Time.deltaTime;
                yield return null;
            }

            // Si no se ha pagado la cuota, pierdes.
            if (!cuotaPagada)
            {
                PerderPartida();
                yield break;
            }

            // Si se pagó, aparece el siguiente pedido.
            cuotaPagada = false;
            GenerarCuota();
        }
    }

    public void GenerarCuota()
    {
        cuotaActual.Clear();

        List<PocionesType> tiposDisponibles = new List<PocionesType>
        {
            PocionesType.Speed,
            PocionesType.jump,
            PocionesType.Fireball
        };

        int maxTipos = Mathf.Min(3, 1 + numeroCuota / 2);
        int cantidadTipos = Random.Range(1, maxTipos + 1);
        int maxCantidad = 2 + numeroCuota / 2;

        for (int i = 0; i < tiposDisponibles.Count; i++)
        {
            int aleatorio = Random.Range(i, tiposDisponibles.Count);

            PocionesType temporal = tiposDisponibles[i];
            tiposDisponibles[i] = tiposDisponibles[aleatorio];
            tiposDisponibles[aleatorio] = temporal;
        }

        for (int i = 0; i < cantidadTipos; i++)
        {
            PocionRequerida requisito = new PocionRequerida();
            requisito.tipo = tiposDisponibles[i];
            requisito.cantidad = Random.Range(1, maxCantidad + 1);

            cuotaActual.Add(requisito);
        }

        numeroCuota++;
        ActualizarCanvas();
    }

    private void ActualizarCanvas()
    {
        TituloCuota.text = "Impuestos:";

        StringBuilder texto = new StringBuilder();
        texto.AppendLine("");

        foreach (PocionRequerida requisito in cuotaActual)
        {
            string nombre = "";

            switch (requisito.tipo)
            {
                case PocionesType.Speed:
                    nombre = "Pocion de velocidad";
                    break;

                case PocionesType.jump:
                    nombre = "Pocion de salto";
                    break;

                case PocionesType.Fireball:
                    nombre = "Pocion de fuego";
                    break;
            }

            texto.AppendLine(nombre + ": " + requisito.cantidad);
        }

        TextoCuota.text = texto.ToString();
    }

    public void RecogerCuota()
    {
        if (partidaPerdida || cuotaPagada) return;

        // Comprobar que tienes todas las pociones necesarias.
        foreach (PocionRequerida requisito in cuotaActual)
        {
            int disponibles = inventarioPociones.GetPocionesCount(requisito.tipo);

            if (disponibles < requisito.cantidad)
            {
                Debug.Log("No tienes suficientes pociones para pagar la cuota.");
                return;
            }
        }

        // Consumir las pociones.
        foreach (PocionRequerida requisito in cuotaActual)
        {
            for (int i = 0; i < requisito.cantidad; i++)
            {
                inventarioPociones.ConsumirPocion(requisito.tipo);
            }
        }

        // Marcar la cuota como pagada.
        cuotaPagada = true;

        // Mostrar que ya está pagada.
        TituloCuota.text = "¡Cuota pagada!";
        TextoCuota.text = "Has pagado los impuestos.\nPreparate para el siguiente pedido.";
    }

    private void PerderPartida()
    {
        partidaPerdida = true;

        if (PantallaDerrota != null)
            PantallaDerrota.SetActive(true);

        Time.timeScale = 0f;
    }
}
