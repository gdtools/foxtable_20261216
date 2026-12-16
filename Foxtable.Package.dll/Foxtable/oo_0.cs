using System;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200039F RID: 927
	internal class oo_0 : PictureBox
	{
		// Token: 0x06003AF2 RID: 15090 RVA: 0x00198090 File Offset: 0x00196290
		internal oo_0()
		{
			base.Size = new Size(9, 9);
			base.Image = OO_00oOO.GetImage("Drag.ico");
			base.SizeMode = PictureBoxSizeMode.Normal;
			base.BorderStyle = BorderStyle.None;
			base.TabStop = false;
			base.Visible = false;
			this.Cursor = Cursors.SizeAll;
		}

		// Token: 0x06003AF3 RID: 15091 RVA: 0x001980EC File Offset: 0x001962EC
		protected virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			base.Location = new Point(0, 0);
			this.Anchor = (AnchorStyles.Top | AnchorStyles.Left);
			((ControlHolder)base.Parent).SelectedChanged += this.oo__oOO0O.__00.;
			((ControlHolder)base.Parent).LockedChanged += this.oO0OOO.O0_0.;
			ControlHolder @object = (ControlHolder)base.Parent;
			base.MouseDown += @object.o_oOo00.OoOOO.;
			base.MouseMove += @object.Oo.0Oo0_.;
			base.MouseUp += @object.oOOO.oO0.;
			base.BringToFront();
		}

		// Token: 0x06003AF4 RID: 15092 RVA: 0x00198190 File Offset: 0x00196390
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & controlHolder.Dock == DockStyle.None);
			base.BringToFront();
		}

		// Token: 0x06003AF5 RID: 15093 RVA: 0x001981D4 File Offset: 0x001963D4
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & controlHolder.Dock == DockStyle.None);
		}

		// Token: 0x04001850 RID: 6224
		private Point <<EMPTY_NAME>>;
	}
}
