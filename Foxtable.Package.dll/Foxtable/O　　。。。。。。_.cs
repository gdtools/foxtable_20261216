using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002C8 RID: 712
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3000\u3002\u3002\u3002\u3002\u3002\u3002_ : Form
	{
		// Token: 0x060025FF RID: 9727 RVA: 0x00102A00 File Offset: 0x00100C00
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOO.o_OooO. != null)
				{
					this.oOO.o_OooO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x00102A40 File Offset: 0x00100C40
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oOO.o_OooO. = new Container();
			this.o.___O0o0.(new ProgressBar());
			this.o.___O0o0.(new Label());
			this.o.___O0o0.(new C1Button());
			this.o.___O0o0.(new Timer(this.oOO.o_OooO.));
			base.SuspendLayout();
			this.o.___O0o0.().Location = new Point(12, 80);
			this.o.___O0o0.().Name = "ProgressBar1";
			this.o.___O0o0.().Size = new Size(453, 23);
			this.o.___O0o0.().TabIndex = 0;
			this.o.___O0o0.().Location = new Point(12, 18);
			this.o.___O0o0.().Name = "Label1";
			this.o.___O0o0.().Size = new Size(453, 48);
			this.o.___O0o0.().TabIndex = 1;
			this.o0OOo0.Oo.().Location = new Point(201, 135);
			this.o0OOo0.Oo.().Name = "Button1";
			this.o0OOo0.Oo.().Size = new Size(75, 23);
			this.o0OOo0.Oo.().TabIndex = 2;
			this.o0OOo0.Oo.().Text = "取消";
			this.o0OOo0.Oo.().UseVisualStyleBackColor = true;
			this.o.___O0o0.().Enabled = true;
			this.o.___O0o0.().Interval = 300;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(477, 172);
			base.ControlBox = false;
			base.Controls.Add(this.o0OOo0.Oo.());
			base.Controls.Add(this.o.___O0o0.());
			base.Controls.Add(this.o.___O0o0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0......";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "正在上传";
			base.ResumeLayout(false);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x00102C52 File Offset: 0x00100E52
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00102C5A File Offset: 0x00100E5A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.oOO.o_OooO. = A_0;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x00102C63 File Offset: 0x00100E63
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x00102C6B File Offset: 0x00100E6B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO.o_OooO. = A_0;
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x00102C74 File Offset: 0x00100E74
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x00102C7C File Offset: 0x00100E7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0._O.);
			C1Button c1Button = this.oOO.o_OooO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOO.o_OooO. = A_0;
			c1Button = this.oOO.o_OooO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x00102CBF File Offset: 0x00100EBF
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x00102CC8 File Offset: 0x00100EC8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.o_o0o0.oO00O00.);
			Timer timer = this.oOO.o_OooO.;
			if (timer != null)
			{
				timer.Tick -= value;
			}
			this.oOO.o_OooO. = A_0;
			timer = this.oOO.o_OooO.;
			if (timer != null)
			{
				timer.Tick += value;
			}
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x00102D0B File Offset: 0x00100F0B
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x00102D14 File Offset: 0x00100F14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.Oo_O0_0 a_ = new FTPClient.Oo_O0_0(this.oO_0O0O_O.o_.);
			FTPClient.oo00Oo_ a_2 = new FTPClient.oo00Oo_(this.oO_0O0O_O.o_.);
			FTPClient.O_00O_OOo00 a_3 = new FTPClient.O_00O_OOo00(this.o0OOo0.Oo.);
			FTPClient.OO_ a_4 = new FTPClient.OO_(this.o0OOo0.Oo.);
			FTPClient.Oooo_000O a_5 = new FTPClient.Oooo_000O(this.o0OOo0.Oo.);
			FTPClient ftpclient = this.oOO.o_OooO.;
			if (ftpclient != null)
			{
				ftpclient.UploadCompleted -= a_;
				ftpclient.UploadError -= a_2;
				ftpclient.UploadProgressChanged -= a_3;
				ftpclient.ShowError -= a_4;
				ftpclient.ShowMessage -= a_5;
			}
			this.oOO.o_OooO. = A_0;
			ftpclient = this.oOO.o_OooO.;
			if (ftpclient != null)
			{
				ftpclient.UploadCompleted += a_;
				ftpclient.UploadError += a_2;
				ftpclient.UploadProgressChanged += a_3;
				ftpclient.ShowError += a_4;
				ftpclient.ShowMessage += a_5;
			}
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x00102DD4 File Offset: 0x00100FD4
		public O\u3000\u3000\u3002\u3002\u3002\u3002\u3002\u3002_(FTPClient A_0, string A_1, string A_2)
		{
			base.Activated += this.o.0_o0O0O0_O.;
			base.FormClosed += this.o0OOo0.Oo.;
			this.o.___O0o0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o.___O0o0.(A_0);
			this.oOO.o_OooO. = A_1;
			this.o_oOoO.0_0_Oo. = A_2;
			this.Text = "上传文件:" + OO_00oOO.FileSys.GetName(A_1);
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x00102E56 File Offset: 0x00101056
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == 0)
			{
				this.a = 1;
				this.o0OOo0.Oo.().ooo0000.OOO0.(this.oOO.o_OooO., this.o_oOoO.0_0_Oo., false);
			}
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x00102E80 File Offset: 0x00101080
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.o0o.__o0O., "", true) > 0)
			{
				this.o.___O0o0.().Text = this.o0o.__o0O.;
				this.o.___O0o0.().Value = this.o__0oO0.___.;
				this.o0o.__o0O. = "";
			}
			if (Operators.CompareString(this.oOo0o._oo., "", true) > 0)
			{
				this.o0OOo0.Oo.().Text = this.oOo0o._oo.;
				this.oOo0o._oo. = "";
			}
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x00102EFE File Offset: 0x001010FE
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x00102F07 File Offset: 0x00101107
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o0o.__o0O. = "上传过程出现意外错误，上传失败....";
			this.oOo0o._oo. = "关闭";
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00102F20 File Offset: 0x00101120
		private void <<EMPTY_NAME>>(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4)
		{
			this.o__0oO0.___. = (int)Math.Round(100.0 * Math.Round((double)(A_2 + A_3) / (double)A_1, 4));
			this.o0o.__o0O. = string.Concat(new string[]
			{
				"总大小:",
				Strings.Format((int)Math.Round((double)A_1 / 1024.0), "#,##0"),
				"K, 已完成:",
				Strings.Format((int)Math.Round((double)(A_2 + A_3) / 1024.0), "#,##0"),
				"K, 平均速度:",
				Conversions.ToString((int)Math.Round((double)A_3 / A_4.TotalSeconds / 1024.0)),
				"K/S"
			});
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x00102FF0 File Offset: 0x001011F0
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			this.o0o.__o0O. = A_0 + "," + A_1;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x00103004 File Offset: 0x00101204
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o0o.__o0O. = A_0;
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x0010300D File Offset: 0x0010120D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0OOo0.Oo.().oO_o_ooo.__0O.();
			this.o.___O0o0.(null);
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x00103028 File Offset: 0x00101228
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.o.___O0o0.(null);
			this.o.___O0o0.().Enabled = false;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000FAA RID: 4010
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000FAB RID: 4011
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04000FAC RID: 4012
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000FAD RID: 4013
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FAE RID: 4014
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000FAF RID: 4015
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000FB0 RID: 4016
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FB1 RID: 4017
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FB2 RID: 4018
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FB3 RID: 4019
		private int <<EMPTY_NAME>>;

		// Token: 0x04000FB4 RID: 4020
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FB5 RID: 4021
		private int a;
	}
}
