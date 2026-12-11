using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;

namespace Portfolio.Controls;

/// <summary>
/// Inline vector graphics converted from the original SVG assets so icons and logos
/// stay crisp at any scale without an external SVG package.
/// </summary>
public static class SvgVectors
{
    private const string LogoPathData =
        "M82.034,20.461L70.481,20.461L67.409,29.869C60.881,49.741 62.321,50.701 70.385,50.893L69.521,53.581L39.953,53.581L40.817,50.893C51.089,50.509 50.993,49.837 57.521,29.869L64.433,8.749C70.481,-9.875 69.809,-11.987 61.457,-12.371L62.321,-14.963L91.793,-14.963L90.929,-12.371C80.369,-12.083 80.177,-9.299 74.321,8.749L71.441,17.581L82.927,17.581C86.767,4.799 85.407,2.916 78.007,2.579L78.871,-0.013L109.303,-0.013L108.439,2.579C98.473,2.664 97.201,4.309 92.855,17.581L105.041,17.581L107.921,8.749C113.969,-9.875 113.297,-11.987 104.945,-12.371L105.809,-14.963L135.281,-14.963L134.417,-12.371C123.857,-12.083 123.665,-9.299 117.809,8.749L110.897,29.869C104.369,49.741 105.809,50.701 113.873,50.893L113.009,53.581L83.441,53.581L84.305,50.893C94.577,50.509 94.481,49.837 101.009,29.869L104.081,20.461L91.919,20.461C91.589,21.482 91.241,22.56 90.871,23.699L83.959,44.819C77.623,64.211 76.471,65.651 92.599,65.651C106.999,65.651 117.079,54.515 123.703,44.051L125.815,44.915L115.447,68.435L56.503,68.435L57.367,65.843C67.639,65.555 67.639,64.595 74.071,44.819L80.983,23.699C81.359,22.56 81.709,21.481 82.034,20.461Z";

    private const string SparkleSmallData =
        "M5 2C5.55228 2 6 2.44772 6 3V4H7C7.55228 4 8 4.44772 8 5C8 5.55228 7.55228 6 7 6H6V7C6 7.55228 5.55228 8 5 8C4.44772 8 4 7.55228 4 7V6H3C2.44772 6 2 5.55228 2 5C2 4.44772 2.44772 4 3 4H4V3C4 2.44772 4.44772 2 5 2ZM5 12C5.55228 12 6 12.4477 6 13V14H7C7.55228 14 8 14.4477 8 15C8 15.5523 7.55228 16 7 16H6V17C6 17.5523 5.55228 18 5 18C4.44772 18 4 17.5523 4 17V16H3C2.44772 16 2 15.5523 2 15C2 14.4477 2.44772 14 3 14H4V13C4 12.4477 4.44772 12 5 12Z";

    private const string SparkleMainData =
        "M11.9999 2C12.4537 2 12.8505 2.30548 12.9667 2.74411L14.1459 7.19893L17.4997 9.13381C17.8092 9.31241 17.9999 9.64262 17.9999 10C17.9999 10.3574 17.8092 10.6876 17.4997 10.8662L14.1459 12.8011L12.9667 17.2559C12.8505 17.6945 12.4537 18 11.9999 18C11.5462 18 11.1493 17.6945 11.0332 17.2559L9.85402 12.8011L6.50027 10.8662C6.19072 10.6876 6 10.3574 6 10C6 9.64262 6.19072 9.31241 6.50027 9.13382L9.85402 7.19893L11.0332 2.74411C11.1493 2.30548 11.5462 2 11.9999 2Z";

    public static Control CreateLogo(double size = 40)
    {
        var path = new Path
        {
            Data = Geometry.Parse(LogoPathData),
            Fill = Brushes.White
        };
        Canvas.SetLeft(path, -23.6168);
        Canvas.SetTop(path, 37.2637);

        var canvas = new Canvas
        {
            Width = 128,
            Height = 128,
            ClipToBounds = true,
            Children = { path }
        };

        return new Viewbox
        {
            Width = size,
            Height = size,
            Child = canvas
        };
    }

    public static Control CreateSparklesIcon(double size = 20)
    {
        var brush = new SolidColorBrush(Color.Parse("#B49BFF"));
        var canvas = new Canvas
        {
            Width = 20,
            Height = 20,
            Children =
            {
                new Path { Data = Geometry.Parse(SparkleSmallData), Fill = brush },
                new Path { Data = Geometry.Parse(SparkleMainData), Fill = brush }
            }
        };

        return new Viewbox
        {
            Width = size,
            Height = size,
            Child = canvas
        };
    }
}
