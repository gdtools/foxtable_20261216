using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200009E RID: 158
	[o_00__("3367")]
	[ComVisible(true)]
	public class InlineGroupTableBuilder
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001E4CD File Offset: 0x0001C6CD
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001E4D5 File Offset: 0x0001C6D5
		public string TableName { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001E4DE File Offset: 0x0001C6DE
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001E4E6 File Offset: 0x0001C6E6
		public DataTable DataTable { get; set; }

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001E4EF File Offset: 0x0001C6EF
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001E4F7 File Offset: 0x0001C6F7
		public string ParentCol { get; set; }

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001E500 File Offset: 0x0001C700
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001E508 File Offset: 0x0001C708
		public string ChildCol { get; set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001E511 File Offset: 0x0001C711
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001E519 File Offset: 0x0001C719
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal List<O0o_0> Totals { get; set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0001E522 File Offset: 0x0001C722
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0001E52A File Offset: 0x0001C72A
		public string Filter { get; set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0001E533 File Offset: 0x0001C733
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0001E53B File Offset: 0x0001C73B
		public bool IncludeParentCol { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001E544 File Offset: 0x0001C744
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001E54C File Offset: 0x0001C74C
		public bool GridTree { get; set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001E555 File Offset: 0x0001C755
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001E55D File Offset: 0x0001C75D
		public int ExpandTo { get; set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0001E566 File Offset: 0x0001C766
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0001E56E File Offset: 0x0001C76E
		public bool OnlyGroupRows { get; set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0001E577 File Offset: 0x0001C777
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0001E57F File Offset: 0x0001C77F
		public int PreserveTo { get; set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0001E588 File Offset: 0x0001C788
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x0001E590 File Offset: 0x0001C790
		public bool ShowTreeInParentCol { get; set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0001E599 File Offset: 0x0001C799
		[o_00__("3699")]
		public MRPExtendTables Additions { get; }

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001E5A4 File Offset: 0x0001C7A4
		public InlineGroupTableBuilder(string A_0, DataTable A_1)
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oO.O_0o_oO__00. = new HashSet<string>();
			this.TableName = A_0;
			this.DataTable = A_1;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
		public InlineGroupTableBuilder(string A_0)
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oO.O_0o_oO__00. = new HashSet<string>();
			this.TableName = A_0;
			this.DataTable = this.DataTable;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001E649 File Offset: 0x0001C849
		public InlineGroupTableBuilder()
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oO.O_0o_oO__00. = new HashSet<string>();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001E680 File Offset: 0x0001C880
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Build(params object[] args)
		{
			if (args.Length == 0)
			{
				this.Build();
				return;
			}
			if (args.Length == 1)
			{
				this.Build(Conversions.ToBoolean(args[0]));
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001E6A4 File Offset: 0x0001C8A4
		public DataTable Build()
		{
			return this.Build(false);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001E6B0 File Offset: 0x0001C8B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(params object[] args)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
			string newName = Conversions.ToString(args[1]);
			if (!(objectValue is bool))
			{
				if (objectValue is string)
				{
					string column = Conversions.ToString(objectValue);
					switch (args.Length)
					{
					case 2:
						this.AddTotal(column, newName);
						return;
					case 3:
					{
						AggregateRange aggregateRange = (AggregateRange)Conversions.ToInteger(args[2]);
						this.AddTotal(column, newName, aggregateRange);
						return;
					}
					case 4:
					{
						AggregateRange aggregateRange2 = (AggregateRange)Conversions.ToInteger(args[2]);
						AggregateType aggregateType = (AggregateType)Conversions.ToInteger(args[3]);
						this.AddTotal(column, newName, aggregateRange2, aggregateType);
						break;
					}
					default:
						return;
					}
				}
				return;
			}
			bool count = Conversions.ToBoolean(objectValue);
			int num = args.Length;
			if (num == 2)
			{
				this.AddTotal(count, newName);
				return;
			}
			if (num != 3)
			{
				return;
			}
			AggregateRange aggregateRange3 = (AggregateRange)Conversions.ToInteger(args[2]);
			this.AddTotal(count, newName, aggregateRange3);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001E775 File Offset: 0x0001C975
		public void AddTotal(string Column, string newName)
		{
			this.AddTotal(Column, newName, AggregateRange.Both, AggregateType.Sum);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001E781 File Offset: 0x0001C981
		public void AddTotal(string Column, string newName, AggregateRange AggregateRange)
		{
			this.AddTotal(Column, newName, AggregateRange, AggregateType.Sum);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001E78D File Offset: 0x0001C98D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(string Column, string newName, int AggregateRange)
		{
			this.AddTotal(Column, newName, (AggregateRange)AggregateRange);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001E798 File Offset: 0x0001C998
		public void AddTotal(string Column, string newName, AggregateRange AggregateRange, AggregateType AggregateType)
		{
			if (!this.oO.O_0o_oO__00..Contains(newName))
			{
				this.oO.O_0o_oO__00..Add(newName);
				this.Totals.Add(new O0o_0(Column, newName, AggregateRange, AggregateType));
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001E7CA File Offset: 0x0001C9CA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(string Column, string newName, int AggregateRange, int AggregateType)
		{
			this.AddTotal(Column, newName, (AggregateRange)AggregateRange, (AggregateType)AggregateType);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001E7D7 File Offset: 0x0001C9D7
		public void AddTotal(bool Count, string newName)
		{
			this.AddTotal(true, newName, AggregateRange.Both);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001E7E2 File Offset: 0x0001C9E2
		public void AddTotal(bool Count, string newName, AggregateRange AggregateRange)
		{
			if (!this.oO.O_0o_oO__00..Contains(newName))
			{
				this.oO.O_0o_oO__00..Add(newName);
				this.Totals.Add(new O0o_0(true, newName, AggregateRange));
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001E812 File Offset: 0x0001CA12
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(bool Count, string newName, int AggregateRange)
		{
			this.AddTotal(Count, newName, (AggregateRange)AggregateRange);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001E820 File Offset: 0x0001CA20
		public DataTable Build(bool OnlyDataTable)
		{
			int num;
			DataTable result;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(this.TableName, "", true) != 0)
				{
					goto IL_2E;
				}
				IL_1C:
				num2 = 3;
				this.TableName = OooOOoOOo.O.o__.("统计表");
				IL_2E:
				num2 = 4;
				if (!OO_00oOO.DataTables.Contains(this.TableName) || OnlyDataTable)
				{
					goto IL_B3;
				}
				IL_45:
				num2 = 5;
				if (!OO_00oOO.DataTables[this.TableName].AddByCode)
				{
					goto IL_70;
				}
				IL_5E:
				num2 = 6;
				OO_00oOO.DataTables.Delete(this.TableName);
				IL_70:
				num2 = 7;
				if (!OO_00oOO.DataTables.Contains(this.TableName))
				{
					goto IL_B3;
				}
				IL_84:
				num2 = 8;
				MessageBox.Show("表" + this.TableName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_A9:
				num2 = 9;
				result = null;
				goto IL_504;
				IL_B3:
				num2 = 10;
				DataTable dataTable = this.O__.__O_0Ooo_.();
				IL_BE:
				num2 = 11;
				dataTable.TableName = this.TableName;
				IL_CE:
				num2 = 12;
				if (!OnlyDataTable)
				{
					goto IL_101;
				}
				IL_D4:
				num2 = 13;
				DataTable dataTable2 = new DataTable(dataTable, null, null, "", O00O0_oo_.O_._0o_Oo0.());
				IL_EC:
				num2 = 14;
				dataTable2.Oo0O._.();
				IL_F6:
				num2 = 15;
				result = dataTable2;
				goto IL_504;
				IL_101:
				num2 = 16;
				if (!this.OnlyGroupRows || dataTable.Rows.Count <= 0)
				{
					goto IL_2BC;
				}
				IL_121:
				num2 = 17;
				List<DataRow> list = new List<DataRow>();
				IL_12B:
				num2 = 18;
				int num3 = dataTable.Rows.Count - 2;
				for (int i = 1; i <= num3; i++)
				{
					IL_146:
					num2 = 19;
					if (Conversions.ToInteger(dataTable.Rows[i]["sys_Hierarchy_Level"]) == Conversions.ToInteger(dataTable.Rows[i + 1]["sys_Hierarchy_Level"]) && Conversions.ToInteger(dataTable.Rows[i]["sys_Hierarchy_Level"]) > 0)
					{
						IL_1A7:
						num2 = 20;
						list.Add(dataTable.Rows[i]);
					}
					else
					{
						IL_1C1:
						num2 = 22;
						if (Conversions.ToInteger(dataTable.Rows[i]["sys_Hierarchy_Level"]) > Conversions.ToInteger(dataTable.Rows[i + 1]["sys_Hierarchy_Level"]))
						{
							IL_202:
							num2 = 23;
							list.Add(dataTable.Rows[i]);
						}
					}
					IL_21A:
					num2 = 24;
				}
				IL_22C:
				num2 = 25;
				if (Conversions.ToInteger(dataTable.Rows[dataTable.Rows.Count - 1]["sys_Hierarchy_Level"]) <= 0)
				{
					goto IL_27F;
				}
				IL_25B:
				num2 = 26;
				list.Add(dataTable.Rows[dataTable.Rows.Count - 1]);
				IL_27F:
				num2 = 27;
				List<DataRow>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataRow dataRow = enumerator.Current;
					IL_296:
					num2 = 28;
					dataRow.Delete();
					IL_2A0:
					num2 = 29;
				}
				IL_2AC:
				num2 = 30;
				((IDisposable)enumerator).Dispose();
				IL_2BC:
				num2 = 31;
				if (this.PreserveTo <= -1)
				{
					goto IL_32D;
				}
				IL_2C8:
				num2 = 32;
				new List<DataRow>();
				IL_2D1:
				num2 = 33;
				for (int j = dataTable.Rows.Count - 1; j >= 0; j += -1)
				{
					IL_2E6:
					num2 = 34;
					if (Conversions.ToInteger(dataTable.Rows[j]["sys_Hierarchy_Level"]) > this.PreserveTo)
					{
						IL_30E:
						num2 = 35;
						dataTable.Rows.RemoveAt(j);
					}
					IL_31F:
					num2 = 36;
				}
				IL_32D:
				num2 = 37;
				dataTable.AcceptChanges();
				IL_337:
				num2 = 38;
				O00O0_oo_.o0._OO.().Tables.Add(dataTable);
				IL_34B:
				num2 = 39;
				OO_00oOO.DataTables.oO._Oo.(new DataTable(dataTable, null, null, this.TableName, O00O0_oo_.O_._0o_Oo0.()));
				IL_36C:
				num2 = 40;
				OO_00oOO.DataTables[this.TableName].Oo0O._.();
				IL_384:
				num2 = 41;
				OO_00oOO.DataTables[this.TableName].AddByCode = true;
				IL_39D:
				num2 = 42;
				new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), OO_00oOO.DataTables[this.TableName].BaseTable);
				IL_3C0:
				num2 = 43;
				OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[this.TableName]);
				IL_3DD:
				num2 = 44;
				Main.O0.oOO00..O.0o_Oo0__.(this.TableName, true, false);
				IL_3F2:
				num2 = 45;
				if (!this.ShowTreeInParentCol || !this.IncludeParentCol)
				{
					goto IL_443;
				}
				IL_405:
				num2 = 46;
				OO_00oOO.DataTables[this.TableName].o.OO00o__o00. = this.ParentCol;
				IL_423:
				num2 = 47;
				OO_00oOO.Tables[this.TableName].O.__Oo0_0. = this.ParentCol;
				goto IL_47F;
				IL_443:
				num2 = 49;
				OO_00oOO.DataTables[this.TableName].o.OO00o__o00. = this.ChildCol;
				IL_461:
				num2 = 50;
				OO_00oOO.Tables[this.TableName].O.__Oo0_0. = this.ChildCol;
				IL_47F:
				num2 = 51;
				OO_00oOO.DataTables[this.TableName].oO000.O000_o. = true;
				IL_498:
				num2 = 52;
				if (!this.GridTree)
				{
					goto IL_4F0;
				}
				IL_4A3:
				num2 = 53;
				OO_00oOO.Tables[this.TableName].HierarchyData = true;
				IL_4BC:
				num2 = 54;
				if (this.ExpandTo <= -1)
				{
					goto IL_4F0;
				}
				IL_4C8:
				num2 = 55;
				((oO0__0Oo0)OO_00oOO.Tables[this.TableName].Grid).o_0_0_0._OO_00.(this.ExpandTo);
				IL_4F0:
				num2 = 56;
				result = OO_00oOO.DataTables[this.TableName];
				IL_504:
				goto IL_63A;
				IL_509:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_5FB:
				goto IL_62F;
				IL_5FD:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_60D:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_5FD;
			}
			IL_62F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_63A:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001EE8C File Offset: 0x0001D08C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001EEA6 File Offset: 0x0001D0A6
		public fxDataSource BuildDataSource()
		{
			return this.O__.__O_0Ooo_.();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		private fxDataSource <<EMPTY_NAME>>()
		{
			int num;
			fxDataSource result;
			int num12;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				fxDataSource fxDataSource = this.O0O.O0_o.();
				IL_11:
				num2 = 3;
				DataView a_ = new DataView(this.DataTable.BaseTable, this.Filter, this.ChildCol, DataViewRowState.CurrentRows);
				IL_33:
				num2 = 4;
				DataView a_2 = new DataView(this.DataTable.BaseTable, this.Filter, this.ParentCol, DataViewRowState.CurrentRows);
				IL_55:
				num2 = 5;
				string text = string.Concat(new string[]
				{
					"(",
					this.ParentCol,
					" Is Null And ",
					this.ChildCol,
					" Is Not Null) or (",
					this.ParentCol,
					" = ",
					this.ChildCol,
					")"
				});
				IL_B1:
				num2 = 6;
				if (Operators.CompareString(this.Filter, "", true) <= 0)
				{
					goto IL_FC;
				}
				IL_C7:
				num2 = 7;
				text = string.Concat(new string[]
				{
					"(",
					text,
					") And (",
					this.Filter,
					")"
				});
				IL_FC:
				num2 = 8;
				DataRow[] array = this.DataTable.BaseTable.Select(text, this.ChildCol, DataViewRowState.CurrentRows);
				IL_11A:
				num2 = 9;
				HashSet<string> hashSet = OooOOoOOo.o0oo.0O00_o.(this.DataTable.BaseTable, this.Filter, "", this.ParentCol);
				IL_140:
				num2 = 10;
				HashSet<string> hashSet2 = OooOOoOOo.o0oo.0O00_o.(this.DataTable.BaseTable, this.Filter, "", this.ChildCol);
				IL_166:
				num2 = 11;
				Dictionary<DataRow, List<DataRow>> dictionary = new Dictionary<DataRow, List<DataRow>>();
				IL_170:
				num2 = 12;
				hashSet.ExceptWith(hashSet2);
				IL_17C:
				num2 = 13;
				foreach (DataRow dataRow in array)
				{
					IL_18F:
					num2 = 14;
					hashSet.Add(dataRow[this.ChildCol].ToString());
					IL_1AC:
					num2 = 15;
				}
				IL_1BD:
				num2 = 16;
				List<string> list = new List<string>();
				IL_1C7:
				num2 = 17;
				list.AddRange(hashSet);
				IL_1D3:
				num2 = 18;
				list.Sort();
				IL_1DD:
				num2 = 19;
				hashSet.Clear();
				IL_1E7:
				num2 = 20;
				hashSet2.Clear();
				IL_1F1:
				num2 = 21;
				List<string>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					IL_208:
					num2 = 22;
					if (Operators.CompareString(text2, "", true) != 0)
					{
						IL_21A:
						num2 = 24;
						this.O0O.O0_o.(fxDataSource, a_2, a_, text2, new List<string>(), dictionary, 0);
					}
					IL_233:
					num2 = 25;
				}
				IL_23F:
				num2 = 26;
				((IDisposable)enumerator).Dispose();
				IL_24F:
				num2 = 27;
				int num3 = fxDataSource.Rows.Count - 1;
				for (int j = 0; j <= num3; j++)
				{
					IL_26A:
					num2 = 28;
					DataRow dataRow2 = fxDataSource.Rows[j];
					IL_27D:
					num2 = 29;
					int num4 = Conversions.ToInteger(dataRow2["sys_Hierarchy_Level"]);
					IL_293:
					num2 = 30;
					List<O0o_0>.Enumerator enumerator2 = this.Totals.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						O0o_0 o0o_ = enumerator2.Current;
						IL_2B1:
						num2 = 31;
						int num5 = 0;
						IL_2B7:
						num2 = 32;
						double num6 = 0.0;
						IL_2C5:
						num2 = 33;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Min)
						{
							IL_2D2:
							num2 = 34;
							num6 = double.MaxValue;
						}
						else
						{
							IL_2E2:
							num2 = 36;
							if (o0o_.O_._0o0oo_Oo.() == AggregateType.Max)
							{
								IL_2EF:
								num2 = 37;
								num6 = double.MinValue;
							}
						}
						IL_2FD:
						num2 = 38;
						int num7 = j;
						IL_304:
						num2 = 39;
						int num8 = fxDataSource.Rows.Count - 1;
						IL_317:
						num2 = 40;
						if (o0o_.O_._0o0oo_Oo.() == AggregateRange.Self)
						{
							IL_323:
							num2 = 41;
							num8 = j;
						}
						else
						{
							IL_32C:
							num2 = 43;
							if (o0o_.O_._0o0oo_Oo.() == AggregateRange.Sub)
							{
								IL_339:
								num2 = 44;
								num7 = j + 1;
							}
						}
						IL_342:
						num2 = 45;
						int num9 = num7;
						int num10 = num8;
						for (int k = num9; k <= num10; k++)
						{
							IL_352:
							num2 = 46;
							DataRow dataRow3 = fxDataSource.Rows[k];
							IL_365:
							num2 = 47;
							if (k > j && Conversions.ToInteger(dataRow3["sys_Hierarchy_Level"]) <= num4)
							{
								break;
							}
							IL_386:
							num2 = 49;
							List<DataRow> list2 = dictionary[dataRow3];
							IL_394:
							num2 = 50;
							num5 += list2.Count;
							IL_3A3:
							num2 = 51;
							if (o0o_.O_._0o0oo_Oo.() != AggregateType.Count)
							{
								IL_3B3:
								num2 = 53;
								List<DataRow>.Enumerator enumerator3 = list2.GetEnumerator();
								while (enumerator3.MoveNext())
								{
									DataRow dataRow4 = enumerator3.Current;
									IL_3CD:
									num2 = 54;
									if (!dataRow4.IsNull(o0o_.O_._0o0oo_Oo.()))
									{
										IL_3E3:
										num2 = 56;
										switch (o0o_.O_._0o0oo_Oo.())
										{
										case AggregateType.Sum:
										case AggregateType.Average:
											IL_408:
											num2 = 58;
											num6 += Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]);
											break;
										case AggregateType.Max:
											IL_446:
											num2 = 62;
											num6 = Math.Max(num6, Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]));
											break;
										case AggregateType.Min:
											IL_425:
											num2 = 60;
											num6 = Math.Min(num6, Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]));
											break;
										}
									}
									IL_465:
									num2 = 64;
								}
								IL_474:
								num2 = 65;
								((IDisposable)enumerator3).Dispose();
							}
							IL_484:
							num2 = 66;
						}
						IL_496:
						num2 = 67;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Average && num5 > 0)
						{
							IL_4A8:
							num2 = 68;
							num6 /= (double)num5;
						}
						IL_4B3:
						num2 = 69;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Count)
						{
							IL_4C0:
							num2 = 70;
							dataRow2[o0o_.O_O0o._O.()] = num5;
						}
						else
						{
							IL_4DA:
							num2 = 72;
							dataRow2[o0o_.O_O0o._O.()] = num6;
						}
						IL_4F2:
						num2 = 73;
					}
					IL_501:
					num2 = 74;
					((IDisposable)enumerator2).Dispose();
					IL_511:
					num2 = 75;
				}
				IL_523:
				num2 = 76;
				dictionary.Clear();
				IL_52D:
				num2 = 77;
				result = fxDataSource;
				IL_533:
				goto IL_6BD;
				IL_538:
				int num11 = num12 + 1;
				num12 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num11);
				IL_67E:
				goto IL_6B2;
				IL_680:
				num12 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_690:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num12 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_680;
			}
			IL_6B2:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6BD:
			if (num12 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001F5A0 File Offset: 0x0001D7A0
		private void <<EMPTY_NAME>>(fxDataSource A_0, DataView A_1, DataView A_2, string A_3, List<string> A_4, Dictionary<DataRow, List<DataRow>> A_5, int A_6)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!A_4.Contains(A_3))
				{
					goto IL_65;
				}
				IL_14:
				num2 = 3;
				MessageBox.Show(string.Concat(new string[]
				{
					"发现循环引用：",
					string.Join("→", A_4.ToArray()),
					"→",
					A_3,
					"\r\n无法完成统计!"
				}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				goto IL_31D;
				IL_65:
				num2 = 5;
				DataRow dataRow = A_0.NewRow();
				IL_6E:
				num2 = 6;
				string text = "";
				IL_77:
				num2 = 7;
				if (A_4.Count <= 0)
				{
					goto IL_B5;
				}
				IL_83:
				num2 = 8;
				text = A_4[A_4.Count - 1];
				IL_97:
				num2 = 9;
				if (!this.IncludeParentCol)
				{
					goto IL_D1;
				}
				IL_A2:
				num2 = 10;
				dataRow[this.ParentCol] = text;
				goto IL_D1;
				IL_B5:
				num2 = 12;
				if (!this.IncludeParentCol)
				{
					goto IL_D1;
				}
				IL_C0:
				num2 = 13;
				dataRow[this.ParentCol] = A_3;
				IL_D1:
				num2 = 14;
				A_4.Add(A_3);
				IL_DD:
				num2 = 15;
				DataRowView[] array = A_2.FindRows(A_3);
				IL_EA:
				num2 = 16;
				dataRow[this.ChildCol] = A_3;
				IL_FB:
				num2 = 17;
				dataRow["sys_Hierarchy_Level"] = A_6;
				IL_110:
				num2 = 18;
				IEnumerator<o0_0_0oO> enumerator = this.Additions.GetEnumerator();
				while (enumerator.MoveNext())
				{
					o0_0_0oO o0_0_0oO = enumerator.Current;
					IL_12B:
					num2 = 19;
					int num3 = o0_0_0oO.o__O_0.O_OOo.().Find(A_3);
					IL_13E:
					num2 = 20;
					if (num3 >= 0)
					{
						IL_146:
						num2 = 21;
						dataRow[o0_0_0oO.oO0.__OO0__ooo.()] = RuntimeHelpers.GetObjectValue(o0_0_0oO.o__O_0.O_OOo.()[num3][o0_0_0oO.oOoo.0O_.()]);
					}
					IL_175:
					num2 = 22;
				}
				IL_181:
				num2 = 23;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_18F:
				num2 = 24;
				A_0.Rows.Add(dataRow);
				IL_19E:
				num2 = 25;
				List<DataRow> list = new List<DataRow>();
				IL_1A8:
				num2 = 26;
				foreach (DataRowView dataRowView in array)
				{
					IL_1BB:
					num2 = 27;
					if (A_6 == 0 || Operators.CompareString(dataRowView[this.ParentCol].ToString(), text, true) == 0)
					{
						IL_1DE:
						num2 = 28;
						list.Add(dataRowView.Row);
					}
					IL_1EF:
					num2 = 29;
				}
				IL_200:
				num2 = 30;
				A_5[dataRow] = list;
				IL_20D:
				num2 = 31;
				array = A_1.FindRows(A_3);
				IL_21A:
				num2 = 32;
				HashSet<string> hashSet = new HashSet<string>();
				IL_224:
				num2 = 33;
				foreach (DataRowView dataRowView2 in array)
				{
					IL_23A:
					num2 = 34;
					if (Operators.CompareString(dataRowView2[this.ChildCol].ToString(), A_3, true) != 0)
					{
						IL_25C:
						num2 = 36;
						if (!dataRowView2.Row.IsNull(this.ChildCol) && !hashSet.Contains(dataRowView2[this.ChildCol].ToString()))
						{
							IL_291:
							num2 = 38;
							if (Operators.CompareString(dataRowView2[this.ParentCol].ToString(), A_3, true) == 0)
							{
								IL_2B0:
								num2 = 40;
								hashSet.Add(dataRowView2[this.ChildCol].ToString());
								IL_2CD:
								num2 = 41;
								List<string> list2 = new List<string>();
								IL_2D7:
								num2 = 42;
								list2.AddRange(A_4);
								IL_2E3:
								num2 = 43;
								this.O0O.O0_o.(A_0, A_1, A_2, dataRowView2[this.ChildCol].ToString(), list2, A_5, A_6 + 1);
							}
						}
					}
					IL_309:
					num2 = 44;
				}
				IL_31D:
				goto IL_423;
				IL_322:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_3E4:
				goto IL_418;
				IL_3E6:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3F6:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3E6;
			}
			IL_418:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_423:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001F9F4 File Offset: 0x0001DBF4
		private fxDataSource <<EMPTY_NAME>>()
		{
			fxDataSource fxDataSource = new fxDataSource();
			if (this.ShowTreeInParentCol)
			{
				if (this.IncludeParentCol)
				{
					fxDataSource.Columns.Add(this.ParentCol, typeof(string));
				}
				fxDataSource.Columns.Add(this.ChildCol, typeof(string));
			}
			else
			{
				fxDataSource.Columns.Add(this.ChildCol, typeof(string));
				if (this.IncludeParentCol)
				{
					fxDataSource.Columns.Add(this.ParentCol, typeof(string));
				}
			}
			try
			{
				foreach (o0_0_0oO o0_0_0oO in this.Additions)
				{
					o0_0_0oO.o__O_0.O_OOo.(true);
					fxDataSource.Columns.Add(o0_0_0oO.oO0.__OO0__ooo.(), o0_0_0oO.o__O_0.O_OOo.().BaseTable.Columns[o0_0_0oO.oOoo.0O_.()].DataType);
					fxDataSource.Columns[o0_0_0oO.oO0.__OO0__ooo.()].MaxLength = o0_0_0oO.o__O_0.O_OOo.().BaseTable.Columns[o0_0_0oO.oOoo.0O_.()].MaxLength;
				}
			}
			finally
			{
				IEnumerator<o0_0_0oO> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			try
			{
				foreach (O0o_0 o0o_ in this.Totals)
				{
					if (o0o_.O_._0o0oo_Oo.() == AggregateType.Count)
					{
						fxDataSource.Columns.Add(o0o_.O_O0o._O.(), typeof(int));
					}
					else
					{
						fxDataSource.Columns.Add(o0o_.O_O0o._O.(), typeof(double));
					}
				}
			}
			finally
			{
				List<O0o_0>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			fxDataSource.Columns.Add("sys_Hierarchy_Level", typeof(int));
			return fxDataSource;
		}

		// Token: 0x04000168 RID: 360
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000169 RID: 361
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400016A RID: 362
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400016B RID: 363
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400016C RID: 364
		[CompilerGenerated]
		private List<O0o_0> <<EMPTY_NAME>>;

		// Token: 0x0400016D RID: 365
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400016E RID: 366
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400016F RID: 367
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000170 RID: 368
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000171 RID: 369
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000172 RID: 370
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000173 RID: 371
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000174 RID: 372
		[CompilerGenerated]
		private MRPExtendTables <<EMPTY_NAME>>;

		// Token: 0x04000175 RID: 373
		private HashSet<string> <<EMPTY_NAME>>;
	}
}
