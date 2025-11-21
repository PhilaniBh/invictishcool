using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StudentCoursesApp.Data;
using StudentCoursesApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace StudentCoursesApp
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();
            services.AddServerSideBlazor();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            // Seed database after migrations
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

              
                db.Database.Migrate();

           
                if (!db.Students.Any())
                {
                    var student1 = new Student { Name = "Philani Bhixi" };
                    var student2 = new Student { Name = "Sandile Nxumalo" };
                    db.Students.AddRange(student1, student2);

                    var course1 = new Course { Title = "Math 101" };
                    var course2 = new Course { Title = "Physics 101" };
                    db.Courses.AddRange(course1, course2);

                  
                    db.Enrollments.AddRange(
                        new Enrollment { Student = student1, Course = course1, Grade = "A" },
                        new Enrollment { Student = student2, Course = course2, Grade = "F" }
                    );

                    db.SaveChanges(); 
                }
            }

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
