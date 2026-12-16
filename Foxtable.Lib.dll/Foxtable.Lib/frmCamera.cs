using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200000B RID: 11
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class frmCamera : Form
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002287 File Offset: 0x00000487
		public frmCamera()
		{
			base.FormClosing += this.Form1_FormClosing;
			base.Load += this.Form1_Load;
			this.iDevice = 0;
			this.InitializeComponent();
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0000265B File Offset: 0x0000085B
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002664 File Offset: 0x00000864
		internal virtual Button btnCam
		{
			[CompilerGenerated]
			get
			{
				return this._btnCam;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnCam_Click);
				Button btnCam = this._btnCam;
				if (btnCam != null)
				{
					btnCam.Click -= value2;
				}
				this._btnCam = value;
				btnCam = this._btnCam;
				if (btnCam != null)
				{
					btnCam.Click += value2;
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000026A7 File Offset: 0x000008A7
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000026B0 File Offset: 0x000008B0
		internal virtual Button btnOK
		{
			[CompilerGenerated]
			get
			{
				return this._btnOK;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnOK_Click);
				Button btnOK = this._btnOK;
				if (btnOK != null)
				{
					btnOK.Click -= value2;
				}
				this._btnOK = value;
				btnOK = this._btnOK;
				if (btnOK != null)
				{
					btnOK.Click += value2;
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026F3 File Offset: 0x000008F3
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000026FC File Offset: 0x000008FC
		internal virtual Button btnCancel
		{
			[CompilerGenerated]
			get
			{
				return this._btnCancel;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.btnCancel_Click);
				Button btnCancel = this._btnCancel;
				if (btnCancel != null)
				{
					btnCancel.Click -= value2;
				}
				this._btnCancel = value;
				btnCancel = this._btnCancel;
				if (btnCancel != null)
				{
					btnCancel.Click += value2;
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000273F File Offset: 0x0000093F
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002748 File Offset: 0x00000948
		internal virtual Button btnProperty
		{
			[CompilerGenerated]
			get
			{
				return this._btnProperty;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				Button btnProperty = this._btnProperty;
				if (btnProperty != null)
				{
					btnProperty.Click -= value2;
				}
				this._btnProperty = value;
				btnProperty = this._btnProperty;
				if (btnProperty != null)
				{
					btnProperty.Click += value2;
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000278B File Offset: 0x0000098B
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002793 File Offset: 0x00000993
		public virtual PictureBox picCapture { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x0600002C RID: 44
		[DllImport("user32", CharSet = CharSet.Ansi, EntryPoint = "SendMessageA", ExactSpelling = true, SetLastError = true)]
		public static extern int SendMessage(int hwnd, int wMsg, int wParam, object lParam);

		// Token: 0x0600002D RID: 45
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern int SetWindowPos(int hwnd, int hWndInsertAfter, int x, int y, int cx, int cy, int wFlags);

		// Token: 0x0600002E RID: 46
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern bool DestroyWindow(int hndw);

		// Token: 0x0600002F RID: 47
		[DllImport("avicap32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern int capCreateCaptureWindowA([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpszWindowName, int dwStyle, int x, int y, int nWidth, short nHeight, int hWndParent, int nID);

		// Token: 0x06000030 RID: 48
		[DllImport("avicap32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		public static extern bool capGetDriverDescriptionA(short wDriver, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpszName, int cbName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpszVer, int cbVer);

		// Token: 0x06000031 RID: 49 RVA: 0x0000279C File Offset: 0x0000099C
		private void OpenPreviewWindow()
		{
			int height = this.picCapture.Height;
			int width = this.picCapture.Width;
			this.btnCam.Enabled = false;
			string text = Conversions.ToString(this.iDevice);
			this.hHwnd = frmCamera.capCreateCaptureWindowA(ref text, 1342177280, 0, 0, 640, 480, this.picCapture.Handle.ToInt32(), 0);
			frmCamera.SendMessage(this.hHwnd, 1034, this.iDevice, 0);
			if (frmCamera.SendMessage(this.hHwnd, 1034, this.iDevice, 0) != 0)
			{
				frmCamera.SendMessage(this.hHwnd, 1077, -1, 0);
				frmCamera.SendMessage(this.hHwnd, 1076, 32, 0);
				frmCamera.SendMessage(this.hHwnd, 1074, -1, 0);
				frmCamera.SetWindowPos(this.hHwnd, 1, 0, 0, this.picCapture.Width, this.picCapture.Height, 6);
				this.btnCam.Text = "照相";
				this.btnProperty.Enabled = true;
			}
			else
			{
				frmCamera.DestroyWindow(this.hHwnd);
				this.btnCam.Text = "重来";
				this.btnProperty.Enabled = false;
			}
			this.btnOK.Enabled = false;
			this.btnCam.Enabled = true;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000291C File Offset: 0x00000B1C
		private void ClosePreviewWindow()
		{
			this.btnCam.Text = "重来";
			this.btnProperty.Enabled = false;
			frmCamera.SendMessage(this.hHwnd, 1035, this.iDevice, 0);
			frmCamera.DestroyWindow(this.hHwnd);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000296E File Offset: 0x00000B6E
		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.ClosePreviewWindow();
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002976 File Offset: 0x00000B76
		private void Form1_Load(object sender, EventArgs e)
		{
			this.OpenPreviewWindow();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002980 File Offset: 0x00000B80
		private void btnCam_Click(object sender, EventArgs e)
		{
			if (Operators.CompareString(this.btnCam.Text, "照相", true) == 0)
			{
				new SaveFileDialog();
				frmCamera.SendMessage(this.hHwnd, 1054, 0, 0);
				IDataObject dataObject = Clipboard.GetDataObject();
				if (dataObject.GetDataPresent(typeof(Bitmap)))
				{
					Image image = (Image)dataObject.GetData(typeof(Bitmap));
					this.ClosePreviewWindow();
					this.picCapture.Image = image;
					this.btnOK.Enabled = true;
					return;
				}
			}
			else
			{
				this.OpenPreviewWindow();
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A16 File Offset: 0x00000C16
		private void btnOK_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002A1F File Offset: 0x00000C1F
		private void btnCancel_Click(object sender, EventArgs e)
		{
			this.ClosePreviewWindow();
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002A2E File Offset: 0x00000C2E
		private void Button1_Click(object sender, EventArgs e)
		{
			frmCamera.SendMessage(this.hHwnd, 1065, 0, 0);
		}

		// Token: 0x0400001C RID: 28
		private const short WM_CAP = 1024;

		// Token: 0x0400001D RID: 29
		private const int WM_CAP_DRIVER_CONNECT = 1034;

		// Token: 0x0400001E RID: 30
		private const int WM_CAP_DRIVER_DISCONNECT = 1035;

		// Token: 0x0400001F RID: 31
		private const int WM_CAP_EDIT_COPY = 1054;

		// Token: 0x04000020 RID: 32
		private const int WM_CAP_SET_PREVIEW = 1074;

		// Token: 0x04000021 RID: 33
		private const int WM_CAP_SET_PREVIEWRATE = 1076;

		// Token: 0x04000022 RID: 34
		private const int WM_CAP_SET_SCALE = 1077;

		// Token: 0x04000023 RID: 35
		private const int WM_CAP_DLG_VIDEOFORMAT = 1065;

		// Token: 0x04000024 RID: 36
		private const int WS_CHILD = 1073741824;

		// Token: 0x04000025 RID: 37
		private const int WS_VISIBLE = 268435456;

		// Token: 0x04000026 RID: 38
		private const short SWP_NOMOVE = 2;

		// Token: 0x04000027 RID: 39
		private const short SWP_NOSIZE = 1;

		// Token: 0x04000028 RID: 40
		private const short SWP_NOZORDER = 4;

		// Token: 0x04000029 RID: 41
		private const short HWND_BOTTOM = 1;

		// Token: 0x0400002A RID: 42
		private int iDevice;

		// Token: 0x0400002B RID: 43
		private int hHwnd;
	}
}
