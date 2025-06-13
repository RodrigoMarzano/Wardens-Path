using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DayNight : MonoBehaviour
{
    [SerializeField] private GameObject dirLight;
    [SerializeField] private Quaternion rotationDay;
    [SerializeField] private Quaternion rotationNight;
    [HideInInspector] public bool selecionado;
    [HideInInspector] public static bool dayFinished = false;
    public GameObject finishDayMenu;
    public static UnityEvent dayFinishedEvent = new();
    private void Start()
    {
        finishDayMenu.SetActive(false);
        dayFinishedEvent.AddListener(SwitchDayNight);
        dayFinishedEvent?.Invoke();
    }
    private void Update()
    {
        DayNightMenu();
    }
    public void CloseMenu()
    {
        finishDayMenu.SetActive(false);
    }
    public void FinishDay()
    {
        finishDayMenu.SetActive(false);
        dayFinishedEvent?.Invoke();
    }
    private void SwitchDayNight()
    {
        if (dayFinished)
        {
            Quaternion.Slerp(dirLight.transform.rotation, rotationNight, 1);
            //dirLight.transform.rotation = rotationNight;
            dayFinished = false;
        }
        else
        {
            Quaternion.Slerp(dirLight.transform.rotation, rotationDay, 1);
            //dirLight.transform.rotation = rotationDay;
            dayFinished = true;
        }
    }
    private void DayNightMenu()
    {
        if (selecionado)
        {
            selecionado = false;
            finishDayMenu.SetActive(true);  
        }
    }
}
