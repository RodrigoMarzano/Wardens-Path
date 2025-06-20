using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DayNight : MonoBehaviour
{
    [Header("References")]
    public GameObject finishDayMenu;
    [SerializeField] private Transform directionalLight;

    [Header("Attributes")]
    [SerializeField] private Quaternion rotationDay;
    [SerializeField] private Quaternion rotationNight;
    [SerializeField] private float transitionSpeed;

    [HideInInspector] public bool slected;

    public static UnityEvent startNightEvent = new();
    private float timeCount = 0f;
    private bool startNight = false;
    private bool isTransitioning = false;
    private void Awake()
    {
        directionalLight.rotation = rotationDay;
    }
    private void Start()
    {
        finishDayMenu.SetActive(false);
        startNightEvent.AddListener(SwitchDayNight);
    }
    private void Update()
    {
        DayNightMenu();
        if (isTransitioning)
            DayNightCycle();
    }
    public void CloseMenu()
    {
        finishDayMenu.SetActive(false);
    }
    public void FinishDay()
    {
        finishDayMenu.SetActive(false);
        startNightEvent?.Invoke();
    }
    private void SwitchDayNight()
    {
        startNight = !startNight;
        if (startNight)
            EnemySpawner.instance.startWave?.Invoke();
        else
            ResourceManager.Instance.ResetStamina();
        timeCount = 0f;
        isTransitioning = true;
        
    }
    private void DayNightCycle()
    {
        timeCount += Time.deltaTime * transitionSpeed;
        float t = Mathf.Clamp01(timeCount);
        Quaternion target = startNight ? rotationNight : rotationDay;
        directionalLight.rotation = Quaternion.Lerp(directionalLight.rotation, target, t);
        if (Quaternion.Angle(directionalLight.rotation, target) < 0.1f)
        {
            directionalLight.rotation = target;
            isTransitioning = false;
        }
    }
    private void DayNightMenu()
    {
        if (slected)
        {
            slected = false;
            finishDayMenu.SetActive(true);  
        }
    }
}
