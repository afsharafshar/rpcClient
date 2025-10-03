using Grpc.Net.Client;
using LearnRpc.Proto;

Console.WriteLine("grpc client ");

var url = "https://localhost:7274";
var chanel = GrpcChannel.ForAddress(url);
var productClient = new ProductRpcService.ProductRpcServiceClient(chanel);

var response = await productClient.GetListAsync(new ProductPageRequest()
{
    PageIndex = 1,
    PageSize = int.MaxValue
});

foreach (var product in response.Products)
{
    Console.WriteLine($"id : {product.Id} name : {product.Name} price : {product.Price}");
}


