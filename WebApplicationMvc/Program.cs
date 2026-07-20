using WebApplicationMvc.Data;
namespace WebApplicationMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //sunucu oluşur ve aşağıda da buna controller ve view özelliği eklenir 

            var d = builder.Configuration["anahtar"];
            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //parametre olarak connection string istiyor ama ayarları elle yapıyoruz burada
            //appsettingsteki ayarları configuration olarak okuyabiliyoruz
            builder.Services.AddSqlite<DersDbContext>(builder.Configuration.GetConnectionString(name: "db"));
            // bu kısımda özellikler eklenir ve oluşturulur.
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            // istek geldiğinde ilk buraya uğrar burada httpsye yönlendirir
            app.UseHttpsRedirection();
            //routing çalışacak, controllerdaki gidilecek actiona yönlendirir
            app.UseRouting();
            //yetkşlendirme, 
            app.UseAuthorization();
            //erişmek istediği yerdeki action değil de dosya gibiyse kodlara erişmesine gerek yok direkt dosyaya erişmesi sağlanır
            app.MapStaticAssets();
            // varsayılan tasarım burada duruyor
            // get ve post farkı nedir?
            // get body sahibi değildir ama postta body vardır
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
