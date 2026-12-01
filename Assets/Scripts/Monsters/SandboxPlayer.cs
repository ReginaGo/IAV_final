using UnityEngine;
using UnityEngine.InputSystem;

namespace MonsterSandbox
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class SandboxPlayer : MonoBehaviour
    {
        public Camera View;
        public SalvageMission mission;
        public bool RoundOver => IsDead || (mission && mission.Finished);
        public MonsterMotor[] monsters;
        public bool IsDead => health <= 0;
        public AudioSource breathing;
        public AudioSource captureAudio;
        public AudioSource ambience;
        private CharacterController controller;
        public float health = 100;
        private float pitch;
        private float vertical;
        private Vector3 spawn;
        private Vector3[] enemySpawns;
        private void Awake()
        {
            if (ambience) ambience.ignoreListenerPause = true;
            controller = GetComponent<CharacterController>();
            spawn = transform.position;
            enemySpawns = new Vector3[monsters.Length];
            for (int i = 0; i < monsters.Length; i++) enemySpawns[i] = monsters[i].transform.position;
        }
        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            if (mission && mission.Finished) return;
            var keys = Keyboard.current;
            var mouse = Mouse.current;
            if (keys == null || mouse == null) return;
            if (Time.timeScale == 0 || keys.escapeKey.wasPressedThisFrame) return;
            if (mouse.leftButton.wasPressedThisFrame && !IsDead) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
            if (keys.rKey.wasPressedThisFrame) ResetSandbox();
            if (IsDead || Cursor.lockState != CursorLockMode.Locked) return;
            if (mission && keys.eKey.wasPressedThisFrame) mission.PickUp(this);
            Vector2 look = mouse.delta.ReadValue() * .12f;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85, 85);
            View.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            Vector2 move = new Vector2((keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0), (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0));
            Vector3 direction = transform.TransformDirection(new Vector3(move.x, 0, move.y).normalized);
            if (controller.isGrounded) vertical = -2;
            vertical += Physics.gravity.y * Time.deltaTime;
            controller.Move((direction * (keys.leftShiftKey.isPressed ? 11 : 5.5f) + Vector3.up * vertical) * Time.deltaTime);
            var velocity = controller.velocity;
            velocity.y = 0;
            bool sprinting = keys.leftShiftKey.isPressed && velocity.sqrMagnitude > 1;
            if (breathing && sprinting != breathing.isPlaying)
            {
                if (sprinting) breathing.Play();
                else breathing.Stop();
            }
        }
        public void TakeDamage(float amount, string source, MonsterMotor attacker = null)
        {
            if (RoundOver) return;
            health = Mathf.Max(0, health - amount);
            if (IsDead)
            {
                if (attacker)
                {
                    View.transform.LookAt(attacker.transform.position + Vector3.up * attacker.eyeHeight);
                    if (captureAudio && attacker.captureSound) captureAudio.PlayOneShot(attacker.captureSound);
                }
                Unlock();
                if (mission) mission.Finish(false, this);
            }
        }
        private void ResetSandbox()
        {
            // Reset locally so the sandbox also works outside Build Settings.
            if (mission) mission.ResetMission();
            controller.enabled = false;
            transform.SetPositionAndRotation(spawn, Quaternion.identity);
            controller.enabled = true;
            health = 100; vertical = pitch = 0;
            View.transform.localRotation = Quaternion.identity;
            for (int i = 0; i < monsters.Length; i++)
            {
                var motor = monsters[i];
                motor.Agent.Warp(enemySpawns[i]);
                motor.Agent.ResetPath();
                motor.transform.rotation = Quaternion.identity;
                foreach (var ai in motor.GetComponents<MonoBehaviour>())
                    if (ai is BrackenAI || ai is CoilHeadAI || ai is ThumperAI || ai is EyeLessDogAI || ai is NutCrackerAI) ai.SendMessage("ResetBehaviour", SendMessageOptions.DontRequireReceiver);
            }
        }
        private void Unlock() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        private void OnDisable() { if (breathing) breathing.Stop(); Unlock(); }
    }
}
