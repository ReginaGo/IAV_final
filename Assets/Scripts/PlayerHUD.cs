using UnityEngine;
using UnityEngine.UI;
using TMPro; // Si usas TextMeshPro para el texto "HP 100"

namespace MonsterSandbox
{

public class PlayerHUD : MonoBehaviour
{
    [Header("Referencias")]
    public SandboxPlayer player;
    public Slider healthSlider;
    public TextMeshProUGUI healthText;

    void Start()
    {
        // Si no lo asignaste a mano, lo busca solo en la escena
        if (player == null) player = FindFirstObjectByType<SandboxPlayer>();

        if (healthSlider != null && player != null)
        {
            healthSlider.maxValue = 100f; // Pon aquí la vida máxima de tu player
        }
    }

    void Update()
    {
        if (player == null) return;

        // Cambia 'player.health' por el nombre real de la variable de vida en tu script
        float currentHP = Mathf.Max(0, player.health);

        if (healthSlider != null)
            healthSlider.value = currentHP;

        if (healthText != null)
            healthText.text = "HP " + Mathf.CeilToInt(currentHP);
    }
}
}