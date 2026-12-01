using UnityEngine;
using UnityEngine.SceneManagement;

namespace MonsterSandbox
{
    public sealed class SalvageMission : MonoBehaviour
    {
        public MissionZone extractionBase;
        [SerializeField] private string menuScene = "MenuScene";
        public Transform[] scrap;
        public TMPro.TMP_Text scrapCounter;
        public TMPro.TMP_Text instruction;
        public TMPro.TMP_Text resultTitle;
        public GameObject resultPanel;
        public SandboxPlayer collector;
        private Transform nearest;
        public int Collected { get; private set; }
        public bool Finished { get; private set; }
        public bool Won { get; private set; }
        private MissionZone[] zones;
        private int target;
        private string objective;
        private bool returning;

        private void Awake()
        {
            zones = GetComponentsInChildren<MissionZone>();
            target = collector ? 5 : zones.Length - 1;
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

        private Transform Nearby(SandboxPlayer player)
        {
            Transform best = null;
            float limit = 2.6f * 2.6f;
            foreach (var piece in scrap)
            {
                if (!piece.gameObject.activeSelf) continue;
                float distance = (piece.position - player.transform.position).sqrMagnitude;
                if (distance >= limit) continue;
                limit = distance;
                best = piece;
            }
            return best;
        }

        private void Update()
        {
            if (!collector || Finished || Time.timeScale == 0 || Collected == target) return;
            var piece = Nearby(collector);
            if (piece == nearest) return;
            nearest = piece;
            UpdateObjective();
        }

        public void PickUp(SandboxPlayer player)
        {
            if (player != collector || Finished || player.IsDead || Time.timeScale == 0 || Collected >= target) return;
            var piece = Nearby(player);
            if (!piece) return;
            piece.gameObject.SetActive(false);
            nearest = null;
            Collected++;
            UpdateObjective();
        }

        private void UpdateObjective()
        {
            if (collector)
            {
                scrapCounter.text = $"{Collected}/{target}";
                instruction.text = Collected == target ? "RETURN TO THE CABIN" :
                    nearest ? "[E]  COLLECT SCRAP" : "RECOVER FIVE SCRAP PIECES";
                return;
            }
            objective = Collected == target
                ? $"Objetos {Collected}/{target} - Regresa a la base azul"
                : $"Objetos {Collected}/{target} - Recoge los objetos";
        }

        public void Finish(bool won, SandboxPlayer player)
        {
            if (Finished) return;
            Finished = true;
            Won = won;
            if (player.breathing) player.breathing.Stop();
            if (resultPanel)
            {
                resultTitle.text = won ? "[ MISSION COMPLETE ]" : "[ GAME OVER ]";
                resultPanel.SetActive(true);
            }
            foreach (var monster in player.monsters) monster.Stop();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

        }

        public void ReturnToMenu()
        {
            if (!Finished || returning) return;
            returning = true;
            SceneManager.LoadSceneAsync(menuScene);
        }

        public void ResetMission()
        {
            returning = false;
            Collected = 0;
            Finished = Won = false;
            foreach (var zone in zones) zone.gameObject.SetActive(true);
            if (collector)
            {
                foreach (var piece in scrap) piece.gameObject.SetActive(true);
                nearest = null;
                resultPanel.SetActive(false);
            }
            UpdateObjective();
        }

        private void OnGUI()
        {
            if (collector) return;
            if (Finished)
            {
                GUI.Box(new Rect((Screen.width - 300) / 2f, (Screen.height - 76) / 2f, 300, 76),
                    Won ? "Ganaste" : "Game Over");
                if (GUI.Button(new Rect((Screen.width-180)/2f,Screen.height/2f,180,30), "Volver al menu")) ReturnToMenu();
            }
            else GUI.Box(new Rect(12, 12, 310, 30), objective);
        }
    }
}
