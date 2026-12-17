using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sonidos")]
    public AudioClip ambiente;
    public AudioClip caminar;
    public AudioClip saltar;
    public AudioClip beber;
    public AudioClip explosion;
    public AudioClip recolectar;

    [Header("Audio Sources")]
    public AudioSource ambienteSource;
    public AudioSource pasosSource;
    public AudioSource efectosSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // Música ambiental en bucle.
        if (ambiente != null && ambienteSource != null)
        {
            ambienteSource.clip = ambiente;
            ambienteSource.loop = true;
            ambienteSource.Play();
        }

        // Preparar los pasos.
        if (caminar != null && pasosSource != null)
        {
            pasosSource.clip = caminar;
            pasosSource.loop = true;
        }
    }

    public void ActualizarPasos(bool caminando)
    {
        if (pasosSource == null || caminar == null) return;

        if (caminando)
        {
            if (!pasosSource.isPlaying)
                pasosSource.Play();
        }
        else
        {
            if (pasosSource.isPlaying)
                pasosSource.Stop();
        }
    }

    public void DetenerPasos()
    {
        if (pasosSource != null && pasosSource.isPlaying)
            pasosSource.Stop();
    }

    public void SonidoSalto()
    {
        ReproducirEfecto(saltar);
    }

    public void SonidoBeber()
    {
        ReproducirEfecto(beber);
    }

    public void SonidoExplosion()
    {
        ReproducirEfecto(explosion);
    }

    public void SonidoRecolectar()
    {
        ReproducirEfecto(recolectar);
    }

    private void ReproducirEfecto(AudioClip clip)
    {
        if (clip != null && efectosSource != null)
            efectosSource.PlayOneShot(clip);
    }
}
