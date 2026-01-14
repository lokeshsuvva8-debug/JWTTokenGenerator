using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

const string issuer = "KnowledgeService";
const string audience = "KnowledgeServiceClients";
const string signingKey = "KnowledgeService_LocalDev_SigningKey_2026";

var username = "lokesh.s";   
var isAdmin = false;         
var expiresMinutes = 60;

var claims = new List<Claim>
{
    new(JwtRegisteredClaimNames.Sub, username),
    new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
    new(ClaimTypes.Name, username)
};

if (isAdmin)
{
    claims.Add(new Claim(ClaimTypes.Role, "Admin"));
}


var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

var token = new JwtSecurityToken(
    issuer: issuer,
    audience: audience,
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
    signingCredentials: creds
);

var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

Console.WriteLine("JWT TOKEN GENERATED: \n");
Console.WriteLine(tokenString);
