# MathEasy — migration Razor Pages ➜ Blazor Server

The MathEasy project (Razor Pages, .NET 8), migrated to **Blazor Server** (interactive components over SignalR).

| Razor Pages (before) | Blazor Server (after) |
|---|---|
| `Pages/Index.cshtml` + `Index.cshtml.cs` | `Components/Pages/Home.razor` |
| `Pages/Calculatrices/EtudeFonction.cshtml(.cs)` | `Components/Pages/Calculatrices/EtudeFonction.razor` |
| `Pages/Calculatrices/EtudeParabolique.cshtml(.cs)` | `Components/Pages/Calculatrices/EtudeParabolique.razor` |
| `Pages/Algebre/NombresComplexes.cshtml(.cs)` | `Components/Pages/Algebre/NombresComplexes.razor` + `wwwroot/js/complexPlane.js` |
| `Pages/Shared/Layout.cshtml` | `Components/Layout/MainLayout.razor` |
| `builder.Services.AddRazorPages()` / `app.MapRazorPages()` | `AddRazorComponents().AddInteractiveServerComponents()` / `MapRazorComponents<App>()` |
| `<form method="post">` + `OnPost()` | `@bind` + `@onclick` (no page reload) |
| `[BindProperty]` | fields bound with `@bind` |
| `@Html.Raw(svg)` | `@((MarkupString)svg)` |
| inline `<script>` | JS interop: `IJSRuntime.InvokeVoidAsync("drawComplexPlane", ...)` |

The URLs stay the same (`/Calculatrices/EtudeFonction`, `/Calculatrices/EtudeParabolique`, `/Algebre/NombresComplexes`).

## Run
```bash
cd MathEasy_EtudeDesFonctions
dotnet run
```

## Database
`MathEasy_EtudeDesFonctions/Database/MathEasyDB.sql` creates **MathEasyDB** in SQL Server (tables Etudiants, Chapitres, Exercices, Tentatives, Reponses, plus the stored procedure `RechercherUneTable`).
