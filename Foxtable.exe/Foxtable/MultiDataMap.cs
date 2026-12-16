using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	/// <summary>
	/// 用于生成多列数据字典
	/// </summary>
	// Token: 0x02000324 RID: 804
	[ComVisible(true)]
	[o_00__("0581")]
	public class MultiDataMap
	{
		// Token: 0x06002D11 RID: 11537 RVA: 0x0014D428 File Offset: 0x0014B628
		public MultiDataMap()
		{
			this.O000OO.O0___. = new List<string>();
		}

		/// <summary>
		/// 增加项目
		/// </summary>
		/// <param name="Item">要增加的项目，每一列的内容用符号“|”隔开</param>
		// Token: 0x06002D12 RID: 11538 RVA: 0x0014D43B File Offset: 0x0014B63B
		public void Add(string Item)
		{
			this.O000OO.O0___..Add(Item);
		}

		/// <summary>
		/// 显示列序号
		/// </summary>
		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x0014D449 File Offset: 0x0014B649
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x0014D451 File Offset: 0x0014B651
		public int DisplayCol
		{
			get
			{
				return this.O000OO.O0___.;
			}
			set
			{
				this.O000OO.O0___. = value;
			}
		}

		/// <summary>
		/// 取值列序号
		/// </summary>
		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x0014D45A File Offset: 0x0014B65A
		// (set) Token: 0x06002D16 RID: 11542 RVA: 0x0014D462 File Offset: 0x0014B662
		public int ValueCol
		{
			get
			{
				return this.o._OooOo.;
			}
			set
			{
				this.o._OooOo. = value;
			}
		}

		/// <summary>
		/// 生成多列数据字典
		/// </summary>
		// Token: 0x06002D17 RID: 11543 RVA: 0x0014D46C File Offset: 0x0014B66C
		public IDictionary CreateDataMap()
		{
			IDictionary result;
			if (this.O000OO.O0___..Count == 0)
			{
				result = null;
			}
			else
			{
				DataTable dataTable = new DataTable();
				int num = this.O000OO.O0___.[0].Split(new char[]
				{
					'|'
				}).Length - 1;
				for (int i = 0; i <= num; i++)
				{
					dataTable.Columns.Add("C" + i.ToString(), typeof(string));
				}
				try
				{
					foreach (string text in this.O000OO.O0___.)
					{
						string[] array = text.Split(new char[]
						{
							'|'
						});
						DataRow dataRow = dataTable.NewRow();
						int num2 = Math.Min(dataTable.Columns.Count - 1, array.Length - 1);
						for (int j = 0; j <= num2; j++)
						{
							dataRow[j] = array[j];
						}
						dataTable.Rows.Add(dataRow);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				result = new MultiColumnDictionary(dataTable, "C" + this.ValueCol.ToString(), null, this.DisplayCol);
			}
			return result;
		}

		// Token: 0x04001248 RID: 4680
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001249 RID: 4681
		private int <<EMPTY_NAME>>;

		// Token: 0x0400124A RID: 4682
		private int <<EMPTY_NAME>>;
	}
}
