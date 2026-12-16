using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000142 RID: 322
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oooo0o___ : C1TopicBar
	{
		// Token: 0x06000F5E RID: 3934 RVA: 0x00068737 File Offset: 0x00066937
		internal Oooo0o___()
		{
			base.Padding = new Padding(6);
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00068766 File Offset: 0x00066966
		public virtual Font <<EMPTY_NAME>>()
		{
			return base.Font;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00068770 File Offset: 0x00066970
		public virtual void <<EMPTY_NAME>>(Font A_0)
		{
			base.Font = A_0;
			base.LinkStyle.NormalPage.DisabledLink.Font = A_0;
			base.LinkStyle.NormalPage.MouseOverLink.Font = new Font((Font)A_0.Clone(), this.o0_0.0_0O_o.().Style | FontStyle.Underline);
			base.LinkStyle.NormalPage.NormalLink.Font = A_0;
			base.LinkStyle.NormalPage.PressedLink.Font = A_0;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x000687F8 File Offset: 0x000669F8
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
