using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B3 RID: 1203
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonMenuButtonEventArgs
	{
		// Token: 0x06005055 RID: 20565 RVA: 0x00239988 File Offset: 0x00237B88
		public RibbonMenuButtonEventArgs(MenuButton A_0)
		{
			this.O0.0O_0o_o_O_. = A_0;
		}

		/// <summary>
		/// 返回触发时间的菜单按钮
		/// </summary>
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06005056 RID: 20566 RVA: 0x00239997 File Offset: 0x00237B97
		public MenuButton MenuButton
		{
			get
			{
				return this.O0.0O_0o_o_O_.;
			}
		}

		// Token: 0x0400210B RID: 8459
		private MenuButton <<EMPTY_NAME>>;
	}
}
