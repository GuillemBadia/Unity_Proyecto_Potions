using TMPro;
using UnityEngine;
using static IngredientesTipos;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventario;
    public InventarioPociones inventarioPociones;

    public TMP_Text bayBoleteText;
    public TMP_Text flyAgaricText;
    public TMP_Text inkyCapText;

    public TMP_Text PocionSpeed;
    public TMP_Text PocionJump;
    public TMP_Text PocionMolotov;

    void Start()
    {
        inventario.OnInventoryChanged += ActualizarUI;
        inventarioPociones.OnInventoryChanged += ActualizarUIpociones;

        ActualizarUI();
        ActualizarUIpociones();
    }

    public void ActualizarUI()
    {
        bayBoleteText.text = "Bay Bolete: " +
            inventario.GetIngredientCount(IngredientType.BayBolete);

        flyAgaricText.text = "Fly Agaric: " +
            inventario.GetIngredientCount(IngredientType.FlyAgaric);

        inkyCapText.text = "Inky Cap: " +
            inventario.GetIngredientCount(IngredientType.InkyCap);
    }

    public void ActualizarUIpociones()
    {
        PocionSpeed.text = "x" +
            inventarioPociones.GetPocionesCount(PocionesType.Speed);

        PocionJump.text = "x" +
            inventarioPociones.GetPocionesCount(PocionesType.jump);

        PocionMolotov.text = "x" +
            inventarioPociones.GetPocionesCount(PocionesType.Fireball);
    }
}