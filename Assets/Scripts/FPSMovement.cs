
using UnityEngine;
using UnityEngine.InputSystem;

public class FPSMovement : MonoBehaviour
{
    private InputSystem_Actions inputs;
    private Rigidbody rb;
    private Animator animator;

    [Header("Referencias")]
    public Animator Animador;

    [Header("Movimiento")]
    public float speed = 5f;
    public float velocidadAtras = 0.5f;
    public float velocidadLateral = 0.75f;
    public float multiplicadorSprint = 2f;

    [Header("Salto")]
    public float fuerzaSalto = 7f;
    private bool saltando = false;
    private float tiempoSalto = 0f;

    [Header("Control del salto")]
    public float tiempoIgnorarSuelo = 0.2f;

    [Header("Deteccion del suelo")]
    public float distanciaSuelo = 0.5f;
    public float radioSuelo = 0.25f;
    public float alturaOrigenSuelo = 0.2f;
    public float anguloMaximoPendiente = 50f;
    public LayerMask capasSuelo = ~0;

    [Header("Animaciones")]
    public string parametroVelocidad = "Velocidad";
    public float suavizadoAnimacion = 0.15f;

    [Header("Caida")]
    public float velocidadAdherenciaSuelo = 2f;

    private Vector2 movimientoInput;
    private bool quiereSaltar;
    private bool Grounded;
    private Vector3 normalSuelo = Vector3.up;

    private float velocidadAnimacion;


    private void Start()
    {
        inputs = new InputSystem_Actions();
        inputs.Enable();

        rb = GetComponent<Rigidbody>();

        if (Animador == null)
            Animador = GetComponentInChildren<Animator>();

        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Update()
    {
        movimientoInput = inputs.Player.Move.ReadValue<Vector2>();

        if (inputs.Player.Jump.WasPressedThisFrame())
            quiereSaltar = true;

        ActualizarAnimacion();

        if (AudioManager.Instance != null)
        {
            bool caminando = Grounded && movimientoInput.magnitude > 0.1f;
            AudioManager.Instance.ActualizarPasos(caminando);
        }
    }

    private void FixedUpdate()
    {
        if (transform.position.y < 0)
        {
            rb.position = new Vector3(320, 15, 30);
            rb.linearVelocity = Vector3.zero;
            return;
        }

        ComprobarSuelo();
        MoverPersonaje();

        if (quiereSaltar)
        {
            if (Grounded && !saltando)
                Saltar();

            quiereSaltar = false;
        }
    }
    private void ComprobarSuelo()
    {
        // Mientras saltamos, ignoramos temporalmente el suelo.
        if (saltando && Time.fixedTime - tiempoSalto < tiempoIgnorarSuelo)
        {
            Grounded = false;
            return;
        }

        Vector3 origen = rb.position + Vector3.up * alturaOrigenSuelo;

        RaycastHit hit;

        bool haDetectadoSuelo = Physics.SphereCast(
            origen,
            radioSuelo,
            Vector3.down,
            out hit,
            distanciaSuelo,
            capasSuelo,
            QueryTriggerInteraction.Ignore
        );

        if (haDetectadoSuelo)
        {
            float angulo = Vector3.Angle(hit.normal, Vector3.up);

            Grounded = angulo <= anguloMaximoPendiente;

            if (Grounded)
            {
                normalSuelo = hit.normal;

                if (saltando && rb.linearVelocity.y <= 0f)
                    saltando = false;
            }
        }
        else
        {
            Grounded = false;
            normalSuelo = Vector3.up;
        }

        Debug.DrawRay(
            origen,
            Vector3.down * distanciaSuelo,
            Grounded ? Color.green : Color.red
        );
    }

    private void MoverPersonaje()
    {
        Vector3 direccionLocal = new Vector3(
            movimientoInput.x,
            0f,
            movimientoInput.y
        );

        direccionLocal = Vector3.ClampMagnitude(direccionLocal, 1f);

        Vector3 direccionMundo = transform.TransformDirection(direccionLocal);

        float multiplicador = 1f;

        if (movimientoInput.y < -0.1f)
        {
            multiplicador = velocidadAtras;
        }
        else if (Mathf.Abs(movimientoInput.y) < 0.1f &&
                 Mathf.Abs(movimientoInput.x) > 0.1f)
        {
            multiplicador = velocidadLateral;
        }

        bool corriendo = Grounded &&
                         movimientoInput.y > 0.1f &&
                         Keyboard.current != null &&
                         (Keyboard.current.leftShiftKey.isPressed ||
                          Keyboard.current.rightShiftKey.isPressed);

        if (corriendo)
            multiplicador *= multiplicadorSprint;

        Vector3 velocidadMovimiento = direccionMundo * speed * multiplicador;

        if (Grounded)
        {
            velocidadMovimiento =
                Vector3.ProjectOnPlane(velocidadMovimiento, normalSuelo);
        }

        Vector3 velocidadActual = rb.linearVelocity;

        if (Grounded)
        {
            // Evita que el personaje rebote al bajar pendientes.
            if (velocidadActual.y < 0f)
                velocidadActual.y = -velocidadAdherenciaSuelo;

            rb.linearVelocity = new Vector3(
                velocidadMovimiento.x,
                velocidadMovimiento.y + Mathf.Min(velocidadActual.y, 0f),
                velocidadMovimiento.z
            );
        }
        else
        {
            rb.linearVelocity = new Vector3(
                velocidadMovimiento.x,
                velocidadActual.y,
                velocidadMovimiento.z
            );
        }
    }

    private void Saltar()
    {
        saltando = true;
        tiempoSalto = Time.fixedTime;

        Grounded = false;

        Vector3 velocidadActual = rb.linearVelocity;

        velocidadActual.y = 0f;

        rb.linearVelocity = velocidadActual;

        rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);

        if (AudioManager.Instance != null)
            AudioManager.Instance.SonidoSalto();
    }
    private void ActualizarAnimacion()
    {
        if (Animador == null)
            return;

        float velocidadObjetivo = 0f;

        if (movimientoInput.magnitude > 0.1f)
        {
            velocidadObjetivo = 0.5f;

            bool corriendo =
                movimientoInput.y > 0.1f &&
                Keyboard.current != null &&
                (Keyboard.current.leftShiftKey.isPressed ||
                 Keyboard.current.rightShiftKey.isPressed);

            if (corriendo)
                velocidadObjetivo = 1f;
        }

        velocidadAnimacion = Mathf.Lerp(
            velocidadAnimacion,
            velocidadObjetivo,
            Time.deltaTime / suavizadoAnimacion
        );

        Animador.SetFloat("Velocidad", velocidadAnimacion);

        Animador.SetBool("Grounded", Grounded);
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
