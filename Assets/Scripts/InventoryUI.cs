using TMPro;
using UnityEngine;
using static IngredientesTipos;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventario;

    public TMP_Text bayBoleteText;
    public TMP_Text flyAgaricText;
    public TMP_Text inkyCapText;

    void Start()
    {
        if (inventario == null)
        {
            Debug.LogError("No se ha asignado el inventario");
            return;
        }

        // Escuchar cambios en el inventario
        inventario.OnInventoryChanged += ActualizarUI;

        // Mostrar cantidades iniciales
        ActualizarUI();
    }

    void ActualizarUI()
    {
        bayBoleteText.text = "Bay Bolete: " +
            inventario.GetIngredientCount(IngredientType.BayBolete);

        flyAgaricText.text = "Fly Agaric: " +
            inventario.GetIngredientCount(IngredientType.FlyAgaric);

        inkyCapText.text = "Inky Cap: " +
            inventario.GetIngredientCount(IngredientType.InkyCap);
    }

    void OnDestroy()
    {
        if (inventario != null)
        {
            inventario.OnInventoryChanged -= ActualizarUI;
        }
    }
}