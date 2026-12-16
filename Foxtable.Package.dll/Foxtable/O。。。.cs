using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200018F RID: 399
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class O\u3002\u3002\u3002 : Form
	{
		// Token: 0x06001265 RID: 4709 RVA: 0x0006FF64 File Offset: 0x0006E164
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOoo_O_O.O__o. != null)
				{
					this.oOoo_O_O.O__o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x0006FFA4 File Offset: 0x0006E1A4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(261, 98);
			base.ControlBox = false;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Name = "Forms";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "文件传输状态";
			base.ResumeLayout(false);
		}

		// Token: 0x06001267 RID: 4711
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06001268 RID: 4712 RVA: 0x00070020 File Offset: 0x0006E220
		internal void <<EMPTY_NAME>>(Control A_0)
		{
			base.SuspendLayout();
			A_0.Width = base.ClientSize.Width;
			A_0.Height = 96;
			A_0.Top = base.Controls.Count * 96;
			A_0.Left = 0;
			base.Controls.Add(A_0);
			if (base.Controls.Count > 1)
			{
				base.Height += 96;
				base.Top -= 96;
			}
			base.ResumeLayout();
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x000700A8 File Offset: 0x0006E2A8
		internal void <<EMPTY_NAME>>(Control A_0)
		{
			int top = A_0.Top;
			base.Controls.Remove(A_0);
			if (base.Controls.Count > 0)
			{
				base.SuspendLayout();
				try
				{
					foreach (object obj in base.Controls)
					{
						Control control = (Control)obj;
						if (control.Top > top)
						{
							control.Top -= 96;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				base.Height -= 96;
				base.Top += 96;
				base.ResumeLayout();
				return;
			}
			base.Close();
			this.oOoo_O_O.O__o..oOo_o____o.o. = null;
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00070174 File Offset: 0x0006E374
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			O\u3002\u3002\u3002.AnimateWindow(base.Handle, 300, 393224);
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x000701D8 File Offset: 0x0006E3D8
		public O\u3002\u3002\u3002(IMClient A_0)
		{
			base.Load += this.O_O0Oo0Oo0o.oo.;
			this.O_O0Oo0Oo0o.oo.();
			this.oOoo_O_O.O__o. = A_0;
			base.TopMost = true;
		}

		// Token: 0x04000740 RID: 1856
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000741 RID: 1857
		private const int <<EMPTY_NAME>> = 1;

		// Token: 0x04000742 RID: 1858
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x04000743 RID: 1859
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x04000744 RID: 1860
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x04000745 RID: 1861
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x04000746 RID: 1862
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x04000747 RID: 1863
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x04000748 RID: 1864
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x04000749 RID: 1865
		private const int <<EMPTY_NAME>> = 524288;

		// Token: 0x0400074A RID: 1866
		private IMClient <<EMPTY_NAME>>;
	}
}
