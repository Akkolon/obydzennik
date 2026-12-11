using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace Obydzennik
{
    public sealed class PathFinale : FinaleSequence
    {
        [Serializable]
        private sealed class Actor
        {
            public Transform root;
            public SpriteRenderer grayOverlay;
        }

        [SerializeField] private List<Actor> actors = new();
        [SerializeField] private Transform[] path;
        [SerializeField] private PathType pathType = PathType.CatmullRom;
        [SerializeField] private bool closedPath;
        [SerializeField, Min(0.5f)] private float travelTime = 4f;
        [SerializeField, Min(0f)] private float stagger = 0.5f;
        [SerializeField, Range(0f, 1f)] private float recolorAt = 0.5f;
        [SerializeField] private SpriteRenderer[] grayLayers;
        [SerializeField, Min(0f)] private float revealDelay = 1f;
        [SerializeField, Min(0.1f)] private float revealDuration = 1.5f;
        [SerializeField] private ParticleSystem[] effects;
        [SerializeField, Min(0f)] private float effectsAt = 1f;
        [SerializeField] private string effectsSfx;
        [SerializeField] private TowelView towel;
        [SerializeField] private string startSfx = Sfx.Blessing;
        [SerializeField, Min(0f)] private float endHold = 0.8f;

        public override void Play(StageContext context, Action onDone)
        {
            if (towel != null) towel.Apply(context.WovenRows);
            AudioManager.PlaySfx(startSfx);

            var points = path.Where(p => p != null).Select(p => p.position).ToArray();
            var sequence = DOTween.Sequence().SetLink(gameObject);
            for (var i = 0; i < actors.Count; i++)
            {
                var actor = actors[i];
                var start = i * stagger;
                if (points.Length >= 2)
                {
                    actor.root.position = points[0];
                    sequence.Insert(start, actor.root.DOPath(points, travelTime, pathType)
                        .SetOptions(closedPath)
                        .SetEase(Ease.Linear));
                }

                if (actor.grayOverlay != null) sequence.Insert(start + travelTime * recolorAt, actor.grayOverlay.DOFade(0f, 0.3f));
            }

            foreach (var layer in grayLayers)
            {
                if (layer != null) sequence.Insert(revealDelay, layer.DOFade(0f, revealDuration));
            }

            if (effects is { Length: > 0 })
            {
                sequence.InsertCallback(effectsAt, () =>
                {
                    foreach (var effect in effects)
                    {
                        if (effect != null) effect.Play();
                    }

                    if (!string.IsNullOrWhiteSpace(effectsSfx)) AudioManager.PlaySfx(effectsSfx);
                });
            }

            sequence.AppendInterval(endHold);
            sequence.OnComplete(() => onDone?.Invoke());
        }
    }
}
