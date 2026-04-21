using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej6.Domain
{
    internal class Product
    {
        private long code;
        private string descripcion;
        private bool active;
        private double price;
        private float tax = 0.21F;
        private int stock;
        private char presentation; //I, S, K, E, P
        private DateTime date;
        private bool _internal;

        public Product(){}
        public Product(long code, string descripcion, double price, char presentation = 'I', bool active = true, bool @internal = false)
        {
            this.code = code;
            this.descripcion = descripcion;
            this.price = price;
            this.presentation = presentation;
            this.active = active;
            this._internal = @internal;
            this.date = DateTime.Now;
        }

        public long GetCode()
        {
            return code;
        }

        public string GetDescripcion()
        {
            return descripcion;
        }

        public bool GetActive()
        {
            return active;
        }

        public double GetPrice()
        {
            return price;
        }

        public float GetTax()
        {
            return tax;
        }

        public int GetStock()
        {
            return stock;
        }

        public char GetPresentation()
        {
            return presentation;
        }

        public DateTime GetDate()
        {
            return date;
        }

        public bool GetInternal()
        {
            return _internal;
        }

        public void SetInternal(bool @internal)
        {
            _internal = @internal;
        }

        public void Deactivate()
        {
            active = false;
        }

        public double GetFinalPrice(double priceProduct)
        {
            double total;
            total = priceProduct + priceProduct * tax;
            return total;
        }

        public string GetDetailedInfo()
        {
            string stockMessage;
            if (stock > 0 && active==true)
            {
                stockMessage = "Disponible";
            }else if (stock > 0 && active==false)
            {
                stockMessage = "No disponible";
            }
            else if (stock = 0 && active==true)
            {
                stockMessage = "Sin stock";
            }

            return {$"[{code}] {descripcion} [{presentation}]: ${price} - {stockMessage}"};
        }
    }
}
