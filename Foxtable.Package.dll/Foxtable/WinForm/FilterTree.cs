using System;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F1 RID: 1265
	[o_00__("3369")]
	[ComVisible(true)]
	public class FilterTree : Control
	{
		// Token: 0x0600511B RID: 20763 RVA: 0x0021A241 File Offset: 0x00218441
		internal FilterTree(o_0O0O_o_ A_0) : base(A_0, ControlTypeEnum.FilterTree)
		{
			this.ooO_O0.OOOoo_. = A_0;
			A_0.O0.0oo. = true;
		}

		// Token: 0x0600511C RID: 20764 RVA: 0x0021A25C File Offset: 0x0021845C
		public void Build(Table Table, string ColNames)
		{
			this.ooO_O0.OOOoo_..O.0O000o. = Table;
			this.ooO_O0.OOOoo_..O.0O000o. = ColNames;
			this.ooO_O0.OOOoo_..O.0O000o.(ColNames);
			if (this.ooO_O0.OOOoo_..O_oOo__.0O__.() != null)
			{
				this.ooO_O0.OOOoo_..O_oOo__.0O__.().Visible = true;
			}
		}

		// Token: 0x040021BF RID: 8639
		private o_0O0O_o_ <<EMPTY_NAME>>;
	}
}
