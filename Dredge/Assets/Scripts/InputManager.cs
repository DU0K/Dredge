using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }

    [SerializeField] private InputActionAsset inputActionAsset;

    //GUI
    private InputActionMap guiInputActionMap;
    private InputAction selectAction;
    private InputAction hookAction;
    private InputAction guiSwitchFishAction;

    //Boat
    private InputActionMap boatInputActionMap;
    private InputAction moveAction;
    private InputAction boatSwitchFishAction;

    public Vector2 MoveInput => moveAction.ReadValue<Vector2>();
    public bool SelectPressed => selectAction.WasPressedThisFrame();
    public bool HookPressed => hookAction.WasPressedThisFrame();
    public bool SwitchFishPressed => (guiInputActionMap.enabled && guiSwitchFishAction.WasPressedThisFrame()) || (boatInputActionMap.enabled && boatSwitchFishAction.WasPressedThisFrame());

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        guiInputActionMap = inputActionAsset.FindActionMap("GUI");
        selectAction = guiInputActionMap.FindAction("Select");
        hookAction = guiInputActionMap.FindAction("Hook");
        guiSwitchFishAction = guiInputActionMap.FindAction("switchFish");

        boatInputActionMap = inputActionAsset.FindActionMap("Boat");
        moveAction = boatInputActionMap.FindAction("Move");
        boatSwitchFishAction = boatInputActionMap.FindAction("switchFish");
    }

    private void OnEnable()
    {
        EnableBoatInput();
    }

    private void OnDisable()
    {
        guiInputActionMap.Disable();
        boatInputActionMap.Disable();
    }

    public void EnableGUIInput()
    {
        guiInputActionMap.Enable();
        boatInputActionMap.Disable();
    }

    public void EnableBoatInput()
    {
        guiInputActionMap.Disable();
        boatInputActionMap.Enable();
    }
}
