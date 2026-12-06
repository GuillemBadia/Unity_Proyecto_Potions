using UnityEngine;
using UnityEngine.InputSystem;

public class Pociones : MonoBehaviour
{
    public InventarioPociones inventarioPociones;

    [Header("Pociones en la mano")]
    public GameObject PocionVelocidad;
    public GameObject PocionSalto;
    public GameObject PocionFuego;

    private void Start()
    {

        OcultarTodasLasPociones();

        SeleccionarPrimeraPocion();
    }

    private void Update()
    {
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SeleccionarPocion(1);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SeleccionarPocion(2);
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SeleccionarPocion(3);
        }

        if (inventarioPociones.SpeedPot <= 0 & inventarioPociones.JumpPot <= 0 & inventarioPociones.FireballPot <= 0)
        {
            OcultarTodasLasPociones();
        }
    }

    private void SeleccionarPocion(int numero)
    {
        OcultarTodasLasPociones();

        switch (numero)
        {
            case 1:
                if (inventarioPociones.SpeedPot > 0)
                    PocionVelocidad.SetActive(true);
                break;

            case 2:
                if (inventarioPociones.JumpPot > 0)
                    PocionSalto.SetActive(true);
                break;

            case 3:
                if (inventarioPociones.FireballPot > 0)
                    PocionFuego.SetActive(true);
                break;
        }
    }

    private void SeleccionarPrimeraPocion()
    {
        if (inventarioPociones.SpeedPot > 0)
            SeleccionarPocion(1);

        else if (inventarioPociones.JumpPot > 0)
            SeleccionarPocion(2);

        else if (inventarioPociones.FireballPot > 0)
            SeleccionarPocion(3);
    }

    private void OcultarTodasLasPociones()
    {
        PocionVelocidad.SetActive(false);
        PocionSalto.SetActive(false);
        PocionFuego.SetActive(false);
    }
}