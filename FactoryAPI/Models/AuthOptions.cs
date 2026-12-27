using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FactoryAPI;

public partial class AuthOptions
{
    public const string ISSUER = "AuthSrver";
    public const string AUDIENCE = "Client";
    const string KEY = "mysupersecret_secretsecretsecretkey!123";
    public static SymmetricSecurityKey GetSymmetriSecurityKey() =>
        new(Encoding.UTF8.GetBytes(KEY));
}