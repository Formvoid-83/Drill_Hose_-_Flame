using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public enum QTEType   { TimedPress, Mash }
public enum QTERating { Miss, Good, Great, Perfect }

public struct QTEResult
{
    public QTERating rating;
    public float     multiplier;
}

/// <summary>
/// Runs a short "action command" (Mario & Luigi style) and produces a damage multiplier.
/// CombatManager yields on Run(...) then reads LastResult.
/// Uses the same InputManager_SO.OnJump button the player already uses to stop the wheel.
/// </summary>
public class QuickTimeEvent : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputManager_SO inputManager;

    [Header("UI (optional but recommended)")]
    [SerializeField] private GameObject         qtePanel;       // wrapper shown only during the QTE
    [SerializeField] private Slider             qteSlider;      // set min = 0, max = 1 in the Inspector
    [SerializeField] private TextMeshProUGUI    qteRatingText;

    [Header("Timed Press — sweep a cursor, press in the sweet spot")]
    [SerializeField] private float timedDuration = 2.5f;   // auto-miss if no press by then
    [SerializeField] private float sweepSpeed    = 1.6f;   // higher = faster / harder
    [SerializeField, Range(0f, 1f)] private float targetCenter  = 0.8f;
    [SerializeField] private float perfectWindow = 0.05f;
    [SerializeField] private float greatWindow   = 0.12f;
    [SerializeField] private float goodWindow    = 0.22f;
    [SerializeField] private float goodMult      = 1.25f;
    [SerializeField] private float greatMult     = 1.6f;
    [SerializeField] private float perfectMult   = 2f;

    [Header("Mash — hammer the button to fill the gauge")]
    [SerializeField] private float mashDuration      = 3f;
    [SerializeField] private int   mashTarget        = 20;   // presses needed to max out
    [SerializeField] private float mashMaxMultiplier = 2f;

    public QTEResult LastResult { get; private set; }

    private int pressCount;
    private void HandlePress() => pressCount++;

    void OnDisable()
    {
        if (inputManager != null) inputManager.OnJump -= HandlePress;  // guard against leaks
    }

    // ─────────────────────────────────────────────
    public IEnumerator Run(QTEType type)
    {
        if (qtePanel)      qtePanel.SetActive(true);
        if (qteRatingText) qteRatingText.text = "";

        pressCount = 0;
        inputManager.OnJump += HandlePress;

        switch (type)
        {
            case QTEType.TimedPress: yield return TimedPressRoutine(); break;
            case QTEType.Mash:       yield return MashRoutine();       break;
        }

        inputManager.OnJump -= HandlePress;

        if (qteRatingText) qteRatingText.text = LastResult.rating.ToString().ToUpper() + "!";
        yield return new WaitForSeconds(0.6f);
        if (qtePanel) qtePanel.SetActive(false);
    }

    // ─────────────────────────────────────────────
    private IEnumerator TimedPressRoutine()
    {
        float elapsed = 0f;
        while (elapsed < timedDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.PingPong(elapsed * sweepSpeed, 1f);   // cursor 0→1→0…
            if (qteSlider) qteSlider.value = t;

            if (pressCount > 0)                                    // player pressed
            {
                float error = Mathf.Abs(t - targetCenter);
                LastResult = ErrorToResult(error);
                yield break;
            }
            yield return null;
        }
        LastResult = new QTEResult { rating = QTERating.Miss, multiplier = 1f };
    }

    private IEnumerator MashRoutine()
    {
        float elapsed = 0f;
        while (elapsed < mashDuration)
        {
            elapsed += Time.deltaTime;
            if (qteSlider) qteSlider.value = Mathf.Clamp01((float)pressCount / mashTarget);
            yield return null;
        }

        float fill = Mathf.Clamp01((float)pressCount / mashTarget);
        float mult = Mathf.Lerp(1f, mashMaxMultiplier, fill);

        QTERating rating =
            fill >= 0.95f ? QTERating.Perfect :
            fill >= 0.66f ? QTERating.Great   :
            fill >= 0.33f ? QTERating.Good    :
                            QTERating.Miss;

        LastResult = new QTEResult { rating = rating, multiplier = mult };
    }

    // ─────────────────────────────────────────────
    private QTEResult ErrorToResult(float error)
    {
        if (error <= perfectWindow) return new QTEResult { rating = QTERating.Perfect, multiplier = perfectMult };
        if (error <= greatWindow)   return new QTEResult { rating = QTERating.Great,   multiplier = greatMult };
        if (error <= goodWindow)    return new QTEResult { rating = QTERating.Good,    multiplier = goodMult };
        return new QTEResult { rating = QTERating.Miss, multiplier = 1f };
    }
}
