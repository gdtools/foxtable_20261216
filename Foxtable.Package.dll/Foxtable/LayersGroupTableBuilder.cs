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
	// Token: 0x020000A4 RID: 164
	[o_00__("3368")]
	[ComVisible(true)]
	public class LayersGroupTableBuilder
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00020A04 File Offset: 0x0001EC04
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00020A0C File Offset: 0x0001EC0C
		public string TableName { get; set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x00020A15 File Offset: 0x0001EC15
		// (set) Token: 0x0600064A RID: 1610 RVA: 0x00020A1D File Offset: 0x0001EC1D
		public DataTable DataTable { get; set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00020A26 File Offset: 0x0001EC26
		// (set) Token: 0x0600064C RID: 1612 RVA: 0x00020A2E File Offset: 0x0001EC2E
		public string PathCol { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x00020A37 File Offset: 0x0001EC37
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x00020A3F File Offset: 0x0001EC3F
		public string NameCol { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00020A48 File Offset: 0x0001EC48
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00020A50 File Offset: 0x0001EC50
		public string Separator { get; set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x00020A5C File Offset: 0x0001EC5C
		internal char Separator2
		{
			get
			{
				char result;
				if (Operators.CompareString(this.Separator, "", true) > 0)
				{
					result = this.Separator[0];
				}
				return result;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00020A8B File Offset: 0x0001EC8B
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00020A93 File Offset: 0x0001EC93
		public object[] lengths { get; set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00020A9C File Offset: 0x0001EC9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int[] lengths2
		{
			get
			{
				List<int> list = new List<int>();
				checked
				{
					int[] result;
					if (this.lengths == null)
					{
						result = list.ToArray();
					}
					else
					{
						object[] array = this.lengths;
						for (int i = 0; i < array.Length; i++)
						{
							object objectValue = RuntimeHelpers.GetObjectValue(array[i]);
							list.Add(Conversions.ToInteger(objectValue));
						}
						result = list.ToArray();
					}
					return result;
				}
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x00020AF4 File Offset: 0x0001ECF4
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00020AFC File Offset: 0x0001ECFC
		internal List<O0o_0> Totals { get; set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00020B05 File Offset: 0x0001ED05
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x00020B0D File Offset: 0x0001ED0D
		public string Filter { get; set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00020B16 File Offset: 0x0001ED16
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00020B1E File Offset: 0x0001ED1E
		public bool GridTree { get; set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00020B27 File Offset: 0x0001ED27
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00020B2F File Offset: 0x0001ED2F
		public int ExpandTo { get; set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00020B38 File Offset: 0x0001ED38
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00020B40 File Offset: 0x0001ED40
		public bool OnlyGroupRows { get; set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00020B49 File Offset: 0x0001ED49
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x00020B51 File Offset: 0x0001ED51
		public int PreserveTo { get; set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00020B5A File Offset: 0x0001ED5A
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00020B62 File Offset: 0x0001ED62
		public bool ShowTreeInPathCol { get; set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00020B6B File Offset: 0x0001ED6B
		[o_00__("3699")]
		public MRPExtendTables Additions { get; }

		// Token: 0x06000664 RID: 1636 RVA: 0x00020B74 File Offset: 0x0001ED74
		public LayersGroupTableBuilder(string A_0, DataTable A_1)
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oOoOO.O__O_00o. = new HashSet<string>();
			this.TableName = A_0;
			this.DataTable = A_1;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00020BC4 File Offset: 0x0001EDC4
		public LayersGroupTableBuilder(string A_0)
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oOoOO.O__O_00o. = new HashSet<string>();
			this.TableName = A_0;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00020C02 File Offset: 0x0001EE02
		public LayersGroupTableBuilder()
		{
			this.Totals = new List<O0o_0>();
			this.ExpandTo = 0;
			this.PreserveTo = -1;
			this.Additions = new MRPExtendTables();
			this.oOoOO.O__O_00o. = new HashSet<string>();
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00020C39 File Offset: 0x0001EE39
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

		// Token: 0x06000668 RID: 1640 RVA: 0x00020C5D File Offset: 0x0001EE5D
		public DataTable Build()
		{
			return this.Build(false);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00020C68 File Offset: 0x0001EE68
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

		// Token: 0x0600066A RID: 1642 RVA: 0x00020D2D File Offset: 0x0001EF2D
		public void AddTotal(string Column, string newName)
		{
			this.AddTotal(Column, newName, AggregateRange.Both, AggregateType.Sum);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00020D39 File Offset: 0x0001EF39
		public void AddTotal(string Column, string newName, AggregateRange AggregateRange)
		{
			this.AddTotal(Column, newName, AggregateRange, AggregateType.Sum);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00020D45 File Offset: 0x0001EF45
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(string Column, string newName, int AggregateRange)
		{
			this.AddTotal(Column, newName, (AggregateRange)AggregateRange);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00020D50 File Offset: 0x0001EF50
		public void AddTotal(string Column, string newName, AggregateRange AggregateRange, AggregateType AggregateType)
		{
			if (!this.oOoOO.O__O_00o..Contains(newName))
			{
				this.oOoOO.O__O_00o..Add(newName);
				this.Totals.Add(new O0o_0(Column, newName, AggregateRange, AggregateType));
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00020D82 File Offset: 0x0001EF82
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(string Column, string newName, int AggregateRange, int AggregateType)
		{
			this.AddTotal(Column, newName, (AggregateRange)AggregateRange, (AggregateType)AggregateType);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00020D8F File Offset: 0x0001EF8F
		public void AddTotal(bool Count, string newName)
		{
			this.AddTotal(true, newName, AggregateRange.Both);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00020D9A File Offset: 0x0001EF9A
		public void AddTotal(bool Count, string newName, AggregateRange AggregateRange)
		{
			if (!this.oOoOO.O__O_00o..Contains(newName))
			{
				this.oOoOO.O__O_00o..Add(newName);
				this.Totals.Add(new O0o_0(true, newName, AggregateRange));
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00020DCA File Offset: 0x0001EFCA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTotal(bool Count, string newName, int AggregateRange)
		{
			this.AddTotal(Count, newName, (AggregateRange)AggregateRange);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00020DD8 File Offset: 0x0001EFD8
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
				goto IL_674;
				IL_B3:
				num2 = 10;
				DataTable dataTable = this.oO0Oo_0o.o_o.();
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
				goto IL_674;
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
				if (!this.GridTree)
				{
					goto IL_660;
				}
				IL_400:
				num2 = 46;
				OO_00oOO.DataTables[this.TableName].oO000.O000_o. = true;
				IL_419:
				num2 = 47;
				if (!this.ShowTreeInPathCol && Operators.CompareString(this.NameCol, "", true) != 0)
				{
					goto IL_4AB;
				}
				IL_437:
				num2 = 48;
				if (this.lengths2 == null || this.lengths2.Length <= 0)
				{
					goto IL_47C;
				}
				IL_44D:
				num2 = 49;
				OO_00oOO.Tables[this.TableName].oo00O.o.(this.PathCol, this.lengths2, this.ExpandTo);
				goto IL_5C8;
				IL_47C:
				num2 = 51;
				OO_00oOO.Tables[this.TableName].oo00O.o.(this.PathCol, this.Separator2, this.ExpandTo);
				goto IL_5C8;
				IL_4AB:
				num2 = 53;
				OO_00oOO.Tables[this.TableName].o0o.00_00. = this.PathCol;
				IL_4C9:
				num2 = 54;
				OO_00oOO.Tables[this.TableName].OO_oo__._O0_. = this.NameCol;
				IL_4E7:
				num2 = 55;
				OO_00oOO.Tables[this.TableName].o_O_00_OO_.0O. = this.ExpandTo;
				IL_505:
				num2 = 56;
				if (this.lengths2 == null || this.lengths2.Length <= 0)
				{
					goto IL_575;
				}
				IL_51B:
				num2 = 57;
				OO_00oOO.Tables[this.TableName].o_0_OO0o.OO.(this.PathCol, this.NameCol, this.lengths2, this.ExpandTo);
				IL_54B:
				num2 = 58;
				OO_00oOO.Tables[this.TableName].OO0_0o.0_OO. = string.Join<int>("", this.lengths2);
				goto IL_5C8;
				IL_575:
				num2 = 60;
				OO_00oOO.Tables[this.TableName].oo00O.o.(this.PathCol, this.NameCol, this.Separator2, this.ExpandTo);
				IL_5A5:
				num2 = 61;
				OO_00oOO.Tables[this.TableName].Ooo.0o. = Conversions.ToString(this.Separator2);
				IL_5C8:
				num2 = 62;
				if (!this.ShowTreeInPathCol && Operators.CompareString(this.NameCol, "", true) != 0)
				{
					goto IL_624;
				}
				IL_5E6:
				num2 = 63;
				OO_00oOO.DataTables[this.TableName].o.OO00o__o00. = this.PathCol;
				IL_604:
				num2 = 64;
				OO_00oOO.Tables[this.TableName].O.__Oo0_0. = this.PathCol;
				goto IL_660;
				IL_624:
				num2 = 66;
				OO_00oOO.DataTables[this.TableName].o.OO00o__o00. = this.NameCol;
				IL_642:
				num2 = 67;
				OO_00oOO.Tables[this.TableName].O.__Oo0_0. = this.NameCol;
				IL_660:
				num2 = 68;
				result = OO_00oOO.DataTables[this.TableName];
				IL_674:
				goto IL_7DA;
				IL_679:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_79B:
				goto IL_7CF;
				IL_79D:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7AD:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_79D;
			}
			IL_7CF:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7DA:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000215E4 File Offset: 0x0001F7E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000215FE File Offset: 0x0001F7FE
		public fxDataSource BuildDataSource()
		{
			return this.oO0Oo_0o.o_o.();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00021608 File Offset: 0x0001F808
		private fxDataSource <<EMPTY_NAME>>()
		{
			int num;
			fxDataSource result;
			int num19;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				fxDataSource fxDataSource = this.oo_OO.o_0000O0.();
				IL_11:
				num2 = 3;
				DataView dataView = new DataView(this.DataTable.BaseTable, this.Filter, this.PathCol, DataViewRowState.CurrentRows);
				IL_33:
				num2 = 4;
				Dictionary<DataRow, List<DataRow>> dictionary = new Dictionary<DataRow, List<DataRow>>();
				IL_3C:
				num2 = 5;
				string left = "";
				IL_45:
				num2 = 6;
				int num3 = dataView.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_5A:
					num2 = 7;
					if (!dataView[i].Row.IsNull(this.PathCol))
					{
						IL_7A:
						num2 = 9;
						List<DataRow> list = new List<DataRow>();
						IL_84:
						num2 = 10;
						string text = dataView[i][this.PathCol].ToString();
						IL_A2:
						num2 = 11;
						if (i <= 0 || Operators.CompareString(left, text, true) != 0)
						{
							IL_B9:
							num2 = 13;
							int num4;
							if (this.lengths2 != null && this.lengths2.Length > 0)
							{
								IL_D5:
								num2 = 14;
								if (this.lengths2.Length == 1)
								{
									IL_E3:
									num2 = 15;
									num4 = text.Length / this.lengths2[0] - 1;
								}
								else
								{
									IL_FF:
									num2 = 17;
									int num5 = 0;
									IL_105:
									num2 = 18;
									int num6 = 0;
									IL_10B:
									num2 = 19;
									num4 = -1;
									for (;;)
									{
										IL_147:
										num2 = 21;
										if (num6 >= text.Length)
										{
											break;
										}
										IL_113:
										num2 = 22;
										num6 += this.lengths2[num5];
										IL_124:
										num2 = 23;
										num4++;
										IL_12D:
										num2 = 24;
										if (num5 < this.lengths2.Length - 1)
										{
											IL_13E:
											num2 = 25;
											num5++;
										}
									}
								}
							}
							else
							{
								IL_157:
								num2 = 28;
								if (Operators.CompareString(Conversions.ToString(this.Separator2), "", true) > 0)
								{
									IL_173:
									num2 = 29;
									num4 = text.Split(new char[]
									{
										this.Separator2
									}).Length - 1;
								}
							}
							IL_192:
							num2 = 30;
							list.Add(dataView[i].Row);
							IL_1AA:
							num2 = 31;
							int num7 = i + 1;
							int num8 = dataView.Count - 1;
							for (int j = num7; j <= num8; j++)
							{
								IL_1C3:
								num2 = 32;
								string text2 = dataView[j][this.PathCol].ToString();
								IL_1E1:
								num2 = 33;
								if (Operators.CompareString(text2, text, true) == 0)
								{
									IL_1F0:
									num2 = 34;
									list.Add(dataView[j].Row);
								}
								else
								{
									IL_20A:
									num2 = 36;
									if (this.lengths2 != null && this.lengths2.Length > 0)
									{
										IL_220:
										num2 = 37;
										if (!text2.StartsWith(text, StringComparison.OrdinalIgnoreCase))
										{
											break;
										}
									}
									else
									{
										IL_231:
										num2 = 40;
										if (Operators.CompareString(Conversions.ToString(this.Separator2), "", true) > 0)
										{
											IL_24D:
											num2 = 41;
											if (!text2.StartsWith(text + Conversions.ToString(this.Separator2), StringComparison.OrdinalIgnoreCase))
											{
												break;
											}
										}
									}
								}
								IL_26C:
								num2 = 43;
							}
							IL_27E:
							num2 = 44;
							DataRow dataRow = fxDataSource.NewRow();
							IL_28A:
							num2 = 45;
							dataRow[this.PathCol] = RuntimeHelpers.GetObjectValue(dataView[i][this.PathCol]);
							IL_2B3:
							num2 = 46;
							dataRow["sys_Hierarchy_Level"] = num4;
							IL_2C9:
							num2 = 47;
							if (Operators.CompareString(this.NameCol, "", true) > 0)
							{
								IL_2E0:
								num2 = 48;
								dataRow[this.NameCol] = RuntimeHelpers.GetObjectValue(dataView[i][this.NameCol]);
							}
							IL_309:
							num2 = 49;
							IEnumerator<o0_0_0oO> enumerator = this.Additions.GetEnumerator();
							while (enumerator.MoveNext())
							{
								o0_0_0oO o0_0_0oO = enumerator.Current;
								IL_324:
								num2 = 50;
								int num9 = o0_0_0oO.o__O_0.O_OOo.().Find(text);
								IL_337:
								num2 = 51;
								if (num9 >= 0)
								{
									IL_33F:
									num2 = 52;
									dataRow[o0_0_0oO.oO0.__OO0__ooo.()] = RuntimeHelpers.GetObjectValue(o0_0_0oO.o__O_0.O_OOo.()[num9][o0_0_0oO.oOoo.0O_.()]);
								}
								IL_36F:
								num2 = 53;
							}
							IL_37B:
							num2 = 54;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
							IL_389:
							num2 = 55;
							fxDataSource.Rows.Add(dataRow);
							IL_39A:
							num2 = 56;
							dictionary[dataRow] = list;
							IL_3A8:
							num2 = 57;
							left = text;
						}
					}
					IL_3AF:
					num2 = 58;
				}
				IL_3C1:
				num2 = 59;
				int num10 = fxDataSource.Rows.Count - 1;
				for (int k = 0; k <= num10; k++)
				{
					IL_3DC:
					num2 = 60;
					DataRow dataRow2 = fxDataSource.Rows[k];
					IL_3EF:
					num2 = 61;
					int num11 = Conversions.ToInteger(dataRow2["sys_Hierarchy_Level"]);
					IL_405:
					num2 = 62;
					List<O0o_0>.Enumerator enumerator2 = this.Totals.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						O0o_0 o0o_ = enumerator2.Current;
						IL_423:
						num2 = 63;
						int num12 = 0;
						IL_429:
						num2 = 64;
						double num13 = 0.0;
						IL_437:
						num2 = 65;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Min)
						{
							IL_444:
							num2 = 66;
							num13 = double.MaxValue;
						}
						else
						{
							IL_454:
							num2 = 68;
							if (o0o_.O_._0o0oo_Oo.() == AggregateType.Max)
							{
								IL_461:
								num2 = 69;
								num13 = double.MinValue;
							}
						}
						IL_46F:
						num2 = 70;
						int num14 = k;
						IL_476:
						num2 = 71;
						int num15 = fxDataSource.Rows.Count - 1;
						IL_489:
						num2 = 72;
						if (o0o_.O_._0o0oo_Oo.() == AggregateRange.Self)
						{
							IL_495:
							num2 = 73;
							num15 = k;
						}
						else
						{
							IL_49E:
							num2 = 75;
							if (o0o_.O_._0o0oo_Oo.() == AggregateRange.Sub)
							{
								IL_4AB:
								num2 = 76;
								num14 = k + 1;
							}
						}
						IL_4B4:
						num2 = 77;
						int num16 = num14;
						int num17 = num15;
						for (int l = num16; l <= num17; l++)
						{
							IL_4C4:
							num2 = 78;
							DataRow dataRow3 = fxDataSource.Rows[l];
							IL_4D7:
							num2 = 79;
							if (l > k && Conversions.ToInteger(dataRow3["sys_Hierarchy_Level"]) <= num11)
							{
								break;
							}
							IL_4F8:
							num2 = 81;
							List<DataRow> list2 = dictionary[dataRow3];
							IL_506:
							num2 = 82;
							num12 += list2.Count;
							IL_515:
							num2 = 83;
							if (o0o_.O_._0o0oo_Oo.() != AggregateType.Count)
							{
								IL_525:
								num2 = 85;
								List<DataRow>.Enumerator enumerator3 = list2.GetEnumerator();
								while (enumerator3.MoveNext())
								{
									DataRow dataRow4 = enumerator3.Current;
									IL_53F:
									num2 = 86;
									if (!dataRow4.IsNull(o0o_.O_._0o0oo_Oo.()))
									{
										IL_555:
										num2 = 88;
										switch (o0o_.O_._0o0oo_Oo.())
										{
										case AggregateType.Sum:
										case AggregateType.Average:
											IL_57A:
											num2 = 90;
											num13 += Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]);
											break;
										case AggregateType.Max:
											IL_5B8:
											num2 = 94;
											num13 = Math.Max(num13, Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]));
											break;
										case AggregateType.Min:
											IL_597:
											num2 = 92;
											num13 = Math.Min(num13, Conversions.ToDouble(dataRow4[o0o_.O_._0o0oo_Oo.()]));
											break;
										}
									}
									IL_5D7:
									num2 = 96;
								}
								IL_5E6:
								num2 = 97;
								((IDisposable)enumerator3).Dispose();
							}
							IL_5F6:
							num2 = 98;
						}
						IL_608:
						num2 = 99;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Average && num12 > 0)
						{
							IL_61A:
							num2 = 100;
							num13 /= (double)num12;
						}
						IL_625:
						num2 = 101;
						if (o0o_.O_._0o0oo_Oo.() == AggregateType.Count)
						{
							IL_632:
							num2 = 102;
							dataRow2[o0o_.O_O0o._O.()] = num12;
						}
						else
						{
							IL_64C:
							num2 = 104;
							dataRow2[o0o_.O_O0o._O.()] = num13;
						}
						IL_664:
						num2 = 105;
					}
					IL_673:
					num2 = 106;
					((IDisposable)enumerator2).Dispose();
					IL_683:
					num2 = 107;
				}
				IL_695:
				num2 = 108;
				dictionary.Clear();
				IL_69F:
				num2 = 109;
				result = fxDataSource;
				IL_6A5:
				goto IL_8AF;
				IL_6AA:
				int num18 = num19 + 1;
				num19 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num18);
				IL_870:
				goto IL_8A4;
				IL_872:
				num19 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_882:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num19 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_872;
			}
			IL_8A4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_8AF:
			if (num19 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00021EEC File Offset: 0x000200EC
		private fxDataSource <<EMPTY_NAME>>()
		{
			fxDataSource fxDataSource = new fxDataSource();
			fxDataSource.Columns.Add(this.PathCol, typeof(string));
			if (Operators.CompareString(this.NameCol, "", true) > 0)
			{
				fxDataSource.Columns.Add(this.NameCol, typeof(string));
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

		// Token: 0x040001A2 RID: 418
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001A3 RID: 419
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040001A4 RID: 420
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001A5 RID: 421
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001A6 RID: 422
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001A7 RID: 423
		[CompilerGenerated]
		private object[] <<EMPTY_NAME>>;

		// Token: 0x040001A8 RID: 424
		[CompilerGenerated]
		private List<O0o_0> <<EMPTY_NAME>>;

		// Token: 0x040001A9 RID: 425
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x040001AA RID: 426
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001AB RID: 427
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040001AC RID: 428
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001AD RID: 429
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040001AE RID: 430
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040001AF RID: 431
		[CompilerGenerated]
		private MRPExtendTables <<EMPTY_NAME>>;

		// Token: 0x040001B0 RID: 432
		private HashSet<string> <<EMPTY_NAME>>;
	}
}
