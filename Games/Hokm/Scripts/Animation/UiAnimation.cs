using System.Collections;
using UnityEngine;

namespace Hokm
{
    public class UiAnimation : MonoBehaviour
    {
        public IEnumerator ScalePop(RectTransform rt, float duration = 0.2f)
        {
            if (rt == null) yield break;
            Vector3 from = Vector3.one;
            Vector3 peak = Vector3.one * 1.1f;
            float half = duration * 0.5f, t = 0;
            while (t < half) { t += Time.deltaTime; rt.localScale = Vector3.Lerp(from, peak, t / half); yield return null; }
            t = 0;
            while (t < half) { t += Time.deltaTime; rt.localScale = Vector3.Lerp(peak, from, t / half); yield return null; }
            rt.localScale = Vector3.one;
        }

        public IEnumerator MoveTo(RectTransform rt, Vector2 endPos, float duration = 0.25f)
        {
            if (rt == null) yield break;
            Vector2 start = rt.anchoredPosition;
            float t = 0;
            while (t < duration)
            {
                t += Time.deltaTime;
                rt.anchoredPosition = Vector2.Lerp(start, endPos, t / duration);
                yield return null;
            }
            rt.anchoredPosition = endPos;
        }
    }
}