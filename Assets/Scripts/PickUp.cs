using UnityEngine;
using UnityEngine.InputSystem;

public class PickUp : MonoBehaviour
{
    InputSystem_Actions inputs;

    public float distance = 3f;
    public LayerMask Pickup;
    public LayerMask Caldero;
    public LayerMask Shop;

    public Inventory inventario;
    public Cook Cook;

    public GameObject ManoRecojer;
    public GameObject Pocion;

    public GameObject Judio;

    private void Start()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();

        ManoRecojer.SetActive(false);
        Pocion.SetActive(false);
        Judio.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;

        Debug.DrawRay(transform.position, transform.forward * distance, Color.red);

        if (Physics.Raycast(transform.position, transform.forward, out hit, distance, Caldero, QueryTriggerInteraction.Collide))
        {
            Pocion.SetActive(true);
            if (inputs.Player.Interact.triggered)
            {
                Debug.Log("Let him cook");
                Cook.Cooking();
            }
        }
        else Pocion.SetActive(false);

        if (Physics.Raycast(transform.position, transform.forward, out hit, distance, Pickup, QueryTriggerInteraction.Collide))
        {
            ManoRecojer.SetActive(true);
            if (inputs.Player.Interact.triggered)
            {
                

                Ingredientes ingrediente = hit.collider.GetComponent<Ingredientes>();

                if (ingrediente != null)
                {
                    ingrediente.Recoger(inventario);
                }
            }
        }
        else ManoRecojer.SetActive(false);

        if (Physics.Raycast(transform.position, transform.forward, out hit, distance, Shop, QueryTriggerInteraction.Collide))
        {
            Judio.SetActive(true);
            if (inputs.Player.Interact.triggered)
            {
                

                Ingredientes ingrediente = hit.collider.GetComponent<Ingredientes>();

                if (ingrediente != null)
                {
                    ingrediente.Recoger(inventario);
                }
            }
        }
        else Judio.SetActive(false);
    }
}