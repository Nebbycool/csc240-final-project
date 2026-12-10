int totalCents;
int payers;

Console.Write("Enter amount in cents: ");
totalCents = int.Parse(Console.ReadLine());
Console.Write("Enter number of people paying: ");
payers = int.Parse(Console.ReadLine());
if (payers < 1){
    Console.WriteLine("Gotta have at least one person paying");
}
else if (totalCents < 0){
    Console.WriteLine("Cant be negative.");
}
else{
    int baseShare = totalCents / payers;
    int leftover = totalCents % payers;
    for (int i = 0; i < payers; i++){
        int share = baseShare;
        if (i < leftover){
            share++;
        }
        Console.WriteLine($"Payer {i + 1}: ${share / 100}.{share % 100:D2}");
    }
}
