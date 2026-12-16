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
	// Token: 0x02000243 RID: 579
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class O\u3002O\u3002 : Form
	{
		// Token: 0x06001B9D RID: 7069 RVA: 0x000C0CFC File Offset: 0x000BEEFC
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

		// Token: 0x06001B9E RID: 7070 RVA: 0x000C0D3C File Offset: 0x000BEF3C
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

		// Token: 0x06001B9F RID: 7071 RVA: 0x000C0F4E File Offset: 0x000BF14E
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000C0F56 File Offset: 0x000BF156
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.O_o0O0O.O. = A_0;
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000C0F5F File Offset: 0x000BF15F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x000C0F67 File Offset: 0x000BF167
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_o0O0O.O. = A_0;
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x000C0F70 File Offset: 0x000BF170
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000C0F78 File Offset: 0x000BF178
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

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000C0FBB File Offset: 0x000BF1BB
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.o0oOoo00.0o.;
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x000C0FC4 File Offset: 0x000BF1C4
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

		// Token: 0x06001BA7 RID: 7079 RVA: 0x000C1007 File Offset: 0x000BF207
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.O_o0O0O.O.;
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000C1010 File Offset: 0x000BF210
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

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000C10D0 File Offset: 0x000BF2D0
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

		// Token: 0x06001BAA RID: 7082 RVA: 0x000C1154 File Offset: 0x000BF354
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_O0o.__o0o. == 0)
			{
				this.oo_O0o.__o0o. = 1;
				string parentPath = OO_00oOO.FileSys.GetParentPath(this.o0oOoo00.0o.);
				if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
				{
					OO_00oOO.FileSys.CreateDirectory(parentPath);
				}
				this.OO_o_.o_.().O0o._0.(this.ooo.0OOo00., this.o0oOoo00.0o., false);
			}
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000C11B4 File Offset: 0x000BF3B4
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

		// Token: 0x06001BAC RID: 7084 RVA: 0x000C12BC File Offset: 0x000BF4BC
		private void <<EMPTY_NAME>>(string A_0)
		{
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000C12C8 File Offset: 0x000BF4C8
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

		// Token: 0x06001BAE RID: 7086 RVA: 0x000C1334 File Offset: 0x000BF534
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

		// Token: 0x06001BAF RID: 7087 RVA: 0x000C1404 File Offset: 0x000BF604
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			this.O0o0o.oOo_O__. = A_0 + "," + A_1;
		}

		// Token: 0x06001BB0 RID: 7088 RVA: 0x000C1418 File Offset: 0x000BF618
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.O0o0o.oOo_O__. = A_0;
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x000C1421 File Offset: 0x000BF621
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_o_.o_.().oO_o_ooo.__0O.();
			this.O_o0O0O.O.(null);
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06001BB2 RID: 7090 RVA: 0x000C143C File Offset: 0x000BF63C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.O_o0O0O.O.(null);
			this.OO_o_.o_.().Enabled = false;
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000B9F RID: 2975
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000BA0 RID: 2976
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04000BA1 RID: 2977
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000BA2 RID: 2978
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000BA3 RID: 2979
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;

		// Token: 0x04000BA4 RID: 2980
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04000BA5 RID: 2981
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BA6 RID: 2982
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BA7 RID: 2983
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BA8 RID: 2984
		private int <<EMPTY_NAME>>;

		// Token: 0x04000BA9 RID: 2985
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BAA RID: 2986
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000BAB RID: 2987
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BAC RID: 2988
		private int <<EMPTY_NAME>>;
	}
}
