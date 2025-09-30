using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sapb1_stock_check.Models
{
    public class Item
    {
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public List<ItemWarehouseInfoCollection> ItemWarehouseInfoCollection { get; set; }
    }
    public class ItemWarehouseInfoCollection
    {
        public string WarehouseCode { get; set; }
        public decimal InStock { get; set; }
    }
}
