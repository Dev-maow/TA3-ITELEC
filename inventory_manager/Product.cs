namespace inventory_manager
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int CurrentStock { get; set; }
        public int ReorderLevel { get; set; }
        public string Supplier { get; set; } = string.Empty;

        public bool IsLowStock => CurrentStock <= ReorderLevel;
    }
}