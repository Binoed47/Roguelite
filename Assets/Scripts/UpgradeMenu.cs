using UnityEngine;
using UnityEngine.UI;

public class UpgradeMenu : MonoBehaviour
{
    [SerializeField] WaveSpawner waves;
    [SerializeField] PlayerHealth player;
    [SerializeField] Weapon weapon;
    [SerializeField] GameObject panel;
    [SerializeField] Text[] cards;

    string[] buffs =
    {
        "POWER\n\n1 MORE DAMAGE",
        "HASTE\n\nFASTER FIRE",
        "SWIFT FEET\n\nMOVE FASTER",
        "RECHARGE\n\nSHORTER SHIELD\nDELAY"
    };

    int[] choices = { 0, 1, 2, 3 };

    void OnEnable()
    {
        waves.RoomCleared += Show;
    }

    void OnDisable()
    {
        waves.RoomCleared -= Show;
        if (panel.activeSelf)
            Time.timeScale = 1;
    }

    void Show()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            int pick = Random.Range(i, choices.Length);
            int swap = choices[i];
            choices[i] = choices[pick];
            choices[pick] = swap;
            cards[i].text = buffs[choices[i]];
        }

        panel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Choose(int slot)
    {
        if (!panel.activeSelf)
            return;

        int buff = choices[slot];
        if (buff == 0)
            weapon.IncreaseDamage();
        else if (buff == 1)
            weapon.IncreaseFireRate();
        else if (buff == 2)
            player.GetComponent<PlayerMovement>().IncreaseSpeed();
        else
            player.FasterRegen();

        panel.SetActive(false);
        Time.timeScale = 1;
        waves.NextLocation();
    }
}
