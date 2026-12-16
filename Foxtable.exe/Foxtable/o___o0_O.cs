using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003AE RID: 942
	[DesignerGenerated]
	internal class o___o0_O : UserControl
	{
		// Token: 0x06003D5B RID: 15707 RVA: 0x001BD974 File Offset: 0x001BBB74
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

		// Token: 0x06003D5C RID: 15708 RVA: 0x001BD9B4 File Offset: 0x001BBBB4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0_.oo_o. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x001BD9C8 File Offset: 0x001BBBC8
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("网页浏览器(已过时)", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x001BDA2E File Offset: 0x001BBC2E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x001BDA36 File Offset: 0x001BBC36
		public o___o0_O()
		{
			base.Resize += this.oO0_.oo_o.;
			this.oO0_.oo_o.();
			this.BackColor = Color.White;
		}

		// Token: 0x04001929 RID: 6441
		private IContainer <<EMPTY_NAME>>;
	}
}
