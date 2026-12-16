int availableStock = 9;
const int pickupBuffer = 5;
Order[] webOrders = [new("WEB-1042", 4), new("WEB-1043", 2)];

foreach (Order order in webOrders)
{
    int stockAfterOrder = availableStock - order.Quantity;
    bool canShip = stockAfterOrder >= pickupBuffer;
    availableStock = canShip ? stockAfterOrder : availableStock;

    string status = canShip ? "reserved" : "not reserved (pickup buffer)";
    Console.WriteLine($"{order.Id} ({order.Quantity} units): {status}; {availableStock} units left");
}

record Order(string Id, int Quantity);
