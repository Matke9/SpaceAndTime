using UnityEngine;

public class HandController : MonoBehaviour
{
    [SerializeField] private GameObject handIdle;
    [SerializeField] private GameObject handPinch;

    void Start()
    {
        handIdle.SetActive(true);
        handPinch.SetActive(false);
    }

    void Update()
    {
        transform.position = GameInput.PointerPosition;
        if (GameInput.GrabPressed)
        {
            handIdle.SetActive(false);
            handPinch.SetActive(true);
        }
        if (GameInput.GrabReleased)
        {
            handIdle.SetActive(true);
            handPinch.SetActive(false);
        }
    }
}
