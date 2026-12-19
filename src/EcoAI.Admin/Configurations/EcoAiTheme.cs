using MudBlazor;

namespace EcoAI.Admin.Configurations;

public static class EcoAiTheme
{
    public static MudTheme Theme => new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#315F8C",
            Secondary = "#32815D",
            Background = "#F5F7FA",
            Surface = "#FFFFFF",
            AppbarBackground = "#FFFFFF",
            AppbarText = "#263445",
            DrawerBackground = "#172B45",
            DrawerText = "#FFFFFF",
            TextPrimary = "#263445",
            TextSecondary = "#667085",
            LinesDefault = "#DCE2E9"
        },

        LayoutProperties = new LayoutProperties
        {
            DefaultBorderRadius = "6px"
        }
    };
}
