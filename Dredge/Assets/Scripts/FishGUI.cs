using System.Collections;
using UnityEngine;

public class FishGUI : MonoBehaviour
{
    [SerializeField] private RectTransform fishInterfaceRect;
    [SerializeField] private RectTransform inventory;
    [SerializeField] private float speed = 500f;

    private bool guiIsActive;
    private Coroutine guiTransitionRoutine;

    private float inventoryOpenX;
    private float inventoryClosedX;
    private float fishOpenX;
    private float fishClosedX;

    private void Start()
    {
        inventoryOpenX = inventory.anchoredPosition.x;
        inventoryClosedX = inventoryOpenX + inventory.rect.width;

        fishOpenX = fishInterfaceRect.anchoredPosition.x;
        fishClosedX = fishOpenX - fishInterfaceRect.rect.width;

        fishInterfaceRect.anchoredPosition = new Vector2(fishClosedX, fishInterfaceRect.anchoredPosition.y);
        inventory.anchoredPosition = new Vector2(inventoryClosedX, inventory.anchoredPosition.y);

        SetPanelsActive(false);
        InputManager.Instance.EnableBoatInput();
    }

    private void Update()
    {
        if (!InputManager.Instance.SwitchFishPressed) return;
        ToggleGUI();
    }

    public void ToggleGUI()
    {
        SetGUIState(!guiIsActive);
    }

    private void StartTransition(float targetFishX, float targetInventoryX, bool disableAfter)
    {
        if (guiTransitionRoutine != null)
        {
            StopCoroutine(guiTransitionRoutine);
        }

        guiTransitionRoutine = StartCoroutine(AnimatePanels(targetFishX, targetInventoryX, disableAfter));
    }

    public void SetGUIState(bool open)
    {
        if (guiIsActive == open) return;
        guiIsActive = open;

        if (guiIsActive)
        {
            SetPanelsActive(true);
            InputManager.Instance.EnableGUIInput();
            StartTransition(fishOpenX, inventoryOpenX, false);
        }
        else
        {
            InputManager.Instance.EnableBoatInput();
            StartTransition(fishClosedX, inventoryClosedX, true);
        }
    }

    private IEnumerator AnimatePanels(float targetFishX, float targetInventoryX, bool disableAfter)
    {
        while (!Mathf.Approximately(fishInterfaceRect.anchoredPosition.x, targetFishX) ||
               !Mathf.Approximately(inventory.anchoredPosition.x, targetInventoryX))
        {
            MovePanelX(fishInterfaceRect, targetFishX);
            MovePanelX(inventory, targetInventoryX);
            yield return null;
        }

        fishInterfaceRect.anchoredPosition = new Vector2(targetFishX, fishInterfaceRect.anchoredPosition.y);
        inventory.anchoredPosition = new Vector2(targetInventoryX, inventory.anchoredPosition.y);

        if (disableAfter)
        {
            SetPanelsActive(false);
        }

        guiTransitionRoutine = null;
    }

    private void MovePanelX(RectTransform panel, float targetX)
    {
        float newX = Mathf.MoveTowards(panel.anchoredPosition.x, targetX, speed * Time.deltaTime);
        panel.anchoredPosition = new Vector2(newX, panel.anchoredPosition.y);
    }

    private void SetPanelsActive(bool isActive)
    {
        fishInterfaceRect.gameObject.SetActive(isActive);
        inventory.gameObject.SetActive(isActive);
    }
}
