using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x02000315 RID: 789
	[o_00__("0581")]
	[ComVisible(true)]
	public class MultiDataMap
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x0012DEB8 File Offset: 0x0012C0B8
		public MultiDataMap()
		{
			this.O000OO.O0___. = new List<string>();
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x0012DECB File Offset: 0x0012C0CB
		public void Add(string Item)
		{
			this.O000OO.O0___..Add(Item);
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x0012DED9 File Offset: 0x0012C0D9
		// (set) Token: 0x06002AF5 RID: 10997 RVA: 0x0012DEE1 File Offset: 0x0012C0E1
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

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x0012DEEA File Offset: 0x0012C0EA
		// (set) Token: 0x06002AF7 RID: 10999 RVA: 0x0012DEF2 File Offset: 0x0012C0F2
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

		// Token: 0x06002AF8 RID: 11000 RVA: 0x0012DEFC File Offset: 0x0012C0FC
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

		// Token: 0x04001178 RID: 4472
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001179 RID: 4473
		private int <<EMPTY_NAME>>;

		// Token: 0x0400117A RID: 4474
		private int <<EMPTY_NAME>>;
	}
}
