using System;
using UnityEngine;

namespace Obydzennik
{
    public abstract class FinaleSequence : MonoBehaviour
    {
        public abstract void Play(StageContext context, Action onDone);
    }
}
