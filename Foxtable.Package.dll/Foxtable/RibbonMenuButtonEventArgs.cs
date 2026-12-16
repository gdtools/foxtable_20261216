using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A1 RID: 1185
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonMenuButtonEventArgs
	{
		// Token: 0x06004D9C RID: 19868 RVA: 0x002029B0 File Offset: 0x00200BB0
		public RibbonMenuButtonEventArgs(MenuButton A_0)
		{
			this.O0.0O_0o_o_O_. = A_0;
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06004D9D RID: 19869 RVA: 0x002029BF File Offset: 0x00200BBF
		public MenuButton MenuButton
		{
			get
			{
				return this.O0.0O_0o_o_O_.;
			}
		}

		// Token: 0x0400201B RID: 8219
		private MenuButton <<EMPTY_NAME>>;
	}
}
