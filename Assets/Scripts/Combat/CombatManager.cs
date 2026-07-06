using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
 
public enum CombatTurn { PlayerSpin, PlayerAction, EnemyTurn, Victory, Defeat }
 
public class CombatManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RouletteController roulette;
    [SerializeField] private QuickTimeEvent     qte;          // NEW
    [SerializeField] private TextMeshProUGUI    instructionText;
    [SerializeField] private Slider             playerHPSlider;
    [SerializeField] private TextMeshProUGUI    playerHPText;
    [SerializeField] private Slider             enemyHPSlider;
    [SerializeField] private TextMeshProUGUI    enemyHPText;
 
    [Header("Stats")]
    [SerializeField] private int playerMaxHP = 100;
    [SerializeField] private int enemyMaxHP  = 80;
 
    private int playerHP;
    private int enemyHP;
    private CombatTurn currentTurn;
 
    // ─────────────────────────────────────────────
    void Start()
    {
        playerHP = playerMaxHP;
        enemyHP  = enemyMaxHP;
 
        playerHPSlider.maxValue = playerMaxHP;
        enemyHPSlider.maxValue  = enemyMaxHP;
        RefreshHPBars();
 
        roulette.OnSegmentSelected += OnPlayerSegmentChosen;
 
        StartCoroutine(BeginPlayerTurn());
    }
 
    void OnDestroy()
    {
        roulette.OnSegmentSelected -= OnPlayerSegmentChosen;
    }
 
    // ─────────────────────────────────────────────
    private IEnumerator BeginPlayerTurn()
    {
        currentTurn = CombatTurn.PlayerSpin;
        SetInstruction("Press [SPACE / A] to spin the wheel!");
        yield return new WaitForSeconds(0.5f);
        roulette.EnablePlayerInput();
    }
 
    // ─────────────────────────────────────────────
    private void OnPlayerSegmentChosen(AttackType attack)
    {
        currentTurn = CombatTurn.PlayerAction;
        StartCoroutine(ResolvePlayerAttack(attack));
    }
 
    private IEnumerator ResolvePlayerAttack(AttackType attack)
    {
        string attackName = attack.ToString();
        SetInstruction($"Wheel landed on {attackName}! Get ready...");
        yield return new WaitForSeconds(0.8f);
 
        // Which action command does this attack use?
        QTEType qteType = attack switch
        {
            AttackType.Water => QTEType.TimedPress,   // precise jet
            AttackType.Fire  => QTEType.Mash,         // stoke the flames
            AttackType.Drill => QTEType.Mash,         // rev it up
            _                => QTEType.TimedPress
        };
 
        SetInstruction(qteType == QTEType.Mash
            ? "MASH [SPACE / A] to charge!"
            : "Press [SPACE / A] on the sweet spot!");
 
        // Run the mini-game and read its result
        yield return StartCoroutine(qte.Run(qteType));
        QTEResult qteResult = qte.LastResult;
 
        int baseDamage = attack switch
        {
            AttackType.Water => 15,
            AttackType.Fire  => 20,
            AttackType.Drill => 25,
            _                => 12
        };
 
        int damage = Mathf.RoundToInt(baseDamage * qteResult.multiplier);
        enemyHP = Mathf.Max(0, enemyHP - damage);
        RefreshHPBars();
 
        string flavor = qteResult.rating == QTERating.Miss ? "" : $" ({qteResult.rating}!)";
        SetInstruction($"{attackName} hit for {damage}{flavor}");
        yield return new WaitForSeconds(1.5f);
 
        if (enemyHP <= 0) { StartCoroutine(EndCombat(true)); yield break; }
 
        yield return StartCoroutine(EnemyTurn());
    }
 
    // ─────────────────────────────────────────────
    private IEnumerator EnemyTurn()
    {
        currentTurn = CombatTurn.EnemyTurn;
        SetInstruction("Enemy is preparing...");
        yield return new WaitForSeconds(1.2f);
 
        int damage = Random.Range(8, 18);
        playerHP = Mathf.Max(0, playerHP - damage);
        RefreshHPBars();
        SetInstruction($"Enemy attacks! You took {damage} damage.");
        yield return new WaitForSeconds(1.5f);
 
        if (playerHP <= 0) { StartCoroutine(EndCombat(false)); yield break; }
 
        yield return StartCoroutine(BeginPlayerTurn());
    }
 
    // ─────────────────────────────────────────────
    private IEnumerator EndCombat(bool playerWon)
    {
        currentTurn = playerWon ? CombatTurn.Victory : CombatTurn.Defeat;
        SetInstruction(playerWon ? "Victory! Returning to overworld..." : "You were defeated...");
        yield return new WaitForSeconds(2.5f);
        // TODO: SceneManager.LoadScene("OverworldScene");
    }
 
    // ─────────────────────────────────────────────
    private void RefreshHPBars()
    {
        playerHPSlider.value = playerHP;
        playerHPText.text    = $"{playerHP} / {playerMaxHP}";
        enemyHPSlider.value  = enemyHP;
        enemyHPText.text     = $"{enemyHP} / {enemyMaxHP}";
    }
 
    public void SetInstruction(string msg)
    {
        instructionText.text = msg;
    }
}
 
