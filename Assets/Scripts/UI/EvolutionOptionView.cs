using System;
using COMP4122.UI.Contracts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace COMP4122.UI
{
    public sealed class EvolutionOptionView : MonoBehaviour
    {
        [SerializeField] private Button chooseButton;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;

        private string optionId;
        private Action<string> choiceRequested;

        private void Awake()
        {
            if (chooseButton == null || titleText == null || descriptionText == null)
            {
                Debug.LogError("EvolutionOptionView requires a choose button, title text, and description text.", this);
            }
        }

        public bool Bind(EvolutionOptionViewData option, Action<string> onChoiceRequested)
        {
            if (option == null)
            {
                Debug.LogError("EvolutionOptionView cannot display a null option.", this);
                return false;
            }

            if (onChoiceRequested == null)
            {
                Debug.LogError("EvolutionOptionView requires a choice callback.", this);
                return false;
            }

            if (string.IsNullOrWhiteSpace(option.Id))
            {
                Debug.LogError("Evolution option must include a stable ID.", this);
                return false;
            }

            if (chooseButton == null || titleText == null || descriptionText == null)
            {
                Debug.LogError("EvolutionOptionView has missing UI references and cannot display the option.", this);
                return false;
            }

            optionId = option.Id;
            choiceRequested = onChoiceRequested;
            titleText.text = option.Title;
            descriptionText.text = option.Description;
            chooseButton.interactable = true;
            chooseButton.onClick.RemoveListener(HandleChooseClicked);
            chooseButton.onClick.AddListener(HandleChooseClicked);
            return true;
        }

        public void SetInteractable(bool interactable)
        {
            if (chooseButton != null)
            {
                chooseButton.interactable = interactable;
            }
        }

        private void HandleChooseClicked()
        {
            if (choiceRequested == null)
            {
                Debug.LogError("EvolutionOptionView has no choice callback.", this);
                return;
            }

            chooseButton.interactable = false;
            choiceRequested.Invoke(optionId);
        }

        private void OnDestroy()
        {
            if (chooseButton != null)
            {
                chooseButton.onClick.RemoveListener(HandleChooseClicked);
            }
        }
    }
}
