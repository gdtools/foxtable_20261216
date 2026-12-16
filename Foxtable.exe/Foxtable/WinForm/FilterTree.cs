using System;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 筛选树
	/// </summary>
	// Token: 0x02000504 RID: 1284
	[ComVisible(true)]
	[o_00__("3369")]
	public class FilterTree : Control
	{
		// Token: 0x06005405 RID: 21509 RVA: 0x002570F9 File Offset: 0x002552F9
		internal FilterTree(o_0O0O_o_ A_0) : base(A_0, ControlTypeEnum.FilterTree)
		{
			this.ooO_O0.OOOoo_. = A_0;
			A_0.O0.0oo. = true;
		}

		/// <summary>
		/// 生成筛选树
		/// </summary>
		/// <param name="Table">要筛选的Table</param>
		/// <param name="ColNames">指定分组列，不同的列之间用符号"|"隔开，例如"产品|客户"</param>
		// Token: 0x06005406 RID: 21510 RVA: 0x00257114 File Offset: 0x00255314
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

		// Token: 0x040022B1 RID: 8881
		private o_0O0O_o_ <<EMPTY_NAME>>;
	}
}
