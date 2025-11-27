using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using School.Core.Helper;
using School.Core.IRebosatory;
using School.Core.Models;
using School.EF.Data;
using School.EF.Rebosatory;
using Microsoft.OpenApi.Models;
using School.Core.Basics;
using Microsoft.Extensions.Localization;
using School.EF.Localization;
using System.Globalization;
using School.Api.Middlewares;
using System.Threading.Tasks;
using School.EF.Seeds;

namespace School.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: MyAllowSpecificOrigins,
                                  policy =>
                                  {
                                      policy.AllowAnyOrigin();
                                      policy.AllowAnyMethod();
                                      policy.AllowAnyHeader();
                                  });
            });


            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            var connect = builder.Configuration.GetConnectionString("defultconnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
            //options.UseLazyLoadingProxies().UseSqlServer(connect)); //using  lazyloding
            options.UseSqlServer(connect));
            // without lazyloding
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.SignIn.RequireConfirmedEmail = true;
            }).AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
            builder.Services.AddScoped(typeof(IGenericRebosatory<>), typeof(GenericRebosatory<>));
            builder.Services.AddScoped<ITokenReposatory, TokenReposatory>();
            builder.Services.AddAutoMapper(typeof(HeperMapper).Assembly);
            builder.Services.AddScoped<IEmailService, EmailSender>();

            builder.Services.AddScoped<ResponseHandler>();

            builder.Services.AddAuthentication(option =>
            {
                option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                option.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

            }).AddJwtBearer(option => // vervifed
            {
                option.RequireHttpsMetadata = true;
                option.SaveToken = true;  // still token is valied
                option.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"])),
                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:ValidIssuerIP"],
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:ValidAudienceIP"],
                    ClockSkew = TimeSpan.Zero
                };
            });
            #region Authcation in Swagger

            builder.Services.AddSwaggerGen(swagger =>
            {
                //This is to generate the Default UI of Swagger Documentation
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "SchoolAPI",
                    Description = "Api for School"
                });
                swagger.EnableAnnotations();
                // To Enable authorization using Swagger (JWT)
                swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token in the tex"
                });

                swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                 {
                     {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                             {
                                  Type = ReferenceType.SecurityScheme,
                                  Id = "Bearer"
                            }
                         },
                         new string[] {}
                     }
                });
            });

            builder.Services.AddLocalization();
            builder.Services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();

            builder.Services.AddMvc().AddDataAnnotationsLocalization(option =>
              option.DataAnnotationLocalizerProvider = (type, factory) =>
              {
                  return factory.Create(typeof(JsonStringLocalizer));
              }
          );

            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var SupportedCulter = new CultureInfo[]
                {
                   new CultureInfo("en-US"),
                   new CultureInfo("fr-FR"),
                   new CultureInfo("ar-EG"),
                };
                //options.DefaultRequestCulture = new RequestCulture(culture: SupportedCulter[0]); // Optional: Set default culture
                options.SupportedCultures = SupportedCulter;
                //options.SupportedUICultures = SupportedCulter;

            });
            #endregion

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var rolemanger = services.GetRequiredService<RoleManager<IdentityRole>>();

                await DefaultRoles.SeedAsync(rolemanger);
                await DefultUser.GenerateAdmin(userManager, rolemanger);

            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            var supportedCulter = new[] { "en-US", "fr-FR", "ar-EG" };
            var requestLocalizationOptions = new RequestLocalizationOptions()
                //.SetDefaultCulture(supportedCulter[0]) // Optional: Set default culture
                .AddSupportedCultures(supportedCulter);
            //.AddSupportedUICultures(supportedCulter);
            app.UseRequestLocalization(requestLocalizationOptions);
            app.UseRequestLanguesMidelware(); //custom midelware for set culture from cookie or browser

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors(MyAllowSpecificOrigins);

            app.MapControllers();

            app.Run();
        }
    }
}
