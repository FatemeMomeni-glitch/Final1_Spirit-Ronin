using UnityEngine;
using System;

public class ComboManager : MonoBehaviour
{
    public static ComboManager I { get; private set; }

    public event Action<string> OnComboText; // UI گوش می‌دهد

    [Header("Slow Motion")]
    [SerializeField] private int slowMoMinHits = 3;            // از چند ضربه به بعد اسلوموشن؟
    [SerializeField] private float slowMoScale = 0.25f;        // سرعت بازی در اسلوموشن
    [SerializeField] private float slowMoRealSeconds = 0.15f;  // مدت اسلوموشن (ثانیه واقعی)

    [Header("Text")]
    [SerializeField] private float comboTextShowSeconds = 0.6f;

    [Header("SFX")]
    [SerializeField] private bool playComboSfx = true;         // صدای کمبو پخش شود؟
    [SerializeField] private bool playSlowMoSfx = false;       // (اختیاری) صدای جدا برای اسلوموشن
    [SerializeField] private float comboSfxVolume = 1f;

    private float clearTextAt;

    private void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
    }

    private void Update()
    {
        // پاک کردن متن بعد از مدت کوتاه
        if (Time.unscaledTime >= clearTextAt && clearTextAt > 0f)
        {
            clearTextAt = 0f;
            OnComboText?.Invoke("");
        }
    }

    // این تابع را CombatManager صدا می‌زند
    public void ReportSwipeHits(int hitCount)
    {
        if (hitCount <= 1) return;

        string msg = hitCount switch
        {
            2 => "DOUBLE SLASH!",
            3 => "TRIPLE SLASH!",
            4 => "QUAD SLASH!",
            _ => $"MULTI SLASH x{hitCount}!"
        };

        // ✅ متن کمبو
        OnComboText?.Invoke(msg);
        clearTextAt = Time.unscaledTime + comboTextShowSeconds;

        // ✅ مرحله ۶: صدای کمبو (برای همون “Power Up / Success”)
        if (playComboSfx)
            AudioManager.I?.Play(AudioManager.I.combo, comboSfxVolume);

        // ✅ اسلوموشن اگر کمبو بزرگ بود
        if (hitCount >= slowMoMinHits)
        {
            if (playSlowMoSfx)
                AudioManager.I?.Play(AudioManager.I.swipe, 0.4f); // یا یک clip جدا برای slowmo

            TriggerSlowMo();
        }
    }

    private void TriggerSlowMo()
    {
        StopAllCoroutines();
        StartCoroutine(SlowMoRoutine());
    }

    private System.Collections.IEnumerator SlowMoRoutine()
    {
        float original = Time.timeScale;

        Time.timeScale = slowMoScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;

        yield return new WaitForSecondsRealtime(slowMoRealSeconds);

        Time.timeScale = original;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }
}
