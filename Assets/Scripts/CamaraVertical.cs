
using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraVertical : MonoBehaviour
{
    public float rotationSpeed = 0.01f;
    public float rotacion;

    public float limiteArriba = 80f;
    public float limiteAbajo = -80f;

    private void Start()
    {
        rotacion = transform.localEulerAngles.x;

        if (rotacion > 180f)
            rotacion -= 360f;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Time.timeScale == 0f) return;

        rotacion -= Mouse.current.delta.ReadValue().y * rotationSpeed;

        rotacion = Mathf.Clamp(
            rotacion,
            limiteAbajo,
            limiteArriba
        );

        transform.localRotation = Quaternion.Euler(
            rotacion,
            0f,
            0f
        );
    }
}
