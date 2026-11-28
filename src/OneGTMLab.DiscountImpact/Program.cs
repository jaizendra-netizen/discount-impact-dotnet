using System.Globalization;
using OneGTMLab.DiscountImpact;
// discountimpact --price 12000 --discount 15 --margin 80 --deals 10
double price = 0, disc = 0, margin = 0, deals = 0; var seen = 0;
for (var i = 0; i < args.Length - 1; i++)
{
    double V() => double.Parse(args[i + 1], CultureInfo.InvariantCulture);
    try
    {
        if (args[i] == "--price") { price = V(); seen |= 1; }
        else if (args[i] == "--discount") { disc = V(); seen |= 2; }
        else if (args[i] == "--margin") { margin = V(); seen |= 4; }
        else if (args[i] == "--deals") { deals = V(); seen |= 8; }
    }
    catch (FormatException) { Console.Error.WriteLine("error: " + args[i] + " needs a number"); return 1; }
}
if (seen != 15)
{
    Console.Error.WriteLine("usage: discountimpact --price 12000 --discount 15 --margin 80 --deals 10\npercentages are plain numbers (15 means 15%). More: https://www.onegtmlab.dev/glossary/monthly-recurring-revenue");
    return 2;
}
try { Console.WriteLine(Discount.Format(Discount.Compute(price, disc, margin, deals))); return 0; }
catch (ArgumentException e) { Console.Error.WriteLine("error: " + e.Message); return 1; }
