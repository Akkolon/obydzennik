using UnityEngine;

namespace Obydzennik
{
    public sealed class FinaleStage : StageBase
    {
        [SerializeField] private FinaleSequence sequence;
        [SerializeField] private AudioClip music;

        public override bool RevealsTowelPiece => false;
        public override bool CountsTime => false;

        protected override void OnBegin()
        {
            Context.Mascot.ShowChibi(false);
            Context.GoodBasket.gameObject.SetActive(false);
            Context.BadBasket.gameObject.SetActive(false);
            if (Context.HutRoot != null) Context.HutRoot.gameObject.SetActive(false);
            AudioManager.PlayMusic(music);

            if (sequence == null)
            {
                Debug.LogError("FinaleStage: не задано поле Sequence.", this);
                Complete(StageResult.Empty);
                return;
            }

            sequence.gameObject.SetActive(true);
            sequence.Play(Context, () => Complete(StageResult.Empty));
        }
    }
}
