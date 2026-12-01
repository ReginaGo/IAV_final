using UnityEngine;

namespace MonsterSandbox
{
    [RequireComponent(typeof(MonsterMotor))]
    public sealed class NutCrackerAI : MonoBehaviour
    {
        public enum Behaviour { Patrol, Scan, Attack }
        public Behaviour CurrentState { get; private set; }
        public AudioClip sonidoDisparo;
        private MonsterMotor motor;
        private Light scanLight;
        private AudioSource shotgun;
        private Vector3 wanderTarget;
        private Vector3 lastPlayerPosition;
        private float nextWander, nextScan, scanUntil, attackUntil, nextShot;

        private void Awake()
        {
            motor = GetComponent<MonsterMotor>();
            scanLight = GetComponentInChildren<Light>(true);
            shotgun = GetComponent<AudioSource>();
        }

        public void ResetBehaviour()
        {
            attackUntil = scanUntil = nextScan = nextShot = nextWander = 0;
            CurrentState = Behaviour.Patrol;
        }

        private void Update()
        {
            if (!motor.Ready || Time.timeScale == 0) { motor.Stop(); return; }
            var position = motor.player.transform.position;
            if (Time.time < attackUntil && motor.Distance <= 7)
            {
                CurrentState = Behaviour.Attack;
                motor.MoveTo(position, 6.3f);
                if (motor.SeesPlayer()) attackUntil = Time.time + 5;
                if (Time.time >= nextShot && motor.Distance <= 6 &&
                    motor.ClearLine(transform.position + Vector3.up * motor.eyeHeight, motor.player.View.transform.position))
                {
                    motor.Attack(50, 6);
                    if (shotgun && sonidoDisparo) shotgun.PlayOneShot(sonidoDisparo);
                    nextShot = Time.time + 1.8f;
                }
            }
            else if (Time.time < scanUntil)
            {
                CurrentState = Behaviour.Scan;
                motor.Stop();
                transform.Rotate(0, 70 * Time.deltaTime, 0);
                if (Vector3.Distance(position, lastPlayerPosition) > Time.deltaTime * .3f && motor.SeesPlayer())
                {
                    attackUntil = Time.time + 5;
                    scanUntil = 0;
                }
            }
            else
            {
                CurrentState = Behaviour.Patrol;
                attackUntil = 0;
                if (Time.time >= nextWander || Vector3.Distance(transform.position, wanderTarget) < 1.5f)
                {
                    wanderTarget = motor.Home + new Vector3(Random.Range(-12f,12f), 0, Random.Range(-12f,12f));
                    nextWander = Time.time + 4;
                }
                motor.MoveTo(wanderTarget, 2.5f);
                if (Time.time >= nextScan)
                {
                    scanUntil = Time.time + 3.5f;
                    nextScan = Time.time + 10;
                }
            }
            if (scanLight) scanLight.enabled = CurrentState == Behaviour.Scan;
            motor.State = CurrentState.ToString();
            lastPlayerPosition = position;
        }
    }
}
