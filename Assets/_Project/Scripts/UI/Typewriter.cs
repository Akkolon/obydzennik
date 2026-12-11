using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace Obydzennik
{
    public static class Typewriter
    {
        public static IEnumerator Run(TMP_Text label, string text, float charactersPerSecond, float voiceFrequency, Func<bool> skip)
        {
            label.text = text;
            label.maxVisibleCharacters = 0;
            label.ForceMeshUpdate();
            var info = label.textInfo;
            var total = info.characterCount;
            var shown = 0f;
            var visible = 0;
            while (visible < total && (skip == null || !skip()))
            {
                shown += charactersPerSecond * Time.deltaTime;
                var next = Mathf.Min(total, Mathf.FloorToInt(shown));
                for (var i = visible; i < next; i++) Voice.Blip(info.characterInfo[i].character, voiceFrequency);
                visible = next;
                label.maxVisibleCharacters = visible;
                yield return null;
            }

            label.maxVisibleCharacters = int.MaxValue;
        }
    }
}
