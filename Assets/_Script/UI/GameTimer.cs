using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }
    public TextMeshProUGUI timeText;
    public bool GameActive;
    private float timer = 0f;
    void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        GameActive = true;
    }
    void Update()
    {
        if (GameActive)
        {
            timer += Time.deltaTime;

            int minutes = Mathf.FloorToInt(timer / 60f);
            int seconds = Mathf.FloorToInt(timer % 60f);

            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }      
    }
}
