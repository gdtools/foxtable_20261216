using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Foxtable
{
	/// <summary>
	/// 根据数据表创建多列数据字典
	/// </summary>
	// Token: 0x02000328 RID: 808
	[o_00__("2653")]
	[ComVisible(true)]
	public class TableDataMap
	{
		/// <summary>
		/// 来源表
		/// </summary>
		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002D3B RID: 11579 RVA: 0x0014D8C7 File Offset: 0x0014BAC7
		// (set) Token: 0x06002D3C RID: 11580 RVA: 0x0014D8CF File Offset: 0x0014BACF
		public string DataTable
		{
			get
			{
				return this.OOo_o.O0.;
			}
			set
			{
				this.OOo_o.O0. = value;
			}
		}

		/// <summary>
		/// 取值列
		/// </summary>
		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002D3D RID: 11581 RVA: 0x0014D8D8 File Offset: 0x0014BAD8
		// (set) Token: 0x06002D3E RID: 11582 RVA: 0x0014D8E0 File Offset: 0x0014BAE0
		public string ValueCol
		{
			get
			{
				return this.o.__oO___0Oo.;
			}
			set
			{
				this.o.__oO___0Oo. = value;
			}
		}

		/// <summary>
		/// 显示列
		/// </summary>
		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002D3F RID: 11583 RVA: 0x0014D8E9 File Offset: 0x0014BAE9
		// (set) Token: 0x06002D40 RID: 11584 RVA: 0x0014D8F1 File Offset: 0x0014BAF1
		public string DisplayCol
		{
			get
			{
				return this.O__O_.oOOoOoO.;
			}
			set
			{
				this.O__O_.oOOoOoO. = value;
			}
		}

		/// <summary>
		/// 指定下拉的表格中，要显示哪些列的内容，不同的列之间用逗号隔开
		/// </summary>
		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06002D41 RID: 11585 RVA: 0x0014D8FA File Offset: 0x0014BAFA
		// (set) Token: 0x06002D42 RID: 11586 RVA: 0x0014D902 File Offset: 0x0014BB02
		public string ListCols
		{
			get
			{
				return this.oo0Oo.oo000_O.;
			}
			set
			{
				this.oo0Oo.oo000_O. = value;
			}
		}

		/// <summary>
		/// 过滤条件表达式，输入的时候，下拉列表只显示符合此条件的行
		/// </summary>
		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06002D43 RID: 11587 RVA: 0x0014D90B File Offset: 0x0014BB0B
		// (set) Token: 0x06002D44 RID: 11588 RVA: 0x0014D913 File Offset: 0x0014BB13
		public string Filter
		{
			get
			{
				return this.O_.__OOOO.;
			}
			set
			{
				this.O_.__OOOO. = value;
			}
		}

		/// <summary>
		/// 排序列
		/// </summary>
		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x0014D91C File Offset: 0x0014BB1C
		// (set) Token: 0x06002D46 RID: 11590 RVA: 0x0014D924 File Offset: 0x0014BB24
		public string Sort
		{
			get
			{
				return this.O00OO_oO.O.;
			}
			set
			{
				this.O00OO_oO.O. = value;
			}
		}

		/// <summary>
		/// 生成多列数据字典
		/// </summary>
		// Token: 0x06002D47 RID: 11591 RVA: 0x0014D92D File Offset: 0x0014BB2D
		public IDictionary CreateDataMap()
		{
			return OooOOoOOo.oooOoo.Oo.(this.DataTable, this.ListCols, this.ValueCol, this.DisplayCol, this.Filter, this.Sort);
		}

		// Token: 0x04001250 RID: 4688
		private string <<EMPTY_NAME>>;

		// Token: 0x04001251 RID: 4689
		private string <<EMPTY_NAME>>;

		// Token: 0x04001252 RID: 4690
		private string <<EMPTY_NAME>>;

		// Token: 0x04001253 RID: 4691
		private string <<EMPTY_NAME>>;

		// Token: 0x04001254 RID: 4692
		private string <<EMPTY_NAME>>;

		// Token: 0x04001255 RID: 4693
		private string <<EMPTY_NAME>>;
	}
}
