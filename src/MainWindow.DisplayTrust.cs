using System;
using System.Linq;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Clin.FlightAssist;
public partial class MainWindow
{
    readonly TextBlock trustInfo=LabelOps("");
    string TrustFile(IPAddress address)=>DisplayPath("local-issuer-"+address+".bin");

    void TrustSettings(Panel network)
    {
        var details=new Expander{Header=T("Android und iPad · Browser meldet „Nicht sicher“","Android and iPad · Browser shows “Not Secure”"),Foreground=ivory};
        var group=new StackPanel();details.Content=group;network.Children.Add(details);
        DeckNote(group,T("1 · Heimnetz stoppen und private PC-IP wählen. Bei einer Warnung keine Daten eingeben. Das eigene öffentliche Zertifikat speichern und über ein vertrauenswürdiges USB-Kabel aufs Tablet übertragen.",
            "1 · Stop LAN and choose the private PC IP. Do not enter data if warned. Save your own public certificate and transfer it by trusted USB cable."));
        var actions=new WrapPanel();group.Children.Add(actions);
        Cmd(actions,T("Android-Zertifikat speichern …","Save Android certificate …"),async()=>await SaveTabletTrust(true));
        Cmd(actions,T("iPad-Zertifikat speichern …","Save iPad certificate …"),async()=>await SaveTabletTrust(false));
        Cmd(actions,T("Datei prüfen …","Verify file …"),VerifyTabletFile);
        Cmd(actions,T("Standardzertifikat verwenden","Use default certificate"),ResetTabletTrust);
        group.Children.Add(trustInfo);
        DeckNote(group,T("2 · Den vollständigen SHA-256-Fingerabdruck des Stammzertifikats prüfen. Alternativ die übertragene Datei vom Tablet über USB in einen neuen Ordner zurückkopieren und mit „Datei prüfen“ vergleichen. Bei Abweichung oder fehlender Prüfung abbrechen. Das Vertrauen gilt geräteweit.",
            "2 · Check the full root SHA-256 fingerprint, or copy the transferred file back to a new folder via USB and select Verify file. If you cannot verify it or it differs, stop. Trust applies to the whole device."));
        DeckNote(group,T("3 · Android (z. B. T80) · In den Einstellungen nach „Zertifikat installieren“ suchen. Unter „Verschlüsselung und Anmeldedaten“ die Option „CA-Zertifikat“ auswählen und die geprüfte .crt-Datei öffnen. Die Menünamen variieren. Nur den eigenen Flight-Assist-Eintrag verwenden.",
            "3 · Android (e.g. T80) · Search settings for Install a certificate. Under Encryption & credentials select CA certificate and the verified .crt file. Labels may vary. Only trust your own Flight Assist entry."));
        DeckNote(group,T("3 · iPad · Eigenes .cer-Profil prüfen und installieren. Unter Einstellungen → Allgemein → Info → Zertifikatsvertrauenseinstellungen nur diesem Stammzertifikat vertrauen.",
            "3 · iPad · Inspect and install your .cer profile. In Settings → General → About → Certificate Trust Settings trust only that root."));
        DeckNote(group,T("4 · Heimnetz starten. Alten Tab schließen und die hier angezeigte HTTPS-Adresse neu öffnen. Erst ohne Warnung koppeln. Beim Entfernen auch das alte Zertifikat auf dem Tablet löschen.",
            "4 · Start LAN. Close the old tab and open the HTTPS address shown here. Only pair once the warning is gone. When retiring a certificate remove it from the tablet too."));
        displayAddress.SelectionChanged+=(_,_)=>trustInfo.Text="";
        PrivateView.Checked+=(_,_)=>trustInfo.Text="";
    }

    IPAddress? TrustAddress()
    {
        if(displayBusy||closing||!displaysOn||PrivateView.IsChecked==true)return null;
        if(displayServer!=null){trustInfo.Text="Zuerst „Heimnetz stoppen“ wählen.";return null;}
        try{
            if(displayAddress.SelectedItem is string addr&&PrivateInterfaces().Contains(addr)&&IPAddress.TryParse(addr,out var ip)&&DisplayAccess.Private(ip))return ip;
        }catch{trustInfo.Text="Netzwerkadapter neu laden und Adresse prüfen.";return null;}
        trustInfo.Text="Zuerst die private IPv4-Adresse dieses PCs auswählen.";return null;
    }
    static string TrustDescription(byte[] root)
    {
        using var cert=new X509Certificate2(root);
        var fp=DisplayIdentity.Fingerprint(root);
        return cert.GetNameInfo(X509NameType.SimpleName,false)+" · Stammzertifikat · SHA-256\n"+fp[..32]+"\n"+fp[32..];
    }
    static X509Certificate2 ReadTabletIdentity(string file,IPAddress ip,out byte[] root)
    {
        var bytes=ProtectedData.Unprotect(Convert.FromBase64String(File.ReadAllText(file)),null,DataProtectionScope.CurrentUser);
        try{return DisplayIdentity.Open(bytes,ip,out root);}
        finally{CryptographicOperations.ZeroMemory(bytes);}
    }
    void VerifyTabletFile()
    {
        if(TrustAddress() is not {} ip)return;
        var dialog=new Microsoft.Win32.OpenFileDialog{Title="Vom Tablet zurückkopiertes Stammzertifikat prüfen",
            Filter="Zertifikate|*.crt;*.cer",CheckFileExists=true};
        if(dialog.ShowDialog(this)!=true||!ip.Equals(TrustAddress()))return;
        try{
            if(!File.Exists(TrustFile(ip))){trustInfo.Text="Zuerst ein Zertifikat für diese IP speichern.";return;}
            using var server=ReadTabletIdentity(TrustFile(ip),ip,out var root);
            using var stream=File.OpenRead(dialog.FileName);
            trustInfo.Text=DisplayIdentity.MatchesFile(root,stream)?
                "Datei identisch mit dem öffentlichen Stammzertifikat für "+ip+". Nur diese geprüfte Datei verwenden.":
                "Falsche Datei. Nicht installieren. IP und Übertragung prüfen.";
        }catch{trustInfo.Text="Vergleich fehlgeschlagen. Nicht installieren.";}
    }
    async Task SaveTabletTrust(bool android)
    {
        if(TrustAddress() is not {} ip)return;
        string ext=android?".crt":".cer";
        var dialog=new Microsoft.Win32.SaveFileDialog{Title="Öffentliches Stammzertifikat für "+(android?"Android":"iPad"),DefaultExt=ext,
            Filter="Öffentliches Zertifikat|*"+ext,FileName="FlightAssist-"+ip+ext,AddExtension=true,OverwritePrompt=true};
        if(dialog.ShowDialog(this)!=true||!ip.Equals(TrustAddress()))return;
        if(!Path.GetExtension(dialog.FileName).Equals(ext,StringComparison.OrdinalIgnoreCase)){
            trustInfo.Text="Bitte als "+ext+" speichern.";return;
        }
        displayBusy=true;startDisplay.IsEnabled=displayAddress.IsEnabled=false;
        try{
            trustInfo.Text="Zertifikat wird geprüft …";
            var file=TrustFile(ip);
            byte[] root;
            if(File.Exists(file)){
                using var server=ReadTabletIdentity(file,ip,out root);
            }else{
                var bundle=await Task.Run(()=>DisplayIdentity.Create(ip));
                try{
                    if(!displaysOn||closing||PrivateView.IsChecked==true||displayAddress.SelectedItem as string!=ip.ToString()){
                        trustInfo.Text="Einrichtung abgebrochen. Adresse und Privatsphäre prüfen.";return;
                    }
                    using var server=DisplayIdentity.Open(bundle,ip,out root);
                    var encrypted=ProtectedData.Protect(bundle,null,DataProtectionScope.CurrentUser);
                    Directory.CreateDirectory(Path.GetDirectoryName(file)!);
                    if(File.Exists(file))throw new IOException("Zertifikat zwischenzeitlich eingerichtet. Erneut öffnen.");
                    // Commit the new identity only if the public file has been written.
                    File.WriteAllBytes(dialog.FileName,root);
                    Atomic(file,Convert.ToBase64String(encrypted));
                    trustInfo.Text=TrustDescription(root)+"\nGespeichert · Datei vor dem Installieren prüfen.";
                    return;
                }finally{CryptographicOperations.ZeroMemory(bundle);}
            }
            File.WriteAllBytes(dialog.FileName,root);
            trustInfo.Text=TrustDescription(root)+"\nDasselbe Zertifikat erneut gespeichert.";
        }catch(Exception e){trustInfo.Text="Zertifikat konnte nicht eingerichtet werden. "+e.Message;}
        finally{displayBusy=false;startDisplay.IsEnabled=displayAddress.IsEnabled=true;}
    }
    void ResetTabletTrust()
    {
        if(TrustAddress() is not {} ip)return;
        var file=TrustFile(ip);
        if(!File.Exists(file)){trustInfo.Text="Standardzertifikat ist bereits aktiv.";return;}
        if(MessageBox.Show(this,"Für "+ip+" das bisherige Standardzertifikat verwenden? Entferne anschließend das zugehörige Stammzertifikat auf allen betroffenen Geräten.",
            "Heimnetz",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
        if(!ip.Equals(TrustAddress()))return;
        try{File.Move(file,file+".retired",true);trustInfo.Text="Standard ausgewählt. Altes Zertifikat auf dem Tablet entfernen.";}
        catch(Exception e){trustInfo.Text=e.Message;}
    }
}
