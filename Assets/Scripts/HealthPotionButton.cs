using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class HealthPotionButton : MonoBehaviour
{
    [SerializeField] private ItemBase potion;
    [SerializeField] private TMP_Text quantityText;

    private Button button;
    private States playerHP;
    private int shownCount = -1;

    private void OnEnable()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Drink);
        Refresh();
    }

    private void OnDisable()
    {
        if (button != null)
            button.onClick.RemoveListener(Drink);
    }

    private void LateUpdate()
    {
        Refresh();
    }

    private bool CanHeal()
    {
        if (Time.timeScale <= 0f) return false;

        if (playerHP == null || !playerHP.isActiveAndEnabled)
        {
            Player player = FindObjectOfType<Player>();
            playerHP = player != null ? player.GetComponentInChildren<States>() : null;
        }

        return playerHP != null && playerHP.isActiveAndEnabled
            && playerHP.currentHealth > 0f
            && playerHP.currentHealth < playerHP.maxHealth;
    }

    private void Refresh()
    {
        var bag = InventoryManager.Instance;
        int count = bag != null ? bag.GetItemCount(potion) : 0;

        if (quantityText != null && count != shownCount)
        {
            quantityText.text = count.ToString();
            shownCount = count;
        }

        button.interactable = count > 0 && CanHeal();
    }

    private void Drink()
    {
        var bag = InventoryManager.Instance;
        if (bag == null || potion == null || !CanHeal()) return;
        if (bag.GetItemCount(potion) < 1) return;
        if (!bag.RemoveItem(potion.itemName, 1)) return;

        playerHP.IncreaseHealth(playerHP.maxHealth * 0.10f);
        Refresh();
    }

    public static bool IsUnderPointer(Vector2 position)
    {
        var events = EventSystem.current;
        if (events == null) return false;

        var hits = new List<RaycastResult>();
        events.RaycastAll(new PointerEventData(events) { position = position }, hits);

        return hits.Count > 0 &&
            hits[0].gameObject.GetComponentInParent<HealthPotionButton>() != null;
    }
}