
using System.Collections;
using UnityEngine;
using static IngredientesTipos;

public class jumpPot : MonoBehaviour
{
    public GameObject Player;
    public GameObject Camara;

    private InventarioPociones Pociones;
    private FPSMovement PlayerMovement;
    private InputSystem_Actions inputs;

    private Coroutine TempPocion;

    [Header("Configuracion")]
    public float aumentoSalto = 2f;
    public float duracion = 25f;
    public int maxStack = 10;

    private int stacks = 0;
    private float fuerzaSaltoBase = 7f;

    void Start()
    {
        PlayerMovement = Player.GetComponent<FPSMovement>();
        Pociones = Camara.GetComponent<InventarioPociones>();

        fuerzaSaltoBase = PlayerMovement.fuerzaSalto;

        inputs = new InputSystem_Actions();
        inputs.Enable();
    }

    void Update()
    {
        if (inputs.Player.Attack.WasPressedThisFrame())
        {
            BeberPocion();
        }
    }

    private void BeberPocion()
    {
        if (Pociones == null || stacks >= maxStack)
            return;

        if (!Pociones.ConsumirPocion(PocionesType.jump))
            return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SonidoBeber();

        stacks++;

        PlayerMovement.fuerzaSalto = fuerzaSaltoBase + (aumentoSalto * stacks);

        // Reiniciar temporizador.
        if (TempPocion != null)
            StopCoroutine(TempPocion);

        TempPocion = StartCoroutine(AcabarPocion());
    }

    IEnumerator AcabarPocion()
    {
        yield return new WaitForSeconds(duracion);

        stacks = 0;
        PlayerMovement.fuerzaSalto = fuerzaSaltoBase;

        TempPocion = null;
    }

    private void OnDestroy()
    {
        if (inputs != null)
        {
            inputs.Disable();
            inputs.Dispose();
        }
    }
}
