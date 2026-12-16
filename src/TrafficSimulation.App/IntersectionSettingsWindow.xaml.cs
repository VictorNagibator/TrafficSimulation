using System.Windows;
using System.Windows.Media;
using TrafficSimulation.App.Rendering;
using TrafficSimulation.App.ViewModels;

namespace TrafficSimulation.App;

/// <summary>
/// Close-up settings of a single intersection, including the traffic lights that control it.
/// </summary>
/// <remarks>
/// The controls are bound to <see cref="IntersectionSettingsViewModel"/>. The only thing left here is
/// the close-up itself: it is a drawing on a canvas rather than a set of controls, so it is rendered
/// imperatively, and a click on one of its roads is passed back to the view model.
/// </remarks>
public partial class IntersectionSettingsWindow : Window
{
    private readonly IntersectionSettingsViewModel _viewModel;
    private readonly IntersectionPreviewRenderer _renderer;

    /// <summary>Creates the window for an intersection.</summary>
    /// <param name="viewModel">View model of the intersection to edit.</param>
    public IntersectionSettingsWindow(IntersectionSettingsViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _renderer = new IntersectionPreviewRenderer(IntersectionCanvas);

        _renderer.RoadClicked += (_, road) => _viewModel.SelectRoad(road);
        _viewModel.PropertyChanged += (_, _) => RenderPreview();

        DataContext = viewModel;
    }

    /// <summary>Draws the close-up of the intersection.</summary>
    private void RenderPreview()
        => _renderer.Render(new IntersectionRenderState(_viewModel.City, _viewModel.Intersection, _viewModel.SelectedRoad));

    private void IntersectionSettingsWindow_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        IntersectionCanvas.Clip = new RectangleGeometry(
            new Rect(0, 0, IntersectionCanvas.ActualWidth, IntersectionCanvas.ActualHeight));

        RenderPreview();
    }
}
