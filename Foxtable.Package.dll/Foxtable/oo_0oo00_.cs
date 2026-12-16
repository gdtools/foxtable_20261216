using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000141 RID: 321
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oo_0oo00_ : C1NavBar
	{
		// Token: 0x06000F5D RID: 3933 RVA: 0x000686BC File Offset: 0x000668BC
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
