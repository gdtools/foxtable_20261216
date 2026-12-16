using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200014E RID: 334
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oo_0oo00_ : C1NavBar
	{
		// Token: 0x06001063 RID: 4195 RVA: 0x0007DAF0 File Offset: 0x0007BCF0
		internal oo_0oo00_()
		{
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.CollapseDirection = CollapseDirectionEnum.ToRight;
			base.AllowCollapse = false;
			base.CloseButton = C1NavBarCloseButtonEnum.None;
			base.ShowOptionsMenu = false;
			base.ButtonFont = new Font("宋体", 9f);
			base.PanelHeaderFont = new Font("宋体", 9f);
			base.StackButtonCount = 5;
		}
	}
}
