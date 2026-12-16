using System;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003AF RID: 943
	internal class oo_0 : PictureBox
	{
		// Token: 0x06003D60 RID: 15712 RVA: 0x001BDA64 File Offset: 0x001BBC64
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

		// Token: 0x06003D61 RID: 15713 RVA: 0x001BDAC0 File Offset: 0x001BBCC0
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

		// Token: 0x06003D62 RID: 15714 RVA: 0x001BDB64 File Offset: 0x001BBD64
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & controlHolder.Dock == DockStyle.None);
			base.BringToFront();
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x001BDBA8 File Offset: 0x001BBDA8
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & controlHolder.Dock == DockStyle.None);
		}

		// Token: 0x0400192A RID: 6442
		private Point <<EMPTY_NAME>>;
	}
}
