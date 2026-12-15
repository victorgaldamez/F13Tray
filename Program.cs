using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace F13Tray;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApp());
    }
}

internal sealed class TrayApp : ApplicationContext
{
    private readonly NotifyIcon tray;
    private readonly System.Windows.Forms.Timer timer;
    private readonly ToolStripMenuItem toggle;
    private readonly Icon greenIcon;
    private readonly Icon redIcon;
    private bool active = true;

    public TrayApp()
    {
        greenIcon = CircleIcon(Color.LimeGreen);
        redIcon = CircleIcon(Color.Red);
        toggle = new ToolStripMenuItem("Pausar F13", null, (_, _) => Toggle());
        var menu = new ContextMenuStrip();
        menu.Items.Add(toggle);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Salir", null, (_, _) => ExitThread());

        tray = new NotifyIcon
        {
            Icon = greenIcon,
            Text = "F13 activa (cada 60 segundos)",
            ContextMenuStrip = menu,
            Visible = true
        };
        tray.DoubleClick += (_, _) => Toggle();

        timer = new System.Windows.Forms.Timer { Interval = 60_000 };
        timer.Tick += (_, _) => SendF13();
        timer.Start();
        SendF13();
    }

    private void SendF13()
    {
        if (!active) return;
        try
        {
            SendKeys.SendWait("{F13}");
            tray.Icon = greenIcon;
            tray.Text = "F13 activa (cada 60 segundos)";
        }
        catch (Exception)
        {
            active = false;
            timer.Stop();
            UpdateStatus();
            tray.Text = "F13 detenida: error al enviar tecla";
        }
    }

    private void Toggle()
    {
        active = !active;
        if (active)
        {
            timer.Start();
            SendF13();
        }
        else timer.Stop();
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        tray.Icon = active ? greenIcon : redIcon;
        tray.Text = active ? "F13 activa (cada 60 segundos)" : "F13 pausada";
        toggle.Text = active ? "Pausar F13" : "Activar F13";
    }

    private static Icon CircleIcon(Color color)
    {
        using var bitmap = new Bitmap(32, 32);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.Transparent);
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(color);
            graphics.FillEllipse(brush, 3, 3, 26, 26);
        }
        IntPtr handle = bitmap.GetHicon();
        try { using var temp = Icon.FromHandle(handle); return (Icon)temp.Clone(); }
        finally { DestroyIcon(handle); }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr handle);

    protected override void ExitThreadCore()
    {
        timer.Stop();
        timer.Dispose();
        tray.Visible = false;
        tray.Dispose();
        greenIcon.Dispose();
        redIcon.Dispose();
        base.ExitThreadCore();
    }
}
