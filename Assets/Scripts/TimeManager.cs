using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class TimeManager : MonoBehaviour
{

    public GameDate date = new GameDate();
    float secondsPerDay = 1f;
    float[] speedMultipliers = {0.5f, 1f, 1.5f, 2f, 4f};
    int currentSpeed = 1;


    float timer;

    public TextMeshProUGUI dateText;

    bool isPaused = false;

    // Update is called once per frame
    void Update()
    {



        if (Keyboard.current.spaceKey.wasPressedThisFrame) TogglePause();
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SetSpeed(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SetSpeed(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SetSpeed(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SetSpeed(3);
        if (Keyboard.current.digit5Key.wasPressedThisFrame) SetSpeed(4);

        if (isPaused)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= secondsPerDay / speedMultipliers[currentSpeed])
        {
            date.NextDay();
            timer = 0f;
            Debug.Log(date.ToString());
            dateText.text = date.ToString();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
    }

    public void SetSpeed(int speed)
    {
        currentSpeed = speed;
    }

}
