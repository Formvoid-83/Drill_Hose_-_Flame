using UnityEngine;

public class CombatPlayerBridge : MonoBehaviour
{
    private Player overworldPlayer;

    void Awake()
    {
        overworldPlayer = GetComponent<Player>();
        if (overworldPlayer != null)
            overworldPlayer.enabled = false; // movement frozen in combat
    }

    void OnDestroy()
    {
        if (overworldPlayer != null)
            overworldPlayer.enabled = true;
    }
}