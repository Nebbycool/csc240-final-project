# Evaluation

## Results
Summary table per experiment is in each experiment's README. Here: Both C# experiments worked for the tests I ran. The invoice thing correctly calculated the subtotal, discount, tax, and total. The bill splitter divided money right between payers, including leftover cents.

## Requirements: tested, passed, failed, or not tested

| Requirement | Experiment | Result |
|---|---|---|
| Calculate subtotal, discount, and tax | Invoice | Passed |
| Reject invalid price input | Invoice | Passed |
| Reject decimal quantity | Invoice | Passed |
| Split money evenly | Bill Split | Passed |
| Distribute leftover cents | Bill Split | Passed |
| Reject zero payers | Bill Split | Passed |
| Test all discount boundaries and input formats | Invoice | Not fully tested |

## Which part of the scenario put the most pressure on the language?
How did each of my three candidates handle it? Mark what I tested and what I only read in the docs.
making sure that every cent was the hard part. if one cent was lost, it would be a problem. c# definately would handle it the best tho because of decimal. C and x86 could have handled it too, it would have been more work beause its lower level

## What I learned
- About the language: its kinda annoying. I definately prefer java with scanners.
- What changed in my learning map: I understand better how C# handles decimals, and what actually happens with variables like double, and input validation.
- Assumptions that turned out wrong: input validation was gonna be easy. Im definately used to scan.hasNextInt() in an if statement and that it.

## Recommendation
Does the evidence support or reject my original choice? Every claim should trace to a result or a source.
Yeah, definately worked even if it was a little annoying. im sure all the languages could have done it, but probably not as easy and more complex to write.

## Tested vs. not tested
- What the experiments showed: C# can calculate invoices and split money without losing leftover cents in the tested examples.
- What they did not show: Basically showed everything for the project. but I guess i didnt try every invalid input that could happen

## If I used AI
(Only if I used AI. Otherwise write "I did not use AI.")
How much of what I noticed comes from the language, and how much from how well my tool handled it?
Used ai to explain unclear stuff about the syntax and language, also helped me set up the github a little. handled it well and explained it well. 
