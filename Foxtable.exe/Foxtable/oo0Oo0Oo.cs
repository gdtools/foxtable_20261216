using System;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003B4 RID: 948
	internal class oo0Oo0Oo : Label
	{
		// Token: 0x06003DB1 RID: 15793 RVA: 0x001BF258 File Offset: 0x001BD458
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

		// Token: 0x06003DB2 RID: 15794 RVA: 0x001BF2D0 File Offset: 0x001BD4D0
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

		// Token: 0x06003DB3 RID: 15795 RVA: 0x001BF34C File Offset: 0x001BD54C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Text = Convert.ToString(base.Parent.TabIndex);
			base.BringToFront();
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x001BF36A File Offset: 0x001BD56A
		public void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Text = Convert.ToString(base.Parent.TabIndex);
		}
	}
}
