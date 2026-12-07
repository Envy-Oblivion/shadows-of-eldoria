using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea(2, 5)] public string text;
}

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private List<DialogueLine> lines = new List<DialogueLine>();
    [SerializeField] private UnityEvent<string, string> onShowLine;
    [SerializeField] private UnityEvent onDialogueFinished;
    private int currentLine;
    private bool playing;

    public void BeginDialogue()
    {
        if (lines.Count == 0) { onDialogueFinished?.Invoke(); return; }
        currentLine = 0;
        playing = true;
        ShowCurrentLine();
    }

    public void AdvanceDialogue()
    {
        if (!playing) return;
        currentLine++;
        if (currentLine >= lines.Count)
        {
            playing = false;
            onDialogueFinished?.Invoke();
            return;
        }
        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = lines[currentLine];
        onShowLine?.Invoke(line.speaker, line.text);
    }
}