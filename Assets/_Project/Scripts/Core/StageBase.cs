using System;
using UnityEngine;

namespace Obydzennik
{
    public abstract class StageBase : MonoBehaviour
    {
        [SerializeField] private string stageId;
        [SerializeField] private bool deactivateOnComplete = true;

        public event Action<StageBase, StageResult> Completed;

        public string StageId => string.IsNullOrWhiteSpace(stageId) ? GetType().Name : stageId.Trim();
        public bool IsRunning { get; private set; }

        public virtual ScoreCategory Category => ScoreCategory.None;
        public virtual bool RevealsTowelPiece => true;
        public virtual bool CountsTime => true;

        protected LevelData Level { get; private set; }
        protected StageContext Context { get; private set; }

        public void Begin(LevelData level, StageContext context)
        {
            Level = level;
            Context = context;
            IsRunning = true;
            gameObject.SetActive(true);
            OnBegin();
        }

        public void DebugSkip()
        {
            if (IsRunning) Complete();
        }

        protected abstract void OnBegin();

        protected virtual void OnEnd()
        {
        }

        protected void Complete() => Complete(Context.Stats.ResultFor(StageId));

        protected void Complete(StageResult result)
        {
            if (!IsRunning) return;
            IsRunning = false;
            OnEnd();
            Completed?.Invoke(this, result);
            if (deactivateOnComplete) gameObject.SetActive(false);
        }

        protected void RegisterHit() => Context.Stats.RegisterHit(StageId, Category);

        protected void RegisterMiss() => Context.Stats.RegisterMiss(StageId, Category);
    }
}
