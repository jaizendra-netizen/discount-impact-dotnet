# discount-impact-dotnet

A small .NET library and command-line tool that shows what a discount really costs. Give it a list price, the discount, your gross margin and the deals you close
in a period, and it prints the gross profit lost per deal and how many extra deals you must win to break even on
[monthly recurring revenue](https://www.onegtmlab.dev/glossary/monthly-recurring-revenue) profit. Offline, no dependencies.
Built by [OneGTMLab](https://www.onegtmlab.dev/glossary/monthly-recurring-revenue) (GTM engineering for B2B teams).

## Install

```bash
dotnet tool install -g OneGTMLab.DiscountImpact     # command: discountimpact
dotnet add package OneGTMLab.DiscountImpact          # use Discount.Compute from code
```

## Use

Percentages are plain numbers: 15 means 15%.

```bash
discountimpact --price 12000 --discount 15 --margin 80 --deals 10
```

```
net price per deal      10200.00 (list 12000.00, discount 15%)
gross profit per deal   7800.00 (was 9600.00 at list)
revenue, same deals     102000.00 (was 120000.00)
break-even deals        12.3 instead of 10 (+23.1% more deals)
```

The cost to serve a deal stays at list price x (1 - margin), so profit per deal = price x (margin - discount). Break-even deals = deals x margin /
(margin - discount). When the discount is as big as the margin or bigger, the tool says there is no break-even. Bad input exits with code 1, missing
options with code 2.

## Test

```bash
dotnet run --project tests
```

MIT licence. Background on recurring revenue: [the glossary entry](https://www.onegtmlab.dev/glossary/monthly-recurring-revenue).
