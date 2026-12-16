int availableStock = 9;
const int minimumForPickup = 5;
Order[] webOrders = [new("WEB-1042", 3), new("WEB-1043", 4)];

foreach (Order order in webOrders)
{
    int stockIfShipped = availableStock - order.Quantity;
    bool canShip = stockIfShipped >= minimumForPickup;
    string status = canShip ? "Can ship" : "Can't ship";
    Console.WriteLine($"{order.Id}: {status} | {stockIfShipped} left if shipped");

    if (canShip)
    {
        availableStock = stockIfShipped;
    }
}

record Order(string Id, int Quantity);
