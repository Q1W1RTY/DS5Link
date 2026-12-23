using System.IO;
using System.Text.Json;
using Avalonia.Media.Imaging;
namespace DS5Link;
internal static class MigrationQa
{
 internal static async Task Run(MainWindow main){
  var report=new System.Collections.Generic.List<string>();
  var folder=Environment.GetEnvironmentVariable("DS5LINK_QA_OUTPUT")??Path.Combine(AppContext.BaseDirectory,"ui-qa");Directory.CreateDirectory(folder);
  try{
   await Task.Delay(100);
   main.WindowState=WindowState.Minimized;
   await Task.Delay(50);
   if(main.IsVisible)throw new Exception("Minimized window did not hide");
   main.Open();
   if(!main.IsVisible || main.WindowState!=WindowState.Normal)throw new Exception("Minimized window did not reopen");
   main.Hide();
   main.Open();
   if(!main.IsVisible)throw new Exception("Hidden window did not reopen");
   report.Add("Minimized and hidden window restore");
   foreach(var weight in new[]{FontWeight.Normal,FontWeight.Medium,FontWeight.SemiBold,FontWeight.Bold}){
    var glyph=new Typeface(main.FontFamily,FontStyle.Normal,weight).GlyphTypeface;
    if(!glyph.FamilyName.Contains("Geologica"))throw new Exception("Unexpected font: "+glyph.FamilyName);
    report.Add("Geologica "+weight);
   }
   foreach(var level in new int?[]{null,0,10,20,50,85,100})foreach(bool charging in new[]{false,true}){
    main.Display(new BridgeState{State="Active",Enabled=true,BatteryPercent=level,Charging=charging});
    if(main.FindControl<BatteryGauge>("BatteryIndicator")!.Level!=level)throw new Exception("Battery level mismatch");
   }
   report.Add("Battery: unknown, 0, 10, 20, 50, 85, 100; charging on/off");
   foreach(var state in new[]{"Active","Paused","Error","Wired","Conflict","Stopping","Connecting"})foreach(var mode in new[]{"ps5","xbox"}){
    main.Display(new BridgeState{State=state,Mode=mode,Enabled=state!="Paused"});
    if(state!="Active" && main.FindControl<TextBlock>("EmuTitle")!.Text==L.T("Эмуляция включена"))throw new Exception("False active state");
   }
   report.Add("14 controller state/mode combinations");
   main.Display(new BridgeState{LogLines=["old event"]},true);
   main.Display(new BridgeState());
   if(main.FindControl<ItemsControl>("EventList")!.ItemCount!=1)throw new Exception("Polling cleared diagnostics");
   main.Display(new BridgeState(),true);
   if(main.FindControl<ItemsControl>("EventList")!.ItemCount!=0)throw new Exception("Empty diagnostics retained stale events");
   report.Add("Diagnostics persist across polls and clear on an empty log");
   main.Display(new BridgeState{State="Active",Enabled=true,BatteryPercent=85,Charging=true});
   await Task.Delay(100);
   var appSettingsButton=main.FindControl<Button>("AppSettingsButton")!;
   var appSettingsPanel=main.FindControl<StackPanel>("AppSettingsPanel")!;
   if(appSettingsPanel.IsVisible)throw new Exception("App settings should start collapsed");
   if(((SolidColorBrush)Application.Current!.Resources["ShellFrameBrush"]!).Color!=Color.Parse("#18181B"))
    throw new Exception("Dark window backdrop must have the original RGB without built-in transparency");
   Capture(main,Path.Combine(folder,"main-active.png"));
   main.SetDiagnosticsOpen(true);
   if(!appSettingsPanel.IsVisible)throw new Exception("Direct diagnostics did not reveal the settings group");
   main.SetDiagnosticsOpen(false);
   appSettingsButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   if(appSettingsPanel.IsVisible)throw new Exception("App settings did not collapse");
   appSettingsButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   report.Add("Original dark colors and collapsed app settings with direct diagnostics access");
   main.Display(new BridgeState{State="Paused",ReasonCode="emulation_paused",AutoDisconnectEnabled=true,IdlePolicy=new(1,5,15,false)});
   main.FindControl<Button>("IdlePolicyExpander")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   await Task.Delay(50);
   if(!main.FindControl<StackPanel>("IdlePolicyPanel")!.IsVisible ||
      main.FindControl<Button>("IdleSave")!.IsVisible ||
      main.FindControl<Button>("ConnectionActionButton")!.IsVisible)
    throw new Exception("Idle policy panel shows redundant actions");
   Capture(main,Path.Combine(folder,"main.png"));
   main.FindControl<Button>("IdlePolicyExpander")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   report.Add("Idle settings disclosure and automatic save controls");
   main.FindControl<Button>("InputSettingsButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   await Task.Delay(100);
   var window=DesktopLifetime.Current.Windows.OfType<InputSettingsWindow>().Single();
   var tabs=window.FindControl<TabControl>("SettingsTabs")!;
   if(tabs.ItemCount!=6)throw new Exception("Missing settings tabs");
   for(int i=0;i<tabs.ItemCount;i++){
    tabs.SelectedIndex=i;await Task.Delay(80);
    var content=(Control)((TabItem)tabs.Items[i]!).Content!;
    if(content.Bounds.Width<=0 || content.Bounds.Height<=0)throw new Exception("Empty tab");
    Capture(window,Path.Combine(folder,"settings-"+i+".png"));
   }
   report.Add("All six real settings pages initialized and rendered");
   main.FindControl<Button>("AppearanceButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   if(!main.FindControl<StackPanel>("AppearancePanel")!.IsVisible)throw new Exception("Appearance panel did not open");
   var theme=main.FindControl<ComboBox>("AppearanceThemePicker")!;
   var opacity=main.FindControl<Slider>("AppearanceOpacity")!;
   if(theme.SelectedIndex!=0 || opacity.Value!=94)throw new Exception("Default appearance changed");
   tabs.SelectedIndex=4;
   foreach(var (name,index) in new[]{("dark",0),("light",1),("gradient",2)}){
    theme.SelectedIndex=index;await Task.Delay(100);
    var expected=index==1?ThemeVariant.Light:ThemeVariant.Dark;
    if(main.ActualThemeVariant!=expected || window.ActualThemeVariant!=expected)throw new Exception("Theme did not reach both windows");
    Capture(main,Path.Combine(folder,"appearance-"+name+".png"));
    Capture(window,Path.Combine(folder,"lighting-"+name+".png"));
   }
   opacity.Value=82;
   if(Math.Abs(main.Opacity-.82)>.001 || Math.Abs(window.Opacity-.82)>.001)throw new Exception("Opacity did not reach both windows");
   await Task.Delay(100);
   Capture(main,Path.Combine(folder,"appearance-transparent.png"));
   opacity.Value=100;theme.SelectedIndex=0;
   await Task.Delay(100);
   Capture(main,Path.Combine(folder,"appearance-opaque.png"));
   Capture(window,Path.Combine(folder,"lighting-opaque.png"));
   var legacy=JsonSerializer.Deserialize<Settings>("{\"SchemaVersion\":1,\"Language\":\"en\"}")!;
   var saved=JsonSerializer.Deserialize<Settings>(JsonSerializer.Serialize(new Settings{Theme="gradient",WindowOpacity=89}))!;
   if(legacy.PreferredTheme!=AppearanceTheme.Dark || legacy.NormalizedOpacity!=94 ||
      saved.PreferredTheme!=AppearanceTheme.Gradient || saved.NormalizedOpacity!=89 ||
      new Settings{Theme="unknown",WindowOpacity=3}.NormalizedOpacity!=75)
    throw new Exception("Appearance preferences are not backward-compatible");
   report.Add("Appearance: three themes, live opacity in both windows, default and saved settings");
   var audioDevice=window.FindControl<ComboBox>("AudioDevice")!;
   var defaultAudio=new AudioOutputDevice("","Default");
   var explicitAudio=new AudioOutputDevice("test-audio-device","Test device");
   var gameAudio=new AudioOutputDevice(AudioReactiveCapture.GameSource,"Game audio");
   audioDevice.ItemsSource=new[]{defaultAudio,explicitAudio,gameAudio};
   foreach(var source in new[]{explicitAudio,gameAudio}){
    audioDevice.SelectedItem=source;
    window.FindControl<Button>("ResetEffectsButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    if(!ReferenceEquals(audioDevice.SelectedItem,defaultAudio))
     throw new Exception("Reset effects retained the previous audio source");
   }
   report.Add("Effects reset restores the default audio source");
   window.SetAudioDevices(AudioReactiveCapture.StandardSources(),explicitAudio.Id);
   if((audioDevice.SelectedItem as AudioOutputDevice)?.Id!=explicitAudio.Id)
    throw new Exception("Unavailable endpoint was lost");
   window.SetAudioDevices(AudioReactiveCapture.StandardSources(),gameAudio.Id);
   if((audioDevice.SelectedItem as AudioOutputDevice)?.Id!=gameAudio.Id || audioDevice.ItemCount!=2)
    throw new Exception("Previous profile's endpoint leaked into fallback devices");
   report.Add("Audio selection survives missing endpoints and profile changes");
   var sample=new InputPreview{Enabled=true,AgeMs=5,LeftX=180,LeftY=130,RightX=128,RightY=200};window.SetPreview(sample);
   if(!window.FindControl<StickView>("LeftVisual")!.HasSample)throw new Exception("Input preview missing");
   window.SetPreview(new InputPreview{AgeMs=1000});
   if(window.FindControl<StickView>("LeftVisual")!.HasSample)throw new Exception("Stale input retained");
   report.Add("Fresh and stale input samples");
   for(int key=0;key<256;key++){
    var binding=new KeyBinding(key,0);if(binding.Valid && KeyInterop.VirtualKeyFromKey(KeyInterop.KeyFromVirtualKey(key))!=key)throw new Exception("Keyboard mapping failed "+key);
   }
   report.Add("Virtual-key round trips for every supported binding");
   tabs.SelectedIndex=1;
   await Task.Delay(80);
   var bindingButton=window.FindControl<Button>("SelectedBindingButton")!;
   foreach(var key in new[]{Key.Enter,Key.Space,Key.Tab,Key.Left}){
    bindingButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    bindingButton.RaiseEvent(new KeyEventArgs{RoutedEvent=InputElement.KeyDownEvent,Key=key});
    if(!Equals(bindingButton.Content,new KeyBinding(KeyInterop.VirtualKeyFromKey(key),0).Label))
     throw new Exception("Focused button consumed binding "+key);
   }
   report.Add("Focused button captures Enter, Space, Tab and navigation keys");
   window.Close();
   InputProfile? flushed=null;
   var draft=new InputSettingsWindow(new(),p=>{flushed=p;return Task.CompletedTask;});
   draft.FindControl<Slider>("LeftDeadzone")!.Value=13;
   if(!await draft.PrepareForClose() || flushed?.Options.LeftDeadzone!=13)
    throw new Exception("Closing before debounce lost the last edit");
   draft.Close();
   bool failSave=true;
   var failedDraft=new InputSettingsWindow(new(),p=>{
    if(failSave)throw new IOException("test save failure");
    flushed=p;return Task.CompletedTask;
   });
   failedDraft.FindControl<Slider>("RightDeadzone")!.Value=8;
   if(await failedDraft.PrepareForClose() || !failedDraft.IsEnabled)
    throw new Exception("Failed save allowed shutdown or locked the editor");
   failSave=false;
   if(!await failedDraft.PrepareForClose() || flushed?.Options.RightDeadzone!=8)
    throw new Exception("Retry lost the failed draft");
   failedDraft.Close();
   report.Add("Closing flushes pending settings and preserves a failed draft");
   L.SetLanguage("en");var english=new MainWindow(true);english.Show();await Task.Delay(80);var settings=english.CreateInputSettingsWindow();settings.Show(english);await Task.Delay(80);
   if(!settings.FindControl<TabItem>("AudioTab")!.GetValue(AutomationProperties.NameProperty)!.Contains("Audio"))throw new Exception("English localization missing");
   settings.Close();english.Hide();L.SetLanguage("ru");report.Add("RU and EN windows");
   File.WriteAllText(Path.Combine(folder,"report.json"),JsonSerializer.Serialize(new{ok=true,checks=report}));
   DesktopLifetime.Current.Shutdown(0);
  }catch(Exception ex){File.WriteAllText(Path.Combine(folder,"report.json"),JsonSerializer.Serialize(new{ok=false,error=ex.ToString(),checks=report}));DesktopLifetime.Current.Shutdown(1);}
 }
 static void Capture(Window window,string path){using var image=new RenderTargetBitmap(new PixelSize((int)window.Bounds.Width,(int)window.Bounds.Height),new Vector(96,96));image.Render(window);image.Save(path,PngBitmapEncoderOptions.Default);}
}
