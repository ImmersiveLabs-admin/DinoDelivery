using UnityEngine;
using System;

public class TimerManager : MonoBehaviour
{
    [Header("Timer Settings")]
    [SerializeField] private float startingTime = 90f;
    [SerializeField] private float bonusTimePerDelivery = 15f;

    public float CurrentTime { get; private set; }

    public event Action OnTimerUpdated;
    public event Action OnTimeExpired;

    private bool isRunning = false;
    private bool hasExpired = false;

    private void Start()
    {
        CurrentTime = startingTime;
        isRunning = true;

        OnTimerUpdated?.Invoke();
    }

    private void Update()
    {
        if (!isRunning || hasExpired)
            return;

        CurrentTime -= Time.deltaTime;

        if (CurrentTime <= 0f)
        {
            CurrentTime = 0f;
            hasExpired = true;
            isRunning = false;

            OnTimerUpdated?.Invoke();
            OnTimeExpired?.Invoke();

            Debug.Log("¡LA EXTINCIÓN HA LLEGADO!");
            return;
        }

        OnTimerUpdated?.Invoke();
    }


    public void AddBonusTime()
    {
        AddBonusTime(bonusTimePerDelivery);
    }

    public void AddBonusTime(float bonusTime)
    {
        if (hasExpired)
            return;

        CurrentTime += bonusTime;

        OnTimerUpdated?.Invoke();

        Debug.Log("¡+" + bonusTime + " segundos!");
    }


    public void StopTimer()
    {
        isRunning = false;
    }
}
