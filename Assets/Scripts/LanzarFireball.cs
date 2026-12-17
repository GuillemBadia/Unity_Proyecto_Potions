using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static IngredientesTipos;

public class LanzarFireball : MonoBehaviour
{

    InputSystem_Actions inputs;

    public GameObject proyectilPrefab;
    public Transform puntoLanzamiento;
    public GameObject Camara;

    private InventarioPociones inventario;

    private void Start()
    {
        inventario = Camara.GetComponent<InventarioPociones>();
        inputs = new InputSystem_Actions();
        inputs.Enable();
    }

    private void Update()
    {

        if (inputs.Player.Attack.WasPressedThisFrame())
        {
            LanzarPocion();
        }
    }

    private void LanzarPocion()
    {
        if (inventario.FireballPot <= 0)
            return;

        if (!inventario.ConsumirPocion(PocionesType.Fireball)) return;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SonidoBeber();

        GameObject proyectil = Instantiate(proyectilPrefab, puntoLanzamiento.position, puntoLanzamiento.rotation);

        FireballPot fireball = proyectil.GetComponent<FireballPot>();

        if (fireball != null)
        {
            fireball.Lanzar(-puntoLanzamiento.up);
        }




        if (inventario.FireballPot <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}