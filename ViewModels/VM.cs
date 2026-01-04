using System;
using WPF_MVVM.Models;
using WPF_MVVM.Entity;

namespace WPF_MVVM.ViewModels
{
    public class VM : BaseVM
    {
        public VM()
        {
            _server = new Server();
            _server.EventTradeDelegate += Server_EventTradeDelegate;
        }

        private void serverEventTradeDelegate(Trade trade)
        {
            throw new NotImplementedException();
        }

        Server _server;
        //--------------------------------------------------------------------
        public decimal Volume
        {
            get => _volume;
            set
            {
                _volume = value;

                OnPropertyChanged(nameof(Volume));
            }
        }
        decimal _volume;
        //------------------------------------------------------------------------
        public decimal Price
        {
            get => _price;
            set
            {
                _price =value;
                OnPropertyChanged(nameof(Price));
            }
        }
        decimal _price;
        //--------------------------------------------------------------------------
        public DateTime DateTimeTrade
        {
            get => _dateTimeTrade;
            set 
            {
                _dateTimeTrade = value;
                OnPropertyChanged(nameof(DateTimeTrade));
            }
        }
        DateTime _dateTimeTrade;
        //-----------------------------------------------------------------------------
        public decimal Summ
        {
            get => _summ;
            set
            {
                _summ = value;
                OnPropertyChanged(nameof(Summ));
            }
        }
        decimal _summ;
        //-------------------------------------------------------------------------
        public Side Side
        {
            get => _side;
            set
            {
                _side = value;
                OnPropertyChanged(nameof(Side));
            }
        }
        public Side _side;
        //=========================== Methods ========================================

        public void Server_EventTradeDelegate(Trade trade)
        {
            Volume = trade.Volume;
            Price = trade.Price;
            DateTimeTrade = trade.DateTime;
            Side = trade.Side;

            Summ += Volume;
          
        }
    }
}
