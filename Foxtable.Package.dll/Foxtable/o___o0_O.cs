using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200039E RID: 926
	[DesignerGenerated]
	internal class o___o0_O : UserControl
	{
		// Token: 0x06003AED RID: 15085 RVA: 0x00197FA0 File Offset: 0x001961A0
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.oO0_.oo_o. != null)
				{
					this.oO0_.oo_o..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003AEE RID: 15086 RVA: 0x00197FE0 File Offset: 0x001961E0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0_.oo_o. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06003AEF RID: 15087 RVA: 0x00197FF4 File Offset: 0x001961F4
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("网页浏览器(已过时)", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003AF0 RID: 15088 RVA: 0x0019805A File Offset: 0x0019625A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06003AF1 RID: 15089 RVA: 0x00198062 File Offset: 0x00196262
		public o___o0_O()
		{
			base.Resize += this.oO0_.oo_o.;
			this.oO0_.oo_o.();
			this.BackColor = Color.White;
		}

		// Token: 0x0400184F RID: 6223
		private IContainer <<EMPTY_NAME>>;
	}
}
