namespace Obydzennik
{
    public readonly struct StageResult
    {
        public StageResult(int hits, int misses)
        {
            Hits = hits;
            Misses = misses;
        }

        public int Hits { get; }
        public int Misses { get; }

        public static StageResult Empty => new(0, 0);
    }
}
