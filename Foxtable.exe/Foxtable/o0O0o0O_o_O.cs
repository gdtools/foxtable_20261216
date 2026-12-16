using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003A9 RID: 937
	internal class o0O0o0O_o_O : Panel, O_00
	{
		// Token: 0x06003D39 RID: 15673 RVA: 0x001BD249 File Offset: 0x001BB449
		public o0O0o0O_o_O()
		{
			base.MouseMove += this.Ooo_.O00OO0_O_.;
			base.MouseUp += this.O0_.oOO0.;
			base.ResizeRedraw = true;
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x001BD27C File Offset: 0x001BB47C
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (base.BorderStyle == BorderStyle.None)
			{
				Graphics graphics = e.Graphics;
				Pen pen = new Pen(SystemColors.ControlDark);
				Rectangle rect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
				pen.DashStyle = DashStyle.Dash;
				graphics.DrawRectangle(pen, rect);
				graphics.Dispose();
			}
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x001BD2D6 File Offset: 0x001BB4D6
		public int <<EMPTY_NAME>>()
		{
			return this.O__O.OO__0O0O_.;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x001BD2DE File Offset: 0x001BB4DE
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O__O.OO__0O0O_. = A_0;
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x001BD2E7 File Offset: 0x001BB4E7
		public int <<EMPTY_NAME>>()
		{
			return this.Oo_0._O_oO0o0O.;
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x001BD2EF File Offset: 0x001BB4EF
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo_0._O_oO0o0O. = A_0;
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x001BD2F8 File Offset: 0x001BB4F8
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x001BD306 File Offset: 0x001BB506
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x001BD313 File Offset: 0x001BB513
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				this.Refresh();
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x001BD328 File Offset: 0x001BB528
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.Refresh();
		}

		// Token: 0x0400191F RID: 6431
		private int <<EMPTY_NAME>>;

		// Token: 0x04001920 RID: 6432
		private int <<EMPTY_NAME>>;
	}
}
