using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuickTimeEvent : MonoBehaviour
{
    [SerializeField] private RectTransform trigger;
    [SerializeField] private GameObject target;

    private FishManager fishManager;
    private FishManager.QTELocation currentQTE;

    private float zoneStartAngle;
    private float zoneEndAngle;
    private float currentAngle;

    private List<Vector2> targetPositions = new List<Vector2>();
    private List<GameObject> spawnedTargets = new List<GameObject>();
    private object lastFish;

    public event Action onHook;

    private void Awake()
    {
        fishManager = FindAnyObjectByType<FishManager>();
    }

    private void OnEnable()
    {
        ResetQTE();
    }

    public void ResetQTE()
    {
        targetPositions.Clear();
        currentAngle = 0f;

        foreach (GameObject obj in spawnedTargets)
        {
            if (obj != null) Destroy(obj);
        }
        spawnedTargets.Clear();
    }

    private void Update()
    {
        if (fishManager == null || fishManager._fish.Length == 0) return;

        // Reset automatisch als er een andere vis vooraan in de lijst staat
        if (fishManager._fish[0] != lastFish)
        {
            lastFish = fishManager._fish[0];
            ResetQTE();
        }

        if (targetPositions.Count < fishManager._fish[0].Locations.Length)
        {
            AddRandomTarget();
        }

        currentAngle = (currentAngle + fishManager._fish[0].speed * Time.deltaTime) % 360f;
        trigger.localEulerAngles = new Vector3(0f, 0f, -currentAngle);

        if (InputManager.Instance.HookPressed)
        {
            if (CheckForOverlap(currentAngle, currentAngle))
            {
                Debug.Log("RAAK! onHook wordt aangeroepen. Aantal listeners: " + (onHook?.GetInvocationList().Length ?? 0));
                onHook?.Invoke();
            }
            else
            {
                Debug.Log($"MIS! Huidige hoek: {currentAngle}");
            }
        }
    }

    private void AddRandomTarget()
    {
        int index = targetPositions.Count;
        currentQTE = fishManager._fish[0].Locations[index];

        zoneStartAngle = currentQTE.location;
        zoneEndAngle = zoneStartAngle + currentQTE.size;

        if (!CheckForOverlap(zoneStartAngle, zoneEndAngle))
        {
            targetPositions.Add(new Vector2(zoneStartAngle, zoneEndAngle));

            GameObject newTarget = Instantiate(target, transform.position, Quaternion.Euler(0f, 0f, -zoneStartAngle), transform);
            newTarget.GetComponent<Image>().fillAmount = currentQTE.size / 360f;
            spawnedTargets.Add(newTarget);
        }
        else
        {
            targetPositions.Add(Vector2.zero);
        }
    }

    private bool CheckForOverlap(float positionA, float positionB)
    {
        for (int i = 0; i < targetPositions.Count; i++)
        {
            float existingStartTargetAngle = targetPositions[i].x;
            float existingEndTargetAngle = targetPositions[i].y;
            if (positionA < existingEndTargetAngle && positionB > existingStartTargetAngle)
            {
                return true;
            }
        }
        return false;
    }
}
