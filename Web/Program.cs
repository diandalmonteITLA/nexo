using System.Text.Encodings.Web;
using System.Text.Unicode;
using Core.Application;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Microsoft.Extensions.WebEncoders;
using Web.Services;
namespace Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.Configure<WebEncoderOptions>(options =>
            {
                options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All);
            });

            builder.Services.AddApplicationLayer();
            builder.Services.AddIdentityLayerIoc(builder.Configuration);
            builder.Services.AddPersistenceLayerIoc(builder.Configuration);
            builder.Services.AddScoped<IImageUploadService, ImageUploadService>();
            var app = builder.Build();

            await app.Services.RunIdentitySeedAsync();
            await app.Services.RunDataSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Login}/{action=Index}/{id?}");

            await app.RunAsync();
        }
    }
}
