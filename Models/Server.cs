
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using System.Threading.Tasks;
using WPF_MVVM.Entity;
using WPF_MVVM.ViewModels;
using System.Threading;
using Timer = System.Timers.Timer;

namespace WPF_MVVM.Models
{
    public  class Server
    {
        public Server()
        {
            Timer timer = new Timer();
            timer.Interval = 1000;
            timer.Elapsed += Timer_Elapsed;
            timer.Start();
        }
        //================================== Fields =============================================

        Random _random = new Random();

        //================================== Methods =============================================
         
         public void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            Trade trade = new Trade();

            trade.Volume = _random.Next(-10, 10);
            trade.Price = _random.Next(50000, 60000);
            trade.DateTime = DateTime.Now ;
           

            EventTradeDelegate?.Invoke(trade);
        }

        //================================== Event =============================================

        public delegate void tradeDelegate(Trade trade);
        public event tradeDelegate EventTradeDelegate;
    }
}
