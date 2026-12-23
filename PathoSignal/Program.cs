using Microsoft.EntityFrameworkCore;
using PathoSignal.Components;
using PathoSignal.Data;
using PathoSignal.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor (interactive server rendering)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Entity Framework Core -> SQL Server.
// We register a FACTORY, not a single DbContext: in Blazor Server one user connection lives for a long time,
// so every service method creates its own short-lived DbContext (like "with Session() as s:" in SQLAlchemy).
builder.Services.AddDbContextFactory<PathoSignalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PathoSignal")));

// Services (one per table group). Pages get them with @inject.
builder.Services.AddScoped<RegionService>();
builder.Services.AddScoped<PatientService>();
builder.Services.AddScoped<DoctorService>();
builder.Services.AddScoped<MedicalVisitService>();
builder.Services.AddScoped<LabTestService>();
builder.Services.AddScoped<DiagnosisService>();
builder.Services.AddScoped<TreatmentPlanService>();
builder.Services.AddScoped<SymptomService>();
builder.Services.AddScoped<PatientSymptomService>();
builder.Services.AddScoped<PathogenService>();
builder.Services.AddScoped<RegionalAlertService>();
builder.Services.AddScoped<DashboardService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
