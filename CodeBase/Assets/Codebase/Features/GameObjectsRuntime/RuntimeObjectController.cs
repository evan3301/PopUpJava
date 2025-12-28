using System.Collections;
using UnityEngine;

namespace Codebase.Features.GameObjectsRuntime
{
    public class RuntimeObjectController : MonoBehaviour
    {
        Vector3 _startPos;
        Quaternion _startRot;
        Coroutine _running;

        void Awake()
        {
            _startPos = transform.position;
            _startRot = transform.rotation;
        }

        public void ResetPose()
        {
            StopAll();
            transform.position = _startPos;
            transform.rotation = _startRot;
        }

        public void StopAll()
        {
            if (_running != null) StopCoroutine(_running);
            _running = null;
        }

        public IEnumerator MoveSteps(float steps, float secondsPerUnit = 0.25f)
        {
            var duration = Mathf.Max(0.05f, Mathf.Abs(steps) * secondsPerUnit);
            var start = transform.position;
            var end = start + transform.forward * steps;

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / duration;
                var eased = EaseInOut(Mathf.Clamp01(t));
                transform.position = Vector3.Lerp(start, end, eased);
                yield return null;
            }
        }

        public IEnumerator TurnDegrees(float degrees, float seconds = 0.25f)
        {
            seconds = Mathf.Max(0.05f, seconds);
            var start = transform.rotation;
            var end = start * Quaternion.Euler(0f, degrees, 0f);

            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / seconds;
                var eased = EaseInOut(Mathf.Clamp01(t));
                transform.rotation = Quaternion.Slerp(start, end, eased);
                yield return null;
            }
        }

        static float EaseInOut(float x) => x * x * (3f - 2f * x);
    }
}