using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200006B RID: 107
	internal partial class o_O_O00O0O_o : Form
	{
		// Token: 0x06000397 RID: 919 RVA: 0x0000C147 File Offset: 0x0000A347
		public o_O_O00O0O_o()
		{
			base.Load += this.oOo0O0O_.0.;
			base.FormClosing += this.oOo0O0O_.0.;
			base.ShowInTaskbar = false;
			base.TopMost = true;
		}

		// Token: 0x06000398 RID: 920
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06000399 RID: 921 RVA: 0x0000C184 File Offset: 0x0000A384
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			o_O_O00O0O_o.AnimateWindow(base.Handle, 1000, 393224);
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
		}

		// Token: 0x040000BD RID: 189
		private const int <<EMPTY_NAME>> = 1;

		// Token: 0x040000BE RID: 190
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x040000BF RID: 191
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x040000C0 RID: 192
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x040000C1 RID: 193
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x040000C2 RID: 194
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x040000C3 RID: 195
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x040000C4 RID: 196
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x040000C5 RID: 197
		private const int <<EMPTY_NAME>> = 524288;
	}
}
