using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    public sealed partial class CourierView
    {
        private static readonly Color32 GardenGreen = new Color32(198, 229, 170, 255);
        private static readonly Color32 GardenWood = new Color32(223, 160, 99, 255);
        private static readonly Color32 RoughStone = new Color32(236, 204, 174, 255);
        private RectTransform gardenTray;
        private Image gardenImpact;
        private TMP_Text gardenTip;
        private CourierGlyph gardenCargo;

        private void BuildGardenTiles(GardenLevel level)
        {
            foreach (var square in level.RoughTiles)
            {
                var tile = Panel(layout, $"PetakBergelombang_{square.x}_{square.y}", CenterOn(square, 132), RoughStone, 4);
                Glyph(tile, "BatuTerangkat", 66, 55, 89, CourierGlyph.Shape.RaisedStones);
                Label(tile, "LabelPetak", new Rect(11, 96, 110, 28), "Bergelombang", 14, true);
            }

            gardenTray = Panel(layout, "BakiBenih", CenterOn(level.Parcel, 119), Honey, 4);
            Glyph(gardenTray, "IlustrasiBaki", 59.5f, 50, 83, CourierGlyph.Shape.SeedTray);
            Label(gardenTray, "LabelBaki", new Rect(7, 87, 105, 26), "Baki benih", 18, true);

            var table = Panel(layout, "MejaSemai", CenterOn(level.Goal, 132), GardenGreen, 4);
            Glyph(table, "IlustrasiMeja", 60, 61, 84, CourierGlyph.Shape.GardenBench);
            Picture(table, "Bendera", new Rect(88, 10, 32, 34), flag);
            Label(table, "LabelMeja", new Rect(6, 98, 120, 27), "Meja semai", 18, true);

            gardenImpact = Frame(layout, "SorotBatu", CenterOn(Vector2.zero, Cell - 4), Error);
            gardenImpact.enabled = false;
        }

        private void BuildGardenFence(Vector2Int square)
        {
            var fence = Panel(layout, $"Pagar_{square.x}_{square.y}", CenterOn(square, 128), GardenGreen, 4);
            Picture(fence, "PalangAtas", new Rect(10, 36, 108, 17), tint: Ink);
            Picture(fence, "PalangBawah", new Rect(10, 77, 108, 17), tint: Ink);
            for (var index = 0; index < 3; index++)
                Panel(fence, "Tiang", new Rect(19 + index * 34, 18, 22, 94), GardenWood, 3);
        }

        private void BuildGardenBrief()
        {
            var panel = Panel(layout, "PanduanBaki", new Rect(CommandsLeft, 126, 580, 161), Cream, 4);
            Glyph(panel, "SimbolBatu", 68, 80, 92, CourierGlyph.Shape.RaisedStones);
            Label(panel, "JudulPanduan", new Rect(129, 22, 424, 53), "Baki Benih Rapuh", 32, true,
                TextAlignmentOptions.MidlineLeft);
            gardenTip = Label(panel, "AturanBaki", new Rect(129, 78, 417, 64), "", 24, false,
                TextAlignmentOptions.MidlineLeft);
            gardenTip.textWrappingMode = TextWrappingModes.Normal;
        }

        internal void SetGardenTargets(bool carrying, bool complete)
        {
            gardenTray.gameObject.SetActive(!carrying);
            if (complete)
            {
                mission.text = "Baki benih tiba";
                gardenTip.text = "Baki sampai dengan selamat di meja semai.";
                return;
            }

            mission.text = carrying ? "Lewati jalur rata" : "Ambil baki benih";
            gardenTip.text = carrying
                ? "Baki sedang dibawa. Hindari petak bergelombang."
                : "Robot kosong boleh lewat petak bergelombang.";
        }
    }
}
