var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages().AddMvcOptions(options =>
{
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
    (value, field) => $"El valor «{value}» no es válido para {field}.");
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(
    _ => "Este campo es obligatorio.");
});

var app = builder.Build();

app.UseRequestLocalization("es-ES");

app.MapStaticAssets();
app.MapRazorPages();

app.Run();
