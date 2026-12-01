using UnityEngine;

namespace MonsterSandbox{
[RequireComponent(typeof(MonsterMotor))]
public sealed class NutCrackerAI : MonoBehaviour
{
   public enum Behaviour{ Patrol, Scan, Attack};
   public Behaviour CurrentState { get; private set; }

    private Light ScanLight;
    private Vector3 wanderTarget; //moverse en el plano
    private float nextWander; //siguiente tiempo de patroll
    private MonsterMotor motor;
    private float scanUntil;
    private float attackUntil;
    private float nextShot; //para q la escopeta no dispare 60/seg
    private Vector3 lastPlayerPos;
    private float nextScan;
    public AudioClip sonidoDisparo;

    private void Awake() { motor = GetComponent<MonsterMotor>(); }
    public void ResetBehaviour() { attackUntil = scanUntil = nextScan = nextShot = 0; sonidoDisparo = null; CurrentState = Behaviour.Patrol; }
    
    public void Start()
    {
    ScanLight = GetComponentInChildren<Light>(true);
    }

   public void Update()
   {


    if(!motor.Ready){ motor.Stop(); return;}

    if(Time.time < attackUntil)
    {
        //ATTACK
        if (ScanLight != null) ScanLight.enabled = false;
        if(motor.SeesPlayer()){ attackUntil = Time.time + 5f;} //renovar tiempo si sigues en su campo de vision

         float dist = Vector3.Distance(transform.position, motor.player.transform.position);
        if (dist > 7f)
        {
            attackUntil = 0f; // Se rinde si lograste sacarle suficiente ventaja
        }


        CurrentState = Behaviour.Attack;
        motor.MoveTo(motor.player.transform.position, 6.3f);

        if(Time.time >= nextShot ){ //solo si estas a una distancia de 6 m y te escaneo, te ataca 
            motor.Attack(50,6f); //ataque 67 
            GetComponent<AudioSource>().PlayOneShot(sonidoDisparo);
            nextShot = Time.time + 1.8f; //cooldown
        }
        
         
    }else if(Time.time < scanUntil)
    {
        //SCAN
        motor.Stop();
        CurrentState = Behaviour.Scan;

     if(ScanLight != null){ ScanLight.enabled = true; }
        transform.Rotate(0f, 70f * Time.deltaTime, 0f); //gira lentito
        bool playerMoved = Vector3.Distance(motor.player.transform.position, lastPlayerPos) > 0.02f; //cambio de posición respecto al frame anterior
        Vector3 flatDir = motor.player.transform.position - transform.position;
        flatDir.y = 0f;
        bool cercaEnFrente = flatDir.magnitude <= 4f && Vector3.Angle(transform.forward, flatDir) <= 70f;

        if ((motor.SeesPlayer() || cercaEnFrente) && playerMoved)
        {
            scanUntil = 0f;
            attackUntil = Time.time + 5f;
        }
    }else{
        //PATROL
        CurrentState = Behaviour.Patrol;
        if(ScanLight != null){ ScanLight.enabled = false; }
        //otro punto semi aleatorio para que camine por el mapa 
        //solo se cambia de direccion cada 4 segundos o al llegar al punto
        if(Time.time >= nextScan|| Vector3.Distance(transform.position, wanderTarget) < 1.5f){
            //otro punto semi aleatorio para que camine por el mapa
            wanderTarget = motor.Home + new Vector3(Random.Range(-12f, 12f), 0f, Random.Range(-12f, 12f)); //nuevo punto
            nextWander = Time.time + 4f;
        }
        motor.MoveTo(wanderTarget,2.5f);
        if (Time.time >= nextScan)
                {
                    scanUntil = Time.time + 3.5f; //dura 3 segundos
                    nextScan = Time.time + 10f; // cada 10 segundos escanea
                }
    }

    
    motor.State = CurrentState.ToString();
    lastPlayerPos = motor.player.transform.position; //para q tenga con q comparar en cada frame actualizado
   }
}
}