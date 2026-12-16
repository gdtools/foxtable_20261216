using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200023C RID: 572
	[ComVisible(true)]
	[o_00__("2314")]
	public class SQLJoinTableBuilder
	{
		// Token: 0x06001A9B RID: 6811 RVA: 0x000AB640 File Offset: 0x000A9840
		public SQLJoinTableBuilder(string A_0, string A_1)
		{
			this.o_O.oo_OOo. = 30;
			this.O0_O_.OoOo. = true;
			this.O0_O_.OoOo. = new List<SQLJoinTableBuilder>();
			this.OO.0oo_o. = new List<SQLJoinTableBuilder>();
			this.o_o0_o.0_. = new List<SQLJoinTableBuilder>();
			this.O0_O_.OoOo. = new List<oooOo00o00oO0>();
			this.O0_O_.OoOo. = new Dictionary<string, string[]>();
			this.ooO00.__. = DataServerTypeEnum.Access;
			this.TableName = A_0;
			this.BaseTable = A_1;
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000AB6AE File Offset: 0x000A98AE
		// (set) Token: 0x06001A9D RID: 6813 RVA: 0x000AB6B6 File Offset: 0x000A98B6
		public string ConnectionName
		{
			get
			{
				return this.o_O.oo_OOo.;
			}
			set
			{
				this.o_O.oo_OOo. = value;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000AB6BF File Offset: 0x000A98BF
		// (set) Token: 0x06001A9F RID: 6815 RVA: 0x000AB6C7 File Offset: 0x000A98C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string BaseTable
		{
			get
			{
				return this.O_OOO.O.;
			}
			set
			{
				this.O_OOO.O. = value;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x000AB6D0 File Offset: 0x000A98D0
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x000AB6D8 File Offset: 0x000A98D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string TableName
		{
			get
			{
				return this.o_o0_o.0_.;
			}
			set
			{
				this.o_o0_o.0_. = value;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x000AB6E1 File Offset: 0x000A98E1
		internal bool AsyncExecute
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId != Main.O0.oOO00.;
			}
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x000AB6F8 File Offset: 0x000A98F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddTable(params object[] args)
		{
			if (args.Length >= 4)
			{
				string leftTable = Conversions.ToString(args[0]);
				string rightTable = Conversions.ToString(args[2]);
				int num = args.Length;
				if (num != 4)
				{
					if (num != 5)
					{
						return;
					}
					JoinModeEnum joinMode = (JoinModeEnum)Conversions.ToInteger(args[4]);
					if (args[1] is string && args[3] is string)
					{
						string leftCol = Conversions.ToString(args[1]);
						string rightCol = Conversions.ToString(args[3]);
						this.AddTable(leftTable, leftCol, rightTable, rightCol, joinMode);
						return;
					}
					if (args[1] is string[] && args[3] is string[])
					{
						string[] leftCol2 = (string[])args[1];
						string[] rightCol2 = (string[])args[3];
						this.AddTable(leftTable, leftCol2, rightTable, rightCol2, joinMode);
					}
				}
				else
				{
					if (args[1] is string && args[3] is string)
					{
						string leftCol3 = Conversions.ToString(args[1]);
						string rightCol3 = Conversions.ToString(args[3]);
						this.AddTable(leftTable, leftCol3, rightTable, rightCol3, JoinModeEnum.Inner);
						return;
					}
					if (args[1] is string[] && args[3] is string[])
					{
						string[] leftCol4 = (string[])args[1];
						string[] rightCol4 = (string[])args[3];
						this.AddTable(leftTable, leftCol4, rightTable, rightCol4, JoinModeEnum.Inner);
						return;
					}
				}
			}
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x000AB814 File Offset: 0x000A9A14
		public void AddTable(string LeftTable, string LeftCol, string RightTable, string RightCol, JoinModeEnum JoinMode = JoinModeEnum.Inner)
		{
			oooOo00o00oO0 item = new oooOo00o00oO0(LeftTable, new string[]
			{
				LeftCol
			}, RightTable, new string[]
			{
				RightCol
			}, JoinMode);
			this.O0_O_.OoOo..Add(item);
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x000AB84C File Offset: 0x000A9A4C
		public void AddTable(string LeftTable, string[] LeftCol, string RightTable, string[] RightCol, JoinModeEnum JoinMode = JoinModeEnum.Inner)
		{
			oooOo00o00oO0 item = new oooOo00o00oO0(LeftTable, LeftCol, RightTable, RightCol, JoinMode);
			this.O0_O_.OoOo..Add(item);
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000AB874 File Offset: 0x000A9A74
		public void AddCols(params object[] Names)
		{
			if (!(Names[Names.Length - 1] is bool))
			{
				checked
				{
					for (int i = 0; i < Names.Length; i++)
					{
						string text = Conversions.ToString(Names[i]);
						this.O0_O_.OoOo..Add(text, new string[]
						{
							text,
							"0"
						});
					}
					return;
				}
			}
			int num = Names.Length - 2;
			if (!Conversions.ToBoolean(Names[Names.Length - 1]))
			{
				int num2 = num;
				for (int j = 0; j <= num2; j++)
				{
					this.O0_O_.OoOo..Add(Names[j].ToString(), new string[]
					{
						Names[j].ToString(),
						"0"
					});
				}
				return;
			}
			int num3 = num;
			for (int k = 0; k <= num3; k++)
			{
				this.O0_O_.OoOo..Add(Names[k].ToString(), new string[]
				{
					Names[k].ToString(),
					"1"
				});
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000AB964 File Offset: 0x000A9B64
		public void AddExp(string Name, string Expression, bool Group = false)
		{
			if (!Group)
			{
				this.O0_O_.OoOo..Add(Name, new string[]
				{
					Expression,
					"0"
				});
				return;
			}
			this.O0_O_.OoOo..Add(Name, new string[]
			{
				Expression,
				"1"
			});
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000AB9B1 File Offset: 0x000A9BB1
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x000AB9B9 File Offset: 0x000A9BB9
		public string Filter
		{
			get
			{
				return this.OOO__o.Oo0.;
			}
			set
			{
				this.OOO__o.Oo0. = value;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000AB9C2 File Offset: 0x000A9BC2
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x000AB9CA File Offset: 0x000A9BCA
		public string Order
		{
			get
			{
				return this.o.O0oo0O0___o.;
			}
			set
			{
				this.o.O0oo0O0___o. = value;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001AAC RID: 6828 RVA: 0x000AB9D3 File Offset: 0x000A9BD3
		// (set) Token: 0x06001AAD RID: 6829 RVA: 0x000AB9DB File Offset: 0x000A9BDB
		public string Top
		{
			get
			{
				return this.o__OO00_.0.;
			}
			set
			{
				this.o__OO00_.0. = value;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x000AB9E4 File Offset: 0x000A9BE4
		// (set) Token: 0x06001AAF RID: 6831 RVA: 0x000AB9EC File Offset: 0x000A9BEC
		public int CommandTimeOut
		{
			get
			{
				return this.o_O.oo_OOo.;
			}
			set
			{
				this.o_O.oo_OOo. = value;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001AB0 RID: 6832 RVA: 0x000AB9F5 File Offset: 0x000A9BF5
		// (set) Token: 0x06001AB1 RID: 6833 RVA: 0x000AB9FD File Offset: 0x000A9BFD
		public bool TableVisible
		{
			get
			{
				return this.O0_O_.OoOo.;
			}
			set
			{
				this.O0_O_.OoOo. = value;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x000ABA06 File Offset: 0x000A9C06
		// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x000ABA0E File Offset: 0x000A9C0E
		public string Caption
		{
			get
			{
				return this.O0_0.0__ooO0o.;
			}
			set
			{
				this.O0_0.0__ooO0o. = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x000ABA17 File Offset: 0x000A9C17
		// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x000ABA1F File Offset: 0x000A9C1F
		public bool Distinct
		{
			get
			{
				return this.O_OOO.O.;
			}
			set
			{
				this.O_OOO.O. = value;
			}
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x000ABA28 File Offset: 0x000A9C28
		public void Union(SQLJoinTableBuilder Builder, bool All = false)
		{
			if (All)
			{
				this.OO.0oo_o..Add(Builder);
				return;
			}
			this.O0_O_.OoOo..Add(Builder);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x000ABA48 File Offset: 0x000A9C48
		private void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.ConnectionName, "", true) > 0)
			{
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.ConnectionName))
				{
					this.ooO00.__. = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].Oo.o00.;
					return;
				}
				if (O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName))
				{
					if (O__OO0__O.OO_.0oo00Oo0O_.(O00O0_oo_.O.o0o_.()[this.ConnectionName]))
					{
						this.ooO00.__. = DataServerTypeEnum.Oracle;
						return;
					}
					if (O__OO0__O.oO_OO0.OOoOO.(O00O0_oo_.O.o0o_.()[this.ConnectionName]))
					{
						this.ooO00.__. = DataServerTypeEnum.SqlServer;
					}
				}
			}
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x000ABAE6 File Offset: 0x000A9CE6
		public void Merge(SQLJoinTableBuilder Builder)
		{
			this.o_o0_o.0_..Add(Builder);
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x000ABAF4 File Offset: 0x000A9CF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable Build(params object[] args)
		{
			DataTable result;
			if (args.Length == 0)
			{
				result = this.Build();
			}
			else if (args.Length == 1 && args[1] is bool)
			{
				bool onlyDataTable = Conversions.ToBoolean(args[1]);
				result = this.Build(onlyDataTable);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x000ABB35 File Offset: 0x000A9D35
		public DataTable Build()
		{
			return this.Build(false);
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x000ABB40 File Offset: 0x000A9D40
		public DataTable Build(bool OnlyDataTable)
		{
			string a_ = OO_00oOO.MainTable.Name;
			if (OO_00oOO.DataTables.Contains(this.TableName) && !OnlyDataTable)
			{
				if (OO_00oOO.DataTables[this.TableName].AddByCode)
				{
					OO_00oOO.DataTables.Delete(this.TableName);
				}
				if (OO_00oOO.DataTables.Contains(this.TableName))
				{
					MessageBox.Show("表" + this.TableName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return null;
				}
			}
			DataTable dataTable = this.BuildDataSource();
			try
			{
				foreach (SQLJoinTableBuilder sqljoinTableBuilder in this.o_o0_o.0_.)
				{
					DataTable table = sqljoinTableBuilder.BuildDataSource();
					dataTable.Merge(table, false, MissingSchemaAction.Ignore);
				}
			}
			finally
			{
				List<SQLJoinTableBuilder>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return this.o_O.oo_OOo.(dataTable, OnlyDataTable, a_);
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000ABC30 File Offset: 0x000A9E30
		public string BuildSql()
		{
			int num2;
			string result;
			int num6;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				this.o_O.oo_OOo.();
				IL_08:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_0F:
				num = 3;
				string text = "";
				IL_18:
				num = 4;
				string text2 = OooOOoOOo.OoO.0OO00_o.(this.BaseTable);
				IL_27:
				num = 5;
				string text3 = "";
				IL_30:
				num = 6;
				string text4 = "";
				IL_39:
				num = 7;
				string text5 = this.Filter;
				IL_43:
				num = 8;
				Dictionary<string, string[]>.KeyCollection.Enumerator enumerator = this.O0_O_.OoOo..Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text6 = enumerator.Current;
					IL_65:
					num = 9;
					if (Operators.CompareString(text, "", true) > 0)
					{
						IL_78:
						num = 10;
						text += ",";
					}
					IL_89:
					num = 11;
					string[] array = this.O0_O_.OoOo.[text6];
					IL_9B:
					num = 12;
					text += array[0];
					IL_AB:
					num = 13;
					if (Operators.CompareString(text6, array[0], true) != 0)
					{
						IL_BC:
						num = 14;
						text = text + " As [" + text6 + "]";
					}
					IL_D4:
					num = 15;
					if (Operators.CompareString(array[1], "1", true) == 0)
					{
						IL_E8:
						num = 16;
						if (Operators.CompareString(text3, "", true) > 0)
						{
							IL_FB:
							num = 17;
							text3 += ",";
						}
						IL_10C:
						num = 18;
						text3 += array[0];
					}
					IL_11C:
					num = 19;
				}
				IL_12B:
				num = 20;
				((IDisposable)enumerator).Dispose();
				IL_13B:
				num = 21;
				int num3 = this.O0_O_.OoOo..Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_155:
					num = 22;
					oooOo00o00oO0 oooOo00o00oO = this.O0_O_.OoOo.[i];
					IL_167:
					num = 23;
					string name = Enum.GetName(typeof(JoinModeEnum), oooOo00o00oO.ooO00.__.);
					IL_187:
					num = 24;
					text2 = string.Concat(new string[]
					{
						text2,
						" ",
						name,
						" JOIN ",
						OooOOoOOo.OoO.0OO00_o.(oooOo00o00oO.O.Ooo0o0.),
						" ON ",
						OooOOoOOo.OoO.0OO00_o.(oooOo00o00oO.O.Ooo0o0.),
						".[",
						oooOo00o00oO.ooO00.__.[0],
						"] = ",
						OooOOoOOo.OoO.0OO00_o.(oooOo00o00oO.ooO00.__.),
						".[",
						oooOo00o00oO.Column[0],
						"]"
					});
					IL_224:
					num = 25;
					if (oooOo00o00oO.Column.Length > 1)
					{
						IL_236:
						num = 26;
						int num4 = oooOo00o00oO.Column.Length - 1;
						for (int j = 1; j <= num4; j++)
						{
							IL_24E:
							num = 27;
							text2 = string.Concat(new string[]
							{
								text2,
								" And ",
								OooOOoOOo.OoO.0OO00_o.(oooOo00o00oO.O.Ooo0o0.),
								".[",
								oooOo00o00oO.ooO00.__.[j],
								"] = ",
								OooOOoOOo.OoO.0OO00_o.(oooOo00o00oO.ooO00.__.),
								".[",
								oooOo00o00oO.Column[j],
								"]"
							});
							IL_2C5:
							num = 28;
						}
					}
					IL_2D7:
					num = 29;
					text2 = "(" + text2 + ")";
					IL_2ED:
					num = 30;
				}
				IL_2FF:
				num = 31;
				if (Operators.CompareString(this.Top, "", true) <= 0)
				{
					goto IL_37F;
				}
				IL_316:
				num = 32;
				if (this.ooO00.__. != DataServerTypeEnum.Oracle)
				{
					goto IL_365;
				}
				IL_322:
				num = 33;
				if (Operators.CompareString(text5, "", true) <= 0)
				{
					goto IL_34E;
				}
				IL_335:
				num = 34;
				text5 = text5 + " And ROWNUM <= " + this.Top;
				goto IL_37F;
				IL_34E:
				num = 36;
				text5 = "ROWNUM <= " + this.Top;
				goto IL_37F;
				IL_365:
				num = 38;
				text4 = "Top " + this.Top.ToString();
				IL_37F:
				num = 39;
				if (!this.Distinct)
				{
					goto IL_3C3;
				}
				IL_38A:
				num = 40;
				text = string.Concat(new string[]
				{
					"Select Distinct ",
					text4,
					" ",
					text,
					" From ",
					text2
				});
				goto IL_3FA;
				IL_3C3:
				num = 42;
				text = string.Concat(new string[]
				{
					"Select ",
					text4,
					" ",
					text,
					" From ",
					text2
				});
				IL_3FA:
				num = 43;
				if (Operators.CompareString(text5, "", true) <= 0)
				{
					goto IL_420;
				}
				IL_40D:
				num = 44;
				text = text + " Where " + text5;
				IL_420:
				num = 45;
				if (Operators.CompareString(text3, "", true) <= 0)
				{
					goto IL_446;
				}
				IL_433:
				num = 46;
				text = text + " Group By " + text3;
				IL_446:
				num = 47;
				if (Operators.CompareString(this.Order, "", true) <= 0)
				{
					goto IL_474;
				}
				IL_45D:
				num = 48;
				text = text + " Order By " + this.Order;
				IL_474:
				num = 49;
				List<SQLJoinTableBuilder>.Enumerator enumerator2 = this.O0_O_.OoOo..GetEnumerator();
				while (enumerator2.MoveNext())
				{
					SQLJoinTableBuilder sqljoinTableBuilder = enumerator2.Current;
					IL_48F:
					num = 50;
					text = text + " UNION " + sqljoinTableBuilder.BuildSql();
					IL_4A7:
					num = 51;
				}
				IL_4B3:
				num = 52;
				((IDisposable)enumerator2).Dispose();
				IL_4C3:
				num = 53;
				List<SQLJoinTableBuilder>.Enumerator enumerator3 = this.OO.0oo_o..GetEnumerator();
				while (enumerator3.MoveNext())
				{
					SQLJoinTableBuilder sqljoinTableBuilder2 = enumerator3.Current;
					IL_4DE:
					num = 54;
					text = text + " UNION All " + sqljoinTableBuilder2.BuildSql();
					IL_4F6:
					num = 55;
				}
				IL_502:
				num = 56;
				((IDisposable)enumerator3).Dispose();
				IL_512:
				num = 57;
				result = text;
				IL_518:
				goto IL_652;
				IL_51D:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_613:
				goto IL_647;
				IL_615:
				num6 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_625:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_615;
			}
			IL_647:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_652:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000AC2B4 File Offset: 0x000AA4B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000AC2D0 File Offset: 0x000AA4D0
		public fxDataSource BuildDataSource()
		{
			fxDataSource fxDataSource = new fxDataSource();
			string text = this.BuildSql();
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			if (Operators.CompareString(this.ConnectionName, "", true) > 0)
			{
				if (O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName))
				{
					oleDbConnection = O00O0_oo_.O.o0o_.()[this.ConnectionName];
				}
				else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.ConnectionName))
				{
					oo00OOO = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName];
				}
				if (oleDbConnection == null && oo00OOO == null)
				{
					MessageBox.Show("不存在名为\"" + this.ConnectionName + "\"的数据源！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return null;
				}
			}
			else
			{
				oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
			}
			if (oleDbConnection != null)
			{
				text = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, text, false);
				if (this.AsyncExecute)
				{
					oleDbConnection = new OleDbConnection(oleDbConnection.ConnectionString);
				}
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, oleDbConnection);
				oleDbDataAdapter.SelectCommand.CommandTimeout = this.CommandTimeOut;
				if (this.AsyncExecute)
				{
					oleDbConnection.Open();
				}
				try
				{
					oleDbDataAdapter.Fill(fxDataSource);
					goto IL_1AC;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					goto IL_1AC;
				}
				finally
				{
					if (this.AsyncExecute)
					{
						oleDbConnection.Close();
					}
				}
			}
			text = OooOOoOOo.OoO_0_OoO_._.(this.ooO00.__., text, false);
			HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
			httpClient.Select = text;
			httpClient.FormData["Action"] = 2.ToString();
			httpClient.FormData["IgnoreSchema"] = "True";
			DataTable baseDataTable = httpClient.GetBaseDataTable();
			if (baseDataTable != null && baseDataTable.Columns.Count > 0)
			{
				fxDataSource.Merge(baseDataTable, false, MissingSchemaAction.AddWithKey);
				baseDataTable.Dispose();
			}
			IL_1AC:
			try
			{
				foreach (object obj in fxDataSource.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.ColumnName.StartsWith("~TMPCLP"))
					{
						dataColumn.Caption = dataColumn.ColumnName.Substring(7);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return fxDataSource;
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000AC51C File Offset: 0x000AA71C
		private DataTable <<EMPTY_NAME>>(DataTable A_0, bool A_1, string A_2)
		{
			A_0.TableName = this.TableName;
			DataTable dataTable;
			if (A_1)
			{
				dataTable = new DataTable(A_0, null, null, "", O00O0_oo_.O_._0o_Oo0.());
				dataTable.Oo0O._.();
			}
			else
			{
				O00O0_oo_.o0._OO.().Tables.Add(A_0);
				OO_00oOO.DataTables.oO._Oo.(new DataTable(A_0, null, null, this.TableName, O00O0_oo_.O_._0o_Oo0.()));
				OO_00oOO.DataTables[this.TableName].Oo0O._.();
				OO_00oOO.DataTables[this.TableName].AddByCode = true;
				OO_00oOO.DataTables[this.TableName].Caption = this.Caption;
				dataTable = OO_00oOO.DataTables[this.TableName];
			}
			DataTable result;
			if (A_1)
			{
				result = dataTable;
			}
			else
			{
				new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), A_0);
				OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[this.TableName]);
				Main.O0.oOO00..O.0o_Oo0__.(this.TableName, this.TableVisible, false);
				if (Operators.CompareString(A_2, this.TableName, true) == 0)
				{
					OO_00oOO.MainTable = OO_00oOO.Tables[this.TableName];
				}
				result = dataTable;
			}
			return result;
		}

		// Token: 0x04000B3E RID: 2878
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B3F RID: 2879
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B40 RID: 2880
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B41 RID: 2881
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B42 RID: 2882
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B43 RID: 2883
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B44 RID: 2884
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B45 RID: 2885
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B46 RID: 2886
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B47 RID: 2887
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B48 RID: 2888
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000B49 RID: 2889
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000B4A RID: 2890
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000B4B RID: 2891
		private List<oooOo00o00oO0> <<EMPTY_NAME>>;

		// Token: 0x04000B4C RID: 2892
		private Dictionary<string, string[]> <<EMPTY_NAME>>;

		// Token: 0x04000B4D RID: 2893
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B4E RID: 2894
		private DataServerTypeEnum <<EMPTY_NAME>>;
	}
}
