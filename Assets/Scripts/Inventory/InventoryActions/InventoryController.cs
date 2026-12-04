using Assets.Scripts.EventBuses;
using EventBuses;
using UnityEngine;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Image background;

    [Header("Inputs")]
    [SerializeField] private EventBusSO inputs;

    private bool isOpen = false;

    private void Start()
    {
        inputs.Subscribe<OnScrollWheelPressed>(ToggleInventory);

        // Si no asignamos el panel en el inspector, intentamos encontrarlo automáticamente
        if (inventoryPanel == null && InventoryManager.Instance != null && InventoryManager.Instance.settings != null)
        {
            string panelName = InventoryManager.Instance.settings.inventoryName;
            GameObject foundPanel = GameObject.Find(panelName);
            if (foundPanel != null)
            {
                inventoryPanel = foundPanel;
            }
        }

        // Al iniciar el juego el inventario y el fondo empiezan desactivados
        SetInventoryState(false);

        if (HeldItemController.Instance != null)
        {
            HeldItemController.Instance.OnItemHeld += HandleItemHeld;
        }
    }

    private void OnDestroy()
    {
        if (HeldItemController.Instance != null)
        {
            HeldItemController.Instance.OnItemHeld -= HandleItemHeld;
        }
    }

    private void HandleItemHeld(string itemName)
    {
        SetInventoryState(false);
        inputs.Publish(new OnInventoryCloseEvent());
    }

    public void ToggleInventory(OnScrollWheelPressed eventArgs)
    {
        bool nextState = !isOpen;

        if (nextState)
        {
            if (HeldItemController.Instance != null)
            {
                HeldItemController.Instance.Release(false);
            }
        }

        SetInventoryState(nextState);
    }

    private void SetInventoryState(bool open)
    {
        isOpen = open;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(isOpen);
        }

        if (background != null)
        {
            background.gameObject.SetActive(isOpen);
        }
    }
}
