using UnityEngine;
using UnityEngine.UI;

public class PlayerHud : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] Image hearts;
    [SerializeField] Image armor;

    void OnEnable()
    {
        player.StatsChanged += ShowStats;
    }

    void OnDisable()
    {
        player.StatsChanged -= ShowStats;
    }

    void ShowStats(int hp, int maxHp, int shield, int maxShield)
    {
        hearts.fillAmount = (float)hp / maxHp;
        armor.fillAmount = (float)shield / maxShield;
    }
}
