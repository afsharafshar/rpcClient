using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using LearnRpc.Proto;
using Microsoft.IdentityModel.Tokens;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace LearnRpc.Server.Services;

public class AuthService : AuthRpcService.AuthRpcServiceBase
{
    public static string SecurityKey = "1234567890123456aaaaa5474875451 dddddddeeedflfj llf lfss lksf jl k4dfjlksdj lkfjkalsjflasfja;fj;dfja";
    private readonly ILogger<AuthService> _logger;

    public AuthService(ILogger<AuthService> logger)
    {
        _logger = logger;
    }
    public override async Task<AuthResponse> Authenticate(Empty request, ServerCallContext context)
    {
        var exp = DateTime.Now.AddHours(1);

        List<Claim> cliams = [new Claim(JwtRegisteredClaimNames.Sub , Guid.NewGuid().ToString())];
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityKey));
        var cred = new SigningCredentials(key,  SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: "",
            audience: "",
            claims: cliams,
            expires: exp,
            signingCredentials: cred
        );
        
        var token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

        await Task.Delay(100);

        return new AuthResponse()
        {
            Token = token
        };

    }
}