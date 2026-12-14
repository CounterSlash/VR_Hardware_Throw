using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

namespace VRThrow.Gameplay
{
    public class DisableLocomotionWhileGrabbing : MonoBehaviour
    {
        [SerializeField] private XRInteractionManager interactionManager;

        [Header("Disable While Grabbing")]
        [SerializeField] private bool disableMove = true;
        [SerializeField] private bool disableContinuousTurn = true;
        [SerializeField] private bool disableSnapTurn = true;

        [Header("Locomotion Providers")]
        [SerializeField] private ContinuousMoveProvider moveProvider;
        [SerializeField] private ContinuousTurnProvider turnProvider;
        [SerializeField] private SnapTurnProvider snapTurnProvider;

        private readonly List<IXRInteractable> registeredInteractables = new List<IXRInteractable>();
        private readonly HashSet<XRGrabInteractable> subscribedInteractables = new HashSet<XRGrabInteractable>();
        private readonly HashSet<XRGrabInteractable> grabbedInteractables = new HashSet<XRGrabInteractable>();

        private bool savedProviderStates;
        private bool moveWasEnabled;
        private bool turnWasEnabled;
        private bool snapTurnWasEnabled;

        private void OnEnable()
        {
            if (interactionManager == null)
            {
                Debug.LogError(
                    $"{nameof(DisableLocomotionWhileGrabbing)} requires an Interaction Manager.",
                    this);
                return;
            }

            if ((disableMove && moveProvider == null) ||
                (disableContinuousTurn && turnProvider == null) ||
                (disableSnapTurn && snapTurnProvider == null))
            {
                Debug.LogError(
                    $"{nameof(DisableLocomotionWhileGrabbing)} has a locomotion option enabled but its provider is not assigned.",
                    this);
            }

            interactionManager.interactableRegistered += OnInteractableRegistered;
            interactionManager.interactableUnregistered += OnInteractableUnregistered;
            interactionManager.GetRegisteredInteractables(registeredInteractables);

            foreach (IXRInteractable interactable in registeredInteractables)
            {
                SubscribeToGrab(interactable as XRGrabInteractable);
            }

            registeredInteractables.Clear();
        }

        private void OnDisable()
        {
            if (interactionManager != null)
            {
                interactionManager.interactableRegistered -= OnInteractableRegistered;
                interactionManager.interactableUnregistered -= OnInteractableUnregistered;
            }

            foreach (XRGrabInteractable interactable in subscribedInteractables)
            {
                if (interactable != null)
                {
                    interactable.selectEntered.RemoveListener(OnGrabbed);
                    interactable.selectExited.RemoveListener(OnReleased);
                }
            }

            subscribedInteractables.Clear();
            grabbedInteractables.Clear();
            RestoreProviderStates();
        }

        private void OnInteractableRegistered(InteractableRegisteredEventArgs args)
        {
            SubscribeToGrab(args.interactableObject as XRGrabInteractable);
        }

        private void OnInteractableUnregistered(InteractableUnregisteredEventArgs args)
        {
            XRGrabInteractable interactable = args.interactableObject as XRGrabInteractable;
            if (interactable == null || !subscribedInteractables.Remove(interactable))
            {
                return;
            }

            interactable.selectEntered.RemoveListener(OnGrabbed);
            interactable.selectExited.RemoveListener(OnReleased);
            grabbedInteractables.Remove(interactable);

            if (grabbedInteractables.Count == 0)
            {
                RestoreProviderStates();
            }
        }

        private void SubscribeToGrab(XRGrabInteractable interactable)
        {
            if (interactable == null || !subscribedInteractables.Add(interactable))
            {
                return;
            }

            interactable.selectEntered.AddListener(OnGrabbed);
            interactable.selectExited.AddListener(OnReleased);

            if (interactable.isSelected)
            {
                SetLocomotionDisabled(interactable);
            }
        }

        private void OnGrabbed(SelectEnterEventArgs args)
        {
            SetLocomotionDisabled(args.interactableObject as XRGrabInteractable);
        }

        private void OnReleased(SelectExitEventArgs args)
        {
            XRGrabInteractable interactable = args.interactableObject as XRGrabInteractable;
            if (interactable != null && !interactable.isSelected)
            {
                grabbedInteractables.Remove(interactable);
            }

            if (grabbedInteractables.Count == 0)
            {
                RestoreProviderStates();
            }
        }

        private void SetLocomotionDisabled(XRGrabInteractable interactable)
        {
            if (interactable == null)
            {
                return;
            }

            if (grabbedInteractables.Count == 0)
            {
                moveWasEnabled = moveProvider != null && moveProvider.enabled;
                turnWasEnabled = turnProvider != null && turnProvider.enabled;
                snapTurnWasEnabled = snapTurnProvider != null && snapTurnProvider.enabled;
                savedProviderStates = true;
            }

            grabbedInteractables.Add(interactable);

            if (disableMove && moveProvider != null)
            {
                moveProvider.enabled = false;
            }

            if (disableContinuousTurn && turnProvider != null)
            {
                turnProvider.enabled = false;
            }

            if (disableSnapTurn && snapTurnProvider != null)
            {
                snapTurnProvider.enabled = false;
            }
        }

        private void RestoreProviderStates()
        {
            if (!savedProviderStates)
            {
                return;
            }

            if (disableMove && moveProvider != null)
            {
                moveProvider.enabled = moveWasEnabled;
            }

            if (disableContinuousTurn && turnProvider != null)
            {
                turnProvider.enabled = turnWasEnabled;
            }

            if (disableSnapTurn && snapTurnProvider != null)
            {
                snapTurnProvider.enabled = snapTurnWasEnabled;
            }

            savedProviderStates = false;
        }
    }
}
