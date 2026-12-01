using UnityEngine;

namespace MonsterSandbox
{
    public sealed class MissionZone : MonoBehaviour
    {
        private SalvageMission mission;
        private void Awake() => mission = GetComponentInParent<SalvageMission>();

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<SandboxPlayer>(out var player))
                mission.Enter(this, player);
        }
    }
}
