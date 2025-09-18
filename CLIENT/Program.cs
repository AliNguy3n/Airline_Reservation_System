using CLIENT.Services;
using CLIENT.Services.Admin;
using CLIENT.Services.AirlineHome;
using CLIENT.Services.FlightBooking;
using CLIENT.Services.Refund;
using CLIENT.Services.Resource;
using CLIENT.Services.User;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
/* --------------------------------- Admin Service ----------------------------*/

// Author : AnhTu
builder.Services.AddHttpClient<IUserService, UserService>();
builder.Services.AddHttpClient<IAirportService, AirportService>();
builder.Services.AddHttpClient<IAircraftService, AircraftService>();
builder.Services.AddHttpClient<IFlightService, FlightService>();
builder.Services.AddHttpClient<IScheduleService, ScheduleService>();

builder.Services.AddHttpClient<ITicketService, TicketService>();
builder.Services.AddHttpClient<ISeatsService, SeatsService>();

// Author : AliNguyen
builder.Services.AddHttpClient<IFlightBookingService, FlightBookingService>();
builder.Services.AddHttpClient<IPublicResourceService, PublicResourceService>();

/* --------------------------------- Airline Service ----------------------------*/

builder.Services.AddHttpClient<IAirlineHomeService, AirlineHomeService>();

/* --------------------------------- Airline Service ----------------------------*/

builder.Services.AddHttpClient<IRefundService, RefundService>();

/* --------------------------------- Permission  ----------------------------*/
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
});

// Claims
builder.Services.AddAuthentication("MyCookieAuth").AddCookie("MyCookieAuth", options =>
{
    options.LoginPath = "/User/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); 
    options.Cookie.HttpOnly = true;  
    options.Cookie.IsEssential = true;  
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 104857600;
    options.Limits.MaxRequestHeadersTotalSize = 65536;
});

/* --------------------------------- Paypal  ----------------------------*/
builder.Services.AddSingleton<PaypalClient>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    return new PaypalClient(
        configuration["PaypalOptions:ClientId"],
        configuration["PaypalOptions:ClientSecret"],
        configuration["PaypalOptions:Mode"]
    );
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AirlineHome}/{action=Index}/{id?}"
    );

app.Run();
