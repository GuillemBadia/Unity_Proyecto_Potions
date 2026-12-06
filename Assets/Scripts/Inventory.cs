using UnityEngine;
using System;
using System.Collections;
using static IngredientesTipos;
using Unity.VisualScripting;

public class Inventory : MonoBehaviour
{

    public int BayBolete;
    public int InkyCap;
    public int FlyAgaric;

    public GameObject Warning;
    private Coroutine mensajeCoroutine;

    public event Action OnInventoryChanged;
    public void AddIngredient(IngredientType tipo)
    {
        switch (tipo)
        {
            case IngredientType.BayBolete:
                if (BayBolete >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());
                    
                }
                else
                {
                    BayBolete++;
                }
                   
                break;

            case IngredientType.BayBolete_Group:
                if (BayBolete >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());

                }
                else
                {
                    BayBolete++;
                    BayBolete++;
                }
                break;

            case IngredientType.InkyCap:
                if (InkyCap >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());

                }
                else
                {
                    InkyCap++;
                }
                
                break;

            case IngredientType.InkyCap_Group:
                if (InkyCap >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());

                }
                else
                {
                    InkyCap++;
                    InkyCap++;
                }
                break;

            case IngredientType.FlyAgaric:
                if (FlyAgaric >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());

                }
                else
                {
                    FlyAgaric++;
                }

                break;

            case IngredientType.FlyAgaric_Group:
                if (FlyAgaric >= 10)
                {
                    Warning.SetActive(true);

                    mensajeCoroutine = StartCoroutine(OcultarMensaje());

                }
                else
                {
                    FlyAgaric++;
                    FlyAgaric++;
                }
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

    IEnumerator OcultarMensaje()
    {
        yield return new WaitForSeconds(3);

        Warning.SetActive(false);

        mensajeCoroutine = null;
    }
}