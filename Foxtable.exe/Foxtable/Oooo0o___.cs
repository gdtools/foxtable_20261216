using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200014F RID: 335
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oooo0o___ : C1TopicBar
	{
		// Token: 0x06001064 RID: 4196 RVA: 0x0007DB6B File Offset: 0x0007BD6B
		internal Oooo0o___()
		{
			base.Padding = new Padding(6);
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x0007DB9A File Offset: 0x0007BD9A
		public virtual Font <<EMPTY_NAME>>()
		{
			return base.Font;
		}

		// Token: 0x06001066 RID: 4198 RVA: 0x0007DBA4 File Offset: 0x0007BDA4
		public virtual void <<EMPTY_NAME>>(Font A_0)
		{
			base.Font = A_0;
			base.LinkStyle.NormalPage.DisabledLink.Font = A_0;
			base.LinkStyle.NormalPage.MouseOverLink.Font = new Font((Font)A_0.Clone(), this.o0_0.0_0O_o.().Style | FontStyle.Underline);
			base.LinkStyle.NormalPage.NormalLink.Font = A_0;
			base.LinkStyle.NormalPage.PressedLink.Font = A_0;
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x0007DC2C File Offset: 0x0007BE2C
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
