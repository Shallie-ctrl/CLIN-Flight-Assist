using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Clin.FlightAssist;
public partial class MainWindow
{
    private static FrameworkElement NavigationItem(string name,bool compact,bool active)
    {
        string path=name switch{
            "Cockpit"=>"M3,18 A10,10 0 1 1 21,18 L3,18 Z M12,14 L17,8 M5,12 L7,12 M12,5 V7 M17,12 H19",
            "Telemetrie"=>"M2,3 V21 H22 M5,15 L10,9 L14,13 L22,4 M17,4 H22 V9",
            "Bordcomputer"=>"M5,5 H19 V19 H5 Z M9,9 H15 V15 H9 Z M9,2 V5 M15,2 V5 M9,19 V22 M15,19 V22 M2,9 H5 M2,15 H5 M19,9 H22 M19,15 H22",
            "Copilot"=>"M3,16 V11 A9,9 0 0 1 21,11 V17 Q21,22 13,22 M3,11 H7 V18 H3 Z M21,11 H17 V18 H21 Z",
            "Schiffsprofile"=>"M12,2 L22,20 L12,16 L2,20 Z M12,9 V16 M9,21 H15",
            "Hangar Assist"=>"M2,20 V9 L12,3 L22,9 V20 H2 M6,20 V10 H18 V20 M12,12 V18 M9,15 H15",
            "Crew Link"=>"M12 2 A4 4 0 1 1 11.99 2 M5 21 V18 Q5 12 12 12 Q19 12 19 18 V21 Z M2 6 A3 3 0 0 0 2 12 M22 6 A3 3 0 0 1 22 12 M1 20 V17 L3 15 M23 20 V17 L21 15",
            "Displays"=>"M2,3 H22 V17 H2 Z M12,17 V21 M6,21 H18 M5,13 L9,9 L13,12 L18,7",
            "Warntöne"=>"M2,9 H6 L12,4 V20 L6,15 H2 Z M15,8 Q20,12 15,16 M18,4 Q26,12 18,20",
            "Flugbuch"=>"M4,2 H20 V22 H4 Z M8,7 H16 M8,12 H16 M8,17 H14",
            "Widgets"=>"M2,2 H10 V10 H2 Z M14,2 H22 V10 H14 Z M2,14 H10 V22 H2 Z M14,14 H22 V22 H14 Z",
            "Verwaltung"=>"M2,5 H9 L12,8 H22 V20 H2 Z M2,11 H22",
            "Diagnose"=>"M1,12 H6 L10,3 L14,21 L18,12 H23",
            "Einstellungen"=>"M2,5 H8 M12,5 H22 M2,12 H14 M18,12 H22 M2,19 H5 M9,19 H22 M8,3 H12 V7 H8 Z M14,10 H18 V14 H14 Z M5,17 H9 V21 H5 Z",
            _=>"M12,2 A10,10 0 1 1 11.99,2 Z M9,9 C9,4 17,5 15,10 Q14,12 12,13 V14 M12,17 V18"
        };
        Brush color=active?new SolidColorBrush(Color.FromRgb(247,205,133)):ivory;
        var panel=new StackPanel{Orientation=Orientation.Horizontal,Width=compact?22:142};
        panel.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse(path),Stroke=color,StrokeThickness=1.7,
            StrokeLineJoin=PenLineJoin.Round,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,
            Width=22,Height=22,Stretch=Stretch.Uniform});
        if(!compact)panel.Children.Add(new TextBlock{Text=name,Foreground=color,Margin=new Thickness(10,0,0,0),VerticalAlignment=VerticalAlignment.Center});
        return panel;
    }
}
