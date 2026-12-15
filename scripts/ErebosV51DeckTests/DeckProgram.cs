using System;

namespace ErebosV51DeckTests
{
    static class DeckProgram
    {
        static int failures;

        static void Main()
        {
            float offset = ThronesOfMyth.ErebosDeck.ChildOffset(164f);
            float parked = ThronesOfMyth.ErebosDeck.ParentY(ThronesOfMyth.ErebosDeck.WalkRow, 164f, offset, 1.45f);
            Check(Math.Abs(parked) < 0.001f, "the paving row must sit on the pivot");
            float far = ThronesOfMyth.ErebosDeck.ParentY(ThronesOfMyth.ErebosDeck.FarRow, 164f, offset, 1.45f);
            float near = ThronesOfMyth.ErebosDeck.ParentY(ThronesOfMyth.ErebosDeck.NearRow, 164f, offset, 1.45f);
            Check(far > 0f && near < 0f, "the far parapet and the near lip must sit on opposite sides of the route");
            Check(Math.Abs(offset - (-35f)) > 5f, "the old local offset is not the paving row");
            int lip = ThronesOfMyth.ErebosDeck.FrontStart(3, 81);
            Check(lip > ThronesOfMyth.ErebosDeck.WalkRow, "the near lip starts below the paving row");
            Check(lip == 68, "the arch lip follows the bottom of the opaque run");
            if (failures > 0)
            {
                Console.Error.WriteLine("erebos v5.1 deck tests failed: " + failures);
                Environment.Exit(1);
            }
            Console.WriteLine("erebos v5.1 deck tests passed");
        }

        static void Check(bool ok, string message)
        {
            if (ok) return;
            failures++;
            Console.Error.WriteLine("FAIL " + message);
        }
    }
}
