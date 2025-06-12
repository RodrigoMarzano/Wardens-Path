using UnityEngine;
using UnityEngine.UI;

public class DayNight : MonoBehaviour
{
    [SerializeField] private Light directionalLight;
    [SerializeField] private Gradient lightColorGradient;
    [SerializeField] private Button transitionButton;
    [SerializeField] private string playerTag = "Jugador";

    private bool canTransition = false;
    private bool transitioned = false;

    private void Start()
    {
        transitionButton.gameObject.SetActive(false);
        transitionButton.onClick.AddListener(OnTransitionButtonPressed);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[DayNight] Trigger Enter: {other.name}, Tag: {other.tag}");
        if (other.CompareTag(playerTag) && !transitioned)
        {
            Debug.Log("[DayNight] Jugador entró al trigger, mostrando botón");
            transitionButton.gameObject.SetActive(true);
            canTransition = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"[DayNight] Trigger Exit: {other.name}, Tag: {other.tag}");
        if (other.CompareTag(playerTag))
        {
            Debug.Log("[DayNight] Jugador salió del trigger, ocultando botón");
            transitionButton.gameObject.SetActive(false);
            canTransition = false;
        }
    }

    private void OnTransitionButtonPressed()
    {
        Debug.Log("[DayNight] Botón presionado. canTransition=" + canTransition + ", transitioned=" + transitioned);
        if (canTransition && !transitioned && AreEnemiesDead())
        {
            Debug.Log("[DayNight] Todas las condiciones cumplidas, aplicando noche");
            // Transición instantánea a la noche
            UpdateLighting(1f);
            transitioned = true;
            transitionButton.gameObject.SetActive(false);
        }
    }

    private void UpdateLighting(float t)
    {
        // t = 0 Día completo, t = 1 Noche completa
        directionalLight.color = lightColorGradient.Evaluate(t);
        directionalLight.intensity = Mathf.Lerp(1f, 0f, t);
        RenderSettings.ambientIntensity = Mathf.Lerp(1f, 0.2f, t);
    }

    private bool AreEnemiesDead()
    {
        // Implementa tu lógica aquí
        return false;
    }
}
