using Model.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Model.ServiceModels
{
    public class ProductServiceModel
    {
        public void Insert(Product product)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    context.Add(product);
                    context.SaveChanges();
                }
                catch
                {
                    throw;
                }
            }
        }

        public void Update(Product product)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    var editedProduct = context.Product.Find(product.Id);

                    if (editedProduct != null)
                    {
                        editedProduct.Code = product.Code;
                        editedProduct.Title = product.Title;
                        editedProduct.UnitPrice = product.UnitPrice;
                        editedProduct.Quantity = product.Quantity;

                        context.SaveChanges();
                    }
                }
                catch
                {
                    throw;
                }
            }
        }

        public void Delete(Product product)
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    var deletedProduct = context.Product.Find(product.Id);

                    if (deletedProduct != null)
                    {
                        context.Product.Remove(deletedProduct);
                        context.SaveChanges();
                    }
                }
                catch
                {
                    throw;
                }
            }
        }

        public List<Product> SelectAll()
        {
            using (var context = new ProjectDbContext())
            {
                try
                {
                    return context.Product.ToList();
                }
                catch
                {
                    throw;
                }
            }
        }
    }
}

