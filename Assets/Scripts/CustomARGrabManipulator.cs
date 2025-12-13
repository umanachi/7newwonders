using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections.Generic;

public class CustomARGrabManipulator : XRGrabInteractable
{    protected override void Awake()
    {
        base.Awake();
    }
    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);

        if (isSelected)
        {
            if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic)
            {
                IXRSelectInteractor currentInteractor = (IXRSelectInteractor)interactorsSelecting;

                if (currentInteractor != null)
                {
                    transform.position = currentInteractor.transform.position;
                    transform.rotation = currentInteractor.transform.rotation;
                }
            }
        }
    }
}

