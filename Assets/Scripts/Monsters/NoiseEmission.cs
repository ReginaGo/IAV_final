using UnityEngine;

namespace MonsterSandbox
{

public class NoiseEmission : MonoBehaviour
{
    [Header("Radios de Ruido (en metros)")]
    public float radioCaminando = 5.1f;    // Ruido moderado
    public float radioCorriendo = 10.0f;   // Ruido muy fuerte

    [Header("Configuración")]
    public LayerMask capaEnemigos;      
    public float intervaloEmision = 0.3f; // Cada cunto emite un pasos asi no es por cada frame
    private float radioActual;
    private CharacterController playerController;
    private float temporizador; 
    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    public void Update(){
       playermoves();
    }
    private void Reset()
{
    capaEnemigos = LayerMask.GetMask("Ignore Raycast");
}

    public void playermoves(){
         //velocidad residual 
        float horizontal = Input.GetAxisRaw("Horizontal"); //A,D
        float vertical = Input.GetAxisRaw("Vertical");     // W,S

        Vector3 horSpeed = playerController != null 
            ? new Vector3(playerController.velocity.x, 0, playerController.velocity.z) 
            : Vector3.zero;
       
        bool anyShiftIsPressed = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        bool arrowIsPressed = horizontal != 0f || vertical != 0f;
        bool hasResidualSpeed = horSpeed.sqrMagnitude > 0.01f;

        if(arrowIsPressed ){
            if(anyShiftIsPressed){
                radioActual = radioCorriendo;
                //Debug.Log("Estoy corriendo");
            }else{
            radioActual = radioCaminando;
            //Debug.Log("Estoy caminando");
            }
        }else{
            radioActual=0;
            return;
        }

        if (radioActual > 0f && Time.time >= temporizador)
        {
            EmitirSonido(transform.position, radioActual);
            temporizador = Time.time + intervaloEmision;
            
        }


    }

    private void EmitirSonido(Vector3 origen, float radio)
    {
        Collider[] enemigos = Physics.OverlapSphere(origen, radio, capaEnemigos);

        foreach (Collider col in enemigos)
        {
            EyeLessDogAI perro = col.GetComponentInParent<EyeLessDogAI>();
            if (perro != null)
            {
                Debug.Log("El perrito existe");
                perro.OnHearNoise(origen, radio);
            }else{
                Debug.Log("NOOOOOOOOOO");
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, radioCaminando);

    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(transform.position, radioCorriendo);
    }
}
}