using BBL;
using BLL;
using DAL;
using DAL.Helper;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IItemBusiness,ItemBusiness>();
builder.Services.AddScoped<IItemRepository,ItemRepository>();
builder.Services.AddScoped<IModifierBusiness, ModifierBusiness>();
builder.Services.AddScoped<IModifierRepository, ModifierRepository>();
builder.Services.AddScoped<ITableBusiness, TableBusiness>();
builder.Services.AddScoped<ITableRepository, TableRepository>();
builder.Services.AddScoped<IingredientBusiness, ingredientBusiness>();
builder.Services.AddScoped<IingredientRepository, ingredientRepository>();
builder.Services.AddScoped<IEmployeeBusiness, EmployeeBusiness>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddTransient<IDatabaseHelper, DatabaseHelper>();
builder.Services.AddMemoryCache();
builder.Services.AddDistributedMemoryCache();

// 1. Register Swagger services before builder.Build()
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
//builder.Services.AddControllers();
//// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
