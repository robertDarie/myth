using System;

namespace ErebosV5ActionTests
{
    static class Program
    {
        static int failures;

        static void Main()
        {
            BoxesDoNotOverlap();
            ButtonsAtBothResolutions();
            HiddenHudDoesNotClick();
            OutsideTheCardIsTheWorld();
            LabelsFollowTheOrder();
            DeliveryIsOnce();
            SitesStayDistinct();
            if (failures > 0)
            {
                Console.Error.WriteLine("erebos v5 action tests failed: " + failures);
                Environment.Exit(1);
            }
            Console.WriteLine("erebos v5 action tests passed");
        }

        static void BoxesDoNotOverlap()
        {
            var recall = ThronesOfMyth.ErebosActions.RecallBox;
            var action = ThronesOfMyth.ErebosActions.ActionBox;
            Check(recall.Right <= action.X, "recall overlaps the action button");
            float y = action.Y + 20f;
            int resource;
            var kind = ThronesOfMyth.ErebosActions.Dispatch(862f, y, true, true, true, "out", false, out resource);
            Check(kind == ThronesOfMyth.ErebosActions.Kind.FindMarch, "x=862 during a march must be the visible action, not Recall");
            kind = ThronesOfMyth.ErebosActions.Dispatch(862f, y, true, true, false, "", true, out resource);
            Check(kind == ThronesOfMyth.ErebosActions.Kind.Begin, "x=862 with no order begins from the action button");
        }

        static void ButtonsAtBothResolutions()
        {
            var boxes = new[]
            {
                ThronesOfMyth.ErebosActions.ZoomInBox,
                ThronesOfMyth.ErebosActions.ZoomOutBox,
                ThronesOfMyth.ErebosActions.RecallBox,
                ThronesOfMyth.ErebosActions.ActionBox,
                ThronesOfMyth.ErebosActions.DismissBox,
                ThronesOfMyth.ErebosActions.MinimapBox
            };
            foreach (var size in new[] { new[] { 1440f, 888f }, new[] { 1920f, 1080f } })
            {
                foreach (var box in boxes)
                {
                    foreach (var u in new[] { 0.02f, 0.5f, 0.98f })
                    {
                        float logicalX = box.X + box.W * u;
                        float logicalY = box.Y + box.H * 0.5f;
                        float screenX = logicalX / ThronesOfMyth.ErebosActions.ViewW * size[0];
                        float screenY = size[1] - logicalY / ThronesOfMyth.ErebosActions.ViewH * size[1];
                        float x, y;
                        ThronesOfMyth.ErebosActions.Logical(screenX, screenY, size[0], size[1], out x, out y);
                        Check(Math.Abs(x - logicalX) < 0.02f && Math.Abs(y - logicalY) < 0.02f, "pointer mapping drifted at " + size[0] + "x" + size[1]);
                        Check(box.Hit(x, y), "mapped point missed its button");
                    }
                }
            }
        }

        static void HiddenHudDoesNotClick()
        {
            var action = ThronesOfMyth.ErebosActions.ActionBox;
            int resource;
            var kind = ThronesOfMyth.ErebosActions.Dispatch(action.Center, action.Y + 10f, false, true, false, "", true, out resource);
            Check(kind == ThronesOfMyth.ErebosActions.Kind.World, "a hidden HUD must not start an order");
        }

        static void OutsideTheCardIsTheWorld()
        {
            int resource;
            var kind = ThronesOfMyth.ErebosActions.Dispatch(400f, 400f, true, true, true, "out", false, out resource);
            Check(kind == ThronesOfMyth.ErebosActions.Kind.World, "a click outside the card must reach the world");
            kind = ThronesOfMyth.ErebosActions.Dispatch(500f, 800f, true, true, true, "out", false, out resource);
            Check(kind == ThronesOfMyth.ErebosActions.Kind.Hud, "a click inside the card must not fall through");
        }

        static void LabelsFollowTheOrder()
        {
            Check(!ThronesOfMyth.ErebosActions.Orderable("home"), "home is not an order");
            Check(!ThronesOfMyth.ErebosActions.Orderable("ally"), "ally is not an order");
            Check(!ThronesOfMyth.ErebosActions.Orderable("bridge"), "bridge is not an order");
            Check(ThronesOfMyth.ErebosActions.ActionLabel(false, false, "home") == "Zoom in", "idle home says Zoom in");
            Check(ThronesOfMyth.ErebosActions.ActionLabel(false, true, "enemy") == "Attack", "an enemy offers Attack");
            Check(ThronesOfMyth.ErebosActions.ActionLabel(true, true, "bridge") == "Find march", "an active order offers Find march");
            Check(ThronesOfMyth.ErebosActions.CardTitle(true, "out", "Ash Patrol", "Dawn Bridge") == "Marching  ·  Ash Patrol", "the card names the order, not the glance");
            Check(ThronesOfMyth.ErebosActions.PhaseLabel("fight") == "Battle", "fight reads Battle");
            Check(ThronesOfMyth.ErebosActions.PhaseLabel("back") == "Returning", "return reads Returning");
            Check(ThronesOfMyth.ErebosActions.PhaseLabel("done") == "Delivered", "arrival reads Delivered");
            var recall = ThronesOfMyth.ErebosActions.RecallBox;
            int resource;
            var duringFight = ThronesOfMyth.ErebosActions.Dispatch(recall.Center, recall.Y + 10f, true, true, true, "fight", false, out resource);
            Check(duringFight != ThronesOfMyth.ErebosActions.Kind.Recall, "recall is not legal in battle");
            var duringReturn = ThronesOfMyth.ErebosActions.Dispatch(recall.Center, recall.Y + 10f, true, true, true, "back", false, out resource);
            Check(duringReturn != ThronesOfMyth.ErebosActions.Kind.Recall, "recall is not legal while returning");
            var legal = ThronesOfMyth.ErebosActions.Dispatch(recall.Center, recall.Y + 10f, true, true, true, "gather", false, out resource);
            Check(legal == ThronesOfMyth.ErebosActions.Kind.Recall, "recall is legal while gathering");
        }

        static void DeliveryIsOnce()
        {
            var stock = new[] { 0, 0, 0, 10 };
            bool paid = false;
            Check(ThronesOfMyth.ErebosActions.ApplyOnce(ref paid, 36, 3, stock) && stock[3] == 46, "the first delivery adds the cargo");
            Check(!ThronesOfMyth.ErebosActions.ApplyOnce(ref paid, 36, 3, stock) && stock[3] == 46, "a repeated delivery does not pay again");
            bool empty = false;
            Check(ThronesOfMyth.ErebosActions.ApplyOnce(ref empty, 0, 3, stock) && stock[3] == 46, "a zero-cargo return is recorded once and adds nothing");
            Check(!ThronesOfMyth.ErebosActions.ApplyOnce(ref empty, 36, 3, stock) && stock[3] == 46, "a later amount cannot pay a return that already settled");
        }

        static void SitesStayDistinct()
        {
            Check(ThronesOfMyth.ErebosActions.VanishedEnemy("enemy", false, 40f, 18f), "a defeated patrol is gone");
            Check(!ThronesOfMyth.ErebosActions.VanishedEnemy("gate", true, 0f, 18f), "a held gate is not a vanished enemy");
            Check(ThronesOfMyth.ErebosActions.HeldSite("gate", true), "a captured gate stays a held site");
            Check(ThronesOfMyth.ErebosActions.DepletedResource("res", 40f, 18f), "a spent node is depleted");
            Check(!ThronesOfMyth.ErebosActions.DepletedResource("enemy", 40f, 18f), "an enemy is not a depleted resource");
            Check(!ThronesOfMyth.ErebosActions.VanishedEnemy("res", false, 40f, 18f), "a depleted resource stays selectable");
        }

        static void Check(bool ok, string message)
        {
            if (ok) return;
            failures++;
            Console.Error.WriteLine("FAIL " + message);
        }
    }
}
