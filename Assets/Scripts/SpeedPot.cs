using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class SpeedPot : MonoBehaviour
{

    public GameObject Player;

    public InventarioPociones Pociones;

    private FPSMovement PlayerMovement;
    InputSystem_Actions inputs;

    public InventoryUI InventarioUI;

    private Coroutine TempPocion;


    void Start()
    {
        PlayerMovement = Player.GetComponent<FPSMovement>();
        inputs = new InputSystem_Actions();
        inputs.Enable();
    }


    void Update()
    {
        if (inputs.Player.Attack.WasPressedThisFrame()) {
            if (Pociones.SpeedPot > 0)
            {
                PlayerMovement.speed += 3;
                Pociones.SpeedPot--;
                InventarioUI.ActualizarUIpociones();
                TempPocion = StartCoroutine(AcabarPocion());
            }
        }
    }

    IEnumerator AcabarPocion()
    {
        yield return new WaitForSeconds(15);

        PlayerMovement.speed = 5;

        TempPocion = null;
    }
}
