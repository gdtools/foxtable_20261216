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
	/// <summary>
	/// 查询表生成器
	/// </summary>
	// Token: 0x02000249 RID: 585
	[ComVisible(true)]
	[o_00__("2314")]
	public class SQLJoinTableBuilder
	{
		/// <param name="TableName">即将生成的查询表的名称</param>
		/// <param name="BaseTable">基表，用于生成查询表的第一个数据表</param>
		// Token: 0x06001BEA RID: 7146 RVA: 0x000C3A68 File Offset: 0x000C1C68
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

		/// <summary>
		/// 数据源名称
		/// </summary>
		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x000C3AD6 File Offset: 0x000C1CD6
		// (set) Token: 0x06001BEC RID: 7148 RVA: 0x000C3ADE File Offset: 0x000C1CDE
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

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x000C3AE7 File Offset: 0x000C1CE7
		// (set) Token: 0x06001BEE RID: 7150 RVA: 0x000C3AEF File Offset: 0x000C1CEF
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

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x000C3AF8 File Offset: 0x000C1CF8
		// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x000C3B00 File Offset: 0x000C1D00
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

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x000C3B09 File Offset: 0x000C1D09
		internal bool AsyncExecute
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId != Main.O0.oOO00.;
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x000C3B20 File Offset: 0x000C1D20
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

		/// <summary>
		/// 添加数据表
		/// </summary>
		/// <param name="LeftTable">基表，或者已经添加的数据表，称之为左表</param>
		/// <param name="LeftCol">左表关联列数组</param>
		/// <param name="RightTable">要添加的统计表，称为右表</param>
		/// <param name="RightCol">右表关联列数组</param>
		/// <param name="JoinMode">连接方式</param>
		// Token: 0x06001BF3 RID: 7155 RVA: 0x000C3C3C File Offset: 0x000C1E3C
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

		/// <summary>
		/// 添加数据表
		/// </summary>
		/// <param name="LeftTable">基表，或者已经添加的数据表，称之为左表</param>
		/// <param name="LeftCol">左表关联列</param>
		/// <param name="RightTable">要添加的统计表，称为右表</param>
		/// <param name="RightCol">右表关联列</param>
		/// <param name="JoinMode">连接方式</param>
		// Token: 0x06001BF4 RID: 7156 RVA: 0x000C3C74 File Offset: 0x000C1E74
		public void AddTable(string LeftTable, string[] LeftCol, string RightTable, string[] RightCol, JoinModeEnum JoinMode = JoinModeEnum.Inner)
		{
			oooOo00o00oO0 item = new oooOo00o00oO0(LeftTable, LeftCol, RightTable, RightCol, JoinMode);
			this.O0_O_.OoOo..Add(item);
		}

		/// <summary>
		/// 添加列
		/// </summary>
		/// <param name="Names">要添加的列,可以在所有列名后再加一个参数True，表示这是分组列</param>
		// Token: 0x06001BF5 RID: 7157 RVA: 0x000C3C9C File Offset: 0x000C1E9C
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

		/// <summary>
		/// 添加表达式列
		/// </summary>
		/// <param name="Name">列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Group">是否是分组列</param>
		// Token: 0x06001BF6 RID: 7158 RVA: 0x000C3D8C File Offset: 0x000C1F8C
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

		/// <summary>
		/// 查询条件
		/// </summary>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x000C3DD9 File Offset: 0x000C1FD9
		// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x000C3DE1 File Offset: 0x000C1FE1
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

		/// <summary>
		/// 加载顺序
		/// </summary>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x000C3DEA File Offset: 0x000C1FEA
		// (set) Token: 0x06001BFA RID: 7162 RVA: 0x000C3DF2 File Offset: 0x000C1FF2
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

		/// <summary>
		/// 要加载的行数
		/// </summary>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000C3DFB File Offset: 0x000C1FFB
		// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000C3E03 File Offset: 0x000C2003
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

		/// <summary>
		/// 超时时限，默认为30秒
		/// </summary>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001BFD RID: 7165 RVA: 0x000C3E0C File Offset: 0x000C200C
		// (set) Token: 0x06001BFE RID: 7166 RVA: 0x000C3E14 File Offset: 0x000C2014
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

		/// <summary>
		/// 设置生成的Table的Visible属性
		/// </summary>
		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001BFF RID: 7167 RVA: 0x000C3E1D File Offset: 0x000C201D
		// (set) Token: 0x06001C00 RID: 7168 RVA: 0x000C3E25 File Offset: 0x000C2025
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

		/// <summary>
		/// 表标题
		/// </summary>
		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000C3E2E File Offset: 0x000C202E
		// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000C3E36 File Offset: 0x000C2036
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

		/// <summary>
		/// 是否排除重复值
		/// </summary>
		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001C03 RID: 7171 RVA: 0x000C3E3F File Offset: 0x000C203F
		// (set) Token: 0x06001C04 RID: 7172 RVA: 0x000C3E47 File Offset: 0x000C2047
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

		/// <summary>
		/// 合并查询结果
		/// </summary>
		/// <param name="Builder">被组合的另一个SQLJoinTableBuilder</param>
		/// <param name="All">合的时候默认是排除重复值的，如果需要组合所有数据，请将此参数设置为True</param>
		// Token: 0x06001C05 RID: 7173 RVA: 0x000C3E50 File Offset: 0x000C2050
		public void Union(SQLJoinTableBuilder Builder, bool All = false)
		{
			if (All)
			{
				this.OO.0oo_o..Add(Builder);
				return;
			}
			this.O0_O_.OoOo..Add(Builder);
		}

		// Token: 0x06001C06 RID: 7174 RVA: 0x000C3E70 File Offset: 0x000C2070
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

		/// <summary>
		/// 如果查询结果来自于不同的数据源，需要采用Merge方法组合，Merge方法不如Union方法高效
		/// </summary>
		/// <param name="Builder"></param>
		// Token: 0x06001C07 RID: 7175 RVA: 0x000C3F0E File Offset: 0x000C210E
		public void Merge(SQLJoinTableBuilder Builder)
		{
			this.o_o0_o.0_..Add(Builder);
		}

		// Token: 0x06001C08 RID: 7176 RVA: 0x000C3F1C File Offset: 0x000C211C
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

		/// <summary>
		/// 生成查询表
		/// </summary>
		// Token: 0x06001C09 RID: 7177 RVA: 0x000C3F5D File Offset: 0x000C215D
		public DataTable Build()
		{
			return this.Build(false);
		}

		/// <summary>
		/// 生成查询表
		/// </summary>
		/// <param name="OnlyDataTable">是否只生成DataTable,不生成Table</param>
		// Token: 0x06001C0A RID: 7178 RVA: 0x000C3F68 File Offset: 0x000C2168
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

		/// <summary>
		/// 生成查询语句
		/// </summary>
		// Token: 0x06001C0B RID: 7179 RVA: 0x000C4058 File Offset: 0x000C2258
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

		// Token: 0x06001C0C RID: 7180 RVA: 0x000C46DC File Offset: 0x000C28DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public fxDataSource2 BuildDataSource2()
		{
			fxDataSource a_ = this.BuildDataSource();
			return new fxDataSource2(a_);
		}

		/// <summary>
		/// 生成一个可以直接绑定到Table的DataSource属性的对象
		/// </summary>
		// Token: 0x06001C0D RID: 7181 RVA: 0x000C46F8 File Offset: 0x000C28F8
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

		// Token: 0x06001C0E RID: 7182 RVA: 0x000C4944 File Offset: 0x000C2B44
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

		// Token: 0x04000BCB RID: 3019
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BCC RID: 3020
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BCD RID: 3021
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BCE RID: 3022
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BCF RID: 3023
		private int <<EMPTY_NAME>>;

		// Token: 0x04000BD0 RID: 3024
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BD1 RID: 3025
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BD2 RID: 3026
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BD3 RID: 3027
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BD4 RID: 3028
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BD5 RID: 3029
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000BD6 RID: 3030
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000BD7 RID: 3031
		private List<SQLJoinTableBuilder> <<EMPTY_NAME>>;

		// Token: 0x04000BD8 RID: 3032
		private List<oooOo00o00oO0> <<EMPTY_NAME>>;

		// Token: 0x04000BD9 RID: 3033
		private Dictionary<string, string[]> <<EMPTY_NAME>>;

		// Token: 0x04000BDA RID: 3034
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BDB RID: 3035
		private DataServerTypeEnum <<EMPTY_NAME>>;
	}
}
