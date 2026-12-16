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
	// Token: 0x020002D8 RID: 728
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3000\u3002\u3002\u3002\u3002\u3002\u3002_ : Form
	{
		// Token: 0x06002823 RID: 10275 RVA: 0x00122590 File Offset: 0x00120790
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

		// Token: 0x06002824 RID: 10276 RVA: 0x001225D0 File Offset: 0x001207D0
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

		// Token: 0x06002825 RID: 10277 RVA: 0x001227E2 File Offset: 0x001209E2
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x001227EA File Offset: 0x001209EA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.oOO.o_OooO. = A_0;
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x001227F3 File Offset: 0x001209F3
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x001227FB File Offset: 0x001209FB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oOO.o_OooO. = A_0;
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x00122804 File Offset: 0x00120A04
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0012280C File Offset: 0x00120A0C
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

		// Token: 0x0600282B RID: 10283 RVA: 0x0012284F File Offset: 0x00120A4F
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00122858 File Offset: 0x00120A58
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

		// Token: 0x0600282D RID: 10285 RVA: 0x0012289B File Offset: 0x00120A9B
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.oOO.o_OooO.;
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x001228A4 File Offset: 0x00120AA4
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

		// Token: 0x0600282F RID: 10287 RVA: 0x00122964 File Offset: 0x00120B64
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

		// Token: 0x06002830 RID: 10288 RVA: 0x001229E6 File Offset: 0x00120BE6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo0__o.__ooO. == 0)
			{
				this.OOo0__o.__ooO. = 1;
				this.o0OOo0.Oo.().ooo0000.OOO0.(this.oOO.o_OooO., this.o_oOoO.0_0_Oo., false);
			}
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x00122A10 File Offset: 0x00120C10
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

		// Token: 0x06002832 RID: 10290 RVA: 0x00122A8E File Offset: 0x00120C8E
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x00122A97 File Offset: 0x00120C97
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o0o.__o0O. = "上传过程出现意外错误，上传失败....";
			this.oOo0o._oo. = "关闭";
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x00122AB0 File Offset: 0x00120CB0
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

		// Token: 0x06002835 RID: 10293 RVA: 0x00122B80 File Offset: 0x00120D80
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			this.o0o.__o0O. = A_0 + "," + A_1;
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x00122B94 File Offset: 0x00120D94
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o0o.__o0O. = A_0;
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x00122B9D File Offset: 0x00120D9D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0OOo0.Oo.().oO_o_ooo.__0O.();
			this.o.___O0o0.(null);
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x00122BB8 File Offset: 0x00120DB8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.o.___O0o0.(null);
			this.o.___O0o0.().Enabled = false;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400108F RID: 4239
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001090 RID: 4240
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04001091 RID: 4241
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001092 RID: 4242
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001093 RID: 4243
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04001094 RID: 4244
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001095 RID: 4245
		private string <<EMPTY_NAME>>;

		// Token: 0x04001096 RID: 4246
		private string <<EMPTY_NAME>>;

		// Token: 0x04001097 RID: 4247
		private string <<EMPTY_NAME>>;

		// Token: 0x04001098 RID: 4248
		private int <<EMPTY_NAME>>;

		// Token: 0x04001099 RID: 4249
		private string <<EMPTY_NAME>>;

		// Token: 0x0400109A RID: 4250
		private int <<EMPTY_NAME>>;
	}
}
