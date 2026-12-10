using UnityEngine;

namespace ThronesOfMyth
{
    /// <summary>
    /// Attached cart / pack load for the owning player's visible cargo only.
    /// Stack height tracks fill of carryCapacity (not raw unit count). Presentation only.
    /// </summary>
    public sealed class ArmyCargoVisual : MonoBehaviour
    {
        private const int MaxStacks = 8;
        private Transform cart;
        private Transform load;
        private Transform pack;
        private WorldArtFactory art;
        private string shown;

        public void Ensure(WorldArtFactory factory)
        {
            if (art != null) return;
            art = factory;
            cart = new GameObject("Cargo cart · presentation").transform;
            cart.SetParent(transform, false);
            cart.localPosition = new Vector3(0f, 0f, -1.05f);
            art.Shape(cart, PrimitiveType.Cube, new Vector3(0f, 0.28f, 0f), new Vector3(0.85f, 0.28f, 1.1f), new Color(0.34f, 0.22f, 0.12f));
            art.Shape(cart, PrimitiveType.Cylinder, new Vector3(-0.38f, 0.18f, -0.42f), new Vector3(0.22f, 0.06f, 0.22f), new Color(0.22f, 0.18f, 0.14f)).localRotation = Quaternion.Euler(0f, 0f, 90f);
            art.Shape(cart, PrimitiveType.Cylinder, new Vector3(0.38f, 0.18f, -0.42f), new Vector3(0.22f, 0.06f, 0.22f), new Color(0.22f, 0.18f, 0.14f)).localRotation = Quaternion.Euler(0f, 0f, 90f);
            art.Shape(cart, PrimitiveType.Cylinder, new Vector3(-0.38f, 0.18f, 0.42f), new Vector3(0.22f, 0.06f, 0.22f), new Color(0.22f, 0.18f, 0.14f)).localRotation = Quaternion.Euler(0f, 0f, 90f);
            art.Shape(cart, PrimitiveType.Cylinder, new Vector3(0.38f, 0.18f, 0.42f), new Vector3(0.22f, 0.06f, 0.22f), new Color(0.22f, 0.18f, 0.14f)).localRotation = Quaternion.Euler(0f, 0f, 90f);
            load = new GameObject("Visible cargo pile").transform;
            load.SetParent(cart, false);
            pack = new GameObject("Visible pack load").transform;
            pack.SetParent(transform, false);
            pack.localPosition = new Vector3(0.55f, 0.55f, -0.35f);
            cart.gameObject.SetActive(false);
            pack.gameObject.SetActive(false);
        }

        public void Observe(ArmyData army, bool ownedVisible, bool reducedMotion)
        {
            if (!TimberRoadPresentation.Enabled || art == null || army == null) { SetActive(false, false); return; }
            if (!ownedVisible) { SetActive(false, false); return; }
            int food = army.cargo?.food ?? 0, wood = army.cargo?.wood ?? 0, stone = army.cargo?.stone ?? 0, gold = army.cargo?.gold ?? 0, mana = army.cargo?.mana ?? 0;
            int total = food + wood + stone + gold + mana;
            if (total <= 0) { SetActive(false, false); shown = null; return; }
            int capacity = Mathf.Max(1, army.carryCapacity);
            float fill = Mathf.Clamp01(total / (float)capacity);
            int stacks = Mathf.Clamp(Mathf.CeilToInt(fill * MaxStacks), 1, MaxStacks);
            string key = food + ":" + wood + ":" + stone + ":" + gold + ":" + mana + ":" + capacity + ":" + stacks;
            if (key != shown)
            {
                shown = key;
                ClearChildren(load);
                ClearChildren(pack);
                string dominant = Dominant(food, wood, stone, gold, mana);
                BuildLoad(load, dominant, stacks);
                BuildPack(pack, dominant);
            }
            bool halfOrMore = total * 2 >= capacity;
            bool returning = army.state == "Returning" || halfOrMore;
            SetActive(returning || total > 0, !returning && fill < 0.45f);
            if (!reducedMotion && cart != null && cart.gameObject.activeSelf)
                cart.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.unscaledTime * 3.2f) * 2f, 0f);
        }

        private static string Dominant(int food, int wood, int stone, int gold, int mana)
        {
            int best = wood; string id = "wood";
            if (food > best) { best = food; id = "food"; }
            if (stone > best) { best = stone; id = "stone"; }
            if (gold > best) { best = gold; id = "gold"; }
            if (mana > best) id = "mana";
            return id;
        }

        private void BuildLoad(Transform root, string resource, int stacks)
        {
            Color tint = resource == "wood" ? TimberRoadPresentation.TimberYard
                : resource == "food" ? new Color(0.86f, 0.72f, 0.28f)
                : resource == "stone" ? new Color(0.72f, 0.72f, 0.68f)
                : resource == "gold" ? new Color(0.90f, 0.68f, 0.22f)
                : new Color(0.55f, 0.42f, 0.90f);
            for (int i = 0; i < stacks; i++)
            {
                float x = (i % 3 - 1) * 0.22f, z = (i / 3 - 0.5f) * 0.28f, y = 0.42f + (i / 3) * 0.16f;
                if (resource == "wood")
                {
                    var log = art.Shape(root, PrimitiveType.Cylinder, new Vector3(x, y, z), new Vector3(0.18f, 0.32f, 0.18f), tint);
                    log.localRotation = Quaternion.Euler(90f, i * 17f, 0f);
                }
                else art.Shape(root, PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(0.26f, 0.18f, 0.26f), tint);
            }
        }

        private void BuildPack(Transform root, string resource)
        {
            Color tint = resource == "wood" ? TimberRoadPresentation.TimberYard : new Color(0.55f, 0.42f, 0.28f);
            art.Shape(root, PrimitiveType.Cube, new Vector3(0f, 0.1f, 0f), new Vector3(0.28f, 0.22f, 0.22f), tint);
        }

        private void SetActive(bool showCart, bool showPack)
        {
            if (cart != null && cart.gameObject.activeSelf != showCart) cart.gameObject.SetActive(showCart);
            if (pack != null && pack.gameObject.activeSelf != showPack) pack.gameObject.SetActive(showPack);
        }

        private static void ClearChildren(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--) Object.Destroy(root.GetChild(i).gameObject);
        }
    }
}
