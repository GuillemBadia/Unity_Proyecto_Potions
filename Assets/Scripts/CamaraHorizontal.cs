
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(100)]
public class CamaraHorizontal : MonoBehaviour
{
    public float rotationSpeed = 0.01f;

    private Rigidbody rb;
    private float rotacionPendiente;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Time.timeScale == 0f) return;

        rotacionPendiente +=
            Mouse.current.delta.ReadValue().x * rotationSpeed;
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        if (Mathf.Abs(rotacionPendiente) < 0.0001f) return;

        Quaternion nuevaRotacion =
            rb.rotation * Quaternion.Euler(0f, rotacionPendiente, 0f);

        rb.MoveRotation(nuevaRotacion);

        rotacionPendiente = 0f;
    }
}
