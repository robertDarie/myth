using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Decorative hoist / work motion driven by live stock and nearby gathering only.
    /// Suspended load stays below the boom. Yard props remain when depleted; only the hoist load hides.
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
        private Vector3 loadRest = new Vector3(0.45f, -0.55f, 0f);
        private bool loadRestCaptured;
        private float activityAt;

        public void Observe(int remaining, int capacity, bool gatheringNearby, bool reduceMotion)
        {
            reducedMotion = reduceMotion;
            depleted = capacity > 0 ? remaining <= 0 : remaining <= 0;
            working = gatheringNearby && !depleted;
            if (hoistLoad != null && !loadRestCaptured)
            {
                loadRest = hoistLoad.localPosition;
                if (loadRest.y > -0.05f) loadRest.y = -0.55f;
                loadRestCaptured = true;
            }
            if (hoistLoad != null)
            {
                // Keep the suspended load invisible when the site is empty; yard stacks stay up via workProps.
                hoistLoad.gameObject.SetActive(!depleted);
                if (depleted) hoistLoad.localPosition = loadRest;
            }
            if (workProps != null)
            {
                for (int i = 0; i < workProps.Length; i++)
                {
                    if (workProps[i] == null) continue;
                    // First props are standing yard features (logs / apron markers) — always visible.
                    // Trailing animated bits may hide when depleted.
                    bool keep = i == 0 || !depleted || workProps[i] != hoistLoad;
                    if (workProps[i] == hoistLoad) keep = !depleted;
                    workProps[i].gameObject.SetActive(keep);
                }
            }
        }

        private void LateUpdate()
        {
            if (reducedMotion) return;
            // Soft occupancy cue while gathering is actually visible — stops when depleted or idle.
            if (working && TimberRoadPresentation.Enabled && Time.unscaledTime >= activityAt)
            {
                activityAt = Time.unscaledTime + (resource == "food" ? 0.85f : 1.1f);
                var tint = resource == "food" ? new Color(0.86f, 0.74f, 0.38f)
                    : resource == "stone" ? new Color(0.72f, 0.74f, 0.70f)
                    : resource == "gold" ? new Color(0.95f, 0.78f, 0.35f)
                    : resource == "mana" ? new Color(0.55f, 0.45f, 0.92f)
                    : new Color(0.68f, 0.70f, 0.47f);
                BattlefieldFeedback.Emit("gather", transform.position + Vector3.up * 0.35f, tint, false);
            }
            if (resource == "gold" && hoistArm == null)
            {
                if (workProps == null) return;
                phase += Time.deltaTime * (working ? 2.2f : 0.4f);
                for (int i = 0; i < workProps.Length; i++)
                {
                    if (workProps[i] == null || !workProps[i].gameObject.activeSelf) continue;
                    float bob = working ? Mathf.Sin(phase + i) * 0.03f : 0f;
                    var p = workProps[i].localPosition;
                    workProps[i].localPosition = new Vector3(p.x, 0.16f + bob, p.z);
                }
                return;
            }
            if (resource == "mana" && hoistLoad != null && hoistArm == null)
            {
                if (!hoistLoad.gameObject.activeSelf) return;
                phase += Time.deltaTime * (working ? 1.6f : 0.5f);
                float pulse = working ? 0.9f + Mathf.PingPong(phase * 0.4f, 0.35f) : 1f;
                hoistLoad.localScale = Vector3.one * pulse;
                return;
            }
            if (hoistArm == null) return;
            phase += Time.deltaTime * (working ? 1.4f : 0.35f);
            float swing = working ? Mathf.Sin(phase) * 14f : Mathf.Sin(phase * 0.4f) * 4f;
            hoistArm.localRotation = Quaternion.Euler(0f, swing, working ? Mathf.Sin(phase * 0.7f) * 6f : 0f);
            if (hoistLoad != null && hoistLoad.gameObject.activeSelf)
            {
                // Hang below the boom (negative local Y). Idle rests lower; work raises toward the arm but never above it.
                float hang = working ? -0.28f - Mathf.PingPong(phase * 0.35f, 0.32f) : -0.55f;
                hoistLoad.localPosition = new Vector3(loadRest.x, hang, loadRest.z);
            }
        }
    }
}
