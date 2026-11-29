using System;
using System.Collections.Generic;
using System.Text;
using ApplicationService.Dtos.ProductDtos;
using Model.DomainModels;
using Model.ServiceModels;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationService.Services
{
    public class ProductApplicationService
    {
        private readonly ProductServiceModel _productServiceModel =
            new ProductServiceModel();

        public List<GetProductDto> GetAll()
        {
            var products = _productServiceModel.SelectAll();

            return products.Select(product => new GetProductDto
            {
                Id = product.Id,
                Code = product.Code,
                Title = product.Title,
                UnitPrice = product.UnitPrice,
                Quantity = product.Quantity
            }).ToList();
        }

        public void Post(PostProductDto dto)
        {
            var product = new Product
            {
                Code = dto.Code,
                Title = dto.Title,
                UnitPrice = dto.UnitPrice,
                Quantity = dto.Quantity
            };

            _productServiceModel.Insert(product);
        }

        public void Put(PutProductDto dto)
        {
            var product = new Product
            {
                Id = dto.Id,
                Code = dto.Code,
                Title = dto.Title,
                UnitPrice = dto.UnitPrice,
                Quantity = dto.Quantity
            };

            _productServiceModel.Update(product);
        }

        public void Delete(DeleteProductDto dto)
        {
            var product = new Product
            {
                Id = dto.Id
            };

            _productServiceModel.Delete(product);
        }
    }
}

