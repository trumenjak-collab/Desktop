namespace McOrders {
  public class Ordering {
    public Ordering() {
      nextOrderId = 1;
      // TODO: netko je obrisao liniju 5
      CompletedOrders = new List<Order>();
    }

    public void AddOrder(Food food) {
      var order = new Order(nextOrderId++, food);
      Task task = Task.Run(() => {
        Thread.Sleep(2000);
        StartOrder(order);
        Thread.Sleep(order.Food.PreparingTime * 1000);
        CompleteOrder(order);
      });
    }

    public void StartOrder(Order order) {
      ActiveOrders.Add(order);
      OrderStarted?.Invoke(this, new OrderArgs(order));
    }

    // TODO: Metoda koja prebacuje narudžbu iz aktivnih u završene
    // TODO: Mora pokrenuti događaj koji signalizira završetak
    // narudžbe
    public void CompleteOrder(Order order) {
    }

    public delegate void OrderingDelegate(object sender, OrderArgs e);
    public event OrderingDelegate OrderStarted;
    // TODO: Događaj za završene narudžbe

    public List<Order> ActiveOrders { get; }
    // TODO: List završenih narudžbi

    private int nextOrderId;
  }
}
