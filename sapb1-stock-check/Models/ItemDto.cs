using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sapb1_stock_check.Models
{
    public class ItemDto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public List<StockDto> Stock { get; set; }
    }

    public class StockDto
    {
        public string Almacen { get; set; }
        public decimal Disponible { get; set; }
    }
}

