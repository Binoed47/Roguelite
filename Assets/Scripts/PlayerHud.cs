using UnityEngine;
using UnityEngine.UI;

public class PlayerHud : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] Image hearts;
    [SerializeField] Image armor;
    [SerializeField] Weapon weapon;
    [SerializeField] Image[] slots;
    [SerializeField] RectTransform selection;

    PlayerMovement movement;
    Image dashBar;

    void Awake()
    {
        movement = player.GetComponent<PlayerMovement>();

        Image track = Instantiate(armor, armor.transform.parent);
        track.transform.SetSiblingIndex(armor.transform.GetSiblingIndex() + 1);
        track.name = "Dash Track";
        track.sprite = null;
        track.type = Image.Type.Simple;
        track.color = new Color32(24, 19, 34, 255);
        track.rectTransform.anchoredPosition = new Vector2(10, -33);
        track.rectTransform.sizeDelta = new Vector2(48, 5);

        dashBar = Instantiate(track, track.transform);
        dashBar.name = "Dash Charge";
        dashBar.rectTransform.anchoredPosition = new Vector2(1, -1);
        dashBar.rectTransform.sizeDelta = new Vector2(46, 3);
    }

    void LateUpdate()
    {
        float charge = movement.DashCharge;
        dashBar.rectTransform.localScale = new Vector3(charge, 1, 1);
        dashBar.color = charge >= 1f ? new Color32(255, 204, 101, 255) : new Color32(200, 125, 68, 255);
    }

    void OnEnable()
    {
        player.StatsChanged += ShowStats;
        weapon.WeaponChanged += ShowWeapon;
    }

    void OnDisable()
    {
        player.StatsChanged -= ShowStats;
        weapon.WeaponChanged -= ShowWeapon;
    }

    void ShowStats(int hp, int maxHp, int shield, int maxShield)
    {
        hearts.fillAmount = (float)hp / maxHp;
        armor.fillAmount = (float)shield / maxShield;
    }

    void ShowWeapon(int index)
    {
        selection.anchoredPosition = slots[index].rectTransform.anchoredPosition;
        for (int i = 0; i < slots.Length; i++)
        {
            if (i == index)
                slots[i].color = Color.white;
            else if (i < weapon.Unlocked)
                slots[i].color = new Color(0.55f, 0.65f, 0.8f);
            else
                slots[i].color = new Color(0.1f, 0.1f, 0.16f);
        }
    }
}
