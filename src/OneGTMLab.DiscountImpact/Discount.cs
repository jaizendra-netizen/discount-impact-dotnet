namespace OneGTMLab.DiscountImpact;

public record Impact(double ListPrice, double DiscountPct, double MarginPct, double DealsPerPeriod,
    double NetPrice, double ProfitPerDealAtList, double ProfitPerDealDiscounted,
    double? BreakEvenDeals, double? ExtraDealsPct, double RevenueAtList, double RevenueDiscountedSameDeals)
{
    /// <summary>True when the discount takes the whole gross margin: no number of extra deals recovers it.</summary>
    public bool Unrecoverable => BreakEvenDeals is null;
}

public static class Discount
{
    /// <summary>
    /// Cost per deal stays fixed at list price x (1 - margin). Profit per deal = price x (margin - discount).
    /// Break-even deals = deals x margin / (margin - discount); extra deals % = discount / (margin - discount).
    /// </summary>
    public static Impact Compute(double listPrice, double discountPct, double marginPct, double deals)
    {
        if (listPrice <= 0) throw new ArgumentException("list price must be above 0");
        if (discountPct < 0 || discountPct >= 100) throw new ArgumentException("discount must be from 0 up to 100 (percent)");
        if (marginPct <= 0 || marginPct > 100) throw new ArgumentException("margin must be above 0 and at most 100 (percent)");
        if (deals < 0) throw new ArgumentException("deals cannot be negative");
        var d = discountPct / 100; var m = marginPct / 100;
        var net = listPrice * (1 - d);
        var gpList = listPrice * m;
        var gpDisc = listPrice * (m - d);
        double? be = m > d ? deals * m / (m - d) : null;
        double? extra = m > d ? d / (m - d) * 100 : null;
        return new Impact(listPrice, discountPct, marginPct, deals, net, gpList, gpDisc, be, extra, listPrice * deals, net * deals);
    }

    public static string Format(Impact i)
    {
        var s = new System.Text.StringBuilder();
        s.AppendLine($"net price per deal      {i.NetPrice:0.00} (list {i.ListPrice:0.00}, discount {i.DiscountPct:0.#}%)");
        s.AppendLine($"gross profit per deal   {i.ProfitPerDealDiscounted:0.00} (was {i.ProfitPerDealAtList:0.00} at list)");
        s.AppendLine($"revenue, same deals     {i.RevenueDiscountedSameDeals:0.00} (was {i.RevenueAtList:0.00})");
        if (i.BreakEvenDeals is double b) s.Append($"break-even deals        {b:0.0} instead of {i.DealsPerPeriod:0.#} (+{i.ExtraDealsPct:0.0}% more deals)");
        else s.Append("break-even deals        none: the discount is as big as the gross margin");
        return s.ToString();
    }
}
