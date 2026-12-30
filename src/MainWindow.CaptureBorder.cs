using System;
using System.Windows;
using System.Windows.Controls;
#if WINDOWS10_0_22621_0_OR_GREATER
using Windows.Graphics.Capture;
using Windows.Security.Authorization.AppCapabilityAccess;
#endif

namespace Clin.FlightAssist;

public partial class MainWindow
{
    // A session-only opt-in for the foreground game capture. No permission request
    // on startup, for unrelated captures, or on unpackaged desktop installations.
    bool omitHangarBorder=false;
    void CaptureBorderOptions(Panel panel)
    {
        var row=Band(panel);
        var note=Info23(panel,"Gelber Rahmen · Windows markiert die Aufnahme. Er sagt nichts über die Zielerkennung aus.");
        Cmd(row,"Ohne Aufnahme peilen",()=>{
            StopAllTracking();
            meterEnabled.IsChecked=false;
            ReleaseMeterWindow();
            note.Text="Automatische Verfolgung pausiert und MFD-Lesen aus. Tor mittig anvisieren und Taste „Markieren“ drücken. Zurück über „Automatik fortsetzen“.";
        });
#if WINDOWS10_0_22621_0_OR_GREATER
        var button=new Button{Content="Rahmen ausblenden anfragen",Margin=new Thickness(4)};
        row.Children.Add(button);
        button.Click+=async (_,_)=>{
            button.IsEnabled=false;
            try{
                if(omitHangarBorder){
                    omitHangarBorder=false;
                    ReleaseWindow();
                    button.Content="Rahmen ausblenden anfragen";
                    note.Text="Bei der nächsten Aufnahme gilt der Windows-Standard.";
                    return;
                }
                if(!OperatingSystem.IsWindowsVersionAtLeast(10,0,20348)){
                    note.Text="Diese Windows-Version unterstützt keine randlose Aufnahme.";return;
                }
                var answer=await GraphicsCaptureAccess.RequestAccessAsync(GraphicsCaptureAccessKind.Borderless);
                if(closing)return;
                if(answer!=AppCapabilityAccessStatus.Allowed){
                    note.Text="Keine Windows-Freigabe. Der Rahmen bleibt sichtbar.";return;
                }
                omitHangarBorder=true;
                ReleaseWindow();
                button.Content="Rahmen wieder anzeigen";
                note.Text="Für diese Sitzung angefragt. Die Aufnahme bleibt aktiv. Andere Aufnahmeprogramme können den Rahmen erzwingen.";
            }catch(Exception){note.Text="Windows erlaubt die Anfrage hier nicht. Der Rahmen bleibt sichtbar.";}
            finally{button.IsEnabled=true;}
        };
#else
        Info23(panel,"Automatik ohne Rahmen erfordert das optionale Windows-Paket mit Systemfreigabe. Die normale Installation behält den Rahmen. „Ohne Aufnahme peilen“ pausiert zusätzlich das MFD-Lesen für diese Sitzung.");
#endif
    }
}
