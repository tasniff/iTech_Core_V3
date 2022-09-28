using iTech.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;

namespace iTech
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("DefaultConnection")));
            services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddMvc(options =>
            {
                options.Filters.Add(new PageFilters.Filters.GlobalAsyncPageFilter());
            });
            //.SetCompatibilityVersion(CompatibilityVersion.Latest);

            services.AddRazorPages()
                .AddRazorPagesOptions(options =>
                {
                    options.Conventions.AuthorizeFolder("/", "AppAdmin");
                    options.Conventions.AllowAnonymousToPage("/Index");
                    //options.Conventions.AuthorizeAreaFolder("Identity", "/Account");
                    options.Conventions.AuthorizeAreaFolder("AppAdmin", "/", "AppAdmin");
                    options.Conventions.AuthorizeAreaFolder("Admin", "/", "AppAdmin");
                    //options.Conventions.AuthorizeAreaFolder("Admin", "/Companies", "CompanyAdmin");
                    //options.Conventions.AuthorizeAreaFolder("Admin", "/Clients", "ClientAdmin");
                });

            services.AddServerSideBlazor();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AppAdmin",
                     policy => policy.RequireRole("Administrator"));
                options.AddPolicy("CompanyAdmin",
                     policy => policy.RequireRole("Administrator", "CompanyAdmin"));
                options.AddPolicy("ClientAdmin",
                     policy => policy.RequireRole("Administrator", "CompanyAdmin", "ClientAdmin"));
            });

            //services.AddScoped<ClientService>();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IServiceProvider sp)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                //app.UseDatabaseErrorPage();
            }
            else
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

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
                endpoints.MapBlazorHub();
                //endpoints.MapFallbackToPage("/Shared/_Host");

            });

            Global.Configure(
                app.ApplicationServices.GetRequiredService<IHttpContextAccessor>(),
                app.ApplicationServices.GetRequiredService<ITempDataDictionaryFactory>()
            );

            //app.UseSession();

            //CreateRoles(sp);
        }

        private void CreateRoles(IServiceProvider serviceProvider)
        {

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            Task<IdentityResult> roleResult;
            string email = "tsniff@ubidog.com";
            string role = "Administrator";

            //Check that there is an Administrator role and create if not
            Task<bool> hasAdminRole = roleManager.RoleExistsAsync(role);
            hasAdminRole.Wait();

            if (!hasAdminRole.Result)
            {
                roleResult = roleManager.CreateAsync(new IdentityRole(role));
                roleResult.Wait();
            }

            //Check if the admin user exists and create it if not
            //Add to the Administrator role


            Task<ApplicationUser> testUser = userManager.FindByEmailAsync(email);
            testUser.Wait();

            if (testUser.Result != null)
            {
                ApplicationUser userToAddToRole = testUser.Result;
                Task<bool> isInRole = userManager.IsInRoleAsync(userToAddToRole, role);
                isInRole.Wait();

                if (!isInRole.Result)
                {
                    Task<IdentityResult> newUserRole = userManager.AddToRoleAsync(userToAddToRole, "Administrator");
                    newUserRole.Wait();
                }
            }

        }

    }
}
