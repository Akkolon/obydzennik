using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public enum Speaker
    {
        Mascot,
        Heroine,
        Narrator
    }

    public enum Emotion
    {
        Neutral,
        Happy,
        Worried
    }

    [Serializable]
    public sealed class DialogueLine
    {
        public Speaker speaker;
        public Emotion emotion;
        public string key;

        public string Text => Loc.Get(key);
    }

    [CreateAssetMenu(menuName = "Obydzennik/Dialogue", fileName = "Dialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        public List<DialogueLine> lines = new();
    }
}
