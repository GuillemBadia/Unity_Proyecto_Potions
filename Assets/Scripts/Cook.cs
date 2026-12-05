using UnityEngine;
using UnityEngine.InputSystem;

public class Cook : MonoBehaviour
{
    public GameObject Player;
    public Inventory inventario;
    public GameObject CookingMenu;

    public FPSMovement PlayerMovement;
    public CamaraVertical CameraV;
    public CamaraHorizontal CameraH;

    private bool menuAbierto = false;

    private void Start()
    {
        if (Player != null)
        {
            PlayerMovement = Player.GetComponent<FPSMovement>();
            CameraV = Player.GetComponent<CamaraVertical>();
            CameraH = Player.GetComponent<CamaraHorizontal>();
        }

        CookingMenu.SetActive(false);
    }

    private void Update()
    {
        if (menuAbierto && Keyboard.current.fKey.wasPressedThisFrame)
        {
            CerrarCocina();
        }
    }

    public void Cooking()
    {
        menuAbierto = true;

        CookingMenu.SetActive(true);

        Debug.Log("Jesse! We have to cook, Jesse!");

        PlayerMovement.enabled = false;
        CameraV.enabled = false;
        CameraH.enabled = false;
    }

    public void CerrarCocina()
    {
        menuAbierto = false;

        Debug.Log("Cerrar Cocina");

        CookingMenu.SetActive(false);

        PlayerMovement.enabled = true;
        CameraV.enabled = true;
        CameraH.enabled = true;
    }
}