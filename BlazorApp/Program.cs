using BlazorApp.Components;
using BlazorApp.Components.Layout;
using BlazorApp.Components.Pages.ChatRoom;
using BlazorApp.Components.Pages.CurrencyConverter;
using MudBlazor;
using MudBlazor.Services;


var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
	.AddInteractiveServerComponents();

builder.Services.AddHttpClient<CurrencyConverterDataService>();
builder.Services.AddScoped<CurrencyConverterState>();
builder.Services.AddScoped<AppBarService>();
builder.Services.AddScoped<JSHelperMethods>();

builder.Services.AddScoped<ISnackbar, SnackbarService>();
builder.Services.AddMudBlazorSnackbar(options =>
{
	options.PositionClass = Defaults.Classes.Position.BottomLeft;
	options.ShowTransitionDuration = 200;
	options.HideTransitionDuration = 200;
	options.VisibleStateDuration = 4000;
	options.MaximumOpacity = 100;
	options.PreventDuplicates = false;
});
builder.Services.AddCors(options => options.AddPolicy("Allow All CORS", p => p.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin()));
builder.Services.AddScoped<ChatClient>();
builder.Services.AddScoped<AttachmentsDataService>();

builder.Services.AddSignalR()
	.AddHubOptions<ChatHub>(options =>
	{
		options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
		options.KeepAliveInterval = TimeSpan.FromSeconds(15);
	});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error", createScopeForErrors: true);
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseCors("Allow All CORS");	// Allow connections from anywhere
app.UseAntiforgery();

//app.MapStaticAssets();
app.UseStaticFiles();
app.UseChatRoomStaticFiles();
app.MapHub<ChatHub>(ChatHub.Path);

app.MapRazorComponents<App>()
	.AddInteractiveServerRenderMode();
app.Run();
