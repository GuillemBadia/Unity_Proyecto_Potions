using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static IngredientesTipos;

public class jumpPot : MonoBehaviour
{

    public GameObject Player;
    public GameObject Camara;
    public Canvas Canva;

    private InventarioPociones Pociones;

    private FPSMovement PlayerMovement;
    InputSystem_Actions inputs;

    public InventoryUI InventarioUI;

    private Coroutine TempPocion;


    void Start()
    {
        PlayerMovement = Player.GetComponent<FPSMovement>();
        InventarioUI = Canva.GetComponent<InventoryUI>();
        Pociones = Camara.GetComponent<InventarioPociones>();
        inputs = new InputSystem_Actions();
        inputs.Enable();
    }


    void Update()
    {
        if (inputs.Player.Attack.WasPressedThisFrame())
        {
            if (Pociones.JumpPot > 0)
            {
                PlayerMovement.fuerzaSalto += 4;
                Pociones.ConsumirPocion(PocionesType.jump);

                TempPocion = StartCoroutine(AcabarPocion());

            }
        }
    }

    IEnumerator AcabarPocion()
    {
        yield return new WaitForSeconds(15);

        PlayerMovement.fuerzaSalto = 7;

        TempPocion = null;
    }
}
