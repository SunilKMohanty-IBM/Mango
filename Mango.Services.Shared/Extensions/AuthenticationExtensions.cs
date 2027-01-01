using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mango.Services.Shared.Extensions
{
    public static class AuthenticationExtensions
    {
        public static WebApplicationBuilder AddJwtAuthentication(this WebApplicationBuilder builder,
            string secretConfigKey = "ApiSettings:JwtOptions:Secret",
            string issuerConfigKey = "ApiSettings:JwtOptions:Issuer",
            string audienceConfigKey = "ApiSettings:JwtOptions:Audience")

        {
            //var jwtOptions = builder.Configuration.GetSection("ApiSettings:JwtOptions");

            //builder.Services
            //    .AddAuthentication(options =>
            //    {
            //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            //    })
            //    .AddJwtBearer(options =>
            //    {
            //        options.TokenValidationParameters = new TokenValidationParameters
            //        {
            //            ValidateIssuer = true,
            //            ValidateAudience = true,
            //            ValidateIssuerSigningKey = true,
            //            ValidateLifetime = true,
            //            ValidIssuer = jwtOptions["Issuer"],            
            //            ValidAudience = jwtOptions["Audience"],            
            //            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions["Secret"]!)),
            //            ClockSkew = TimeSpan.Zero
            //        };        
            //    });


            var secret = builder.Configuration.GetValue<string>(secretConfigKey);
            var issuer = builder.Configuration.GetValue<string>(issuerConfigKey);
            var audience = builder.Configuration.GetValue<string>(audienceConfigKey);

            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,
                        ValidIssuer = issuer,
                        ValidAudience = audience,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret!)),
                        ClockSkew = TimeSpan.Zero
                    };
                });

            return builder;

        }
    }
}
