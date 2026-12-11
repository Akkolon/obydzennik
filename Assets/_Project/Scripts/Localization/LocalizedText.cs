using TMPro;
using UnityEngine;

namespace Obydzennik
{
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;

        private TMP_Text label;
        private object[] args;

        public string Key => key;
        public TMP_Text Label => label != null ? label : label = GetComponent<TMP_Text>();

        private void OnEnable()
        {
            Loc.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => Loc.Changed -= Refresh;

        public void SetKey(string value, params object[] formatArgs)
        {
            key = value;
            args = formatArgs is { Length: > 0 } ? formatArgs : null;
            Refresh();
        }

        public void SetRaw(string text)
        {
            key = string.Empty;
            args = null;
            Label.text = text;
        }

        public void Refresh()
        {
            if (string.IsNullOrWhiteSpace(key)) return;
            Label.text = args == null ? Loc.Get(key) : Loc.Format(key, args);
        }
    }
}
