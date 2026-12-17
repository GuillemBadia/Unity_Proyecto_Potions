using UnityEngine;
using UnityEngine.InputSystem;

public class FireballPot : MonoBehaviour
{

    public float velocidad = 12f;
    public float fuerzaVertical = 1f;


    public GameObject explosionPrefab;


    public bool girarEnVuelo = true;
    public float velocidadRotacion = 500f;



    private Rigidbody rb;
    private bool haExplotado = false;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }


    public void Lanzar(Vector3 direccion)
    {
        Vector3 movimiento = direccion.normalized * velocidad;
        movimiento += Vector3.up * fuerzaVertical;

        rb.linearVelocity = movimiento;
    }

    private void Update()
    {
        if (girarEnVuelo && !haExplotado)
        {
            transform.Rotate(Vector3.forward, velocidadRotacion * Time.deltaTime);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (haExplotado) return;

        Explotar();
    }

    private void Explotar()
    {
        haExplotado = true;

        if (AudioManager.Instance != null)
            AudioManager.Instance.SonidoExplosion();

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(explosionPrefab, transform.position,Quaternion.identity);

            ParticleSystem particulas = explosion.GetComponent<ParticleSystem>();

            if (particulas != null)
            {
                float duracion = particulas.main.duration + particulas.main.startLifetime.constantMax;

                Destroy(explosion, duracion);
            }
            else
            {
                Destroy(explosion, 5f);
            }
        }
        Destroy(gameObject);
    }
}