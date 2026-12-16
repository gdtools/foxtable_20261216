using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003AB RID: 939
	internal class O_o_00Oo00o : Panel, O_00
	{
		// Token: 0x06003D46 RID: 15686 RVA: 0x001BD3A8 File Offset: 0x001BB5A8
		public O_o_00Oo00o()
		{
			this.Dock = DockStyle.Fill;
			this.BackColor = Color.Transparent;
			base.ResizeRedraw = true;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x001BD3CC File Offset: 0x001BB5CC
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

		// Token: 0x06003D48 RID: 15688 RVA: 0x001BD435 File Offset: 0x001BB635
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			base.Invalidate();
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x001BD444 File Offset: 0x001BB644
		public int <<EMPTY_NAME>>()
		{
			return this.o0__.o0OOO0.;
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x001BD44C File Offset: 0x001BB64C
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0__.o0OOO0. = A_0;
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x001BD455 File Offset: 0x001BB655
		public int <<EMPTY_NAME>>()
		{
			return this.oOoO._o.;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x001BD45D File Offset: 0x001BB65D
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.oOoO._o. = A_0;
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x001BD466 File Offset: 0x001BB666
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x001BD474 File Offset: 0x001BB674
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x04001923 RID: 6435
		private int <<EMPTY_NAME>>;

		// Token: 0x04001924 RID: 6436
		private int <<EMPTY_NAME>>;
	}
}
