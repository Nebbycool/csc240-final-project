# Language comparison (in my own words)

Compare all three languages against the same needs from my scenario.

## The needs that matter most
Which client needs or rules of my scenario will test a language the hardest, and why?

Keeping track of every cent bc easy to lose some money, Calculating tax and discounts well bc its the point of the program, Splitting the total without losing any cents bc its important to not lose money, Handling invalid user input bc the user has to not mess up the program.

## Comparison
For each cell: what I believe, where I verified it (doc link or a program I ran), and how sure I am.

| Need | C# | C | x86 Assembly |
|---|---|---|---|
| Accurate money | decimal handles decimal and money values well. Tested in my program. High confidence. | Can use integer cents. Verified through research. High confidence. | Can use integer cents, but requires lots of more manual work. Verified through research. Medium confidence. |
| Splitting money | Integer division and remainder work well. Tested in my program. High confidence. | Supports integer division and remainder. Verified through research. High confidence. | Possible with division instructions, but more complicated. Verified through research. low/medium confidence. |
| Input validation | Parsing and try catch stuff, but can be annoying. Tested in my program. High confidence. | Requires more manual checking. Verified through research. Medium confidence. | Requires much more manual work. Verified through research. Medium confidence. |



## My choice
**Chosen language:** C#
**One advantage:** Decimal data type
**One limitation:** terrible input validation garbage
**Why this one over the other two:** auto garbage collection, most familiar, decimal 
**The strongest argument for the one I did not choose:** C had similar syntax, not as easy tho.
