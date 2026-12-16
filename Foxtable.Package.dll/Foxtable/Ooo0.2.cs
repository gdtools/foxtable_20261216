using System;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000083 RID: 131
	internal class Ooo0 : C1TopicBar
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x0001B495 File Offset: 0x00019695
		public Ooo0()
		{
			base.ParentChanged += this.O0ooO00o_o.__o.;
			base.VisualStyle = VisualStyle.Custom;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0001B4B6 File Offset: 0x000196B6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null)
			{
				Main.O0.oOO00..o_._OO.(new object[]
				{
					this
				});
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0001B4D4 File Offset: 0x000196D4
		protected virtual void <<EMPTY_NAME>>(PaintEventArgs A_0)
		{
			if (base.LinkStyle.NormalPage.PressedLink.ForeColor != base.LinkStyle.NormalPage.NormalLink.ForeColor)
			{
				base.LinkStyle.NormalPage.PressedLink.ForeColor = base.LinkStyle.NormalPage.NormalLink.ForeColor;
			}
			base.OnPaint(A_0);
		}
	}
}
