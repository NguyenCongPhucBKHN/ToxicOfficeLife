using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using EasyDialogue;

namespace EasyDialogue.Samples
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Castle.Components.DictionaryAdapter.Xml;
    using Cysharp.Threading.Tasks;
    using Zenject;
    using Random = UnityEngine.Random;

    /// <summary>
    /// The only script in the Minimal_Implementation Scene, this houses all interactions with the user and EasyDialogue System
    /// </summary>
    public class DialogueManager : MonoBehaviour
    {
        public Action       OnCloseDialogue;
        public Action<bool> OnCompleteDialogue;

        #region Attributes

        [SerializeField] private TMP_Text          textBox;
        [SerializeField] private TMP_Text[]        playerChoices;
        [SerializeField] public  EasyDialogueGraph graphToPlay;

        private item_data[] items = new item_data[3]
        {
            new item_data("coffe", "coffee", ItemType.Consumable),
            new item_data("sword", "sword", ItemType.Equippable),
            new item_data("watter_ballon", "water ballon", ItemType.Throwable)
        };

        private EasyDialogueGraph   currentGraph;
        public  bool                HasDialogueGraph() => currentGraph != null;
        public  EasyDialogueManager easyDialogueManager;
        private CancellationTokenSource cts;

        #endregion

        #region Setup And Input

        private void Start() { this.easyDialogueManager.OnDialogueProgressed += this.OnDialogueProgressedHandler; }

        public void OnDialogueProgressedHandler(EasyDialogueGraph _graph, dialogue_line _line) { }

        #endregion

        #region Main Functionality

        public void StartConversation() { StartDialogueEncounter(graphToPlay); }

        /// <summary>
        /// Called to start the dialogue with the given graph.
        /// </summary>
        /// <param name="_dialogueGraph"></param>
        public void StartDialogueEncounter(EasyDialogueGraph _dialogueGraph)
        {
            currentGraph                   = _dialogueGraph;
            currentGraph.localGraphContext = SetupCustomGraphContext();
            dialogue_line dialogue = easyDialogueManager.StartDialogueEncounter(ref _dialogueGraph);
            DisplayDialogue(dialogue);
        }

        /// <summary>
        /// Get's the next dialogue, from the 1,2,3 inputs as well as button clicks.
        /// </summary>
        /// <param name="_choiceIndex"></param>
        public void GetNextDialogue(int _choiceIndex = 0)
        {
            if (!HasDialogueGraph()) return;
            dialogue_line dialogue;
            if (easyDialogueManager.GetNextDialogue(ref currentGraph, out dialogue, (ushort)_choiceIndex))
            {
                DisplayDialogue(dialogue);
            }
            else
            {
                InitializeDialogue();
                //Close dialogue view
                this.OnCloseDialogue?.Invoke();
            }
        }

        /// <summary>
        /// Abruptly ends or kills the current dialogue session.
        /// </summary>
        public void EndDialogue()
        {
            if (easyDialogueManager.EndDialogueEncounter(ref currentGraph))
            {
                InitializeDialogue();
            }
        }

        #endregion

        //All of the following functions are for the presentation and setting of UI.

        #region Helper Functions

        private CustomGraphContext SetupCustomGraphContext()
        {
            CustomGraphContext cgc = new CustomGraphContext();
            cgc.heldItem = items[Random.Range(0, items.Length)];

            return cgc;
        }

        private void InitializeDialogue()
        {
            currentGraph = null;
            textBox.text = "Initialized text box, please start a dialogue";
            for (int i = 0;
                 i < playerChoices.Length;
                 ++i)
            {
                playerChoices[i].text = "Tmp player choice";
            }

            HidePlayerResponses();
        }

        private async void DisplayDialogue(dialogue_line _dialogue)
        {
            Debug.LogError("Loi day");
            try
            {
                await ShowCharacterDialogue(_dialogue.text);

            }
            catch (Exception e)
            {
              //
            }
            
            if (_dialogue.HasPlayerResponses())
            {
                ShowPlayerResponses(_dialogue.playerResponces);
            }
            else
            {
                HidePlayerResponses();
            }
        }

        private async UniTask ShowCharacterDialogue(string text)
        {
            this.cts?.Cancel();
            this.cts = new CancellationTokenSource();
            this.HideAllButtonResponses();
            this.textBox.text = "";
            this.OnCompleteDialogue?.Invoke(false);
            foreach (char c in text)
            {
                textBox.text += c;

                await UniTask.Delay(40, cancellationToken: this.cts.Token);
            }

            this.OnCompleteDialogue?.Invoke(true);
        }

        private void HidePlayerResponses()
        {
            for (int i = 0;
                 i < playerChoices.Length;
                 ++i)
            {
                playerChoices[i].text = "No option avalible";
                playerChoices[i].transform.parent.gameObject.SetActive(false);
            }
        }

        private void ShowPlayerResponses(string[] _responses)
        {
            for (int i = 0;
                 i < _responses.Length;
                 ++i)
            {
                playerChoices[i].text = _responses[i];
                playerChoices[i].transform.parent.gameObject.SetActive(true);
            }
        }

        public void HideAllButtonResponses()
        {
            for (int i = 0; i < playerChoices.Length; i++)
            {
                playerChoices[i].transform.parent.gameObject.SetActive(false);
            }
        }

        #endregion
    }
}