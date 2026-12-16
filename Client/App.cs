using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Client {
    public class App : ComponentBase {
        [Inject] public IJSRuntime JSRuntime { get; set; }
        [Inject] public IDbContextFactory<AppDbContext> DbContextFactory { get; set; }
        [Inject] public IGradeService GradeService { get; set; }
    }
}
