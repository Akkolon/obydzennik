using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public sealed class FinaleStage : StageBase
    {
        public override bool RevealsTowelPiece => false;
        public override bool CountsTime => false;

        [Serializable]
        private sealed class Variant
        {
            public DisasterType disaster;
            public FinaleSequence sequence;
        }

        [SerializeField] private List<Variant> variants = new();
        [SerializeField] private FinaleSequence fallback;
        [SerializeField] private GameObject[] hideDuringFinale;
        [SerializeField] private AudioClip music;

        protected override void OnBegin()
        {
            foreach (var variant in variants)
            {
                if (variant.sequence != null) variant.sequence.gameObject.SetActive(false);
            }

            if (fallback != null) fallback.gameObject.SetActive(false);
            foreach (var go in hideDuringFinale)
            {
                if (go != null) go.SetActive(false);
            }

            var chosen = variants.Find(v => v.disaster == Level.disaster && v.sequence != null)?.sequence;
            if (chosen == null) chosen = fallback;

            AudioManager.PlayMusic(music);
            Context.Mascot.ShowChibi(false);
            if (chosen == null)
            {
                Debug.LogWarning("FinaleStage: нет подходящего варианта финала.");
                Complete(StageResult.Empty);
                return;
            }

            chosen.gameObject.SetActive(true);
            chosen.Play(Context, () => Complete(StageResult.Empty));
        }
    }
}
