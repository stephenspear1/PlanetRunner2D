using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    public TMP_Text timerText;
    private float timeElapsed;
    private bool running = true;


    void Start()
    {
        timeElapsed = 0f;
    }

    void Update()
    {
        if (!running) return;
        timeElapsed += Time.deltaTime;

        int minutes = Mathf.FloorToInt(timeElapsed / 60);
        int seconds = Mathf.FloorToInt(timeElapsed % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    public void StopTimer()
    {
        running = false;
    }

    public void ResetTimer()
    {
        timeElapsed = 0f;
        running = true;
    }

    public float GetTime() => timeElapsed;
}
