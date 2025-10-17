using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Net.Client;
using LearnRpc.Proto;

Console.WriteLine("grpc client ");

var url = "https://localhost:7274";
var chanel = GrpcChannel.ForAddress(url, new GrpcChannelOptions()
{
    Credentials = ChannelCredentials.Insecure
});
var authClient = new AuthRpcService.AuthRpcServiceClient(chanel);

var tokenResponse = await authClient.AuthenticateAsync(new Empty());

var productClient = new ProductRpcService.ProductRpcServiceClient(chanel);

var headers = new Metadata()
{
    { "Authorization", $"Bearer {tokenResponse.Token}" }
};

var response = await productClient.GetListAsync(new ProductPageRequest()
{
    PageIndex = 1,
    PageSize = int.MaxValue
}, headers);

foreach (var product in response.Products)
{
    Console.WriteLine($"id : {product.Id} name : {product.Name} price : {product.Price}");
}