namespace onthi1.Models
{
    public class ProductService
    {
        private readonly static List<Product> _service=new List<Product>()
        {
            new Product(){Id=1,Name="Iphone 14 Pro Max",Price=30000000},
            new Product(){Id=2,Name="Iphone 14 Pro",Price=25000000},
            new Product(){Id=3,Name="Iphone 14 Plus",Price=20000000},
            new Product(){Id=4,Name="Iphone 14",Price=15000000},
        };
        public List<Product> getAll()
        {
            return _service;
        }
        public void add(Product product)
        {
            product.Id=_service.Any()?_service.Max(p=>p.Id)+1:1;
            _service.Add(product);
        }
        public void delete(int id)
        {
            var product=_service.FirstOrDefault(p=>p.Id==id);
            if (product!=null)
            {
                _service.Remove(product);
            }
        }
        public void update(Product product)
        {
            var p=_service.FirstOrDefault(p=>p.Id==product.Id);
            if (p!=null)
            {
                p.Name=product.Name;
                p.Price=product.Price;
                
            }
        }
        public Product? getProductById(int id)
        {
            return _service.FirstOrDefault(p=>p.Id==id);
        }
    }
}
