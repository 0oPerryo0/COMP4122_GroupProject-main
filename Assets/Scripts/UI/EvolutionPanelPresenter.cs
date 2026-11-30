using System.Collections.Generic;
using COMP4122.UI.Contracts;
using UnityEngine;

namespace COMP4122.UI
{
    public sealed class EvolutionPanelPresenter : MonoBehaviour
    {
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private EvolutionOptionView[] options;

        private IRunFlowUiEvents events;
        private IRunFlowUiCommands commands;
        private bool subscribed;
        private bool setupValid;

        private void Awake()
        {
            setupValid = panel != null && options != null && options.Length == 2;
            if (setupValid)
            {
                for (int i = 0; i < options.Length; i++)
                {
                    if (options[i] == null)
                    {
                        setupValid = false;
                        break;
                    }
                }
            }

            if (!setupValid)
            {
                Debug.LogError("EvolutionPanelPresenter requires a CanvasGroup and exactly two option views.", this);
            }

            SetVisible(false);
        }

        public void Bind(IRunFlowUiEvents eventSource, IRunFlowUiCommands commandSource)
        {
            if (eventSource == null || commandSource == null)
            {
                Debug.LogError("EvolutionPanelPresenter requires non-null flow events and commands.", this);
                return;
            }

            Unsubscribe();
            events = eventSource;
            commands = commandSource;
            Subscribe();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (!isActiveAndEnabled || events == null || subscribed)
            {
                return;
            }

            events.EvolutionOpened += HandleEvolutionOpened;
            events.EvolutionClosed += HandleEvolutionClosed;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed || events == null)
            {
                return;
            }

            events.EvolutionOpened -= HandleEvolutionOpened;
            events.EvolutionClosed -= HandleEvolutionClosed;
            subscribed = false;
        }

        private void HandleEvolutionOpened(IReadOnlyList<EvolutionOptionViewData> choices)
        {
            SetVisible(false);

            if (!setupValid)
            {
                Debug.LogError("EvolutionPanelPresenter cannot display choices because its UI references are invalid.", this);
                return;
            }

            if (choices == null || choices.Count != options.Length)
            {
                Debug.LogError($"Evolution event must contain exactly {options.Length} choices.", this);
                return;
            }

            for (int i = 0; i < choices.Count; i++)
            {
                if (choices[i] == null)
                {
                    Debug.LogError($"Evolution event contained a null choice at index {i}.", this);
                    return;
                }
            }

            for (int i = 0; i < choices.Count; i++)
            {
                if (!options[i].Bind(choices[i], RequestChoice))
                {
                    Debug.LogError($"Evolution option view at index {i} could not be bound.", this);
                    return;
                }
            }

            SetVisible(true);
        }

        private void HandleEvolutionClosed()
        {
            SetVisible(false);
        }

        private void RequestChoice(string optionId)
        {
            if (!setupValid)
            {
                Debug.LogError("EvolutionPanelPresenter cannot submit a choice because its UI references are invalid.", this);
                return;
            }

            if (commands == null)
            {
                Debug.LogError("EvolutionPanelPresenter has no flow command source.", this);
                return;
            }

            for (int i = 0; i < options.Length; i++)
            {
                options[i].SetInteractable(false);
            }

            commands.ChooseEvolution(optionId);
        }

        private void SetVisible(bool visible)
        {
            if (panel == null)
            {
                return;
            }

            panel.alpha = visible ? 1f : 0f;
            panel.interactable = visible;
            panel.blocksRaycasts = visible;
        }
    }
}
