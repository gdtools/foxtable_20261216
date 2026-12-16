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
	// Token: 0x02000223 RID: 547
	[o_00__("A0063")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTable : wElement, O__O__OoO_
	{
		// Token: 0x0600195F RID: 6495 RVA: 0x000A4DC7 File Offset: 0x000A2FC7
		public wTable(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oo00_O0._O. = new wRowCollection();
			this.o.OO__OO_0_. = new wRowCollection();
			this.O_oo0.0o0OO. = new wRowCollection();
			this.o.OO__OO_0_. = "●○";
			this.O_00Oo0o_00._o. = -1;
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001960 RID: 6496 RVA: 0x000A4E04 File Offset: 0x000A3004
		[o_00__("A0064")]
		public wRowCollection Head
		{
			get
			{
				return this.oo00_O0._O.;
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001961 RID: 6497 RVA: 0x000A4E0C File Offset: 0x000A300C
		public wRowCollection Body
		{
			get
			{
				return this.o.OO__OO_0_.;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x000A4E14 File Offset: 0x000A3014
		public wRowCollection Foot
		{
			get
			{
				return this.O_oo0.0o0OO.;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001963 RID: 6499 RVA: 0x000A4E1C File Offset: 0x000A301C
		// (set) Token: 0x06001964 RID: 6500 RVA: 0x000A4E24 File Offset: 0x000A3024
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

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x000A4E2D File Offset: 0x000A302D
		// (set) Token: 0x06001966 RID: 6502 RVA: 0x000A4E35 File Offset: 0x000A3035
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

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001967 RID: 6503 RVA: 0x000A4E3E File Offset: 0x000A303E
		// (set) Token: 0x06001968 RID: 6504 RVA: 0x000A4E46 File Offset: 0x000A3046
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

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001969 RID: 6505 RVA: 0x000A4E4F File Offset: 0x000A304F
		// (set) Token: 0x0600196A RID: 6506 RVA: 0x000A4E57 File Offset: 0x000A3057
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

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600196B RID: 6507 RVA: 0x000A4E60 File Offset: 0x000A3060
		// (set) Token: 0x0600196C RID: 6508 RVA: 0x000A4E68 File Offset: 0x000A3068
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

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x000A4E71 File Offset: 0x000A3071
		// (set) Token: 0x0600196E RID: 6510 RVA: 0x000A4E79 File Offset: 0x000A3079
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

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x0600196F RID: 6511 RVA: 0x000A4E8E File Offset: 0x000A308E
		// (set) Token: 0x06001970 RID: 6512 RVA: 0x000A4E96 File Offset: 0x000A3096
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

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001971 RID: 6513 RVA: 0x000A4E9F File Offset: 0x000A309F
		// (set) Token: 0x06001972 RID: 6514 RVA: 0x000A4EA7 File Offset: 0x000A30A7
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

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001973 RID: 6515 RVA: 0x000A4EB0 File Offset: 0x000A30B0
		// (set) Token: 0x06001974 RID: 6516 RVA: 0x000A4EB8 File Offset: 0x000A30B8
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

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x000A4EC1 File Offset: 0x000A30C1
		// (set) Token: 0x06001976 RID: 6518 RVA: 0x000A4EC9 File Offset: 0x000A30C9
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

		// Token: 0x06001977 RID: 6519 RVA: 0x000A4ED4 File Offset: 0x000A30D4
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

		// Token: 0x06001978 RID: 6520 RVA: 0x000A52A8 File Offset: 0x000A34A8
		private bool <<EMPTY_NAME>>(int A_0)
		{
			return this.Alternate >= 2 && (A_0 + 1) % this.Alternate == 0;
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x000A52D4 File Offset: 0x000A34D4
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

		// Token: 0x0600197A RID: 6522 RVA: 0x000A56DC File Offset: 0x000A38DC
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter, string Sort, List<string> dataCols)
		{
			this.CreateFromDataTable(dataTable, RowNum, Filter, Sort, dataCols.ToArray());
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x000A56F0 File Offset: 0x000A38F0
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

		// Token: 0x0600197C RID: 6524 RVA: 0x000A575C File Offset: 0x000A395C
		public void CreateFromDataTable(DataTable dataTable, bool RowNum, string Filter)
		{
			this.CreateFromDataTable(dataTable, RowNum, Filter, "");
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x000A576C File Offset: 0x000A396C
		public void CreateFromDataTable(DataTable dataTable, bool RowNum)
		{
			this.CreateFromDataTable(dataTable, RowNum, "", "");
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000A5780 File Offset: 0x000A3980
		public void CreateFromDataTable(DataTable dataTable)
		{
			this.CreateFromDataTable(dataTable, false, "", "");
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000A5794 File Offset: 0x000A3994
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

		// Token: 0x06001980 RID: 6528 RVA: 0x000A590A File Offset: 0x000A3B0A
		public void CreateFromTable(Table table, bool RowNum, List<string> Cols)
		{
			this.CreateFromTable(table, RowNum, Cols.ToArray());
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x000A591C File Offset: 0x000A3B1C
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

		// Token: 0x06001982 RID: 6530 RVA: 0x000A598C File Offset: 0x000A3B8C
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

		// Token: 0x06001983 RID: 6531 RVA: 0x000A59E3 File Offset: 0x000A3BE3
		public void CreateFromTable(Table table)
		{
			this.CreateFromTable(table, false);
		}

		// Token: 0x04000AB8 RID: 2744
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000AB9 RID: 2745
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000ABA RID: 2746
		private wRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000ABB RID: 2747
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ABC RID: 2748
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ABD RID: 2749
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ABE RID: 2750
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ABF RID: 2751
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AC0 RID: 2752
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AC1 RID: 2753
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AC2 RID: 2754
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AC3 RID: 2755
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AC4 RID: 2756
		private string <<EMPTY_NAME>>;
	}
}
