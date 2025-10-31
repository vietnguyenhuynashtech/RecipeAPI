
namespace RecipeAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddCors(options =>
            {
                // Define a specific policy name (e.g., "AllowAll")
                options.AddPolicy(name: "AllowAll",
                    policy =>
                    {
                        // Allow requests from *any* domain
                        policy.AllowAnyOrigin()
                              // Allow *any* HTTP method (GET, POST, PUT, DELETE, etc.)
                              .AllowAnyMethod()
                              // Allow *any* headers (Content-Type, Authorization, etc.)
                              .AllowAnyHeader();
                    });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            ////app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseCors("AllowAll");

            app.MapControllers();

            app.Run();
        }
    }
}
