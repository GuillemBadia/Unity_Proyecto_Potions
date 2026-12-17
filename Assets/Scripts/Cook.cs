
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using static IngredientesTipos;

public class Cook : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camera;
    public GameObject CookingMenu;
    public GameObject SelectMarcador;

    private FPSMovement PlayerMovement;
    private CamaraVertical CameraV;
    private CamaraHorizontal CameraH;
    private RectTransform Select;
    private RectTransform BotonMarcado;

    [Header("Imágenes de ingredientes")]
    public GameObject[] imagenesPos1;
    public GameObject[] imagenesPos2;

    private Inventory inventario;

    [Header("Inventario de pociones")]
    public InventarioPociones inventarioPociones;

    [Header("Botones de ingredientes")]
    public Button[] botones;

    public int botonSeleccionado = 0;

    private bool menuAbierto = false;

    private IngredientType? primerIngrediente = null;

    private void Start()
    {
        PlayerMovement = Player.GetComponent<FPSMovement>();
        CameraV = Camera.GetComponent<CamaraVertical>();
        CameraH = Player.GetComponent<CamaraHorizontal>();

        Select = SelectMarcador.GetComponent<RectTransform>();
        inventario = Camera.GetComponent<Inventory>();

        CookingMenu.SetActive(false);
    }

    private void Update()
    {
        if (!menuAbierto) return;
        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.rightArrowKey.wasPressedThisFrame)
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
        primerIngrediente = null;

        OcultarImagenes();

        CookingMenu.SetActive(true);

        PlayerMovement.enabled = false;
        CameraV.enabled = false;
        CameraH.enabled = false;

        botonSeleccionado = 0;
        SeleccionarBoton();
    }

    private void CambiarSeleccion(int direccion)
    {
        botonSeleccionado += direccion;

        if (botonSeleccionado >= botones.Length)
            botonSeleccionado = 0;

        if (botonSeleccionado < 0)
            botonSeleccionado = botones.Length - 1;

        SeleccionarBoton();
    }

    private void SeleccionarBoton()
    {
        EventSystem.current.SetSelectedGameObject(
            botones[botonSeleccionado].gameObject
        );

        BotonMarcado = botones[botonSeleccionado]
            .GetComponent<RectTransform>();

        Select.transform.position = BotonMarcado.transform.position;
    }



    public void SeleccionarBayBolete()
    {
        SeleccionarIngrediente(IngredientType.BayBolete);
    }

    public void SeleccionarFlyAgaric()
    {
        SeleccionarIngrediente(IngredientType.FlyAgaric);
    }

    public void SeleccionarInkyCap()
    {
        SeleccionarIngrediente(IngredientType.InkyCap);
    }

    private void SeleccionarIngrediente(IngredientType ingrediente)
    {
        if (primerIngrediente == null)
        {
            primerIngrediente = ingrediente;

            MostrarImagen(ingrediente, 1);

            Debug.Log("Primer ingrediente: " + ingrediente);
            return;
        }

        if (primerIngrediente.Value == ingrediente)
        {
            Debug.Log("No puedes seleccionar dos veces el mismo ingrediente.");
            return;
        }

        MostrarImagen(ingrediente, 2);

        Debug.Log("Segundo ingrediente: " + ingrediente);

        CombinarIngredientes(primerIngrediente.Value, ingrediente);

        primerIngrediente = null;
    }

    private void CombinarIngredientes(
        IngredientType ingrediente1,
        IngredientType ingrediente2)
    {
        if ((ingrediente1 == IngredientType.BayBolete &&
             ingrediente2 == IngredientType.InkyCap) ||
            (ingrediente1 == IngredientType.InkyCap &&
             ingrediente2 == IngredientType.BayBolete))
        {
            inventarioPociones.AddPocion(PocionesType.Speed);
            OcultarImagenes();
        }
        else if ((ingrediente1 == IngredientType.BayBolete &&
                  ingrediente2 == IngredientType.FlyAgaric) ||
                 (ingrediente1 == IngredientType.FlyAgaric &&
                  ingrediente2 == IngredientType.BayBolete))
        {
            inventarioPociones.AddPocion(PocionesType.jump);
            OcultarImagenes();
        }
        else if ((ingrediente1 == IngredientType.FlyAgaric &&
                  ingrediente2 == IngredientType.InkyCap) ||
                 (ingrediente1 == IngredientType.InkyCap &&
                  ingrediente2 == IngredientType.FlyAgaric))
        {
            inventarioPociones.AddPocion(PocionesType.Fireball);
            OcultarImagenes();
        }
    }

    public void CerrarCocina()
    {
        menuAbierto = false;
        primerIngrediente = null;

        OcultarImagenes();

        CookingMenu.SetActive(false);

        PlayerMovement.enabled = true;
        CameraV.enabled = true;
        CameraH.enabled = true;

        EventSystem.current.SetSelectedGameObject(null);
    }

    private void OcultarImagenes()
    {
        foreach (GameObject imagen in imagenesPos1)
            imagen.SetActive(false);

        foreach (GameObject imagen in imagenesPos2)
            imagen.SetActive(false);
    }

    private int ObtenerIndice(IngredientType ingrediente)
    {
        switch (ingrediente)
        {
            case IngredientType.BayBolete:
                return 0;

            case IngredientType.FlyAgaric:
                return 1;

            case IngredientType.InkyCap:
                return 2;

            default:
                return -1;
        }
    }

    private void MostrarImagen(IngredientType ingrediente, int posicion)
    {
        int indice = ObtenerIndice(ingrediente);

        if (indice < 0) return;

        if (posicion == 1)
            imagenesPos1[indice].SetActive(true);
        else
            imagenesPos2[indice].SetActive(true);
    }
}
