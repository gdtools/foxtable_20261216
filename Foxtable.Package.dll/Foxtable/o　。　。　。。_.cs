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
	// Token: 0x02000369 RID: 873
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000 : Form
	{
		// Token: 0x060036D5 RID: 14037 RVA: 0x001741BC File Offset: 0x001723BC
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

		// Token: 0x060036D6 RID: 14038 RVA: 0x001741FC File Offset: 0x001723FC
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

		// Token: 0x060036D7 RID: 14039 RVA: 0x00174334 File Offset: 0x00172534
		[CompilerGenerated]
		internal virtual ProgressBar <<EMPTY_NAME>>()
		{
			return this.O__oO0__O._O.;
		}

		// Token: 0x060036D8 RID: 14040 RVA: 0x0017433C File Offset: 0x0017253C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ProgressBar A_0)
		{
			this.O__oO0__O._O. = A_0;
		}

		// Token: 0x060036D9 RID: 14041 RVA: 0x00174345 File Offset: 0x00172545
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O__oO0__O._O.;
		}

		// Token: 0x060036DA RID: 14042 RVA: 0x00174350 File Offset: 0x00172550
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

		// Token: 0x060036DB RID: 14043 RVA: 0x00174393 File Offset: 0x00172593
		public o\u3000\u3002\u3000\u3002\u3000\u3002\u3002_\u3000()
		{
			base.Load += this.OO0_oO_o.o.;
			base.Shown += this.oOO.00_00.;
			this.O__oO0__O._O.();
		}

		// Token: 0x060036DC RID: 14044 RVA: 0x001743C8 File Offset: 0x001725C8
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

		// Token: 0x060036DD RID: 14045 RVA: 0x00174484 File Offset: 0x00172684
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Image image = null;
			string parentPath = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath);
			string text = OO_00oOO.ApplicationPath + "Project\\";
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

		// Token: 0x060036DE RID: 14046 RVA: 0x00174678 File Offset: 0x00172878
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!OO_00oOO.HardWareInfo.Ready)
			{
				OO_00oOO.HardWareInfo.initialize();
			}
		}

		// Token: 0x04001695 RID: 5781
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001696 RID: 5782
		[CompilerGenerated]
		private ProgressBar <<EMPTY_NAME>>;

		// Token: 0x04001697 RID: 5783
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;
	}
}
