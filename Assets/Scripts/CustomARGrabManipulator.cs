using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections.Generic;

public class CustomARGrabManipulator : XRGrabInteractable
{

    // The previous code for ProcessInteractable, OnSelectEntering, etc., remains here 
    // to handle the actual movement/rotation, but we modify the setup.

    protected override void Awake()
    {
        base.Awake();

        
    }

    // ⭐️ Override the selection methods to toggle the text visibility ⭐️

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        base.OnSelectEntering(args);

        
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);

        
    }
    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {

        base.ProcessInteractable(updatePhase);

        // We only want to run this logic while the object is actively selected/grabbed
        if (isSelected)
        {
            if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            {
                // Get the interactor that is currently selecting this object (the Screen Space Ray Interactor)
                IXRSelectInteractor currentInteractor = (IXRSelectInteractor)interactorsSelecting;

                if (currentInteractor != null)
                {
                    // 1. Translation (Movement)
                    // We directly set the object's position to the interactor's world position.
                    // The interactor's position is calculated based on the raycast hit point.
                    transform.position = currentInteractor.transform.position;

                    // 2. Rotation
                    // We directly set the object's rotation to the interactor's world rotation.
                    // (Note: The rotation calculation for a Screen Space Ray Interactor is often
                    // based on a two-finger twist gesture that modifies the hit pose.)
                    transform.rotation = currentInteractor.transform.rotation;
                }
            }
        }
    }

    // Optional: Override the start pose to ensure smooth rotation

}

