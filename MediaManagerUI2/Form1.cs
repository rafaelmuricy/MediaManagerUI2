using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace MediaManagerUI2;

public partial class Form1 : Form
{
    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_TOOLWINDOW = 0x80;

            CreateParams cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOOLWINDOW;
            return cp;
        }
    }
    public Form1()
    {
        InitializeComponent();

        string deviceName = Media.ChangeSelectedAudioDevice();
        label1.Text = "Device selected: \n" + deviceName;
        ResizeAndPosition();
        SetOpacityToZeroAndClose();
    }

    

    public void RoundBorder(int radius)
    {
        GraphicsPath path = new();
        path.StartFigure();

        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, this.Height - radius, radius, radius, 90, 90);

        path.CloseFigure();

        this.Region = new Region(path);
    }


    void SetOpacityToZeroAndClose()
    {
        Task.Run(async () =>
        {
            await Task.Delay(2000);

            while (Opacity > 0)
            {
                Invoke(() => { Opacity -= 0.05; });
                await Task.Delay(50);
            }
            Invoke(Close);
        });
    }

    public void ResizeAndPosition()
    {
        this.Width = label1.Width + 30;
        this.Height = label1.Height + 18;


        //move
        int screenWidth = Screen.PrimaryScreen?.Bounds.Width ?? 0;
        int screenHeight = Screen.PrimaryScreen?.Bounds.Height ?? 0;

        int offset = 10;

        this.Location = new Point(screenWidth - Width - offset, screenHeight - Height - offset);
    }

    

    static readonly IntPtr HWND_TOPMOST = new(-1);
    const uint SWP_NOMOVE = 0x0002;
    const uint SWP_NOSIZE = 0x0001;

    private void Form1_Load(object sender, EventArgs e)
    {
        RoundBorder(20);
        ExternalMethods.SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
    }
}
