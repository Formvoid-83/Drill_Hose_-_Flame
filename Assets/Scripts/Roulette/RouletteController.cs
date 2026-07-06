using System;
using System.Collections;
using UnityEngine;

public class RouletteController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputManager_SO inputManager;
    [SerializeField] private RectTransform wheelRect;   // Base_Roulette RectTransform

    [Header("Spin Settings")]
    [SerializeField] private float maxSpinSpeed = 720f;      // degrees/sec at peak
    [SerializeField] private float accelerationTime = 0.4f;  // ramp-up duration
    [SerializeField] private float autoStopDelay = 3f;       // auto-stops after this many seconds
    [SerializeField] private float decelerationTime = 0.6f;  // smooth stop duration

    [Header("Segments — must match your image layout")]
    // The wheel image has: Bottom=Water(0°), Right=Fire(90°), Top=Drill(180°), Left=Random(270°)
    // (These match your Filled/Radial 360 starts: Bottom=Water, Right=Fire, Top=Drill)
    [SerializeField] private RouletteSegment[] segments = new RouletteSegment[]
    {
        new RouletteSegment { type = AttackType.Water,  startAngle = 0f,   endAngle = 90f  },
        new RouletteSegment { type = AttackType.Fire,   startAngle = 90f,  endAngle = 180f },
        new RouletteSegment { type = AttackType.Drill,  startAngle = 180f, endAngle = 270f },
        new RouletteSegment { type = AttackType.Random, startAngle = 270f, endAngle = 360f },
    };

    // Events consumed by CombatManager
    public event Action<AttackType> OnSegmentSelected;

    // State
    public bool IsSpinning { get; private set; }
    private bool playerCanInteract = false;
    private Coroutine spinCoroutine;

    // ─────────────────────────────────────────────
    void OnEnable()  => inputManager.OnJump += HandleSpinButton;
    void OnDisable() => inputManager.OnJump -= HandleSpinButton;

    // ─────────────────────────────────────────────
    /// Called by CombatManager when it becomes the player's turn.
    public void EnablePlayerInput()
    {
        playerCanInteract = true;
    }

    public void DisablePlayerInput()
    {
        playerCanInteract = false;
    }

    // ─────────────────────────────────────────────
    private void HandleSpinButton()
    {
        if (!playerCanInteract) return;

        if (!IsSpinning)
            StartSpin();
        else
            StopSpin();
    }

    // ─────────────────────────────────────────────
    public void StartSpin()
    {
        if (spinCoroutine != null) StopCoroutine(spinCoroutine);
        spinCoroutine = StartCoroutine(SpinRoutine());
    }

    public void StopSpin()
    {
        if (spinCoroutine != null)
        {
            StopCoroutine(spinCoroutine);
            spinCoroutine = null;
        }
        StartCoroutine(DecelerateAndStop());
    }

    // ─────────────────────────────────────────────
    private IEnumerator SpinRoutine()
    {
        IsSpinning = true;
        float elapsed = 0f;
        float currentSpeed = 0f;

        // Accelerate
        while (elapsed < accelerationTime)
        {
            elapsed += Time.deltaTime;
            currentSpeed = Mathf.Lerp(0f, maxSpinSpeed, elapsed / accelerationTime);
            wheelRect.Rotate(0f, 0f, currentSpeed * Time.deltaTime);
            yield return null;
        }

        // Cruise at max speed
        float cruiseElapsed = 0f;
        while (cruiseElapsed < autoStopDelay - accelerationTime)
        {
            cruiseElapsed += Time.deltaTime;
            wheelRect.Rotate(0f, 0f, maxSpinSpeed * Time.deltaTime);
            yield return null;
        }

        // Auto-stop after delay
        yield return DecelerateAndStop();
    }

    private IEnumerator DecelerateAndStop()
    {
        float elapsed = 0f;
        float startSpeed = maxSpinSpeed;

        while (elapsed < decelerationTime)
        {
            elapsed += Time.deltaTime;
            float speed = Mathf.Lerp(startSpeed, 0f, elapsed / decelerationTime);
            wheelRect.Rotate(0f, 0f, speed * Time.deltaTime);
            yield return null;
        }

        IsSpinning = false;
        ResolveSegment();
    }

    // ─────────────────────────────────────────────
    /// Reads current wheel angle and maps it to a segment.
    private void ResolveSegment()
    {
        // Unity's Z euler can drift; normalize to 0–360
        float rawAngle = wheelRect.localEulerAngles.z;
        // The ARROW is fixed at top. The wheel rotates clockwise (negative Z in Unity = clockwise visually).
        // What segment is under the arrow = opposite of wheel rotation direction.
        float pointerAngle = (360f - (rawAngle % 360f)) % 360f;

        AttackType result = AttackType.Random;
        foreach (var seg in segments)
        {
            if (pointerAngle >= seg.startAngle && pointerAngle < seg.endAngle)
            {
                result = seg.type;
                break;
            }
        }

        if (result == AttackType.Random)
            result = (AttackType)UnityEngine.Random.Range(0, 3); // Water/Fire/Drill only

        DisablePlayerInput();
        OnSegmentSelected?.Invoke(result);
    }
}