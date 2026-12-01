using UnityEngine;

namespace MonsterSandbox{

[RequireComponent(typeof(MonsterMotor))]
public sealed class EyeLessDogAI : MonoBehaviour
{
   public enum Behaviour{ Patrol, Investigate, Lunge};
   public Behaviour CurrentState { get; private set; }
        [SerializeField] private float investigateDuration = 6f;

        private MonsterMotor motor;
        private Vector3 lastSound;
        private Vector3 wanderTarget;
        private float investigateUntil;//tiempo costumizable
        private float lungeUntil; //te persigue por 2.5 seg en un radio de 15
        private float nextWander;

        private void Awake() { motor = GetComponent<MonsterMotor>(); }
        public void ResetBehaviour() { investigateUntil = lungeUntil = nextWander = 0; lastSound = Vector3.zero; CurrentState = Behaviour.Patrol; }
        
  public void OnHearNoise(Vector3 source, float radius)
    {
        lastSound = source;
        investigateUntil = Time.time + investigateDuration;
        
        // Solo embiste si corriste (radio >= 12) o si caminaste pegado a su hocico (<= 3.5m)
        if (Vector3.Distance(transform.position, source) <= 3.5f || radius >= 12f)
            lungeUntil = Time.time + 1.5f;
    }


    private void Update()
        {
            if (!motor.Ready) { motor.Stop(); return; }

            if (Time.time < lungeUntil)
            {
                //LUNGE
                //Debug.Log("EyelessDog: cazando");
                CurrentState = Behaviour.Lunge;
                motor.MoveTo(lastSound, 7.5f); //a donde y que tan rápido
                motor.Attack(50); //su atque te baja el 50% de vida 
                // Si ya llegA al punto donde sono el ruido y no te atrapó, frena y pasa a investigar
                if (Vector3.Distance(transform.position, lastSound) <= 1.2f) lungeUntil = 0;
            }
            else if (Time.time < investigateUntil)
            {
                //INVESTIGATE
                CurrentState = Behaviour.Investigate;
                //Debug.Log("EyelessDog: Investigando");
                if (Vector3.Distance(transform.position, lastSound) > 1.5f) motor.MoveTo(lastSound, 3.8f);
                else motor.Stop();
            }
            else
            {
                //PATROL
                //Debug.Log("EyelessDog: Patrullando");
                CurrentState = Behaviour.Patrol;
                if (Time.time >= nextWander || Vector3.Distance(transform.position, wanderTarget) < 1.5f)
                {
                    wanderTarget = motor.Home + new Vector3(Random.Range(-12f, 12f), 0f, Random.Range(-12f, 12f));
                    nextWander = Time.time + 4f;
                }
                motor.MoveTo(wanderTarget, 2.0f);
            }
            motor.State = CurrentState.ToString();
        }
}
}
