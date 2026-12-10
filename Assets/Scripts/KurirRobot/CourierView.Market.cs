using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    public sealed partial class CourierView
    {
        private static readonly Color32 FruitTile = new Color32(244, 173, 132, 255);
        private static readonly Color32 BreadTile = new Color32(251, 208, 120, 255);
        private static readonly Color32 DeliveredTile = new Color32(198, 234, 185, 255);
        private readonly RectTransform[] marketParcels = new RectTransform[MarketLevel.DeliveryCount];
        private readonly Image[] marketPickupFrames = new Image[MarketLevel.DeliveryCount];
        private readonly Image[] marketKioskFrames = new Image[MarketLevel.DeliveryCount];
        private readonly Image[] deliveryFills = new Image[MarketLevel.DeliveryCount];
        private readonly TMP_Text[] deliveryLabels = new TMP_Text[MarketLevel.DeliveryCount];
        private readonly CourierGlyph[] deliveryChecks = new CourierGlyph[MarketLevel.DeliveryCount];

        private static CourierGlyph.Shape StallIcon(MarketStall stall) =>
            stall == MarketStall.Fruit ? CourierGlyph.Shape.Apple : CourierGlyph.Shape.Bread;

        private void BuildMarketTiles(MarketLevel level)
        {
            for (var index = 0; index < MarketLevel.DeliveryCount; index++)
            {
                var delivery = level.GetDelivery(index);
                var icon = StallIcon(delivery.Stall);
                var kiosk = Panel(layout, $"Kios_{index + 1}", CenterOn(delivery.Destination, 131),
                    delivery.Stall == MarketStall.Fruit ? FruitTile : BreadTile, 4);
                Picture(kiosk, "Atap", new Rect(13, 13, 105, 16), tint: Ink);
                for (var stripe = 0; stripe < 3; stripe++)
                    Picture(kiosk, "GarisTenda", new Rect(21 + stripe * 34, 16, 18, 10), tint: Cream);
                Glyph(kiosk, "Simbol", 65.5f, 62, 55, icon);
                Label(kiosk, "NamaKios", new Rect(7, 98, 117, 26), delivery.Name, 17, true);
                marketKioskFrames[index] = Frame(layout, $"KiosAktif_{index + 1}",
                    CenterOn(delivery.Destination, 141), Focus);

                var parcel = Picture(layout, $"PaketPasar_{index + 1}", CenterOn(delivery.Parcel, 108), package);
                marketParcels[index] = parcel.rectTransform;
                Panel(parcel.rectTransform, "LabelPaket", new Rect(27, 41, 54, 54), Cream, 3);
                Glyph(parcel.rectTransform, "Simbol", 54, 68, 39, icon);
                marketPickupFrames[index] = Frame(layout, $"PaketAktif_{index + 1}",
                    CenterOn(delivery.Parcel, 132), Focus);
            }
        }

        private void BuildMarketCrate(Vector2Int square)
        {
            var crate = Panel(layout, $"Peti_{square.x}_{square.y}", CenterOn(square, 130),
                new Color32(179, 114, 65, 255), 5);
            for (var slat = 0; slat < 3; slat++)
                Picture(crate, "Papan", new Rect(14, 17 + slat * 34, 102, 27), tint: new Color32(228, 169, 98, 255));
            Picture(crate, "PenguatKiri", new Rect(19, 11, 11, 108), tint: Ink);
            Picture(crate, "PenguatKanan", new Rect(100, 11, 11, 108), tint: Ink);
        }

        private void BuildMarketList(MarketLevel level)
        {
            var panel = Panel(layout, "DaftarKiriman", new Rect(CommandsLeft, 126, 580, 161), Cream, 4);
            Label(panel, "JudulDaftar", new Rect(16, 9, 548, 42), "Daftar Kiriman", 31, true);
            for (var index = 0; index < MarketLevel.DeliveryCount; index++)
            {
                var delivery = level.GetDelivery(index);
                var row = Panel(panel, $"Kiriman_{index + 1}", new Rect(14 + index * 281, 57, 270, 90), Paper, 3);
                deliveryFills[index] = row.Find("Fill").GetComponent<Image>();
                Label(row, "Urutan", new Rect(8, 13, 38, 64), (index + 1).ToString(), 27, true);
                Glyph(row, "Simbol", 68, 44, 43, StallIcon(delivery.Stall));
                Label(row, "Tujuan", new Rect(99, 12, 139, 36), delivery.Name, 24, true, TextAlignmentOptions.MidlineLeft);
                deliveryLabels[index] = Label(row, "StatusKiriman", new Rect(99, 49, 139, 29), "", 20, false,
                    TextAlignmentOptions.MidlineLeft);
                deliveryChecks[index] = Glyph(row, "Centang", 245, 28, 25, CourierGlyph.Shape.Check);
            }
        }

        internal void SetMarketDeliveries(int completed, bool carrying)
        {
            for (var index = 0; index < MarketLevel.DeliveryCount; index++)
            {
                var done = index < completed;
                var active = index == completed;
                marketParcels[index].gameObject.SetActive(!done && !(active && carrying));
                marketPickupFrames[index].enabled = active && !carrying;
                marketKioskFrames[index].enabled = active && carrying;
                deliveryFills[index].color = done ? DeliveredTile : active ? Honey : Paper;
                deliveryLabels[index].text = done ? "Terkirim" : active ? (carrying ? "Antar paket" : "Ambil paket") : "Menunggu";
                deliveryChecks[index].enabled = done;
            }
            mission.text = $"{completed} / {MarketLevel.DeliveryCount} paket terkirim";
        }
    }
}
