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
        if (!beenGrabbed)
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.Self);
        }
    }
}
