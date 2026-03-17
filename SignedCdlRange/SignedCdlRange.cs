using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class SignedCandleRangeHistogram : Indicator
    {
        [Output("Positive Range", PlotType = PlotType.Histogram, LineColor = "Lime")]
        public IndicatorDataSeries PositiveRange { get; set; }

        [Output("Negative Range", PlotType = PlotType.Histogram, LineColor = "Red")]
        public IndicatorDataSeries NegativeRange { get; set; }

        [Parameter("Threshold(in pips)", DefaultValue = 0.8)]
        public double Threshold { get; set; }

        public override void Calculate(int index)
        {
            double high = Bars.HighPrices[index];
            double low = Bars.LowPrices[index];
            double open = Bars.OpenPrices[index];
            double close = Bars.ClosePrices[index];

            double range = high - low;
            if(range/Symbol.PipSize>Threshold)
            {
            if (close >= open)
            {
                PositiveRange[index] = range;
                NegativeRange[index] = 0;
            }
            else
            {
                PositiveRange[index] = 0;
                NegativeRange[index] = -range;
            }}
        }
    }
}
