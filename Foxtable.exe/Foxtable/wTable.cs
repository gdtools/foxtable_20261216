using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000230 RID: 560
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0063")]
	public class wTable : wElement, O__O__OoO_
	{
		// Token: 0x06001AAE RID: 6830 RVA: 0x000BD1EF File Offset: 0x000BB3EF
		public wTable(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oo00_O0._O. = new wRowCollection();
			this.o.OO__OO_0_. = new wRowCollection();
			this.O_oo0.0o0OO. = new wRowCollection();
			this.o.OO__OO_0_. = "●○";
			this.O_00Oo0o_00._o. = -1;
		}

		/// <summary>
		/// 表头
		/// </summary>
		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001AAF RID: 6831 RVA: 0x000BD22C File Offset: 0x000BB42C
		[o_00__("A0064")]
		public wRowCollection Head
		{
			get
			{
				return this.oo00_O0._O.;
			}
		}

		/// <summary>
		/// 表体
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x000BD234 File Offset: 0x000BB434
		public wRowCollection Body
		{
			get
			{
				return this.o.OO__OO_0_.;
			}
		}

		/// <summary>
		/// 表尾
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001AB1 RID: 6833 RVA: 0x000BD23C File Offset: 0x000BB43C
		public wRowCollection Foot
		{
			get
			{
				return this.O_oo0.0o0OO.;
			}
		}

		/// <summary>
		/// 用于设置行列的高亮显示方式
		/// </summary>
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x000BD244 File Offset: 0x000BB444
		// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x000BD24C File Offset: 0x000BB44C
		[o_00__("A0069")]
		public int Highlight
		{
			get
			{
				return this.oo00_O0._O.;
			}
			set
			{
				this.oo00_O0._O. = value;
			}
		}

		/// <summary>
		/// 设置交替行显示
		/// </summary>
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x000BD255 File Offset: 0x000BB455
		// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x000BD25D File Offset: 0x000BB45D
		[o_00__("A0070")]
		public int Alternate
		{
			get
			{
				return this.o.OO__OO_0_.;
			}
			set
			{
				this.o.OO__OO_0_. = value;
			}
		}

		/// <summary>
		/// 设置合并列数量
		/// </summary>
		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001AB6 RID: 6838 RVA: 0x000BD266 File Offset: 0x000BB466
		// (set) Token: 0x06001AB7 RID: 6839 RVA: 0x000BD26E File Offset: 0x000BB46E
		[o_00__("A0065")]
		public int MergeCols
		{
			get
			{
				return this.o_0_0oooo.o0O.;
			}
			set
			{
				this.o_0_0oooo.o0O. = value;
			}
		}

		/// <summary>
		/// 设置行头列数量，行头列通常用于显示行号
		/// </summary>
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001AB8 RID: 6840 RVA: 0x000BD277 File Offset: 0x000BB477
		// (set) Token: 0x06001AB9 RID: 6841 RVA: 0x000BD27F File Offset: 0x000BB47F
		[o_00__("A0066")]
		public int RowHead
		{
			get
			{
				return this.oOOo._O.;
			}
			set
			{
				this.oOOo._O. = value;
			}
		}

		/// <summary>
		/// 用于设置列宽
		/// </summary>
		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001ABA RID: 6842 RVA: 0x000BD288 File Offset: 0x000BB488
		// (set) Token: 0x06001ABB RID: 6843 RVA: 0x000BD290 File Offset: 0x000BB490
		[o_00__("A0071")]
		public string ColWidth
		{
			get
			{
				return this.oo00_O0._O.;
			}
			set
			{
				this.oo00_O0._O. = value;
			}
		}

		/// <summary>
		/// 设置逻辑值的替代显示符号, 默认True用符号●代替，False用符号○代替
		/// </summary>
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001ABC RID: 6844 RVA: 0x000BD299 File Offset: 0x000BB499
		// (set) Token: 0x06001ABD RID: 6845 RVA: 0x000BD2A1 File Offset: 0x000BB4A1
		[o_00__("A0074")]
		public string BooleanSymbol
		{
			get
			{
				return this.o.OO__OO_0_.;
			}
			set
			{
				if (value != null && value.Length == 2)
				{
					this.o.OO__OO_0_. = value;
				}
			}
		}

		/// <summary>
		/// 设置主键列
		/// </summary>
		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001ABE RID: 6846 RVA: 0x000BD2B6 File Offset: 0x000BB4B6
		// (set) Token: 0x06001ABF RID: 6847 RVA: 0x000BD2BE File Offset: 0x000BB4BE
		[o_00__("A0118")]
		public string Primarykey
		{
			get
			{
				return this.oOOo._O.;
			}
			set
			{
				this.oOOo._O. = value;
			}
		}

		/// <summary>
		/// 设置页码
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x000BD2C7 File Offset: 0x000BB4C7
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x000BD2CF File Offset: 0x000BB4CF
		[o_00__("A0118")]
		public int PageNumber
		{
			get
			{
				return this.O_00Oo0o_00._o.;
			}
			set
			{
				this.O_00Oo0o_00._o. = value;
			}
		}

		/// <summary>
		/// 设置表格的菜单
		/// </summary>
		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001AC2 RID: 6850 RVA: 0x000BD2D8 File Offset: 0x000BB4D8
		// (set) Token: 0x06001AC3 RID: 6851 RVA: 0x000BD2E0 File Offset: 0x000BB4E0
		[o_00__("A0117")]
		public string ActiveSheet
		{
			get
			{
				return this.O.O_0_O___oO.;
			}
			set
			{
				this.O.O_0_O___oO. = value;
			}
		}

		/// <summary>
		/// 指定在表格中选择不同单元格后，要执行的js事件代码
		/// </summary>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x000BD2E9 File Offset: 0x000BB4E9
		// (set) Token: 0x06001AC5 RID: 6853 RVA: 0x000BD2F1 File Offset: 0x000BB4F1
		[o_00__("A0147")]
		public string AfterSelChange
		{
			get
			{
				return this.O_00Oo0o_00._o.;
			}
			set
			{
				this.O_00Oo0o_00._o. = value;
			}
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000BD2FC File Offset: 0x000BB4FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<table id='",
				base.ID,
				"' name='",
				base.ID,
				"' class='fox_table"
			}));
			switch (this.Highlight)
			{
			case 0:
				A_0.Append(" fox_highligh_row fox_highligh_col");
				break;
			case 1:
				A_0.Append(" fox_highligh_row");
				break;
			case 2:
				A_0.Append(" fox_highligh_col");
				break;
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.Append(" data-fixed='" + Conversions.ToString(this.oo00_O0._O..Count) + "'");
			if (this.oo00_O0._O..Count > 0)
			{
				A_0.Append(" data-cols='" + Conversions.ToString(this.oo00_O0._O.[0].o0o._0O0o0..Count) + "'");
			}
			else if (this.o.OO__OO_0_..Count > 0)
			{
				A_0.Append(" data-cols='" + Conversions.ToString(this.o.OO__OO_0_.[0].o0o._0O0o0..Count) + "'");
			}
			else if (this.O_oo0.0o0OO..Count > 0)
			{
				A_0.Append(" data-cols='" + Conversions.ToString(this.O_oo0.0o0OO.[0].o0o._0O0o0..Count) + "'");
			}
			if (Operators.CompareString(this.O.O_0_O___oO., "", true) > 0)
			{
				A_0.Append(" data-activesheet='" + this.O.O_0_O___oO. + "'");
			}
			if (this.O_00Oo0o_00._o. >= 0)
			{
				A_0.Append(" data-pagenumber='" + Conversions.ToString(this.O_00Oo0o_00._o.) + "'");
			}
			if (Operators.CompareString(this.O_00Oo0o_00._o., "", true) > 0)
			{
				A_0.Append(" data-afterselchange='" + this.O_00Oo0o_00._o. + "'");
			}
			A_0.AppendLine(">");
			if (this.oo00_O0._O..Count > 0)
			{
				A_0.AppendLine("<thead>");
				int num = this.oo00_O0._O..Count - 1;
				for (int i = 0; i <= num; i++)
				{
					wTableRow wTableRow = this.oo00_O0._O.[i];
					wTableRow.ooo.0o. = true;
					wTableRow.ooo.0o.(A_0, i, this.oo00_O0._O., this.o_0_0oooo.o0O., false, 0, this.ColWidth);
				}
				A_0.AppendLine("</thead>");
			}
			if (this.o.OO__OO_0_..Count > 0)
			{
				A_0.AppendLine("<tbody>");
				int num2 = this.o.OO__OO_0_..Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					this.o.OO__OO_0_.[j].ooo.0o.(A_0, j, this.o.OO__OO_0_., this.o_0_0oooo.o0O., this.ooOO.o0.(j), this.oOOo._O., "");
				}
				A_0.AppendLine("</tbody>");
			}
			if (this.O_oo0.0o0OO..Count > 0)
			{
				A_0.AppendLine("<tfoot>");
				int num3 = this.O_oo0.0o0OO..Count - 1;
				for (int k = 0; k <= num3; k++)
				{
					this.O_oo0.0o0OO.[k].ooo.0o.(A_0, k, this.O_oo0.0o0OO., this.o_0_0oooo.o0O., false, this.oOOo._O., "");
				}
				A_0.AppendLine("</tfoot>");
			}
			A_0.AppendLine("</table>");
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000BD6D0 File Offset: 0x000BB8D0
		private bool <<EMPTY_NAME>>(int A_0)
		{
			return this.Alternate >= 2 && (A_0 + 1) % this.Alternate == 0;
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Filter">可选参数，指定筛选条件表达式</param>
		/// <param name="Sort">可选参数，指定排序列</param>
		/// <param name="dataCols">可选参数，指定要显示的列</param>
		// Token: 0x06001AC8 RID: 6856 RVA: 0x000BD6FC File Offset: 0x000BB8FC
		[o_00__("0074")]
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter, string Sort, params string[] dataCols)
		{
			if (RowNum)
			{
				this.RowHead = 1;
			}
			int num;
			foreach (string text in dataCols)
			{
				string text2 = text;
				if (Operators.CompareString(dataTable.DataCols[text].Caption, "", true) > 0)
				{
					text2 = dataTable.DataCols[text].Caption;
				}
				num = Math.Max(num, text2.Split(new char[]
				{
					'_'
				}).Length);
			}
			int num2 = num - 1;
			for (int j = 0; j <= num2; j++)
			{
				List<string> list = new List<string>();
				if (RowNum)
				{
					list.Add("");
				}
				foreach (string text3 in dataCols)
				{
					string text4 = text3;
					if (Operators.CompareString(dataTable.DataCols[text3].Caption, "", true) > 0)
					{
						text4 = dataTable.DataCols[text3].Caption;
					}
					string[] array = text4.Split(new char[]
					{
						'_'
					});
					if (array.Length > j)
					{
						list.Add(array[j]);
					}
					else
					{
						list.Add(array[array.Length - 1]);
					}
				}
				this.Head.AddRow(list);
			}
			DataColumn dataColumn = null;
			if (Operators.CompareString(this.Primarykey, "", true) > 0)
			{
				dataColumn = dataTable.BaseTable.Columns[this.Primarykey];
			}
			try
			{
				foreach (DataRow dataRow in dataTable.Select(Filter, Sort))
				{
					int num3;
					num3++;
					wTableRow wTableRow = this.Body.AddRow(new string[0]);
					if (dataColumn != null)
					{
						wTableRow.oOOo._O. = dataRow.BaseRow[dataColumn].ToString();
					}
					if (RowNum)
					{
						wTableRow.AddCell(num3.ToString(), "");
					}
					foreach (string text5 in dataCols)
					{
						if (dataRow.get_IsNull(text5))
						{
							wTableRow.AddCell("", "");
						}
						else if (dataTable.DataCols[text5].IsBoolean)
						{
							if (Conversions.ToBoolean(dataRow[text5]))
							{
								wTableRow.AddCell(Conversions.ToString(this.BooleanSymbol[0]), "");
							}
							else
							{
								wTableRow.AddCell(Conversions.ToString(this.BooleanSymbol[1]), "");
							}
						}
						else if (dataTable.DataCols[text5].IsDate)
						{
							wTableRow.AddCell(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[text5]), "yyyy-MM-dd"), "");
						}
						else
						{
							string name = dataTable.DataCols[text5].DataType.Name;
							if (Operators.CompareString(name, "single", true) == 0 || Operators.CompareString(name, "double", true) == 0 || Operators.CompareString(name, "decimal", true) == 0)
							{
								if (dataTable.DataCols[text5].BaseColumn.ExtendedProperties.Contains("displayformat"))
								{
									wTableRow.AddCell(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[text5]), dataTable.DataCols[text5].BaseColumn.ExtendedProperties["displayformat"].ToString()), "");
								}
								else
								{
									wTableRow.AddCell(Strings.Format(RuntimeHelpers.GetObjectValue(dataRow[text5]), "#0.00"), "");
								}
							}
							else
							{
								wTableRow.AddCell(dataRow[text5].ToString(), "");
							}
						}
					}
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Filter">可选参数，指定筛选条件表达式</param>
		/// <param name="Sort">可选参数，指定排序列</param>
		/// <param name="dataCols">可选参数，指定要显示的列</param>
		// Token: 0x06001AC9 RID: 6857 RVA: 0x000BDB04 File Offset: 0x000BBD04
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter, string Sort, List<string> dataCols)
		{
			this.CreateFromDataTable(dataTable, RowNum, Filter, Sort, dataCols.ToArray());
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Filter">可选参数，指定筛选条件表达式</param>
		/// <param name="Sort">可选参数，指定排序列</param>
		// Token: 0x06001ACA RID: 6858 RVA: 0x000BDB18 File Offset: 0x000BBD18
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter, string Sort)
		{
			List<string> list = new List<string>();
			try
			{
				foreach (DataCol dataCol in dataTable.DataCols)
				{
					list.Add(dataCol.Name);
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
			this.CreateFromDataTable(dataTable, RowNum, Filter, Sort, list.ToArray());
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Filter">可选参数，指定筛选条件表达式</param>
		// Token: 0x06001ACB RID: 6859 RVA: 0x000BDB84 File Offset: 0x000BBD84
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter)
		{
			this.CreateFromDataTable(dataTable, RowNum, Filter, "");
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		// Token: 0x06001ACC RID: 6860 RVA: 0x000BDB94 File Offset: 0x000BBD94
		public void CreateFromDataTable(DataTable dataTable, bool RowNum)
		{
			this.CreateFromDataTable(dataTable, RowNum, "", "");
		}

		/// <summary>
		/// 根据DataTable生成表格
		/// </summary>
		/// <param name="dataTable">DataTable类型，根据此DataTable生成表格</param>
		// Token: 0x06001ACD RID: 6861 RVA: 0x000BDBA8 File Offset: 0x000BBDA8
		public void CreateFromDataTable(DataTable dataTable)
		{
			this.CreateFromDataTable(dataTable, false, "", "");
		}

		/// <summary>
		/// 根据Table生成表格
		/// </summary>
		/// <param name="table">Table类型，根据此Table生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Cols">可选参数，用于指定要显示的列</param>
		// Token: 0x06001ACE RID: 6862 RVA: 0x000BDBBC File Offset: 0x000BBDBC
		public void CreateFromTable(Table table, bool RowNum, params string[] Cols)
		{
			if (RowNum)
			{
				this.RowHead = 1;
			}
			int num = table.Grid.Rows.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				List<string> list = new List<string>();
				if (RowNum)
				{
					if (i < table.Grid.Rows.Fixed)
					{
						list.Add("");
					}
					else
					{
						list.Add((i - table.Grid.Rows.Fixed + 1).ToString());
					}
				}
				foreach (string text in Cols)
				{
					if (table.Cols[text].IsBoolean() && i >= table.Grid.Rows.Fixed)
					{
						if (table.Grid.GetCellCheck(i, table.Grid.Cols[text].Index) == CheckEnum.Checked)
						{
							list.Add(Conversions.ToString(this.BooleanSymbol[0]));
						}
						else
						{
							list.Add(Conversions.ToString(this.BooleanSymbol[1]));
						}
					}
					else
					{
						list.Add(table.Grid.GetDataDisplay(i, text).ToString());
					}
				}
				if (i < table.Grid.Rows.Fixed)
				{
					this.Head.AddRow(list.ToArray());
				}
				else
				{
					this.Body.AddRow(list.ToArray());
				}
			}
		}

		/// <summary>
		/// 根据Table生成表格
		/// </summary>
		/// <param name="table">Table类型，根据此Table生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="Cols">可选参数，用于指定要显示的列</param>
		// Token: 0x06001ACF RID: 6863 RVA: 0x000BDD32 File Offset: 0x000BBF32
		public void CreateFromTable(Table table, bool RowNum, List<string> Cols)
		{
			this.CreateFromTable(table, RowNum, Cols.ToArray());
		}

		/// <summary>
		/// 根据Table生成表格
		/// </summary>
		/// <param name="table">Table类型，根据此Table生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		/// <param name="OnlyVisible">是否只包括可见列</param>
		// Token: 0x06001AD0 RID: 6864 RVA: 0x000BDD44 File Offset: 0x000BBF44
		public void CreateFromTable(Table table, bool RowNum, bool OnlyVisible)
		{
			List<string> list = new List<string>();
			int num = table.Cols.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (table.Cols[i].Visible)
				{
					list.Add(table.Cols[i].Name);
				}
			}
			this.CreateFromTable(table, RowNum, list.ToArray());
		}

		/// <summary>
		/// 根据Table生成表格
		/// </summary>
		/// <param name="table">Table类型，根据此Table生成表格</param>
		/// <param name="RowNum">可选参数，逻辑型，是否显示行号</param>
		// Token: 0x06001AD1 RID: 6865 RVA: 0x000BDDB4 File Offset: 0x000BBFB4
		public void CreateFromTable(Table table, bool RowNum)
		{
			List<string> list = new List<string>();
			int num = table.Cols.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				list.Add(table.Cols[i].Name);
			}
			this.CreateFromTable(table, RowNum, list.ToArray());
		}

		/// <summary>
		/// 根据Table生成表格
		/// </summary>
		/// <param name="table">Table类型，根据此Table生成表格</param>
		// Token: 0x06001AD2 RID: 6866 RVA: 0x000BDE0B File Offset: 0x000BC00B
		public void CreateFromTable(Table table)
		{
			this.CreateFromTable(table, false);
		}

		// Token: 0x04000B45 RID: 2885
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000B46 RID: 2886
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000B47 RID: 2887
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000B48 RID: 2888
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B49 RID: 2889
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B4A RID: 2890
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B4B RID: 2891
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B4C RID: 2892
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B4D RID: 2893
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B4E RID: 2894
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B4F RID: 2895
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B50 RID: 2896
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B51 RID: 2897
		private string <<EMPTY_NAME>>;
	}
}
