# Demo outline

Order: scenario → choice → experiments → evidence → recommendation.

1. **Scenario** (what the client needs): As an accountant, I want prices and the tax rate read from text and every amount computed exactly, with no rounding drift.
As a client, I want an itemized invoice showing subtotal, discount, tax, and total in dollars and cents.
As a client, I want the total split among payers so the shares add up to exactly the total.
As an accountant, I want bad input rejected rather than producing a wrong total.
2. **My language choice** (and why not the other two): C#, easiest, most familiar, automatic garbage collection
3. **Experiments** (what I built, what each was meant to answer): 1. invoice was to keep money in its format and do the tax and dicount and all that.
2. bill split was made to split up money without losing any.
4. **Evidence** (results, one useful language feature, one difficulty): Useful feature was the decimal type, one difficulty was getting input from the user with all the garbage parsing and try catches just so the user doesnt enter the wrong input.
5. **Recommendation** (and what I did not test): C# is what I reccomend. Didnt test ALL the wrong inputs you can throw at it.

## Questions I expect, and my answers
- Maybe what the decimal data type is and how its different. answer is that it gives you the exact answer. types like double and float give you crazy numbers like 0.3 would be 0.300000002 or something. decimal gives you 0.3 exactly

## Questions to compare with students who chose the same scenario
- What variable types they used. if they did input validation.
