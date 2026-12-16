using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using TrafficSimulation.App.Rendering;
using TrafficSimulation.App.ViewModels;

namespace TrafficSimulation.App;

/// <summary>
/// Main window of the simulator.
/// </summary>
/// <remarks>
/// The toolbar is bound to <see cref="MainViewModel"/>. What remains here is the part that is
/// inherently about the view: drawing the map onto the canvas whenever the view model asks for it,
/// and passing mouse gestures on the canvas to the view model in canvas coordinates.
/// </remarks>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly CityMapRenderer _renderer;

    /// <summary>Creates the window.</summary>
    /// <param name="viewModel">View model of the window.</param>
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _renderer = new CityMapRenderer(CityCanvas);
        _viewModel.RedrawRequested += (_, _) => Render();

        DataContext = viewModel;
        Render();
    }

    /// <summary>Draws the current state of the map.</summary>
    private void Render() => _renderer.Render(_viewModel.RenderState);

    private void CityCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        // Clip the canvas so that shapes outside the visible area are not drawn.
        CityCanvas.Clip = new RectangleGeometry(new Rect(0, 0, CityCanvas.ActualWidth, CityCanvas.ActualHeight));
        Render();
    }

    private void CityCanvas_LeftMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (_viewModel.PressMap(e.GetPosition(CityCanvas)))
        {
            CityCanvas.CaptureMouse();
        }
    }

    private void CityCanvas_MouseMove(object sender, MouseEventArgs e)
        => _viewModel.MoveOverMap(e.GetPosition(CityCanvas), e.LeftButton == MouseButtonState.Pressed);

    private void CityCanvas_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _viewModel.ReleaseMap();
        CityCanvas.ReleaseMouseCapture();
    }

    private void CityCanvas_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_viewModel.IsPanning)
        {
            _viewModel.ReleaseMap();
            CityCanvas.ReleaseMouseCapture();
        }
    }

    private void CityCanvas_MouseWheel(object sender, MouseWheelEventArgs e)
    {
        ICommand zoom = e.Delta > 0 ? _viewModel.ZoomInCommand : _viewModel.ZoomOutCommand;
        zoom.Execute(null);
    }
}
