using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonsterSandbox
{
    public sealed class SalvageMission : MonoBehaviour
    {
        public MissionZone extractionBase;
        [SerializeField] private string menuScene = "MenuScene";
        public int Collected { get; private set; }
        public bool Finished { get; private set; }
        public bool Won { get; private set; }
        private MissionZone[] zones;
        private int target;
        private string objective;
        private Coroutine returnToMenu;

        private void Awake()
        {
            zones = GetComponentsInChildren<MissionZone>();
            target = zones.Length - 1;
            UpdateObjective();
        }

        public void Enter(MissionZone zone, SandboxPlayer player)
        {
            if (Finished || player.IsDead || player.mission != this) return;
            if (zone == extractionBase)
            {
                if (Collected == target && target > 0) Finish(true, player);
                return;
            }
            if (!zone.gameObject.activeSelf) return;
            zone.gameObject.SetActive(false);
            Collected++;
            UpdateObjective();
        }

        private void UpdateObjective()
        {
            objective = Collected == target
                ? $"Objetos {Collected}/{target}   ·   Regresa a la base azul"
                : $"Objetos {Collected}/{target}   ·   Toca los núcleos dorados";
        }

        public void Finish(bool won, SandboxPlayer player)
        {
            if (Finished) return;
            Finished = true;
            Won = won;
            foreach (var monster in player.monsters) monster.Stop();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            returnToMenu = StartCoroutine(ReturnToMenu());
        }

        private IEnumerator ReturnToMenu()
        {
            yield return new WaitForSecondsRealtime(4);
            SceneManager.LoadSceneAsync(menuScene);
        }

        public void ResetMission()
        {
            if (returnToMenu != null) StopCoroutine(returnToMenu);
            returnToMenu = null;
            Collected = 0;
            Finished = Won = false;
            foreach (var zone in zones) zone.gameObject.SetActive(true);
            UpdateObjective();
        }

        private void OnGUI()
        {
            if (Finished)
            {
                GUI.Box(new Rect((Screen.width - 300) / 2f, (Screen.height - 76) / 2f, 300, 76),
                    (Won ? "¡Ganaste! Objetos entregados." : "Perdiste. Te atraparon los monstruos.") +
                    "\n\nVolviendo al menú…");
            }
            else GUI.Box(new Rect(12, 12, 310, 30), objective);
        }
    }
}
