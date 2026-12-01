using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [Header("ConfiguraciÃ³n de Escenas")]
    public string nombreDeEscenaJuego = "FinalGame";

    [Header("ConfiguraciÃ³n de Fade")]
    public Image panelFade;
    public float duracionFade = 1.2f; // Segundos que tarda en oscurecerse

    [Header("Paneles de InformaciÃ³n")]
    public GameObject controlsPanel;
    public GameObject entitiesPanel;

    private bool cambiandoEscena = false;

    private void Awake()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        CerrarPaneles();
        if (panelFade)
        {
            var color = panelFade.color;
            color.a = 0;
            panelFade.color = color;
            panelFade.raycastTarget = false;
        }
    }

    public void IniciarJuego()
    {
        // Evita que el jugador dÃ© mÃºltiples clics seguidos mientras ya estÃ¡ cargando
        if (!cambiandoEscena)
        {
            StartCoroutine(HacerFadeYCargar());
        }
    }

    public void SalirDelJuego()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void MostrarControles()
    {
        controlsPanel.SetActive(true);
        entitiesPanel.SetActive(false);
    }

    // botÃ³n [Next]
    public void MostrarEntidades()
    {
        controlsPanel.SetActive(false);
        entitiesPanel.SetActive(true);
    }

    //  botÃ³n X 
    public void CerrarPaneles()
    {
        controlsPanel.SetActive(false);
        entitiesPanel.SetActive(false);
    }

    IEnumerator HacerFadeYCargar()
    {
        cambiandoEscena = true;

        if (panelFade != null)
        {
            // Bloquea clics en otros botones mientras se oscurece la pantalla
            panelFade.raycastTarget = true;

            float tiempo = 0f;
            Color colorActual = panelFade.color;
            Debug.Log("Iniciando fade");
            while (tiempo < duracionFade)
            {
                tiempo += Time.deltaTime;
                colorActual.a = Mathf.Lerp(0f, 1f, tiempo / duracionFade);
                panelFade.color = colorActual;
                yield return null;
            }

            // Asegura negro total antes del cambio
            colorActual.a = 1f;
            panelFade.color = colorActual;
        }

        // Carga la escena del juego
        SceneManager.LoadSceneAsync(nombreDeEscenaJuego);
    }
}
