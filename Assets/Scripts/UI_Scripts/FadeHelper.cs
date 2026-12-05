using System.Collections;
using UnityEngine;

namespace UI_Scripts
{
    public static class FadeHelper
    {
        const float fadeDuration = 0.25f;
        const float maxStep = 0.05f;

        //leveraging CanvasGroup functions, makes the object (usually a panel) and its children inactive in favor of 
        //another one t otake its place calls fade on every frame to smoothly transition between them
        public static IEnumerator SwitchPanels(GameObject from, GameObject to)
        {
            CanvasGroup fromGroup = from.GetComponent<CanvasGroup>();
            CanvasGroup toGroup = to.GetComponent<CanvasGroup>();

            fromGroup.interactable = false;
            toGroup.interactable = false;

            yield return Fade(fromGroup, 0f);
            from.SetActive(false);

            toGroup.alpha = 0f;
            to.SetActive(true);
            yield return Fade(toGroup, 1f);

            toGroup.interactable = true;
        }

        //takes the whole canvas group (usually a panel and its children UI elements), fades them until the target is
        //reached (0 being 0% alpha or opacity, 1 being 100%), over a given duration
        public static IEnumerator Fade(CanvasGroup group, float target, float duration = fadeDuration)
        {
            float start = group.alpha;
            float time = 0f;

            while (time < duration)
            {
                time += Mathf.Min(Time.unscaledDeltaTime, maxStep);
                group.alpha = Mathf.Lerp(start, target, time / duration);
                yield return null;
            }

            group.alpha = target;
        }
    }
}