using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Cook : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camera;
    public Inventory inventario;
    public GameObject CookingMenu;

    public GameObject SelectMarcador;

    private FPSMovement PlayerMovement;
    private CamaraVertical CameraV;
    private CamaraHorizontal CameraH;
    private RectTransform Select;
    private RectTransform BotonMarcado;

    public Button[] botones;

    public int botonSeleccionado = 0;
    private bool menuAbierto = false;

    private void Start()
    {

        PlayerMovement = Player.GetComponent<FPSMovement>();
        CameraV = Camera.GetComponent<CamaraVertical>();
        CameraH = Player.GetComponent<CamaraHorizontal>();
        Select = SelectMarcador.GetComponent<RectTransform>();

        CookingMenu.SetActive(false);
    }

    private void Update()
    {
        if (!menuAbierto) return;

        if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(-1);
        }


        if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(1);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            botones[botonSeleccionado].onClick.Invoke();
        }


        if (Keyboard.current.fKey.wasPressedThisFrame)
        {
            CerrarCocina();
        }
    }

    public void Cooking()
    {
        if (menuAbierto) return;

        menuAbierto = true;

        CookingMenu.SetActive(true);

        Debug.Log("Jesse! We have to cook, Jesse!");

        PlayerMovement.enabled = false;
        CameraV.enabled = false;
        CameraH.enabled = false;


        botonSeleccionado = 0;
        SeleccionarBoton();
    }

    private void CambiarSeleccion(int direccion)
    {
        botonSeleccionado += direccion;

        // Pasar del último al primero
        if (botonSeleccionado >= botones.Length)
            botonSeleccionado = 0;

        // Pasar del primero al último
        if (botonSeleccionado < 0)
            botonSeleccionado = botones.Length - 1;

        SeleccionarBoton();
    }

    private void SeleccionarBoton()
    {

        EventSystem.current.SetSelectedGameObject(botones[botonSeleccionado].gameObject);

        BotonMarcado = botones[botonSeleccionado].gameObject.GetComponent<RectTransform>();

        Select.transform.position = BotonMarcado.transform.position;
    }

    public void CerrarCocina()
    {
        menuAbierto = false;

        Debug.Log("Cerrar Cocina");

        CookingMenu.SetActive(false);

        PlayerMovement.enabled = true;
        CameraV.enabled = true;
        CameraH.enabled = true;


        EventSystem.current.SetSelectedGameObject(null);
    }
}