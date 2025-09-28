using System;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace PlotFormer.Game.Misc
{
    public class SpriteFlicker : IDisposable
    {
        protected Color OriginalColor;

        protected CancellationTokenSource FlickerCtx;

        protected readonly SpriteRenderer SpriteRenderer;

        public SpriteFlicker(SpriteRenderer spriteRenderer)
        {
            SpriteRenderer = spriteRenderer;
            OriginalColor = spriteRenderer.color;
        }

        public virtual void StartFlicker(Color color, float duration, float interval = 0.1f)
        {
            FlickerCtx?.Cancel();
            FlickerCtx = new CancellationTokenSource();

            Flicker(color, duration, interval).Forget();
        }

        public virtual void StopFlicker()
        {
            FlickerCtx?.Cancel();
            FlickerCtx = null;
        }

        protected virtual async UniTask Flicker(Color flickerColor, float duration, float interval = 0.1f)
        {
            var endTime = Time.time + duration;

            try
            {
                var showFlickerColor = false;

                while (Time.time < endTime && !FlickerCtx.Token.IsCancellationRequested)
                {
                    if (!SpriteRenderer) return;

                    SpriteRenderer.color = showFlickerColor ? flickerColor : OriginalColor;
                    showFlickerColor = !showFlickerColor;

                    await UniTask.Delay((int)(interval * 1000), cancellationToken: FlickerCtx.Token);
                }
            }
            finally
            {
                if (SpriteRenderer) SpriteRenderer.color = OriginalColor;
            }
        }

        public virtual void Dispose()
        {
            FlickerCtx?.Cancel();
            FlickerCtx?.Dispose();
        }
    }
}