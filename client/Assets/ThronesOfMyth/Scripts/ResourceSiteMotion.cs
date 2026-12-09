using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Decorative hoist / work motion driven by live stock and nearby gathering only.
    /// Never issues gather orders, awards resources or decides returns.
    /// </summary>
    public sealed class ResourceSiteMotion : MonoBehaviour
    {
        public Transform hoistArm;
        public Transform hoistLoad;
        public Transform[] workProps;
        public string resource;
        private float phase;
        private bool working;
        private bool depleted;
        private bool reducedMotion;

        public void Observe(int remaining, int capacity, bool gatheringNearby, bool reduceMotion)
        {
            reducedMotion = reduceMotion;
            depleted = capacity > 0 ? remaining <= 0 : remaining <= 0;
            working = gatheringNearby && !depleted;
            if (hoistLoad != null) hoistLoad.gameObject.SetActive(!depleted);
            if (workProps != null)
                for (int i = 0; i < workProps.Length; i++)
                    if (workProps[i] != null) workProps[i].gameObject.SetActive(!depleted || i == 0);
        }

        private void LateUpdate()
        {
            if (reducedMotion || hoistArm == null) return;
            phase += Time.deltaTime * (working ? 1.4f : 0.35f);
            float swing = working ? Mathf.Sin(phase) * 14f : Mathf.Sin(phase * 0.4f) * 4f;
            hoistArm.localRotation = Quaternion.Euler(0f, swing, working ? Mathf.Sin(phase * 0.7f) * 6f : 0f);
            if (hoistLoad != null && hoistLoad.gameObject.activeSelf)
                hoistLoad.localPosition = new Vector3(0.25f, working ? 0.45f + Mathf.PingPong(phase * 0.35f, 0.55f) : 0.7f, 0.05f);
        }
    }
}
