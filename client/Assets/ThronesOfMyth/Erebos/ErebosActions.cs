namespace ThronesOfMyth
{
    /// <summary>
    /// Shared rectangles and action decisions for the Erebos V5 review candidate.
    /// The V4 control keeps its own drawing and hit tests.
    /// </summary>
    public static class ErebosActions
    {
        public const float ViewW = 1440f;
        public const float ViewH = 888f;

        public struct Box
        {
            public float X, Y, W, H;
            public bool Hit(float x, float y) { return x >= X && y >= Y && x <= X + W && y <= Y + H; }
            public float Left { get { return X; } }
            public float Center { get { return X + W * 0.5f; } }
            public float Right { get { return X + W; } }
        }

        public enum Kind
        {
            World, Hud, Realm, Home, ZoomIn, ZoomOut, Resource,
            Begin, ZoomTarget, FindMarch, Recall, Dismiss, Minimap
        }

        public static Box ZoomInBox { get { return new Box { X = ViewW - 75f, Y = ViewH - 187f, W = 52f, H = 48f }; } }
        public static Box ZoomOutBox { get { return new Box { X = ViewW - 75f, Y = ViewH - 132f, W = 52f, H = 48f }; } }
        public static Box RealmBox { get { return new Box { X = 1174f, Y = 21f, W = 129f, H = 44f }; } }
        public static Box HomeBox { get { return new Box { X = 1313f, Y = 21f, W = 105f, H = 44f }; } }
        public static Box MinimapBox { get { return new Box { X = 24f, Y = ViewH - 157f, W = 217f, H = 134f }; } }
        public static Box ActionBox { get { return new Box { X = 824f, Y = ViewH - 100f, W = 176f, H = 47f }; } }
        public static Box DismissBox { get { return new Box { X = 1016f, Y = ViewH - 100f, W = 50f, H = 47f }; } }
        public static Box RecallBox { get { return new Box { X = 668f, Y = ViewH - 100f, W = 140f, H = 47f }; } }
        public static Box CardBox { get { return new Box { X = 348f, Y = ViewH - 133f, W = 744f, H = 111f }; } }
        public static Box TopBox { get { return new Box { X = 0f, Y = 0f, W = ViewW, H = 128f }; } }
        public static Box CampaignBox { get { return new Box { X = 21f, Y = 113f, W = 274f, H = 77f }; } }
        public static Box ResourceBox(int index) { return new Box { X = 542f + index * 113f, Y = 21f, W = 110f, H = 49f }; }

        public static bool RecallLegal(string phase) { return phase == "out" || phase == "gather"; }

        public static bool Orderable(string type)
        {
            switch (type)
            {
                case "res":
                case "enemy":
                case "altar":
                case "shrine":
                case "gate":
                case "fort":
                case "camp":
                case "keep":
                    return true;
                default:
                    return false;
            }
        }

        public static string Verb(string type)
        {
            if (type == "res") return "Gather";
            if (type == "gate") return "Capture";
            if (type == "altar") return "Light";
            if (type == "shrine") return "Claim";
            if (type == "keep") return "Siege";
            if (type == "enemy" || type == "fort" || type == "camp") return "Attack";
            return "Zoom in";
        }

        public static string PhaseLabel(string phase)
        {
            if (phase == "out") return "Marching";
            if (phase == "gather") return "Gathering";
            if (phase == "fight") return "Battle";
            if (phase == "back") return "Returning";
            if (phase == "done") return "Delivered";
            return phase ?? "";
        }

        public static string ActionLabel(bool hasOrder, bool canBegin, string type)
        {
            if (hasOrder) return "Find march";
            if (canBegin) return Verb(type);
            return "Zoom in";
        }

        public static string CardTitle(bool hasOrder, string phase, string orderName, string selectedName)
        {
            if (hasOrder) return PhaseLabel(phase) + "  ·  " + (orderName ?? "");
            return selectedName ?? "";
        }

        public static bool VanishedEnemy(string type, bool done, float until, float time)
        {
            return (type == "enemy" || type == "camp") && (done || until > time);
        }

        public static bool DepletedResource(string type, float until, float time)
        {
            return type == "res" && until > time;
        }

        public static bool HeldSite(string type, bool done)
        {
            return done && (type == "gate" || type == "shrine" || type == "altar" || type == "keep" || type == "fort");
        }

        public static Kind Dispatch(float x, float y, bool hud, bool hasSelection, bool hasOrder, string phase, bool canBegin, out int resource)
        {
            resource = -1;
            if (!hud) return Kind.World;
            if (ZoomInBox.Hit(x, y)) return Kind.ZoomIn;
            if (ZoomOutBox.Hit(x, y)) return Kind.ZoomOut;
            if (RealmBox.Hit(x, y)) return Kind.Realm;
            if (HomeBox.Hit(x, y)) return Kind.Home;
            for (int i = 0; i < 4; i++)
            {
                if (ResourceBox(i).Hit(x, y)) { resource = i; return Kind.Resource; }
            }
            bool card = hasSelection || hasOrder;
            if (card && hasOrder && RecallLegal(phase) && RecallBox.Hit(x, y)) return Kind.Recall;
            if (card && ActionBox.Hit(x, y))
            {
                if (hasOrder) return Kind.FindMarch;
                if (canBegin) return Kind.Begin;
                return Kind.ZoomTarget;
            }
            if (hasSelection && DismissBox.Hit(x, y)) return Kind.Dismiss;
            if (MinimapBox.Hit(x, y)) return Kind.Minimap;
            if ((hasSelection || hasOrder) && CardBox.Hit(x, y)) return Kind.Hud;
            if (TopBox.Hit(x, y) || CampaignBox.Hit(x, y)) return Kind.Hud;
            return Kind.World;
        }

        public static void Logical(float screenX, float screenY, float screenW, float screenH, out float x, out float y)
        {
            x = screenX * ViewW / screenW;
            y = (screenH - screenY) * ViewH / screenH;
        }

        public static bool ApplyOnce(ref bool paid, int amount, int loot, int[] stock)
        {
            if (paid) return false;
            paid = true;
            if (amount > 0 && stock != null && loot >= 0 && loot < stock.Length) stock[loot] += amount;
            return true;
        }
    }
}
