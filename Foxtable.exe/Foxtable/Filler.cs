using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 数据填充器
	/// </summary>
	// Token: 0x02000297 RID: 663
	[o_00__("0680")]
	public class Filler
	{
		// Token: 0x06002160 RID: 8544 RVA: 0x000EA15F File Offset: 0x000E835F
		public Filler()
		{
			this.o.OO__0OOo_. = true;
			this.o.000o0____o0O. = true;
		}

		/// <summary>
		/// 数据来源表
		/// </summary>
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x000EA175 File Offset: 0x000E8375
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x000EA17D File Offset: 0x000E837D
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

		/// <summary>
		/// 数据接收表
		/// </summary>
		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000EA186 File Offset: 0x000E8386
		// (set) Token: 0x06002164 RID: 8548 RVA: 0x000EA18E File Offset: 0x000E838E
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

		/// <summary>
		/// 数据来源列，不同的列用逗号分割
		/// </summary>
		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000EA198 File Offset: 0x000E8398
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x000EA25C File Offset: 0x000E845C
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

		/// <summary>
		/// 数据接收列，不同的列用逗号分割
		/// </summary>
		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x000EA268 File Offset: 0x000E8468
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x000EA32C File Offset: 0x000E852C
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

		/// <summary>
		/// 填充条件
		/// </summary>
		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000EA335 File Offset: 0x000E8535
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x000EA33D File Offset: 0x000E853D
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

		/// <summary>
		/// 是否排除接收表中已经存在的内容
		/// </summary>
		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x000EA346 File Offset: 0x000E8546
		// (set) Token: 0x0600216C RID: 8556 RVA: 0x000EA34E File Offset: 0x000E854E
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

		/// <summary>
		/// 是否排除空白值
		/// </summary>
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000EA357 File Offset: 0x000E8557
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x000EA35F File Offset: 0x000E855F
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

		/// <summary>
		/// 是否排除重复内容
		/// </summary>
		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x000EA368 File Offset: 0x000E8568
		// (set) Token: 0x06002170 RID: 8560 RVA: 0x000EA370 File Offset: 0x000E8570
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

		/// <summary>
		/// 是否在原有数据之后填充，如果设置为False，则会清空原有数据
		/// </summary>
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000EA379 File Offset: 0x000E8579
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x000EA381 File Offset: 0x000E8581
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

		/// <summary>
		/// 开始填充
		/// </summary>
		// Token: 0x06002173 RID: 8563 RVA: 0x000EA38A File Offset: 0x000E858A
		public void Fill()
		{
			if (this.Distinct)
			{
				this.O.O_0.();
				return;
			}
			this.O.O_0.();
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x000EA3A1 File Offset: 0x000E85A1
		internal void <<EMPTY_NAME>>()
		{
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x000EA3A4 File Offset: 0x000E85A4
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

		// Token: 0x04000DF3 RID: 3571
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000DF4 RID: 3572
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000DF5 RID: 3573
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DF6 RID: 3574
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DF7 RID: 3575
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DF8 RID: 3576
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF9 RID: 3577
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DFA RID: 3578
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DFB RID: 3579
		private bool <<EMPTY_NAME>>;
	}
}
