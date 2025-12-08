using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
public class AutoRotateController : MonoBehaviour
{
    public float rotationSpeed = 90f;

    private XRGrabInteractable grabInteractable;
    private bool beenGrabbed = false;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable == null) return;
        grabInteractable.selectEntered.AddListener(OnSelectEnter);
    }

    private void OnSelectEnter(SelectEnterEventArgs args)
    {
        beenGrabbed = true;
        grabInteractable.selectEntered.RemoveListener(OnSelectEnter);
    }

    void Update()
    {
        // Check the 'isSelected' property of the XRGrabInteractable component directly.
        // 'isSelected' is TRUE when a user is grabbing the object.
        if (!beenGrabbed)
        {
            // If the user is NOT interacting, rotate the object.
            // Use a visibly fast speed like 90 degrees/second initially.
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
