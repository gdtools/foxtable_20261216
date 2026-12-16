using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000287 RID: 647
	[o_00__("0680")]
	public class Filler
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x000CA5C3 File Offset: 0x000C87C3
		public Filler()
		{
			this.o.OO__0OOo_. = true;
			this.o.000o0____o0O. = true;
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x000CA5D9 File Offset: 0x000C87D9
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x000CA5E1 File Offset: 0x000C87E1
		public DataTable SourceTable
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000CA5EA File Offset: 0x000C87EA
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x000CA5F2 File Offset: 0x000C87F2
		public DataTable DataTable
		{
			get
			{
				return this.O.O_0.;
			}
			set
			{
				this.O.O_0. = value;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x000CA5FC File Offset: 0x000C87FC
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x000CA6C0 File Offset: 0x000C88C0
		public string SourceCols
		{
			get
			{
				string result;
				if (Operators.CompareString(this.Oo_0_o__.o_oo_., "", true) > 0)
				{
					result = this.Oo_0_o__.o_oo_.;
				}
				else if (Operators.CompareString(this.O.O_0., "", true) > 0)
				{
					result = this.O.O_0.;
				}
				else
				{
					string text = "";
					try
					{
						foreach (DataCol dataCol in this.SourceTable.DataCols)
						{
							if (this.DataTable.DataCols.Contains(dataCol.Name))
							{
								text = text + "," + dataCol.Name;
							}
						}
					}
					finally
					{
						IEnumerator<DataCol> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text.Substring(1);
				}
				return result;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x000CA6CC File Offset: 0x000C88CC
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x000CA790 File Offset: 0x000C8990
		public string DataCols
		{
			get
			{
				string result;
				if (Operators.CompareString(this.O.O_0., "", true) > 0)
				{
					result = this.O.O_0.;
				}
				else if (Operators.CompareString(this.Oo_0_o__.o_oo_., "", true) > 0)
				{
					result = this.Oo_0_o__.o_oo_.;
				}
				else
				{
					string text = "";
					try
					{
						foreach (DataCol dataCol in this.SourceTable.DataCols)
						{
							if (this.DataTable.DataCols.Contains(dataCol.Name))
							{
								text = text + "," + dataCol.Name;
							}
						}
					}
					finally
					{
						IEnumerator<DataCol> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					result = text.Substring(1);
				}
				return result;
			}
			set
			{
				this.O.O_0. = value;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x000CA799 File Offset: 0x000C8999
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x000CA7A1 File Offset: 0x000C89A1
		public string Filter
		{
			get
			{
				return this.O0_OO0Oo_o.0.;
			}
			set
			{
				this.O0_OO0Oo_o.0. = value;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x000CA7AA File Offset: 0x000C89AA
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x000CA7B2 File Offset: 0x000C89B2
		public bool ExcludeExistValue
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x000CA7BB File Offset: 0x000C89BB
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x000CA7C3 File Offset: 0x000C89C3
		public bool ExcludeNullValue
		{
			get
			{
				return this.O._0o0O__O0_.;
			}
			set
			{
				this.O._0o0O__O0_. = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x000CA7CC File Offset: 0x000C89CC
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x000CA7D4 File Offset: 0x000C89D4
		public bool Distinct
		{
			get
			{
				return this.o.OO__0OOo_.;
			}
			set
			{
				this.o.OO__0OOo_. = value;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x000CA7DD File Offset: 0x000C89DD
		// (set) Token: 0x06001F4D RID: 8013 RVA: 0x000CA7E5 File Offset: 0x000C89E5
		public bool Append
		{
			get
			{
				return this.o.000o0____o0O.;
			}
			set
			{
				this.o.000o0____o0O. = value;
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000CA7EE File Offset: 0x000C89EE
		public void Fill()
		{
			if (this.Distinct)
			{
				this.O.O_0.();
				return;
			}
			this.O.O_0.();
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000CA805 File Offset: 0x000C8A05
		internal void <<EMPTY_NAME>>()
		{
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000CA808 File Offset: 0x000C8A08
		internal void <<EMPTY_NAME>>()
		{
			string[] array = this.SourceCols.Split(new char[]
			{
				','
			});
			string text = array[0];
			int num = array.Length - 1;
			for (int i = 1; i <= num; i++)
			{
				text = text + "," + array[i];
			}
			DataView dataView = new DataView(this.SourceTable.BaseTable, this.Filter, text, DataViewRowState.CurrentRows);
			string[] array2 = this.DataCols.Split(new char[]
			{
				','
			});
			string text2 = array2[0];
			int num2 = array2.Length - 1;
			for (int j = 1; j <= num2; j++)
			{
				text2 = text2 + "," + array2[j];
			}
			DataView dataView2 = new DataView(this.DataTable.BaseTable, "", text2, DataViewRowState.CurrentRows);
			int num3 = 0;
			object[] array3 = new object[array2.Length - 1 + 1];
			int count = this.DataTable.BaseTable.Rows.Count;
			List<Table> list = new List<Table>();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this.DataTable && table.foxGrid.AllowAddNew)
					{
						list.Add(table);
						table.foxGrid.AllowAddNew = false;
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			OO_00oOO.LockBaseMainForm();
			this.DataTable.StopRedraw();
			try
			{
				DataTable dataTable = this.DataTable.BaseTable;
				int num4 = dataView.Count - 1;
				int k = 0;
				while (k <= num4)
				{
					if (!this.Distinct || k <= 0)
					{
						goto IL_1E7;
					}
					bool flag = true;
					int num5 = array.Length - 1;
					for (int l = 0; l <= num5; l++)
					{
						if (Operators.CompareString(dataView[k][array[l]].ToString(), dataView[k - 1][array[l]].ToString(), true) != 0)
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						goto IL_1E7;
					}
					IL_2DB:
					k++;
					continue;
					IL_1E7:
					bool flag2 = false;
					int num6 = array.Length - 1;
					for (int m = 0; m <= num6; m++)
					{
						if (this.ExcludeNullValue && dataView[k].Row.IsNull(array[m]))
						{
							flag2 = true;
							break;
						}
						array3[m] = RuntimeHelpers.GetObjectValue(dataView[k][array[m]]);
					}
					if ((this.ExcludeNullValue && flag2) || (this.ExcludeExistValue && dataView2.Find(array3) >= 0))
					{
						goto IL_2DB;
					}
					num3++;
					DataRow dataRow;
					if (!this.Append && num3 <= count)
					{
						dataRow = dataTable.Rows[num3 - 1];
					}
					else
					{
						dataRow = dataTable.NewRow();
					}
					int num7 = array2.Length - 1;
					for (int n = 0; n <= num7; n++)
					{
						dataRow[array2[n]] = RuntimeHelpers.GetObjectValue(array3[n]);
					}
					if (dataRow.RowState == DataRowState.Detached)
					{
						dataTable.Rows.Add(dataRow);
						goto IL_2DB;
					}
					goto IL_2DB;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				try
				{
					foreach (Table table2 in list)
					{
						table2.foxGrid.AllowAddNew = true;
					}
				}
				finally
				{
					List<Table>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				this.DataTable.ResumeRedraw();
				OO_00oOO.UnlockBaseMainForm();
			}
		}

		// Token: 0x04000D0D RID: 3341
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000D0E RID: 3342
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000D0F RID: 3343
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D10 RID: 3344
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D11 RID: 3345
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D12 RID: 3346
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D13 RID: 3347
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D14 RID: 3348
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D15 RID: 3349
		private bool <<EMPTY_NAME>>;
	}
}
