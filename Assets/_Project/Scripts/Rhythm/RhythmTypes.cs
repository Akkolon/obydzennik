namespace Obydzennik
{
    public enum Judgement
    {
        Perfect,
        Good,
        Miss
    }

    public enum RhythmDifficulty
    {
        Easy,
        Normal,
        Dense
    }

    public sealed class RhythmNote
    {
        public RhythmNote(int index, double time)
        {
            Index = index;
            Time = time;
        }

        public int Index { get; }
        public double Time { get; }
        public bool Judged { get; internal set; }
        public Judgement Result { get; internal set; }
    }
}
