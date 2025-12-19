using System.Diagnostics;

namespace Background_Stock_Checker___Logger.Services
{
    public class StockBackgroundWorker : BackgroundService
    {
        private readonly StockService _stock;

        public StockBackgroundWorker(StockService stock)
        {
            _stock = stock;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            Trace.WriteLine("Background start working");


            while (!stoppingToken.IsCancellationRequested)
            {
                _stock.CheckStock();
                Trace.WriteLine("Stock checking by background worker");

                await Task.Delay(5000); 
            }
        }
    }
}
