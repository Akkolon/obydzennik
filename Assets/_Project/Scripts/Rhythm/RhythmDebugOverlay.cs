using UnityEngine;

namespace Obydzennik
{
    public sealed class RhythmDebugOverlay : MonoBehaviour
    {
        [SerializeField] private RhythmEngine engine;

        private GUIStyle style;

        private void Awake() => enabled = Debug.isDebugBuild;

        private void OnGUI()
        {
            if (engine == null || !engine.IsPlaying) return;
            var unit = Screen.height * 0.03f;
            style ??= new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(unit * 0.7f) };
            var text = $"t = {engine.SongTime:F2} c   темп x{engine.Rate:0.00}   сложность: {engine.Difficulty.Current}\n" +
                       $"последний удар: {engine.LastOffset * 1000d:+0;-0;0} мс   калибровка: {RhythmCalibration.OffsetMs} мс";
            GUI.Label(new Rect(unit, unit, Screen.width - unit * 2f, unit * 3f), text, style);
            if (GUI.Button(new Rect(unit, unit * 3.5f, unit * 4f, unit * 1.5f), "-10 мс")) Shift(-10);
            if (GUI.Button(new Rect(unit * 5.5f, unit * 3.5f, unit * 4f, unit * 1.5f), "+10 мс")) Shift(10);
        }

        private void Shift(int milliseconds)
        {
            RhythmCalibration.OffsetMs += milliseconds;
            engine.RefreshCalibration();
        }
    }
}
