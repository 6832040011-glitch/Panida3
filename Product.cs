using System;

namespace ProductApp
{
    public class Product
    {
        // รหัสสินค้าต้องเป็นตัวอ่านอย่างเดียวหลังจากสร้างเสร็จ (Read-only property)
        public string Id { get; private set; }

        public string Name { get; set; }

        private decimal _price;
        // ถ้าราคาสินค้าห้ามติดลบ ถ้าค่าที่รับมา < 0 ให้เซตเป็น 0
        public decimal Price
        {
            get { return _price; }
            set 
            { 
                if (value < 0)
                {
                    _price = 0;
                }
                else
                {
                    _price = value;
                }
            }
        }

        public int Stock { get; set; }

        // Constructor สำหรับรับค่าเริ่มต้นตอนสร้าง Object
        public Product(string id, string name, decimal price, int stock)
        {
            Id = id;
            Name = name;
            Price = price; // ใช้ property เพื่อให้เข้าเงื่อนไขการตรวจสอบราคา
            Stock = stock;
        }
    }
}
