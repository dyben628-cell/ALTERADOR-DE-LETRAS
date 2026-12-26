using System.IO;
using System.Speech.Synthesis;
using System.Text;
using System.Windows;
using System.Windows.Controls;
namespace AlteradorLetras;

public partial class MainWindow : Window
{
    readonly SpeechSynthesizer voice = new();
    public MainWindow() => InitializeComponent();

    void Run(object s, RoutedEventArgs e)
    {
        int level = Soft.IsChecked == true ? 1 : Strong.IsChecked == true ? 3 : 2;
        Output.Text = Engine.Transform(Input.Text, new(level, KeepSyl.IsChecked == true, KeepRhyme.IsChecked == true, KeepRep.IsChecked == true));
        Status.Text = Output.Text == Input.Text ? "No encontré cambios seguros con estas opciones." : "✅ Texto transformado. Revíselo antes de usarlo.";
    }
    void Count(object s, TextChangedEventArgs e)
    {
        if (CountIn != null) CountIn.Text = $"{Input.Text.Length}/5000";
        if (CountOut != null) CountOut.Text = Output.Text.Length.ToString();
    }
    void Try(Action action, string ok)
    {
        try { action(); Status.Text = ok; }
        catch (Exception ex) { MessageBox.Show(ex.Message, "No se pudo completar"); }
    }
    void Paste(object s, RoutedEventArgs e) => Try(Input.Paste, "Texto pegado.");
    void Clear(object s, RoutedEventArgs e) { Input.Clear(); Output.Clear(); voice.SpeakAsyncCancelAll(); }
    void Copy(object s, RoutedEventArgs e) { if (Output.Text != "") Try(() => Clipboard.SetText(Output.Text), "Copiado."); }
    void Listen(object s, RoutedEventArgs e) => Try(() =>
    {
        voice.SpeakAsyncCancelAll();
        var es = voice.GetInstalledVoices().FirstOrDefault(v => v.Enabled && v.VoiceInfo.Culture.TwoLetterISOLanguageName == "es");
        if (es != null) voice.SelectVoice(es.VoiceInfo.Name);
        voice.SpeakAsync(Output.Text);
    }, "Reproduciendo.");
    void Stop(object s, RoutedEventArgs e) => voice.SpeakAsyncCancelAll();
    void Save(object s, RoutedEventArgs e)
    {
        var d = new Microsoft.Win32.SaveFileDialog { Filter = "Texto (*.txt)|*.txt", FileName = "letra.txt" };
        if (d.ShowDialog() != true) return;
        Try(() => File.WriteAllText(d.FileName, $"TEXTO ORIGINAL\r\n{Input.Text}\r\n\r\nTEXTO ALTERADO\r\n{Output.Text}", Encoding.UTF8), "Guardado.");
    }
    void Home(object s, RoutedEventArgs e) => Input.Focus();
    void About(object s, RoutedEventArgs e) => MessageBox.Show("ALTERADOR DE LETRAS 1.0\nMUNDO ALTERNO CON IA\npor Joseph Tineo\n\nUse letras propias o con permiso.", "Acerca de");
}
