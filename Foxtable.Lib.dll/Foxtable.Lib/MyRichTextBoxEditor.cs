using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000039 RID: 57
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MyRichTextBoxEditor : RichTextBox
	{
		// Token: 0x0600009D RID: 157
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		private static extern int GetScrollPos(IntPtr hwnd, int nBar);

		// Token: 0x0600009E RID: 158
		[DllImport("user32.dll", CharSet = CharSet.Ansi, EntryPoint = "SendMessageW", ExactSpelling = true, SetLastError = true)]
		public static extern int SendMessage(IntPtr hWnd, int msg, int wParam, ref Point lParam);

		// Token: 0x0600009F RID: 159 RVA: 0x00005280 File Offset: 0x00003480
		public MyRichTextBoxEditor()
		{
			this.DoubleBuffered = true;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005290 File Offset: 0x00003490
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x000052BE File Offset: 0x000034BE
		public Point ScrollPosition
		{
			get
			{
				int scrollPos = MyRichTextBoxEditor.GetScrollPos(base.Handle, 0);
				int scrollPos2 = MyRichTextBoxEditor.GetScrollPos(base.Handle, 1);
				return new Point(scrollPos, scrollPos2);
			}
			set
			{
				MyRichTextBoxEditor.SendMessage(base.Handle, 1246, 0, ref value);
			}
		}

		// Token: 0x04000171 RID: 369
		private const int WM_USER = 1024;

		// Token: 0x04000172 RID: 370
		private const int EM_SETSCROLLPOS = 1246;

		// Token: 0x04000173 RID: 371
		private const int WM_HSCROLL = 276;

		// Token: 0x04000174 RID: 372
		private const int WM_VSCROLL = 277;

		// Token: 0x04000175 RID: 373
		private const int SBS_HORZ = 0;

		// Token: 0x04000176 RID: 374
		private const int SBS_VERT = 1;
	}
}
