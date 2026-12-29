using System;
using System.Threading;
using System.Windows;

namespace Clin.FlightAssist;
public partial class App : Application
{
    internal static string InstanceName=>@"Local\CLIN.FlightAssist."+System.Security.Principal.WindowsIdentity.GetCurrent().User!.Value;
    private Mutex? owner;
    private EventWaitHandle? activate;
    private RegisteredWaitHandle? listener;
    private bool acquired;
    private readonly System.Collections.Generic.List<(EventWaitHandle Signal,RegisteredWaitHandle Wait)> commands=new();
    protected override void OnStartup(StartupEventArgs e)
    {
        if(e.Args.Length>0&&e.Args[0]==UpdateInstaller.Switch)
        {
#if CLIN_DESKTOP_TRIAL
            Shutdown(2);
#else
            Shutdown(UpdateInstaller.Run(e.Args));
#endif
            return;
        }
        var name=InstanceName;
        if(e.Args.Length>0&&e.Args[0] is ("--clin" or "--flight-assist"))
        {
            int result=1;
            if(Companion.Command(e.Args) is string command)
            {
                try
                {
                    if(EventWaitHandle.TryOpenExisting(name+".CLIN."+command,out var signal))
                    {
                        using(signal)signal.Set();
                        result=0;
                    }
                }
                catch(UnauthorizedAccessException){}
            }
            Shutdown(result);
            return;
        }
        activate=new EventWaitHandle(false,EventResetMode.AutoReset,name+".Activate");
        owner=new Mutex(false,name+".Single");
        try { acquired=owner.WaitOne(0); }
        catch(AbandonedMutexException){ acquired=true; }
        if(!acquired)
        {
            activate.Set();
            Shutdown();
            return;
        }
        // WPF rejects a null StartupUri. Only the primary UI instance needs one.
        StartupUri=new Uri("MainWindow.xaml",UriKind.Relative);
        base.OnStartup(e);
        // Keep a simultaneous second launch pending until the main window exists.
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle,new Action(()=>{
            if(activate==null)return;
            foreach(string command in Companion.Commands)
            {
                try
                {
                    var signal=new EventWaitHandle(false,EventResetMode.AutoReset,name+".CLIN."+command);
                    var wait=ThreadPool.RegisterWaitForSingleObject(signal,(_,_)=>{
                        Dispatcher.BeginInvoke(new Action(()=>{
                            if(MainWindow is MainWindow window)window.CompanionCommand(command);
                        }));
                    },null,Timeout.Infinite,false);
                    commands.Add((signal,wait));
                }
                catch(UnauthorizedAccessException){}
            }
            listener=ThreadPool.RegisterWaitForSingleObject(activate,(_,_)=>{
                Dispatcher.BeginInvoke(new Action(()=>{
                    if(MainWindow is MainWindow window)window.ShowWindow();
                }));
            },null,Timeout.Infinite,false);
        }));
    }
    protected override void OnExit(ExitEventArgs e)
    {
        foreach(var entry in commands){entry.Wait.Unregister(null!);entry.Signal.Dispose();}
        listener?.Unregister(null!);
        activate?.Dispose();activate=null;
        if(acquired)owner!.ReleaseMutex();
        owner?.Dispose();
        base.OnExit(e);
    }
}
