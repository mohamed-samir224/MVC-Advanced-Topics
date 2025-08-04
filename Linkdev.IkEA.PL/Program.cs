using Linkdev.IkEA.PL.Helper;
using Linkdev.IkEA.PL.Mapping;
using Linkdev.IkEA.PL.Services;
using Linkdev.IKEA.BLL.Dtos.DepartmentsDTOs;
using Linkdev.IKEA.BLL.Service.Attachments;
using Linkdev.IKEA.BLL.Services;
using Linkdev.IKEA.DAL.DomainModel.Identity;
using Linkdev.IKEA.DAL.Presistence.Data;
using Linkdev.IKEA.DAL.Presistence.Repositories;
using Linkdev.IKEA.DAL.UnitOfWork;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using System.Configuration;

namespace Linkdev.IkEA.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            #region The Latest way
            builder.Services.AddDbContext<ApplicationDbContext>(
                
                    contextLifetime: ServiceLifetime.Scoped,
                    optionsLifetime: ServiceLifetime.Scoped,
                    optionsAction: (OptionsBuilder =>

                    OptionsBuilder.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
                    ));


            #endregion
            #region Explained_Way
            //builder.Services.AddScoped<ApplicationDbContext>();
            //builder.Services.AddScoped<DbContextOptions>((ServiceProvider) =>
            //{
            //    var options = new DbContextOptionsBuilder<ApplicationDbContext>();

            //    options.UseSqlServer("server = . ; Database = IKEADB ; trusted_connection = true");

            //    //var options = optionsBuilder.Options;

            //    return options.Options;


            // }); 
            #endregion


            builder.Services.AddScoped<IDepartmentService, DepartmentService /*, DefaultDepartmentService*/>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddTransient<IAttachmentServices, AttachmentServices>();
            builder.Services.AddAutoMapper(M => M.AddProfile(new MappingProfile()));


            builder.Services.AddIdentity<AppUser , IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/SignIn";
                options.LogoutPath = "/Home";
                options.AccessDeniedPath = "/Home/Error";

            });
            //builder.Services.AddAuthentication().AddScheme("Hamada" , "AspNet.Hamada" , options => options.ForwardDefault = "Hamada");


            builder.Services.Configure<MailSetting>(builder.Configuration.GetSection("EmailSetting"));
            builder.Services.AddTransient<IMailService, MailService>();
            //builder.Services.AddTransient<MailService, MailService>();
















			var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            

            app.Run();
        }
    }
}
