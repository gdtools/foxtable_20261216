using System;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003A4 RID: 932
	internal class oo0Oo0Oo : Label
	{
		// Token: 0x06003B43 RID: 15171 RVA: 0x00199884 File Offset: 0x00197A84
		public oo0Oo0Oo()
		{
			base.Click += this.ooOo_0._oO0OO.;
			base.ParentChanged += this.O00_0OO.O0.;
			this.BackColor = Color.Blue;
			this.ForeColor = Color.White;
			this.TextAlign = ContentAlignment.MiddleCenter;
			base.Size = new Size(20, 16);
			base.Location = new Point(0, 0);
			base.Visible = false;
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x001998FC File Offset: 0x00197AFC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_00 o_;
			if (base.Parent.Parent is PictureBox)
			{
				o_ = (O_00)base.Parent.Parent.Parent;
			}
			else
			{
				o_ = (O_00)base.Parent.Parent;
			}
			base.Parent.TabIndex = o_.O.O_oO__00_OO.();
			o_.O.O_oO__00_OO.(o_.O.O_oO__00_OO.() + 1);
			if (o_.O.O_oO__00_OO.() > o_.Oo.Oo0O_O_o_O.())
			{
				o_.O.O_oO__00_OO.(0);
			}
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x00199978 File Offset: 0x00197B78
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Text = Convert.ToString(base.Parent.TabIndex);
			base.BringToFront();
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x00199996 File Offset: 0x00197B96
		public void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Text = Convert.ToString(base.Parent.TabIndex);
		}
	}
}
