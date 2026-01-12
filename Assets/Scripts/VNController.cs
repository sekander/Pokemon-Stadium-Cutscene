using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class DialogueNode
{
    public string id;
    public string content;
    public string characterName;
    public string characterImage;
    public List<string> nextNodes;
}

[System.Serializable]
public class DialogueData
{
    public List<DialogueNode> nodes;
}

public class VNController : MonoBehaviour
{
    [Header("UI References")]
    // [SerializeField] private TextMeshProUGUI characterNameText;
    // [SerializeField] private Image portraitImage;
    [SerializeField] private TextMeshProUGUI dialogueText;
    // [SerializeField] private Button continueButton;
    [SerializeField] public GameObject dialogPanel;

    [Header("JSON Data")]
    [SerializeField] private TextAsset dialogueJson;

    private Dictionary<string, DialogueNode> dialogueNodes;
    private DialogueNode currentNode;
    private bool isTyping = false;
    private bool isPaused = false;
    private Coroutine typingCoroutine;
    
    public GameObject gameCursor;
    

    [Header("Auto-Advance Settings")]
    [SerializeField] private bool enableAutoAdvance = true;
    [SerializeField] private float autoAdvanceDelay = 2f;
    private Coroutine autoAdvanceCoroutine;
    
    [Header("Fallback JSON")]
    [TextArea(10, 20)]
    public string fallbackDialogueJson = @"
    {
        ""nodes"": [
            {
                ""id"": ""Stage00A_00"",
                ""content"": ""Akhmon Landship. 255 kilometers from home."",
                ""characterName"": null,
                ""nextNodes"": [""Stage00A_01""]
            },
            {
                ""id"": ""Stage00A_01"",
                ""content"": ""Anything?"",
                ""characterName"": ""Sada"",
                ""nextNodes"": [""Stage00A_02""]
            }
        ]
    }";
    
    // [SerializeField] private float speed = 5f;
    
    // NEW: Track if dialogue is at the end
    private bool isDialogueEnded = false;
    
    // NEW: Typing speed control
    [SerializeField] private float typingSpeed = 0.02f;
    
    // NEW: Event for when typing is complete
    public System.Action OnTypingComplete;
    public System.Action OnDialogueComplete;
    
    void Start()
    {
        // if(continueButton != null)
        //     continueButton.onClick.AddListener(OnContinue);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnContinue();
        }
        
        // Restart with R key
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartDialogue();
        }
        
        // Clear text with C key
        if (Input.GetKeyDown(KeyCode.C))
        {
            ClearText();
        }
        
        if (gameObject.activeInHierarchy)
        {
            TogglePause();
        }
    }

    // NEW: Public method to check if dialogue is at the end
    public bool IsDialogueAtEnd()
    {
        return isDialogueEnded;
    }

    // NEW: Public method to manually set dialogue end state
    public void SetDialogueEnded(bool ended)
    {
        isDialogueEnded = ended;
    }

    // NEW: Method to check if typing is in progress
    public bool IsTypingInProgress()
    {
        return isTyping;
    }

    // NEW: Method to skip to end of current typing
    public void SkipToEndOfTyping()
    {
        if (isTyping && typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = currentNode.content;
            isTyping = false;
            OnTypingComplete?.Invoke();
        }
    }

    // 1. Load JSON from a string parameter - UPDATED to fix double characters
    public void LoadJsonFromString(string jsonString, string startNodeId = null)
    {
        ClearText();
        isDialogueEnded = false; // Reset end state
        
        try
        {
            DialogueData data = JsonUtility.FromJson<DialogueData>(jsonString);
            if (data != null && data.nodes != null && data.nodes.Count > 0)
            {
                dialogueNodes = new Dictionary<string, DialogueNode>();
                
                foreach (var node in data.nodes)
                {
                    dialogueNodes[node.id] = node;
                }
                Debug.Log($"Loaded {dialogueNodes.Count} nodes from JSON string");
                
                // Debug: Print all loaded nodes
                Debug.Log("Nodes loaded:");
                foreach (var key in dialogueNodes.Keys)
                {
                    Debug.Log($"  - {key}: {dialogueNodes[key].content}");
                }
                
                // Start with the specified node, or first node if not specified
                if (startNodeId != null && dialogueNodes.ContainsKey(startNodeId))
                {
                    StartDialogue(startNodeId);
                }
                else
                {
                    // Just use the first node in the JSON
                    foreach (var node in dialogueNodes.Values)
                    {
                        Debug.Log($"Starting with first node: {node.id}");
                        StartDialogue(node.id);
                        break;
                    }
                }
            }
            else
            {
                Debug.LogError("Invalid JSON string or empty nodes");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to parse JSON string: {e.Message}");
        }
    }

    // 2. Load JSON from TextAsset parameter - UPDATED
    public void LoadJsonFromAsset(TextAsset jsonAsset, string startNodeId = null)
    {
        if (jsonAsset == null)
        {
            Debug.LogError("JSON asset is null!");
            return;
        }
        
        ClearText();
        isDialogueEnded = false; // Reset end state
        
        try
        {
            DialogueData data = JsonUtility.FromJson<DialogueData>(jsonAsset.text);
            if (data != null && data.nodes != null)
            {
                dialogueNodes = new Dictionary<string, DialogueNode>();
                
                foreach (var node in data.nodes)
                {
                    dialogueNodes[node.id] = node;
                }
                Debug.Log($"Loaded {dialogueNodes.Count} nodes from {jsonAsset.name}");
                
                // Start with the specified node, or first node if not specified
                if (startNodeId != null && dialogueNodes.ContainsKey(startNodeId))
                {
                    StartDialogue(startNodeId);
                }
                else if (dialogueNodes.ContainsKey("Stage00A_00"))
                {
                    StartDialogue("Stage00A_00");
                }
                else
                {
                    // Just use the first node
                    foreach (var node in dialogueNodes.Values)
                    {
                        StartDialogue(node.id);
                        break;
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load JSON from {jsonAsset.name}: {e.Message}");
        }
    }

    // 6. Start dialogue from specific node
    public void StartDialogue(string startNodeId)
    {
        if (dialogueNodes == null)
        {
            Debug.LogError("No dialogue nodes loaded! Call LoadJsonFromString first.");
            return;
        }
        
        if (dialogueNodes.ContainsKey(startNodeId))
        {
            currentNode = dialogueNodes[startNodeId];
            ShowCurrentNode();
            isDialogueEnded = false; // Reset when starting new dialogue
        }
        else
        {
            Debug.LogError($"Node '{startNodeId}' not found! Available nodes:");
            foreach (var key in dialogueNodes.Keys)
            {
                Debug.Log($"  - {key}");
            }
        }
    }

    // 7. Function to clear all text
    public void ClearText()
    {
        if (isTyping)
        {
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            isTyping = false;
        }
        
        dialogueText.text = "";
        // characterNameText.text = "";
        
        Debug.Log("Text cleared");
    }

    // 8. Function to restart from beginning
    public void RestartDialogue()
    {
        ClearText();
        isDialogueEnded = false;
        
        if (dialogueNodes == null || dialogueNodes.Count == 0)
        {
            Debug.LogError("No dialogue loaded to restart!");
            return;
        }
        
        // Try to find a starting node
        if (dialogueNodes.ContainsKey("Stage00A_00"))
        {
            StartDialogue("Stage00A_00");
        }
        else if (dialogueNodes.ContainsKey("start"))
        {
            StartDialogue("start");
        }
        else
        {
            // Use the first node
            foreach (var node in dialogueNodes.Values)
            {
                StartDialogue(node.id);
                break;
            }
        }
        
        Debug.Log("Dialogue restarted from beginning");
    }

    void ShowCurrentNode()
    {
        dialogPanel.gameObject.SetActive(true);
        gameObject.SetActive(true);
    
        if (string.IsNullOrEmpty(currentNode.characterName))
        {
            // characterNameText.text = "";
        }
        else
        {
            // characterNameText.text = currentNode.characterName;
            //Load portrait image

            // var handle = UnityEngine.AddressableAssets.Addressables.LoadAssetAsync<UnityEngine.Sprite>(currentNode.characterImage);
            // handle.Completed += (UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationHandle<UnityEngine.Sprite> op) =>
            // {
            //     if (op.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded && op.Result != null)
            //     {
            //         portraitImage.sprite = op.Result;
            //         Color currentColor = portraitImage.color;
            //         currentColor.a = 1f; // Full opacity
            //         portraitImage.color = currentColor;
            //     }
            //     else
            //     {
            //         Debug.LogWarning($"Addressables failed to load sprite with key : {op.OperationException}");
            //     }
            // };
        }
        
        // Start typing coroutine
        typingCoroutine = StartCoroutine(TypeText(currentNode.content));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";
        
        // FIX for double characters: Clear any existing text and ensure we're not appending
        string displayText = "";
        
        foreach (char letter in text.ToCharArray())
        {
            displayText += letter;
            dialogueText.text = displayText; // Set the complete string each time
            
            // Wait for the specified time, but check for interruption
            float elapsedTime = 0f;
            while (elapsedTime < typingSpeed)
            {
                // If we're still typing, continue waiting
                if (isTyping)
                {
                    elapsedTime += Time.unscaledDeltaTime;
                    yield return null;
                }
                else
                {
                    // Typing was interrupted, break out
                    yield break;
                }
            }
        }
        
        // Typing completed successfully
        isTyping = false;
        OnTypingComplete?.Invoke();
        
        StartAutoAdvance();
    }
    
    void TogglePause()
    {
        if (isPaused)
        {
            if (gameCursor != null)
                gameCursor.SetActive(true);
            Debug.Log("Game Resumed");
            // GameEvents.InvokeShowHeroPanel();
            // GameEvents.InvokeTogglePlayerPanels(true);
        }
        else
        {
            if (gameCursor != null)
                gameCursor.SetActive(false);
            Debug.Log("Game Paused");
            // GameEvents.InvokeHideHeroPanel();
            // GameEvents.InvokeTogglePlayerPanels(false);
        }
    }

    void OnContinue()
    {
        if (isTyping)
        {
            // Skip to the end of current typing instead of immediately moving to next node
            SkipToEndOfTyping();
            return;
        }
        
        // Check if there are next nodes
        if (currentNode.nextNodes != null && currentNode.nextNodes.Count > 0)
        {
            string nextId = currentNode.nextNodes[0];
            
            if (dialogueNodes.ContainsKey(nextId))
            {
                currentNode = dialogueNodes[nextId];
                ShowCurrentNode();
                isDialogueEnded = false;
            }
            else
            {
                EndDialogue();
            }
        }
        else
        {
            EndDialogue();
        }
    }

    // NEW: Separate method for ending dialogue
    private void EndDialogue()
    {
        Debug.Log($"End of dialogue at: {currentNode.id}");
        isDialogueEnded = true;
        
        // Notify that dialogue is complete
        OnDialogueComplete?.Invoke();
        
        // dialogPanel.gameObject.SetActive(false);
        
        // if (gameCursor != null)
        // {
        //     if(GameEvents.InvokeGetCurrentPlayer() is AIPlayer)
        //         gameCursor.SetActive(false);
        //     else
        //         gameCursor.SetActive(true);

        // }
        // GameEvents.InvokeShowHeroPanel();
        // GameEvents.InvokeTogglePlayerPanels(true);
        
        if(isPaused)
        {        
            isPaused = false;
        }
    }
    
    // NEW: Method to wait for typing to complete
    public IEnumerator WaitForTypingToComplete()
    {
        while (isTyping)
        {
            yield return null;
        }
    }
    
    // NEW: Method to wait for dialogue to end
    public IEnumerator WaitForDialogueToEnd()
    {
        while (!isDialogueEnded)
        {
            yield return null;
        }
    }
    

    // NEW: Function to start auto-advance timer
    private void StartAutoAdvance()
    {
        // Stop any existing auto-advance coroutine
        if (autoAdvanceCoroutine != null)
        {
            StopCoroutine(autoAdvanceCoroutine);
        }
        
        // Start auto-advance if enabled
        if (enableAutoAdvance)
        {
            autoAdvanceCoroutine = StartCoroutine(AutoAdvanceCoroutine());
        }
    }

    // NEW: Coroutine for auto-advancing to next node or closing panel
    private IEnumerator AutoAdvanceCoroutine()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(autoAdvanceDelay);
        
        // Check if we should still auto-advance (panel is still active)
        if (dialogPanel.activeInHierarchy)
        {
            // Call OnContinue to either go to next node or end dialogue
            OnContinue();
        }
        
        autoAdvanceCoroutine = null;
    }
}