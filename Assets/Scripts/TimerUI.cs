using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
   [SerializeField] private TMP_Text timerText;

   void Start()
   {
      GameManager.OnTimeChanged += UpdateTimerUI;
   }

   private void UpdateTimerUI(float time)
   {
      timerText.text = "Time: " + time.ToString("F1");
   }

    void OnDisable()
    {
        GameManager.OnTimeChanged -= UpdateTimerUI;
    }
}
