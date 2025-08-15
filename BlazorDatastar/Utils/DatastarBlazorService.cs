using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using StarFederation.Datastar;
using StarFederation.Datastar.DependencyInjection;
namespace BlazorDatastar.Utils
{
    public interface IDatastarBlazorService
    {
        Task PatchElementsAsync(string html);
        Task PatchSignalsAsync<TSignal>(TSignal signal, PatchSignalsOptions? options = null);
        Task MergeComponentAsFragementAsync<TComponent>(Dictionary<string, object?> parameters, PatchElementsOptions options) where TComponent : IComponent;
    }

    public class DatastarBlazorService : IDatastarBlazorService
    {
        private readonly IDatastarService _ds;
        private readonly HtmlRenderer _htmlRenderer;

        public DatastarBlazorService(IDatastarService dsService, HtmlRenderer htmlRenderer)
        {
            _ds = dsService;
            _htmlRenderer = htmlRenderer;
        }

        public async Task MergeComponentAsFragementAsync<TComponent>(Dictionary<string, object?> parameters, PatchElementsOptions options) where TComponent : IComponent
        {
            var html = await _htmlRenderer.Dispatcher.InvokeAsync(async () =>
            {
                var pv = ParameterView.FromDictionary(parameters);
                var output = await _htmlRenderer.RenderComponentAsync<TComponent>(pv);

                return output.ToHtmlString();
            });

            await _ds.PatchElementsAsync(html, options);
        }

        public Task PatchElementsAsync(string html)
        {
            return _ds.PatchElementsAsync(html);
        }

        public Task PatchSignalsAsync<TSignal>(TSignal signal, PatchSignalsOptions? options = null)
        {
            return _ds.PatchSignalsAsync(signal, options ?? new());
        }
    }
}
