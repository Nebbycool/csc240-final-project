# Requirements coverage

List every client need and rule from my scenario, and which experiment tests it.
Every row needs at least one experiment. Plan at least two experiments.


Requirement | Experiment | Test case
Read prices 1 Enter 18.50
Read tax rate 1 Enter 8.25
Read quantities 1 Enter 3
Check price format 1 Enter 18.5, 18.505, abc
Check negative price 1 Enter -1.00
Check tax format 1 Enter abc
Check negative tax rate 1 Enter -8.25
Check quantity 1 Enter 0
Calculate subtotal 1 3 items with different prices
Apply 5% discount 1 Subtotal of 100.00
Apply 10% discount 1 Subtotal of 500.00
Round discount 1 Subtotal of 100.10
Calculate tax after discount 1 100.00 at 8.25%
Round tax 1 2.00 at 8.25%
Split total among payers 2 14000 cents / 4 payers
Divide shares down to cents 2 201 cents / 2 payers
Distribute leftover cents 2 201 cents / 2 payers
Ensure shares equal total 2 Add all shares together
Split between one payer 2 1000 cents / 1 payer

## Experiments
| # | Question it answers | Folder |
|---|---|---|
| 1 | Can C# calculate an invoice with accurate prices, quantities, discounts, and tax and also not accept invalid input? | Invoice folder |
| 2 | Can C# split a total between multiple payers without losing any cents? | Bill Split folder |