using UnityEngine;
using Unity.Cinemachine;

public class OrbitTopDownTransition : MonoBehaviour
{
    public CinemachineCamera cineCam;
    public float topDownAngle = 89f;
    public float transitionSpeed = 3f;

    private CinemachineOrbitalFollow orbitalFollow;
    private CinemachineInputAxisController inputController;
    private bool isTopDown = false;
    private bool isTransitioning = false;
    private float savedVerticalAngle;

    void Start()
    {
        orbitalFollow = cineCam.GetComponent<CinemachineOrbitalFollow>();
        inputController = cineCam.GetComponent<CinemachineInputAxisController>();

        savedVerticalAngle = orbitalFollow.VerticalAxis.Value;
    }

    void Update()
    {
        if (InputManager.Instance.SwitchFishPressed)
        {
            isTopDown = !isTopDown;
            isTransitioning = true;

            if (isTopDown)
            {
                savedVerticalAngle = orbitalFollow.VerticalAxis.Value;

                if (inputController != null && inputController.Controllers.Count > 1)
                    inputController.Controllers[1].Enabled = false;
            }
            else
            {
                if (inputController != null && inputController.Controllers.Count > 1)
                    inputController.Controllers[1].Enabled = true;
            }
        }

        if (isTransitioning)
        {
            float targetAngle = isTopDown ? topDownAngle : savedVerticalAngle;

            orbitalFollow.VerticalAxis.Value = Mathf.Lerp(
                orbitalFollow.VerticalAxis.Value,
                targetAngle,
                Time.deltaTime * transitionSpeed
            );

            if (Mathf.Abs(orbitalFollow.VerticalAxis.Value - targetAngle) < 0.05f)
            {
                orbitalFollow.VerticalAxis.Value = targetAngle;
                isTransitioning = false;
            }
        }
    }
}
