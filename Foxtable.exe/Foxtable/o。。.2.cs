using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200036D RID: 877
	[DesignerGenerated]
	internal partial class o\u3002\u3002 : Form
	{
		// Token: 0x060037E0 RID: 14304 RVA: 0x0018CCC0 File Offset: 0x0018AEC0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0_o.o00_. != null)
				{
					this.O0_o.o00_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x0018CD00 File Offset: 0x0018AF00
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooo_O.o_0OO00.(new PictureViewer());
			base.SuspendLayout();
			this.ooo_O.o_0OO00.().AutoScroll = true;
			this.ooo_O.o_0OO00.().BackColor = SystemColors.ControlLightLight;
			this.ooo_O.o_0OO00.().Dock = DockStyle.Fill;
			this.ooo_O.o_0OO00.().ImageFiles = null;
			this.ooo_O.o_0OO00.().Location = new Point(0, 0);
			this.ooo_O.o_0OO00.().Name = "PictureViewer1";
			this.ooo_O.o_0OO00.().ReadOnly = BooleanEnum.Default;
			this.ooo_O.o_0OO00.().Size = new Size(703, 471);
			this.ooo_O.o_0OO00.().SizeMode = PictureBoxSizeMode.Zoom;
			this.ooo_O.o_0OO00.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(703, 471);
			base.Controls.Add(this.ooo_O.o_0OO00.());
			base.Name = "O...oo..";
			base.ShowIcon = false;
			this.Text = "图片浏览";
			base.WindowState = FormWindowState.Maximized;
			base.ResumeLayout(false);
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x0018CE1F File Offset: 0x0018B01F
		public o\u3002\u3002()
		{
			base.FormClosing += this.ooo_O.o_0OO00.;
			base.Load += this.ooo_O.o_0OO00.;
			this.ooo_O.o_0OO00.();
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x0018CE51 File Offset: 0x0018B051
		[CompilerGenerated]
		internal virtual PictureViewer <<EMPTY_NAME>>()
		{
			return this.O0_o.o00_.;
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x0018CE59 File Offset: 0x0018B059
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PictureViewer A_0)
		{
			this.O0_o.o00_. = A_0;
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x0018CE62 File Offset: 0x0018B062
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.ooo_O.o_0OO00.().DataBindings[0].WriteValue();
		}

		// Token: 0x060037E6 RID: 14310 RVA: 0x0018CE7A File Offset: 0x0018B07A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooo_O.o_0OO00.().PrevRecord.Visible = true;
			this.ooo_O.o_0OO00.().NextRecord.Visible = true;
			this.ooo_O.o_0OO00.().Full.Visible = false;
		}

		// Token: 0x040016D2 RID: 5842
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016D3 RID: 5843
		[CompilerGenerated]
		private PictureViewer <<EMPTY_NAME>>;
	}
}
