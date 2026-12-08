using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MenuPrincipal : MonoBehaviour
{

    public Button[] botones;

    private int seleccionActual = 0;

    private void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SeleccionarBoton();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame || Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(1);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            botones[seleccionActual].onClick.Invoke();
        }
    }

    private void CambiarSeleccion(int direccion)
    {
        seleccionActual += direccion;

        if (seleccionActual >= botones.Length) seleccionActual = 0;

        if (seleccionActual < 0) seleccionActual = botones.Length - 1;

        SeleccionarBoton();
    }

    private void SeleccionarBoton()
    {
        EventSystem.current.SetSelectedGameObject(botones[seleccionActual].gameObject);
    }

    public void Jugar()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        SceneManager.LoadScene("Bosque");
    }

    public void Salir()
    {
        Application.Quit();
    }
}