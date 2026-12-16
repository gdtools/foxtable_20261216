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
	// Token: 0x02000236 RID: 566
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3002O\u3002 : Form
	{
		// Token: 0x06001A4E RID: 6734 RVA: 0x000A88D4 File Offset: 0x000A6AD4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0oOoo00.0o. != null)
				{
					this.o0oOoo00.0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x000A8914 File Offset: 0x000A6B14
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0oOoo00.0o. = new Container();
			this.O_o0O0O.O.(new ProgressBar());
			this.O_o0O0O.O.(new Label());
			this.OO_o_.o_.(new C1Button());
			this.O_o0O0O.O.(new Timer(this.o0oOoo00.0o.));
			base.SuspendLayout();
			this.OO_o_.o_.().Location = new Point(12, 80);
			this.OO_o_.o_.().Name = "ProgressBar1";
			this.OO_o_.o_.().Size = new Size(453, 23);
			this.OO_o_.o_.().TabIndex = 0;
			this.OO_o_.o_.().Location = new Point(12, 18);
			this.OO_o_.o_.().Name = "Label1";
			this.OO_o_.o_.().Size = new Size(453, 48);
			this.OO_o_.o_.().TabIndex = 1;
			this.OO_o_.o_.().Location = new Point(201, 135);
			this.OO_o_.o_.().Name = "Button1";
			this.OO_o_.o_.().Size = new Size(75, 23);
			this.OO_o_.o_.().TabIndex = 2;
			this.OO_o_.o_.().Text = "取消";
			this.OO_o_.o_.().UseVisualStyleBackColor = true;
			this.OO_o_.o_.().Enabled = true;
			this.OO_o_.o_.().Interval = 300;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(477, 172);
			base.ControlBox = false;
			base.Controls.Add(this.OO_o_.o_.());
			base.Controls.Add(this.OO_o_.o_.());
			base.Controls.Add(this.OO_o_.o_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O...o0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "正在下载";
			base.ResumeLayout(false);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x000A8B26 File Offset: 0x000A6D26
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000A8B2E File Offset: 0x000A6D2E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.O_o0O0O.O. = A_0;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x000A8B37 File Offset: 0x000A6D37
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x000A8B3F File Offset: 0x000A6D3F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_o0O0O.O. = A_0;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000A8B48 File Offset: 0x000A6D48
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000A8B50 File Offset: 0x000A6D50
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O._00o_.);
			C1Button o_o0O0O.O. = this.O_o0O0O.O.;
			if (o_o0O0O.O. != null)
			{
				o_o0O0O.O..Click -= value;
			}
			this.O_o0O0O.O. = A_0;
			o_o0O0O.O. = this.O_o0O0O.O.;
			if (o_o0O0O.O. != null)
			{
				o_o0O0O.O..Click += value;
			}
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x000A8B93 File Offset: 0x000A6D93
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.o0oOoo00.0o.;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x000A8B9C File Offset: 0x000A6D9C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.oo_O0o.__o0o.);
			Timer timer = this.o0oOoo00.0o.;
			if (timer != null)
			{
				timer.Tick -= value;
			}
			this.o0oOoo00.0o. = A_0;
			timer = this.o0oOoo00.0o.;
			if (timer != null)
			{
				timer.Tick += value;
			}
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x000A8BDF File Offset: 0x000A6DDF
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000A8BE8 File Offset: 0x000A6DE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.o00o_O a_ = new FTPClient.o00o_O(this.OOO.O0o_O_O_.);
			FTPClient.o_O000O_0oo0 a_2 = new FTPClient.o_O000O_0oo0(this.O._00o_.);
			FTPClient.O0__00OO0_O a_3 = new FTPClient.O0__00OO0_O(this.OO_o_.o_.);
			FTPClient.OO_ a_4 = new FTPClient.OO_(this.OO_o_.o_.);
			FTPClient.Oooo_000O a_5 = new FTPClient.Oooo_000O(this.OO_o_.o_.);
			FTPClient o_o0O0O.O. = this.O_o0O0O.O.;
			if (o_o0O0O.O. != null)
			{
				o_o0O0O.O..DownloadCompleted -= a_;
				o_o0O0O.O..DownloadError -= a_2;
				o_o0O0O.O..DownloadProgressChanged -= a_3;
				o_o0O0O.O..ShowError -= a_4;
				o_o0O0O.O..ShowMessage -= a_5;
			}
			this.O_o0O0O.O. = A_0;
			o_o0O0O.O. = this.O_o0O0O.O.;
			if (o_o0O0O.O. != null)
			{
				o_o0O0O.O..DownloadCompleted += a_;
				o_o0O0O.O..DownloadError += a_2;
				o_o0O0O.O..DownloadProgressChanged += a_3;
				o_o0O0O.O..ShowError += a_4;
				o_o0O0O.O..ShowMessage += a_5;
			}
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x000A8CA8 File Offset: 0x000A6EA8
		public O\u3002O\u3002(FTPClient A_0, string A_1, string A_2)
		{
			base.Activated += this.Oo_.__OOO0_.;
			base.FormClosed += this.O._00o_.;
			this.OO_o_.o_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O_o0O0O.O.(A_0);
			this.ooo.0OOo00. = A_1;
			this.o0oOoo00.0o. = A_2;
			this.Text = "下载文件:" + OO_00oOO.FileSys.GetName(A_1);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x000A8D2C File Offset: 0x000A6F2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.a == 0)
			{
				this.a = 1;
				string parentPath = OO_00oOO.FileSys.GetParentPath(this.o0oOoo00.0o.);
				if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
				{
					OO_00oOO.FileSys.CreateDirectory(parentPath);
				}
				this.OO_o_.o_.().O0o._0.(this.ooo.0OOo00., this.o0oOoo00.0o., false);
			}
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000A8D8C File Offset: 0x000A6F8C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.O0o0o.oOo_O__., "", true) > 0)
			{
				this.OO_o_.o_.().Text = this.O0o0o.oOo_O__.;
				this.OO_o_.o_.().Value = this.o0oOoo00.0o.;
				this.O0o0o.oOo_O__. = "";
			}
			if (Operators.CompareString(this.o0.o0_0O., "", true) > 0)
			{
				this.OO_o_.o_.().Text = this.o0.o0_0O.;
				this.o0.o0_0O. = "";
			}
			lock (this)
			{
				if (base.Visible && this.o0oOoo00.0o. && (DateTime.Now - this.o0oOoo00.0o.).TotalSeconds > 2.0 && this.OO_o_.o_.().AsyncState == o__o0_O0.O0oo.0.)
				{
					this.OO_o_.o_.().O0o._0.(this.ooo.0OOo00., this.o0oOoo00.0o., false);
					this.o0oOoo00.0o. = false;
				}
			}
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000A8E94 File Offset: 0x000A7094
		private void <<EMPTY_NAME>>(string A_0)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x000A8EA0 File Offset: 0x000A70A0
		private void <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			lock (this)
			{
				if (A_1 && !this.o0oOoo00.0o.)
				{
					this.o0oOoo00.0o. = true;
					this.o0oOoo00.0o. = DateTime.Now;
					this.O0o0o.oOo_O__. = "下载过程出现意外错误，正在准备重新尝试....";
				}
				else
				{
					this.o0.o0_0O. = "关闭";
				}
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000A8F0C File Offset: 0x000A710C
		private void <<EMPTY_NAME>>(string A_0, long A_1, long A_2, long A_3, TimeSpan A_4)
		{
			this.o0oOoo00.0o. = (int)Math.Round(100.0 * Math.Round((double)(A_2 + A_3) / (double)A_1, 4));
			this.O0o0o.oOo_O__. = string.Concat(new string[]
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

		// Token: 0x06001A60 RID: 6752 RVA: 0x000A8FDC File Offset: 0x000A71DC
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			this.O0o0o.oOo_O__. = A_0 + "," + A_1;
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x000A8FF0 File Offset: 0x000A71F0
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.O0o0o.oOo_O__. = A_0;
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x000A8FF9 File Offset: 0x000A71F9
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_o_.o_.().oO_o_ooo.__0O.();
			this.O_o0O0O.O.(null);
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x000A9014 File Offset: 0x000A7214
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.O_o0O0O.O.(null);
			this.OO_o_.o_.().Enabled = false;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000B12 RID: 2834
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000B13 RID: 2835
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04000B14 RID: 2836
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000B15 RID: 2837
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000B16 RID: 2838
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000B17 RID: 2839
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000B18 RID: 2840
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B19 RID: 2841
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1A RID: 2842
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1B RID: 2843
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B1C RID: 2844
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B1D RID: 2845
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000B1E RID: 2846
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1F RID: 2847
		private int a;
	}
}
