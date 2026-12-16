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
	// Token: 0x0200018B RID: 395
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002\u3000\u3000O\u3002 : Form
	{
		// Token: 0x0600123E RID: 4670 RVA: 0x0006EFEF File Offset: 0x0006D1EF
		public o\u3002\u3000\u3000O\u3002()
		{
			base.FormClosing += this.O0_o.o00_.;
			base.Load += this.O_0.0.;
			this.o.o0oO. = new Stack<o\u3002\u3000\u3000O\u3002.Ooo>();
			this.O0_o.o00_.();
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0006F02C File Offset: 0x0006D22C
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

		// Token: 0x06001240 RID: 4672 RVA: 0x0006F06C File Offset: 0x0006D26C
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

		// Token: 0x06001241 RID: 4673 RVA: 0x0006F2DE File Offset: 0x0006D4DE
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x0006F2E6 File Offset: 0x0006D4E6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.OO0o0._. = A_0;
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x0006F2EF File Offset: 0x0006D4EF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0006F2F7 File Offset: 0x0006D4F7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO0o0._. = A_0;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x0006F300 File Offset: 0x0006D500
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.oOOo.;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x0006F308 File Offset: 0x0006D508
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.oOOo. = A_0;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0006F311 File Offset: 0x0006D511
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.OO0o0._.;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0006F31C File Offset: 0x0006D51C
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

		// Token: 0x06001249 RID: 4681
		[DllImport("user32")]
		private static extern bool AnimateWindow(IntPtr A_0, int A_1, int A_2);

		// Token: 0x0600124A RID: 4682 RVA: 0x0006F360 File Offset: 0x0006D560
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

		// Token: 0x0600124B RID: 4683 RVA: 0x0006F428 File Offset: 0x0006D628
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int x = Screen.PrimaryScreen.WorkingArea.Right - base.Width;
			int y = Screen.PrimaryScreen.WorkingArea.Bottom - base.Height;
			base.Location = new Point(x, y);
			o\u3002\u3000\u3000O\u3002.AnimateWindow(base.Handle, 1000, 393224);
			base.TopMost = true;
		}

		// Token: 0x0600124C RID: 4684 RVA: 0x0006F494 File Offset: 0x0006D694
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

		// Token: 0x0600124D RID: 4685 RVA: 0x0006F520 File Offset: 0x0006D720
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O0_o.o00_.().Enabled = false;
			base.Close();
		}

		// Token: 0x0400070F RID: 1807
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000710 RID: 1808
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x04000711 RID: 1809
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000712 RID: 1810
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000713 RID: 1811
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000714 RID: 1812
		private const int <<EMPTY_NAME>> = 2;

		// Token: 0x04000715 RID: 1813
		private const int <<EMPTY_NAME>> = 4;

		// Token: 0x04000716 RID: 1814
		private const int <<EMPTY_NAME>> = 8;

		// Token: 0x04000717 RID: 1815
		private const int <<EMPTY_NAME>> = 16;

		// Token: 0x04000718 RID: 1816
		private const int <<EMPTY_NAME>> = 65536;

		// Token: 0x04000719 RID: 1817
		private const int <<EMPTY_NAME>> = 131072;

		// Token: 0x0400071A RID: 1818
		private const int <<EMPTY_NAME>> = 262144;

		// Token: 0x0400071B RID: 1819
		private const int <<EMPTY_NAME>> = 524288;

		// Token: 0x0400071C RID: 1820
		private Stack<o\u3002\u3000\u3000O\u3002.Ooo> <<EMPTY_NAME>>;

		// Token: 0x0400071D RID: 1821
		private o\u3002\u3000\u3000O\u3002.Ooo <<EMPTY_NAME>>;

		// Token: 0x0200018C RID: 396
		private class Ooo
		{
			// Token: 0x0600124E RID: 4686 RVA: 0x0006F534 File Offset: 0x0006D734
			internal Ooo(string A_0, string A_1, int A_2, int A_3)
			{
				this.OOo000_O_o0._. = -1;
				this.o.o0oO. = A_0;
				this.OOo000_O_o0._. = A_1;
				this.o.o0oO. = A_2;
				this.OOo000_O_o0._. = A_3;
			}

			// Token: 0x0400071E RID: 1822
			internal string <<EMPTY_NAME>>;

			// Token: 0x0400071F RID: 1823
			internal string <<EMPTY_NAME>>;

			// Token: 0x04000720 RID: 1824
			internal int <<EMPTY_NAME>>;

			// Token: 0x04000721 RID: 1825
			internal int <<EMPTY_NAME>>;
		}
	}
}
