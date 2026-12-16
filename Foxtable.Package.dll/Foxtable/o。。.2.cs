using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200035D RID: 861
	[DesignerGenerated]
	internal partial class o\u3002\u3002 : Form
	{
		// Token: 0x0600358E RID: 13710 RVA: 0x00169948 File Offset: 0x00167B48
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

		// Token: 0x0600358F RID: 13711 RVA: 0x00169988 File Offset: 0x00167B88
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

		// Token: 0x06003590 RID: 13712 RVA: 0x00169AA7 File Offset: 0x00167CA7
		public o\u3002\u3002()
		{
			base.FormClosing += this.ooo_O.o_0OO00.;
			base.Load += this.ooo_O.o_0OO00.;
			this.ooo_O.o_0OO00.();
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00169AD9 File Offset: 0x00167CD9
		[CompilerGenerated]
		internal virtual PictureViewer <<EMPTY_NAME>>()
		{
			return this.O0_o.o00_.;
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x00169AE1 File Offset: 0x00167CE1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PictureViewer A_0)
		{
			this.O0_o.o00_. = A_0;
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x00169AEA File Offset: 0x00167CEA
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.ooo_O.o_0OO00.().DataBindings[0].WriteValue();
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x00169B02 File Offset: 0x00167D02
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooo_O.o_0OO00.().PrevRecord.Visible = true;
			this.ooo_O.o_0OO00.().NextRecord.Visible = true;
			this.ooo_O.o_0OO00.().Full.Visible = false;
		}

		// Token: 0x040015F9 RID: 5625
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040015FA RID: 5626
		[CompilerGenerated]
		private PictureViewer <<EMPTY_NAME>>;
	}
}
