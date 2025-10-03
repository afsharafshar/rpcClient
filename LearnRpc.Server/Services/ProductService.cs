using System.Text.Json;
using System.Text.Json.Serialization;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using LearnRpc.Proto;
using Microsoft.AspNetCore.Authorization;

namespace LearnRpc.Server.Services;

public class ProductService : ProductRpcService.ProductRpcServiceBase
{
    private readonly ILogger<ProductService> _logger;

    private List<Product> _products =
    [
        new Product() { Id = 1, Description = "test ", Name = "test", Sku = 3, Price = 5 }
    ];

    private int _id = 0;

    public ProductService(ILogger<ProductService> logger)
    {
        _logger = logger;
    }

    public override Task<Product> Create(ProductCreateRequest request, ServerCallContext context)
    {
        _id += 1;
        _products.Add(new Product()
        {
            Description = request.Description,
            Id = _id,
            Name = request.Name,
            Price = request.Price,
            Sku = request.Sku
        });

        _logger.LogInformation("prodcut with  id: {0} created ", _id);
        // _logger.LogInformation(JsonSerializer.Serialize(context));
        var product = _products.First(x => x.Id == _id);
        return Task.FromResult(product);
    }

    public override Task<Empty> Delete(DeleteProductRequest request, ServerCallContext context)
    {
        var product = _products.FirstOrDefault(x => x.Id == request.Id);
        if (product is null)
            throw new RpcException(new Status(StatusCode.NotFound, "product not found"));

        _products.Remove(product);

        return Task.FromResult(new Empty());
    }

    [Authorize]
    public override Task<ProductPageResponse> GetList(ProductPageRequest request, ServerCallContext context)
    {
        var response = new ProductPageResponse();
        response.Products.AddRange(_products);
        response.PageIndex = 1;
        response.PageSize = _products.Count;
        return Task.FromResult(response);
    }

    public override Task<Product> Update(Product request, ServerCallContext context)
    {
        var product = _products.FirstOrDefault(x => x.Id == request.Id);
        if (product is null)
            throw new RpcException(new Status(StatusCode.NotFound, "product not found"));

        product.Name = request.Name;
        product.Price = request.Price;
        product.Description = request.Description;
        product.Sku = request.Sku;

        return Task.FromResult(product);
    }
}