using OneGTMLab.DiscountImpact;
var fail = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fail++; }
bool Near(double a, double b) => Math.Abs(a - b) < 1e-6;
var i = Discount.Compute(12000, 15, 80, 10);
Check("net price", Near(i.NetPrice, 10200));
Check("profit at list", Near(i.ProfitPerDealAtList, 9600));
Check("profit discounted", Near(i.ProfitPerDealDiscounted, 7800));
Check("break-even deals 12.3", Near(i.BreakEvenDeals!.Value, 10 * 0.8 / 0.65));
Check("extra deals % 23.1", Near(i.ExtraDealsPct!.Value, 15.0 / 65 * 100));
Check("break-even gives equal profit", Near(i.BreakEvenDeals!.Value * i.ProfitPerDealDiscounted, i.DealsPerPeriod * i.ProfitPerDealAtList));
Check("zero discount changes nothing", Near(Discount.Compute(100, 0, 50, 4).BreakEvenDeals!.Value, 4));
Check("discount equal to margin cannot be recovered", Discount.Compute(100, 40, 40, 5).Unrecoverable);
Check("discount above margin cannot be recovered", Discount.Compute(100, 60, 40, 5).Unrecoverable);
Check("bad price", Throws(() => Discount.Compute(0, 10, 50, 1)));
Check("bad discount", Throws(() => Discount.Compute(100, 100, 50, 1)));
Check("bad margin", Throws(() => Discount.Compute(100, 10, 0, 1)));
Console.WriteLine(Discount.Format(i));
static bool Throws(Action a) { try { a(); return false; } catch (ArgumentException) { return true; } }
return fail;
