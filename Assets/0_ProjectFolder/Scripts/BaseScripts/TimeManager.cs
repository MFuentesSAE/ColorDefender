using UnityEngine;
using System;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public static TimeManager instance;
    public event Action onPauseGame, onResumeGame;
    private Coroutine freezeRoutine;

    void Awake()
    {
        instance = this;
    }
    
    public bool pause
    {
        get { return _pause; }
        private set { _pause = value; }
    }

    private bool _pause;

    public void ToggleGamePause(bool pause)
    {
        this.pause = pause; 
        float targetTimeScale = pause ? 0f : 1f;
        Action targetEvent = pause ? onPauseGame : onResumeGame;
        targetEvent?.Invoke();
        Time.timeScale = targetTimeScale;
    }

    public void FreezeFame(float freezeDuration, float timescale = 0, float delay = 0)
    {
        if (freezeRoutine != null)
        {
            StopCoroutine(freezeRoutine);
        }
        
        freezeRoutine = StartCoroutine(FreezeRoutine(freezeDuration, timescale, delay));
    }

    IEnumerator FreezeRoutine(float freezeDuration, float timescale = 0, float delay = 0)
    {
        yield return new WaitForSecondsRealtime(delay);
        Time.timeScale = timescale;
        yield return new WaitForSecondsRealtime(freezeDuration);
        Time.timeScale = 1;
    }
}
