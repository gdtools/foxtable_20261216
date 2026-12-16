using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000399 RID: 921
	internal class o0O0o0O_o_O : Panel, O_00
	{
		// Token: 0x06003ACB RID: 15051 RVA: 0x00197875 File Offset: 0x00195A75
		public o0O0o0O_o_O()
		{
			base.MouseMove += this.Ooo_.O00OO0_O_.;
			base.MouseUp += this.O0_.oOO0.;
			base.ResizeRedraw = true;
		}

		// Token: 0x06003ACC RID: 15052 RVA: 0x001978A8 File Offset: 0x00195AA8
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

		// Token: 0x06003ACD RID: 15053 RVA: 0x00197902 File Offset: 0x00195B02
		public int <<EMPTY_NAME>>()
		{
			return this.O__O.OO__0O0O_.;
		}

		// Token: 0x06003ACE RID: 15054 RVA: 0x0019790A File Offset: 0x00195B0A
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O__O.OO__0O0O_. = A_0;
		}

		// Token: 0x06003ACF RID: 15055 RVA: 0x00197913 File Offset: 0x00195B13
		public int <<EMPTY_NAME>>()
		{
			return this.Oo_0._O_oO0o0O.;
		}

		// Token: 0x06003AD0 RID: 15056 RVA: 0x0019791B File Offset: 0x00195B1B
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo_0._O_oO0o0O. = A_0;
		}

		// Token: 0x06003AD1 RID: 15057 RVA: 0x00197924 File Offset: 0x00195B24
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003AD2 RID: 15058 RVA: 0x00197932 File Offset: 0x00195B32
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06003AD3 RID: 15059 RVA: 0x0019793F File Offset: 0x00195B3F
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				this.Refresh();
			}
		}

		// Token: 0x06003AD4 RID: 15060 RVA: 0x00197954 File Offset: 0x00195B54
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.Refresh();
		}

		// Token: 0x04001845 RID: 6213
		private int <<EMPTY_NAME>>;

		// Token: 0x04001846 RID: 6214
		private int <<EMPTY_NAME>>;
	}
}
