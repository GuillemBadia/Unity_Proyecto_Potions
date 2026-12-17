using UnityEngine;
using System;
using System.Collections;
using static IngredientesTipos;
using Unity.VisualScripting;

public class InventarioPociones : MonoBehaviour
{

    public int SpeedPot;
    public int JumpPot;
    public int FireballPot;

    public Inventory Ingredientes;

    public GameObject Warning;
    private Coroutine mensajeCoroutine;

    private InventoryUI InvetarioUi;
    public Canvas UI;

    public event Action OnInventoryChanged;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvetarioUi = UI.GetComponent<InventoryUI>();
    }

    public void CrearPocionSpeed()
    {
        AddPocion(PocionesType.Speed);
    }

    public void CrearPocionJump()
    {
        AddPocion(PocionesType.jump);
    }

    public void CrearPocionFireball()
    {
        AddPocion(PocionesType.Fireball);
    }

    public void AddPocion(PocionesType tipo)
    {
        switch (tipo)
        {
            case PocionesType.Speed:
                if (Ingredientes.BayBolete < 1 || Ingredientes.InkyCap < 1)
                {
                    Warning.SetActive(true);
                    mensajeCoroutine = StartCoroutine(OcultarMensaje());
                }
                else
                {
                    SpeedPot++;
                    Ingredientes.BayBolete--;
                    Ingredientes.InkyCap--;
                    InvetarioUi.ActualizarUI();
                }
                break;

            case PocionesType.jump:
                if (Ingredientes.BayBolete < 1 || Ingredientes.FlyAgaric < 1)
                {
                    Warning.SetActive(true);
                    mensajeCoroutine = StartCoroutine(OcultarMensaje());
                }
                else
                {
                    JumpPot++;
                    Ingredientes.FlyAgaric--;
                    Ingredientes.BayBolete--;
                    InvetarioUi.ActualizarUI();
                }
                break;

            case PocionesType.Fireball:
                if (Ingredientes.FlyAgaric < 1 || Ingredientes.InkyCap < 1)
                {
                    Warning.SetActive(true);
                    mensajeCoroutine = StartCoroutine(OcultarMensaje());
                }
                else
                {
                    FireballPot++;
                    Ingredientes.FlyAgaric--;
                    Ingredientes.InkyCap--;
                    InvetarioUi.ActualizarUI();
                }
                break;
        }
        OnInventoryChanged?.Invoke();
    }

    public int GetPocionesCount(PocionesType tipo)
    {
        switch (tipo)
        {
            case PocionesType.Speed:
                return SpeedPot;

            case PocionesType.jump:
                return JumpPot;

            case PocionesType.Fireball:
                return FireballPot;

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

    public bool ConsumirPocion(PocionesType tipo)
    {
        switch (tipo)
        {
            case PocionesType.Speed:
                if (SpeedPot <= 0) return false;
                SpeedPot--;
                break;

            case PocionesType.jump:
                if (JumpPot <= 0) return false;
                JumpPot--;
                break;

            case PocionesType.Fireball:
                if (FireballPot <= 0) return false;
                FireballPot--;
                break;

            default:
                return false;
        }

        OnInventoryChanged?.Invoke();

        return true;
    }
}
