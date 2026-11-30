using UnityEngine;
// Ejercicio 3
public class ObservadorHumanoide : MonoBehaviour
{
    // Asignar en el Inspector el escudo que corresponda a este humanoide
    public Transform escudoObjetivo; 
    public float velocidad = 3f;
    
    private bool moverse = false;
    private Rigidbody rb;
    public float distanciaLlegada = 1.5f;
    private AudioSource audioSource;
    private bool llegado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        NotificadorCubo.OnCuboTocaTipo1 += ReaccionarATipo1;
        NotificadorCubo.OnCuboTocaTipo2 += ReaccionarATipo2;
        NotificadorCuboFisico.OnCuboTocaTipo1 += ReaccionarATipo1;
        NotificadorCuboFisico.OnCuboTocaTipo2 += ReaccionarATipo2;
    }

    void OnDestroy()
    {
        NotificadorCubo.OnCuboTocaTipo1 -= ReaccionarATipo1;
        NotificadorCubo.OnCuboTocaTipo2 -= ReaccionarATipo2;
        NotificadorCuboFisico.OnCuboTocaTipo1 -= ReaccionarATipo1;
        NotificadorCuboFisico.OnCuboTocaTipo2 -= ReaccionarATipo2;
    }

    // Si el cubo toca un Tipo 1, los Tipo 2 se mueven
    void ReaccionarATipo1()
    {
        if (gameObject.CompareTag("Tipo2")) moverse = true;
    }

    // Si el cubo toca un Tipo 2, los Tipo 1 se mueven
    void ReaccionarATipo2()
    {
        if (gameObject.CompareTag("Tipo1")) moverse = true;
    }

    void FixedUpdate()
    {
        if (moverse && !llegado)
        {
            Vector3 objetivoPlano = new Vector3(escudoObjetivo.position.x, transform.position.y, escudoObjetivo.position.z);

            if (Vector3.Distance(transform.position, objetivoPlano) <= distanciaLlegada)
            {
                llegado = true;
                moverse = false;
                audioSource.Play();
                return;
            }

            transform.LookAt(objetivoPlano);
            rb.MovePosition(transform.position + transform.forward * velocidad * Time.fixedDeltaTime);
        }
    }
}