decimal price;
int qty;
decimal taxRate;
decimal subtotal = 0;
decimal discount = 0;
int itemCount;
Console.Write("Enter number of items: ");
try {
	itemCount = int.Parse(Console.ReadLine());
}
catch {
	Console.WriteLine("Invalid number of items.");
	return;
}
if (itemCount < 1){
	Console.WriteLine("Must have at least one item.");
	return;
}
for (int i = 0; i < itemCount; i++){
	Console.Write("Enter the price: ");
	string priceInput = Console.ReadLine();
	try {
		price = decimal.Parse(priceInput);
	}
	catch {
		Console.WriteLine("Invalid price.");
		return;
	}
	if (price < 0){
		Console.WriteLine("Price cant be negative.");
		return;
	}
	string[] priceParts = priceInput.Split('.');
	bool validPrice = priceParts.Length == 2 && priceParts[0].Length > 0 && priceParts[1].Length == 2;
	for (int j = 0; j < priceInput.Length; j++){
		if (!char.IsDigit(priceInput[j]) && priceInput[j] != '.'){
			validPrice = false;
		}
	}
	if (!validPrice){
		Console.WriteLine("Invalid price. gotta have two decimal places.");
		return;
	}
	Console.Write("Enter quantity: ");
	try {
		qty = int.Parse(Console.ReadLine());
	}
	catch {
		Console.WriteLine("Invalid quantity.");
		return;
	}
	if (qty < 1){
		Console.WriteLine("Invalid quantity.");
		return;
	}
	subtotal += price * qty;
	Console.WriteLine($"Item {i + 1}: {qty} x ${price:F2} = ${price * qty:F2}");
}
Console.Write("Enter tax rate percent: ");
string taxInput = Console.ReadLine();
string[] taxParts = taxInput.Split('.');
bool validTax = taxParts.Length <= 2 && taxParts[0].Length > 0;
if (taxParts.Length == 2 && (taxParts[1].Length < 1 || taxParts[1].Length > 2)){
	validTax = false;
}
for (int i = 0; i < taxInput.Length; i++){
	if (!char.IsDigit(taxInput[i]) && taxInput[i] != '.'){
		validTax = false;
	}
}
if (!validTax){
	Console.WriteLine("Invalid tax rate.");
	return;
}
try {
	taxRate = decimal.Parse(taxInput);
}
catch {
	Console.WriteLine("Invalid tax rate.");
	return;
}
if (taxRate < 0){
	Console.WriteLine("Tax rate cant be negative.");
	return;
}
if (subtotal >= 500){
	discount = subtotal * 0.10m;
}
else if (subtotal >= 100){
	discount = subtotal * 0.05m;
}
discount = decimal.Round(discount, 2, MidpointRounding.AwayFromZero);
decimal taxableAmount = subtotal - discount;
decimal tax = taxableAmount * (taxRate / 100);
tax = decimal.Round(tax, 2, MidpointRounding.AwayFromZero);
decimal total = taxableAmount + tax;
Console.WriteLine($"Subtotal: ${subtotal:F2} \nDiscount: ${discount:F2} \nTax: ${tax:F2} \nTotal: ${total:F2}");
