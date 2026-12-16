using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200039B RID: 923
	internal class O_o_00Oo00o : Panel, O_00
	{
		// Token: 0x06003AD8 RID: 15064 RVA: 0x001979D4 File Offset: 0x00195BD4
		public O_o_00Oo00o()
		{
			this.Dock = DockStyle.Fill;
			this.BackColor = Color.Transparent;
			base.ResizeRedraw = true;
		}

		// Token: 0x06003AD9 RID: 15065 RVA: 0x001979F8 File Offset: 0x00195BF8
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (((OOo__0ooOOO)base.Parent.Parent).BorderStyle == BorderStyle.None)
			{
				Graphics graphics = e.Graphics;
				Pen pen = new Pen(SystemColors.ControlDark);
				Rectangle rect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
				pen.DashStyle = DashStyle.Dash;
				graphics.DrawRectangle(pen, rect);
				graphics.Dispose();
			}
		}

		// Token: 0x06003ADA RID: 15066 RVA: 0x00197A61 File Offset: 0x00195C61
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			base.Invalidate();
		}

		// Token: 0x06003ADB RID: 15067 RVA: 0x00197A70 File Offset: 0x00195C70
		public int <<EMPTY_NAME>>()
		{
			return this.o0__.o0OOO0.;
		}

		// Token: 0x06003ADC RID: 15068 RVA: 0x00197A78 File Offset: 0x00195C78
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0__.o0OOO0. = A_0;
		}

		// Token: 0x06003ADD RID: 15069 RVA: 0x00197A81 File Offset: 0x00195C81
		public int <<EMPTY_NAME>>()
		{
			return this.oOoO._o.;
		}

		// Token: 0x06003ADE RID: 15070 RVA: 0x00197A89 File Offset: 0x00195C89
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oOoO._o. = A_0;
		}

		// Token: 0x06003ADF RID: 15071 RVA: 0x00197A92 File Offset: 0x00195C92
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003AE0 RID: 15072 RVA: 0x00197AA0 File Offset: 0x00195CA0
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x04001849 RID: 6217
		private int <<EMPTY_NAME>>;

		// Token: 0x0400184A RID: 6218
		private int <<EMPTY_NAME>>;
	}
}
