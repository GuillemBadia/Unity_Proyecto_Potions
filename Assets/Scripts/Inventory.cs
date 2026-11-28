using UnityEngine;
using System;
using static IngredientesTipos;

public class Inventory : MonoBehaviour
{

    public int BayBolete;
    public int InkyCap;
    public int FlyAgaric;

    public event Action OnInventoryChanged;
    public void AddIngredient(IngredientType tipo)
    {
        switch (tipo)
        {
            case IngredientType.BayBolete:
                BayBolete++;
                break;

            case IngredientType.BayBolete_Group:
                BayBolete++;
                BayBolete++;
                break;

            case IngredientType.InkyCap:
                InkyCap++;
                break;

            case IngredientType.InkyCap_Group:
                InkyCap++;
                InkyCap++;
                break;

            case IngredientType.FlyAgaric:
                FlyAgaric++;
                break;

            case IngredientType.FlyAgaric_Group:
                FlyAgaric++;
                FlyAgaric++;
                break;
        }

        OnInventoryChanged?.Invoke();
    }

    // Consultar cantidades
    public int GetIngredientCount(IngredientType tipo)
    {
        switch (tipo)
        {
            case IngredientType.BayBolete:
                return BayBolete;

            case IngredientType.InkyCap:
                return InkyCap;

            case IngredientType.FlyAgaric:
                return FlyAgaric;

            default:
                return 0;
        }
    }
}