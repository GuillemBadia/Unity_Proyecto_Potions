
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class GameManager : MonoBehaviour
{
    [Header("Menu de pausa")]
    public GameObject MenuPausa;
    public Button[] botones;

    public bool Pausa = false;

    private int seleccionActual = 0;

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        MenuPausa.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Abrir o cerrar pausa
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!Pausa)
                AbrirPausa();
            else
                Jugar();
        }

        // Si no está pausado, no navegar por el menú
        if (!Pausa) return;

        // Navegación
        if (Keyboard.current.wKey.wasPressedThisFrame ||
            Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(-1);
        }

        if (Keyboard.current.sKey.wasPressedThisFrame ||
            Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            CambiarSeleccion(1);
        }

        // Seleccionar botón
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            botones[seleccionActual].onClick.Invoke();
        }
    }

    public void AbrirPausa()
    {
        Pausa = true;

        MenuPausa.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        seleccionActual = 0;
        SeleccionarBoton();
    }

    private void CambiarSeleccion(int direccion)
    {
        seleccionActual += direccion;

        if (seleccionActual >= botones.Length)
            seleccionActual = 0;

        if (seleccionActual < 0)
            seleccionActual = botones.Length - 1;

        SeleccionarBoton();
    }

    private void SeleccionarBoton()
    {
        EventSystem.current.SetSelectedGameObject(
            botones[seleccionActual].gameObject
        );
    }

    public void Jugar()
    {
        Pausa = false;

        MenuPausa.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        EventSystem.current.SetSelectedGameObject(null);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}
