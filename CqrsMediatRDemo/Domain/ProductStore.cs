using System.Collections.Generic;

namespace CqrsMediatRDemo.Domain;

public static class ProductStore
{
    public static List<Product> Products { get; } = new();
}