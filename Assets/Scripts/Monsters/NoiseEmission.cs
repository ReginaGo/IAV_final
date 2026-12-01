using UnityEngine;

namespace MonsterSandbox
{
    [RequireComponent(typeof(SandboxPlayer), typeof(CharacterController))]
    public sealed class NoiseEmission : MonoBehaviour
    {
        public float radioCaminando = 5.1f;
        public float radioCorriendo = 10f;
        public float intervaloEmision = .3f;
        private SandboxPlayer player;
        private CharacterController controller;
        private EyeLessDogAI[] dogs;
        private float nextStep;

        private void Start()
        {
            player = GetComponent<SandboxPlayer>();
            controller = GetComponent<CharacterController>();
            dogs = FindObjectsByType<EyeLessDogAI>(FindObjectsSortMode.None);
        }

        private void LateUpdate()
        {
            if (!player.enabled || player.RoundOver || Time.timeScale == 0 || Time.time < nextStep) return;
            var velocity = controller.velocity;
            velocity.y = 0;
            if (velocity.sqrMagnitude < .1f) return;
            bool sprinting = UnityEngine.InputSystem.Keyboard.current?.leftShiftKey.isPressed == true;
            float radius = sprinting ? radioCorriendo : radioCaminando;
            nextStep = Time.time + intervaloEmision;
            foreach (var dog in dogs)
                if (dog && dog.isActiveAndEnabled && Vector3.Distance(transform.position,dog.transform.position) <= radius)
                    dog.OnHearNoise(transform.position,sprinting);
        }
    }
}
