using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000379 RID: 889
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 : Form
	{
		// Token: 0x0600393A RID: 14650 RVA: 0x00198D8C File Offset: 0x00196F8C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O__oO0__O._O. != null)
				{
					this.O__oO0__O._O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600393B RID: 14651 RVA: 0x00198DCC File Offset: 0x00196FCC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O__oO0__O._O. = new Container();
			this.O__oO0__O._O.(new ProgressBar());
			this.O__oO0__O._O.(new Timer(this.O__oO0__O._O.));
			base.SuspendLayout();
			this.oOO.00_00.().Anchor = AnchorStyles.Bottom;
			this.oOO.00_00.().Location = new Point(178, 200);
			this.oOO.00_00.().Name = "ProgressBar1";
			this.oOO.00_00.().Size = new Size(140, 10);
			this.oOO.00_00.().Style = ProgressBarStyle.Marquee;
			this.oOO.00_00.().TabIndex = 1;
			this.oOO.00_00.().Visible = false;
			this.O__oO0__O._O.().Enabled = true;
			this.O__oO0__O._O.().Interval = 20;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(496, 256);
			base.Controls.Add(this.oOO.00_00.());
			base.FormBorderStyle = FormBorderStyle.None;
			base.Name = "o_O.....";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "frmStart";
			base.ResumeLayout(false);
		}

		// Token: 0x0600393C RID: 14652 RVA: 0x00198F04 File Offset: 0x00197104
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.O__oO0__O._O.;
		}

		// Token: 0x0600393D RID: 14653 RVA: 0x00198F0C File Offset: 0x0019710C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.O__oO0__O._O. = A_0;
		}

		// Token: 0x0600393E RID: 14654 RVA: 0x00198F15 File Offset: 0x00197115
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O__oO0__O._O.;
		}

		// Token: 0x0600393F RID: 14655 RVA: 0x00198F20 File Offset: 0x00197120
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.o__.0_.);
			Timer o__oO0__O._O. = this.O__oO0__O._O.;
			if (o__oO0__O._O. != null)
			{
				o__oO0__O._O..Tick -= value;
			}
			this.O__oO0__O._O. = A_0;
			o__oO0__O._O. = this.O__oO0__O._O.;
			if (o__oO0__O._O. != null)
			{
				o__oO0__O._O..Tick += value;
			}
		}

		// Token: 0x06003940 RID: 14656 RVA: 0x00198F63 File Offset: 0x00197163
		public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000()
		{
			base.Load += this.OO0_oO_o.o.;
			base.Shown += this.oOO.00_00.;
			this.O__oO0__O._O.();
		}

		// Token: 0x06003941 RID: 14657 RVA: 0x00198F98 File Offset: 0x00197198
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!base.Disposing && !base.IsDisposed)
			{
				if (!this.oOO.00_00.().Visible)
				{
					this.oOO.00_00.().Visible = true;
				}
				switch (Main.O0.oOO00.)
				{
				case SplashFormStateEnum.Show:
					if (!base.Visible)
					{
						base.ShowDialog();
						return;
					}
					break;
				case SplashFormStateEnum.DelayClose:
				case SplashFormStateEnum.Close:
					this.O__oO0__O._O.().Enabled = false;
					base.Close();
					Main.O0.oOO00. = SplashFormStateEnum.Normal;
					break;
				case SplashFormStateEnum.Hide:
					if (OO_00oOO.SystemReady)
					{
						Main.O0.oOO00. = SplashFormStateEnum.Close;
						this.O__oO0__O._O.().Interval = 1000;
						return;
					}
					if (base.Top != -1000)
					{
						base.Top = -1000;
						return;
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06003942 RID: 14658 RVA: 0x00199054 File Offset: 0x00197254
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Image image = null;
			string text = "";
			string parentPath = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath);
			if (c.O000OO.O0___.().CommandLineArgs.Count > 0 && c.oo0o__o00O._.().FileSystem.FileExists(c.O000OO.O0___.().CommandLineArgs[0]))
			{
				text = OO_00oOO.FileSys.GetParentPath(c.O000OO.O0___.().CommandLineArgs[0]);
			}
			if (Operators.CompareString(text, "", true) > 0)
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(text + "\\Splash.jpg"))
				{
					image = OO_00oOO.GetImage(text + "\\Splash.jpg");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(text + "\\Splash.png"))
				{
					image = OO_00oOO.GetImage(text + "\\Splash.png");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(text + "\\Splash.gif"))
				{
					image = OO_00oOO.GetImage(text + "\\Splash.gif");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(text + "\\Splash.bmp"))
				{
					image = OO_00oOO.GetImage(text + "\\Splash.bmp");
				}
			}
			if (image == null)
			{
				if (c.oo0o__o00O._.().FileSystem.FileExists(parentPath + "\\Splash.jpg"))
				{
					image = OO_00oOO.GetImage(parentPath + "\\Splash.jpg");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(parentPath + "\\Splash.png"))
				{
					image = OO_00oOO.GetImage(parentPath + "\\Splash.png");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(parentPath + "\\Splash.gif"))
				{
					image = OO_00oOO.GetImage(parentPath + "\\Splash.gif");
				}
				else if (c.oo0o__o00O._.().FileSystem.FileExists(parentPath + "\\Splash.bmp"))
				{
					image = OO_00oOO.GetImage(parentPath + "\\Splash.bmp");
				}
			}
			if (image != null)
			{
				base.Width = image.Width;
				base.Height = image.Height;
				this.BackgroundImage = image;
			}
			base.CenterToScreen();
		}

		// Token: 0x06003943 RID: 14659 RVA: 0x00199286 File Offset: 0x00197486
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!OO_00oOO.HardWareInfo.Ready)
			{
				OO_00oOO.HardWareInfo.initialize();
			}
		}

		// Token: 0x0400176E RID: 5998
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400176F RID: 5999
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04001770 RID: 6000
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;
	}
}
