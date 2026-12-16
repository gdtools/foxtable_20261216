using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000198 RID: 408
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class o\u3002\u3000\u3000O\u3002 : Form
	{
		// Token: 0x06001344 RID: 4932 RVA: 0x00084423 File Offset: 0x00082623
		public o\u3002\u3000\u3000O\u3002()
		{
			base.FormClosing += this.O0_o.o00_.;
			base.Load += this.O_0.0.;
			this.o.o0oO. = new Stack<o\u3002\u3000\u3000O\u3002.Ooo>();
			this.O0_o.o00_.();
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00084460 File Offset: 0x00082660
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0000_OO0o_O.o. != null)
				{
					this.o0000_OO0o_O.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x000844A0 File Offset: 0x000826A0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0000_OO0o_O.o. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(o\u3002\u3000\u3000O\u3002));
			this.OO0o0._.(new ImageList(this.o0000_OO0o_O.o.));
			this.O.oOOo.(new Label());
			this.OO0o0._.(new Label());
			this.OO0o0._.(new Timer(this.o0000_OO0o_O.o.));
			base.SuspendLayout();
			this.O0_o.o00_.().ImageStream = (ImageListStreamer)componentResourceManager.GetObject("ImageList1.ImageStream");
			this.O0_o.o00_.().TransparentColor = Color.Transparent;
			this.O0_o.o00_.().Images.SetKeyName(0, "info");
			this.O0_o.o00_.().Images.SetKeyName(1, "OK");
			this.O0_o.o00_.().Images.SetKeyName(2, "alert");
			this.O0_o.o00_.().Images.SetKeyName(3, "error");
			this.O0_o.o00_.().Images.SetKeyName(4, "question");
			this.O0_o.o00_.().ImageIndex = 0;
			this.O0_o.o00_.().ImageList = this.O0_o.o00_.();
			this.O0_o.o00_.().Location = new Point(10, 24);
			this.O0_o.o00_.().Name = "lblIcon";
			this.O0_o.o00_.().Size = new Size(28, 28);
			this.O0_o.o00_.().TabIndex = 0;
			this.O_0.0.().Font = new Font("宋体", 10.5f, FontStyle.Regular, GraphicsUnit.Point, 134);
			this.O_0.0.().Location = new Point(50, 22);
			this.O_0.0.().Name = "lblMessage";
			this.O_0.0.().Size = new Size(237, 62);
			this.O_0.0.().TabIndex = 1;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.FromArgb(239, 246, 253);
			base.ClientSize = new Size(299, 93);
			base.Controls.Add(this.O_0.0.());
			base.Controls.Add(this.O0_o.o00_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.O.O.0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "信息";
			base.ResumeLayout(false);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00084712 File Offset: 0x00082912
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0008471A File Offset: 0x0008291A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.OO0o0._. = A_0;
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00084723 File Offset: 0x00082923
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0008472B File Offset: 0x0008292B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0o0._. = A_0;
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00084734 File Offset: 0x00082934
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.oOOo.;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0008473C File Offset: 0x0008293C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.oOOo. = A_0;
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x00084745 File Offset: 0x00082945
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x00084750 File Offset: 0x00082950
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.OO0o0._.);
			Timer oo0o0._. = this.OO0o0._.;
			if (oo0o0._. != null)
			{
				oo0o0._..Tick -= value;
			}
			this.OO0o0._. = A_0;
			oo0o0._. = this.OO0o0._.;
			if (oo0o0._. != null)
			{
				oo0o0._..Tick += value;
			}
		}

		// Token: 0x0600134F RID: 4943
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06001350 RID: 4944 RVA: 0x00084794 File Offset: 0x00082994
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.o.o0oO..Count > 0)
			{
				this.o0000_OO0o_O.o. = this.o.o0oO..Pop();
				this.O0_o.o00_.().ImageIndex = this.o0000_OO0o_O.o..o.o0oO.;
				this.O_0.0.().Text = this.o0000_OO0o_O.o..o.o0oO.;
				this.Text = this.o0000_OO0o_O.o..OOo000_O_o0._.;
				if (this.o0000_OO0o_O.o..OOo000_O_o0._. > 0)
				{
					this.O0_o.o00_.().Interval = this.o0000_OO0o_O.o..OOo000_O_o0._. * 1000;
					this.O0_o.o00_.().Enabled = true;
				}
				else
				{
					this.O0_o.o00_.().Enabled = false;
				}
				A_1.Cancel = true;
				return;
			}
			this.o0000_OO0o_O.o. = null;
			O00O0_oo_.OO.o0o. = null;
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x0008485C File Offset: 0x00082A5C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			o\u3002\u3000\u3000O\u3002.AnimateWindow(base.Handle, 1000, 393224);
			base.TopMost = true;
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000848C8 File Offset: 0x00082AC8
		internal void <<EMPTY_NAME>>(string A_0, string A_1, int A_2, int A_3)
		{
			if (this.o0000_OO0o_O.o. != null)
			{
				this.o.o0oO..Push(this.o0000_OO0o_O.o.);
			}
			this.o0000_OO0o_O.o. = new o\u3002\u3000\u3000O\u3002.Ooo(A_0, A_1, A_2, A_3);
			this.O0_o.o00_.().ImageIndex = A_2;
			this.O_0.0.().Text = A_0;
			this.Text = A_1;
			base.Show();
			if (A_3 > 0)
			{
				this.O0_o.o00_.().Interval = A_3 * 1000;
				this.O0_o.o00_.().Enabled = true;
				return;
			}
			this.O0_o.o00_.().Enabled = false;
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00084954 File Offset: 0x00082B54
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0_o.o00_.().Enabled = false;
			base.Close();
		}

		// Token: 0x04000783 RID: 1923
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000784 RID: 1924
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x04000785 RID: 1925
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000786 RID: 1926
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000787 RID: 1927
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000788 RID: 1928
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x04000789 RID: 1929
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x0400078A RID: 1930
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x0400078B RID: 1931
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x0400078C RID: 1932
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x0400078D RID: 1933
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x0400078E RID: 1934
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x0400078F RID: 1935
		private const int <<EMPTY_NAME>> = 524288;

		// Token: 0x04000790 RID: 1936
		private Stack<o\u3002\u3000\u3000O\u3002.Ooo> <<EMPTY_NAME>>;

		// Token: 0x04000791 RID: 1937
		private o\u3002\u3000\u3000O\u3002.Ooo <<EMPTY_NAME>>;

		// Token: 0x02000199 RID: 409
		private class Ooo
		{
			// Token: 0x06001354 RID: 4948 RVA: 0x00084968 File Offset: 0x00082B68
			internal Ooo(string A_0, string A_1, int A_2, int A_3)
			{
				this.OOo000_O_o0._. = -1;
				this.o.o0oO. = A_0;
				this.OOo000_O_o0._. = A_1;
				this.o.o0oO. = A_2;
				this.OOo000_O_o0._. = A_3;
			}

			// Token: 0x04000792 RID: 1938
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000793 RID: 1939
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000794 RID: 1940
			internal int <<EMPTY_NAME>>;

			// Token: 0x04000795 RID: 1941
			internal int <<EMPTY_NAME>>;
		}
	}
}
