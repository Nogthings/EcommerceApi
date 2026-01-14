using EcommerceApi.Common;
using EcommerceApi.Dtos;
using EcommerceApi.Mapping;
using EcommerceApi.Models;
using EcommerceApi.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PageResult<ProductDto>> GetAllAsync(PaginationDto paginationDto)
    {
        var query = _productRepository.GetAllQuery();

        if(!string.IsNullOrWhiteSpace(paginationDto.Search))
        {
            var term = paginationDto.Search.Trim().ToLower();
            query = query.Where(p =>
            
                p.Name.ToLower().Contains(term) ||
                p.Description.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((paginationDto.PageNumber - 1) * paginationDto.PageSize)
            .Take(paginationDto.PageSize)
            .ToListAsync();

        var itemDtos = items.Select(p => p.AsDto()).ToList();

        return new PageResult<ProductDto>
        {
            Items = itemDtos,
            TotalCount = totalCount,
            PageNumber = paginationDto.PageNumber,
            PageSize = paginationDto.PageSize
        };
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product?.AsDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto productDto)
    {   
        var slug = productDto.Name.ToLower().Replace(" ", "-");

        var product = new Product
        {
            Name = productDto.Name,
            Description = productDto.Description,
            Price = productDto.Price,
            Stock = productDto.Stock,
            CategoryId = productDto.CategoryId,
            ImageUrl = productDto.ImageUrl,
            Sku = productDto.Sku,
            Slug = slug
        };

        await _productRepository.AddAsync(product);

        var createdProduct = await _productRepository.GetByIdAsync(product.Id);

        return createdProduct!.AsDto();
    }

    public async Task<bool> UpdateAsync(int id, CreateProductDto productDto)
    {
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null) return false;

        existingProduct.Name = productDto.Name;
        existingProduct.Description = productDto.Description;
        existingProduct.Price = productDto.Price;
        existingProduct.Stock = productDto.Stock;

        await _productRepository.UpdateAsync(existingProduct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingProduct = await _productRepository.GetByIdAsync(id);
        if (existingProduct == null) return false;

        await _productRepository.DeleteAsync(existingProduct);
        return true;
    }
}
