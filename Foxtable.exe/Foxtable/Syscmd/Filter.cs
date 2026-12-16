using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 和筛选相关的系统命令
	/// </summary>
	// Token: 0x02000542 RID: 1346
	[StandardModule]
	public sealed class Filter
	{
		/// <summary>
		/// 高级筛选
		/// </summary>
		// Token: 0x06005A69 RID: 23145 RVA: 0x00265E40 File Offset: 0x00264040
		[o_00__("0126")]
		public static void Advanced()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					IEnumerator enumerator = Application.OpenForms.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (((Form)enumerator.Current) is ef)
						{
							return;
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
				new ef(OO_00oOO.CurrentTable)
				{
					Owner = Main.O0.oOO00.
				}.Show();
			}
		}

		/// <summary>
		/// 筛选指定值
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6A RID: 23146 RVA: 0x00265EC0 File Offset: 0x002640C0
		[o_00__("0126")]
		public static void Equal(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" = ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsString())
				{
					Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.等于);
					return;
				}
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.等于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.等于);
				}
			}
		}

		/// <summary>
		/// 筛选非指定值的行
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6B RID: 23147 RVA: 0x00265F5C File Offset: 0x0026415C
		public static void Unequal(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" <> ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsString())
				{
					Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不等于);
					return;
				}
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.不等于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不等于);
				}
			}
		}

		/// <summary>
		/// 筛选大于指定值的行
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6C RID: 23148 RVA: 0x00265FF8 File Offset: 0x002641F8
		public static void MoreThan(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" > ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.大于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.晚于);
				}
			}
		}

		/// <summary>
		/// 筛选不大于指定值的行
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6D RID: 23149 RVA: 0x00266084 File Offset: 0x00264284
		public static void NotMoreThan(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" <= ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.不大于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不晚于);
				}
			}
		}

		/// <summary>
		/// 筛选小于指定值的行
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6E RID: 23150 RVA: 0x00266110 File Offset: 0x00264310
		public static void LessThan(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" < ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.小于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.早于);
				}
			}
		}

		/// <summary>
		/// 筛选不小于指定值的行
		/// </summary>
		/// <param name="Current">设置为True，筛选值为选定单元格的值，设置为False，会出现一个窗口输入筛选值</param>
		// Token: 0x06005A6F RID: 23151 RVA: 0x0026619C File Offset: 0x0026439C
		public static void NotLessThan(bool Current = true)
		{
			if (Current)
			{
				Filter.O__0_.o0.(" >= ");
				return;
			}
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					Filter.Ooo_.o_0.(O\u3000o\u3000\u3002.FilterModeEnum.不小于);
					return;
				}
				if (col.IsDate())
				{
					Filter.Ooo_.o_0.(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum.不早于);
				}
			}
		}

		/// <summary>
		/// 筛选指定季度的数据
		/// </summary>
		/// <param name="Quarter">季度</param>
		// Token: 0x06005A70 RID: 23152 RVA: 0x00266228 File Offset: 0x00264428
		public static void FilterByQuarter(int Quarter)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				DateTime dateTime = Conversions.ToDate(table.Value);
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				DateTime a_ = DateAndTime.DateSerial(dateTime.Year, Quarter * 3 - 2, 1);
				DateTime a_2 = DateAndTime.DateSerial(dateTime.Year, Quarter * 3, DateTime.DaysInMonth(dateTime.Year, Quarter * 3)).AddDays(1.0);
				Filter.Ooo_.o_0.(table, name, a_, a_2, false);
			}
		}

		// Token: 0x06005A71 RID: 23153 RVA: 0x002662DC File Offset: 0x002644DC
		internal static void <<EMPTY_NAME>>(Table A_0, string A_1, DateTime A_2, DateTime A_3, bool A_4 = false)
		{
			bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(A_0);
			string text = "";
			string a_ = string.Concat(new string[]
			{
				"FilterDateBetween\v",
				A_0.Name,
				"\v",
				A_1,
				"\v",
				Conversions.ToString(A_2),
				"\v",
				Conversions.ToString(A_3),
				"\v",
				Conversions.ToString(A_4)
			});
			string text2 = "";
			if (flag)
			{
				if (Operators.CompareString(A_0.DataTable.LoadFilter, "", true) > 0)
				{
					text = "(" + A_0.DataTable.LoadFilter + ") And ";
				}
			}
			else if (Operators.CompareString(A_0.View.get_Filter(), "", true) > 0)
			{
				text = "(" + A_0.Filter + ") And ";
			}
			A_0.ClearEditInfos();
			string text3 = Strings.Format(A_2, "MM/dd/yyyy HH:mm:ss");
			string text4 = Strings.Format(A_3, "MM/dd/yyyy HH:mm:ss");
			string text5;
			if (flag)
			{
				text5 = OooOOoOOo.O0Oo.o_0.(A_1, A_0);
			}
			else
			{
				text5 = "[" + A_1 + "]";
			}
			if (flag)
			{
				if (A_0.DataTable.SourceType == 1)
				{
					text2 = string.Concat(new string[]
					{
						text5,
						" >= #",
						text3,
						"# And ",
						text5,
						"  < #",
						text4,
						"#"
					});
				}
				else if (A_0.DataTable.SourceType == 2)
				{
					text2 = string.Concat(new string[]
					{
						text5,
						" >= '",
						text3,
						"' And ",
						text5,
						"  < '",
						text4,
						"'"
					});
				}
				else if (A_0.DataTable.SourceType == 3)
				{
					text2 = string.Concat(new string[]
					{
						text5,
						" >= TO_DATE('",
						text3,
						"', 'MM/DD/YYYY HH24:MI:SS') And ",
						text5,
						"  < TO_DATE('",
						text4,
						"', 'MM/DD/YYYY HH24:MI:SS')"
					});
				}
				if (A_4)
				{
					text2 = "Not (" + text2 + ")";
				}
				text += text2;
				A_0.DataTable.oO_O_O_.oOoO0_.(text, a_);
				A_0.DataTable.LoadPage = 0;
				A_0.DataTable.O0._O0OoO0____.(true, null);
				if (A_0.OO_OoOO.O0o_. != null && A_0.OO_OoOO.O0o_..FindForm() != null)
				{
					A_0.OO_OoOO.O0o_..oO_.o__o__0.();
					return;
				}
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					text2,
					text5,
					" >= #",
					text3,
					"# And ",
					text5,
					"  < #",
					text4,
					"#"
				});
				if (A_4)
				{
					text2 = "Not (" + text2 + ")";
				}
				text += text2;
				A_0.Filter = text;
			}
		}

		// Token: 0x06005A72 RID: 23154 RVA: 0x002665D4 File Offset: 0x002647D4
		internal static void <<EMPTY_NAME>>(Table A_0, string A_1, bool A_2 = true)
		{
			bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(A_0);
			string a_ = string.Concat(new string[]
			{
				"FilterByExpression\v",
				A_0.Name,
				"\v",
				A_1,
				"\v",
				Conversions.ToString(A_2)
			});
			A_0.ClearEditInfos();
			if (flag)
			{
				string a_2;
				if (Operators.CompareString(A_0.DataTable.LoadFilter, "", true) > 0)
				{
					if (A_2)
					{
						a_2 = string.Concat(new string[]
						{
							"(",
							A_0.DataTable.LoadFilter,
							") And (",
							A_1,
							")"
						});
					}
					else if (Operators.CompareString(A_0.DataTable.O._0_., "", true) > 0)
					{
						a_2 = string.Concat(new string[]
						{
							"(",
							A_0.DataTable.O._0_.,
							") And (",
							A_1,
							")"
						});
					}
					else
					{
						a_2 = A_1;
					}
				}
				else
				{
					a_2 = A_1;
				}
				A_0.DataTable.LoadPage = 0;
				A_0.DataTable.oO_O_O_.oOoO0_.(a_2, a_);
				A_0.DataTable.O0._O0OoO0____.(true, null);
				if (A_0.OO_OoOO.O0o_. != null && A_0.OO_OoOO.O0o_..FindForm() != null)
				{
					A_0.OO_OoOO.O0o_..oO_.o__o__0.();
					return;
				}
			}
			else
			{
				string a_2;
				if (Operators.CompareString(A_0.View.get_Filter(), "", true) > 0 && A_2)
				{
					a_2 = string.Concat(new string[]
					{
						"(",
						A_0.Filter,
						") And (",
						A_1,
						")"
					});
				}
				else
				{
					a_2 = A_1;
				}
				A_0.Filter = a_2;
			}
		}

		/// <summary>
		/// 筛选指定月份的数据
		/// </summary>
		/// <param name="Month">月份</param>
		// Token: 0x06005A73 RID: 23155 RVA: 0x00266784 File Offset: 0x00264984
		public static void FilterByMonth(int Month)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				OooOOoOOo.Oo._oOo0Oo__oo.(table);
				DateTime dateTime = Conversions.ToDate(table.Value);
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				DateTime a_ = DateAndTime.DateSerial(dateTime.Year, Month, 1);
				DateTime a_2 = DateAndTime.DateSerial(dateTime.Year, Month, DateTime.DaysInMonth(dateTime.Year, Month)).AddDays(1.0);
				Filter.Ooo_.o_0.(table, name, a_, a_2, false);
			}
		}

		/// <summary>
		/// 逻辑列筛选
		/// </summary>
		/// <param name="Value">设为True，筛选已经选中的行，设为False，筛选未选中的行</param>
		// Token: 0x06005A74 RID: 23156 RVA: 0x00266838 File Offset: 0x00264A38
		[o_00__("0123")]
		public static void FilterBoolean(bool Value)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(table);
				string text;
				if (flag)
				{
					text = OooOOoOOo.O0Oo.o_0.(name, table);
				}
				else
				{
					text = "[" + name + "]";
				}
				string a_;
				if (Value)
				{
					if (flag)
					{
						if (table.DataTable.SourceType == 1)
						{
							a_ = text + " = True";
						}
						else
						{
							a_ = text + " = 1";
						}
					}
					else
					{
						a_ = text + " = True";
					}
				}
				else if (flag)
				{
					if (table.DataTable.SourceType == 1)
					{
						a_ = string.Concat(new string[]
						{
							"(",
							text,
							" = False Or ",
							text,
							" Is Null)"
						});
					}
					else
					{
						a_ = string.Concat(new string[]
						{
							"(",
							text,
							" = 0 Or ",
							text,
							" Is Null)"
						});
					}
				}
				else
				{
					a_ = string.Concat(new string[]
					{
						"(",
						text,
						" = False Or ",
						text,
						" Is Null)"
					});
				}
				Filter.OoO.ooo0Oo_00.(table, a_, true);
			}
		}

		/// <summary>
		/// 根据行的锁定状态进行筛选
		/// </summary>
		/// <param name="Locked">设为True，筛选已经锁定的行，设为False，筛选未选中的行</param>
		// Token: 0x06005A75 RID: 23157 RVA: 0x002669B4 File Offset: 0x00264BB4
		[o_00__("0125")]
		public static void LockStatusFilter(bool Locked)
		{
			Table table = OO_00oOO.CurrentTable;
			string text = "";
			string text2 = "";
			if (table != null)
			{
				string text3;
				if (OooOOoOOo.Oo._oOo0Oo__oo.(table) && table.DataTable.oOoOO.oO0O.)
				{
					if (table.DataTable.SourceType == 1)
					{
						text = "([_Locked] = True)";
						text2 = "([_Locked] = False Or [_Locked] Is Null)";
					}
					else if (table.DataTable.SourceType == 2)
					{
						text = "([_Locked] = 1)";
						text2 = "([_Locked] = 0 Or [_Locked] Is Null)";
					}
					else if (table.DataTable.SourceType == 3)
					{
						text = "(\"_Locked\" = 1)";
						text2 = "(\"_Locked\" = False Or \"_Locked\" Is Null)";
					}
					text3 = table.DataTable.LoadFilter;
				}
				else
				{
					if (O__OO0__O.OO_.0oo00Oo0O_.(table.DataTable.frd_Connection))
					{
						text = "([_Locked] IS NOT NULL)";
						text2 = "([_Locked] IS NULL)";
					}
					else
					{
						text = "([_Locked] = True)";
						text2 = "([_Locked] = False Or [_Locked] Is Null)";
					}
					text3 = table.View.get_Filter();
				}
				if (Operators.CompareString(text3, "", true) > 0)
				{
					if (text3.IndexOf("[_Locked]", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						if (Locked)
						{
							if (text3.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0)
							{
								return;
							}
							text3 = ShareLibriay.ReplaceIgnoreCase(text3, text2, text);
						}
						else
						{
							if (text3.IndexOf(text2, StringComparison.CurrentCultureIgnoreCase) >= 0)
							{
								return;
							}
							text3 = ShareLibriay.ReplaceIgnoreCase(text3, text, text2);
						}
					}
					else if (Locked)
					{
						text3 = text3 + " And " + text;
					}
					else
					{
						text3 = text3 + " And " + text2;
					}
				}
				else if (Locked)
				{
					text3 = text;
				}
				else
				{
					text3 = text2;
				}
				if (table.DataTable.oOoOO.oO0O.)
				{
					Filter.OoO.ooo0Oo_00.(table, text3, false);
					return;
				}
				table.ClearEditInfos();
				table.Filter = text3;
			}
		}

		// Token: 0x06005A76 RID: 23158 RVA: 0x00266B28 File Offset: 0x00264D28
		private static void <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				Col col = table.Cols[name];
				if (table.foxGrid.Rows[table.foxGrid.Row].DataIndex != -1)
				{
					DataRowView dataRowView = (DataRowView)table.foxGrid.Rows[table.foxGrid.Row].DataSource;
					bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(table);
					string text2;
					if (flag)
					{
						text2 = OooOOoOOo.O0Oo.o_0.(name, table);
					}
					else
					{
						text2 = "[" + name + "]";
					}
					if (dataRowView.Row.IsNull(name))
					{
						if (Operators.CompareString(A_0.Trim(), "=", true) == 0)
						{
							text = text2 + " Is Null";
						}
						else
						{
							text = text2 + " Is Not Null";
						}
					}
					else
					{
						string text3 = dataRowView[name].ToString();
						if (col.IsString())
						{
							text = string.Concat(new string[]
							{
								text2,
								A_0,
								"'",
								text3.Replace("'", "''"),
								"'"
							});
						}
						else if (col.IsNumeric())
						{
							text = text2 + A_0 + text3;
						}
						else if (col.IsDate())
						{
							if (flag)
							{
								if (table.DataTable.SourceType == 1)
								{
									text = string.Concat(new string[]
									{
										text2,
										A_0,
										"#",
										text3,
										"#"
									});
								}
								else if (table.DataTable.SourceType == 2)
								{
									text = string.Concat(new string[]
									{
										text2,
										A_0,
										"'",
										text3,
										"'"
									});
								}
								else if (table.DataTable.SourceType == 3)
								{
									string text4 = Strings.Format(Conversions.ToDate(text3), "MM/dd/yyyy HH:mm:ss");
									text = string.Concat(new string[]
									{
										text2,
										" ",
										A_0,
										" TO_DATE('",
										text4,
										"', 'MM/DD/YYYY HH24:MI:SS')"
									});
								}
							}
							else
							{
								text = string.Concat(new string[]
								{
									text2,
									A_0,
									"#",
									text3,
									"#"
								});
							}
						}
						if (Operators.CompareString(A_0, " <> ", true) == 0)
						{
							text = string.Concat(new string[]
							{
								"(",
								text,
								" Or ",
								text2,
								" Is Null)"
							});
						}
					}
					Filter.OoO.ooo0Oo_00.(table, text, true);
				}
			}
		}

		// Token: 0x06005A77 RID: 23159 RVA: 0x00266E20 File Offset: 0x00265020
		private static void <<EMPTY_NAME>>(string A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				if (table.foxGrid.Rows[table.foxGrid.Row].DataIndex != -1)
				{
					DataRowView dataRowView = (DataRowView)table.foxGrid.Rows[table.foxGrid.Row].DataSource;
					bool flag = OooOOoOOo.Oo._oOo0Oo__oo.(table);
					if (dataRowView.Row.IsNull(name))
					{
						string str;
						if (flag)
						{
							str = OooOOoOOo.O0Oo.o_0.(name, table);
						}
						else
						{
							str = "[" + name + "]";
						}
						Filter.OoO.ooo0Oo_00.(table, str + " Is Null", true);
						return;
					}
					DateTime dateValue = Conversions.ToDate(dataRowView[name]);
					DateTime dateTime;
					DateTime a_;
					if (Operators.CompareString(A_0, "Y", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, 1, 1);
						a_ = DateAndTime.DateAdd(DateInterval.Year, 1.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "Q", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, DateAndTime.DatePart(DateInterval.Quarter, dateValue, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1) * 3 - 2, 1);
						a_ = DateAndTime.DateAdd(DateInterval.Month, 3.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "M", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, dateValue.Month, 1);
						a_ = DateAndTime.DateAdd(DateInterval.Month, 1.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "W", true) == 0)
					{
						dateValue = dateValue.Date;
						if (dateValue.DayOfWeek == DayOfWeek.Sunday)
						{
							dateTime = DateAndTime.DateAdd(DateInterval.Day, -6.0, dateValue);
						}
						else
						{
							dateTime = DateAndTime.DateAdd(DateInterval.Day, (double)(-(double)dateValue.DayOfWeek + 1), dateValue);
						}
						a_ = DateAndTime.DateAdd(DateInterval.Day, 7.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "D", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, dateValue.Month, dateValue.Day);
						a_ = DateAndTime.DateAdd(DateInterval.Day, 1.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "H", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, dateValue.Month, dateValue.Day);
						dateTime = DateAndTime.DateAdd(DateInterval.Hour, (double)dateValue.Hour, dateTime);
						a_ = DateAndTime.DateAdd(DateInterval.Hour, 1.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "N", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, dateValue.Month, dateValue.Day);
						dateTime = DateAndTime.DateAdd(DateInterval.Hour, (double)dateValue.Hour, dateTime);
						dateTime = DateAndTime.DateAdd(DateInterval.Minute, (double)dateValue.Minute, dateTime);
						a_ = DateAndTime.DateAdd(DateInterval.Minute, 1.0, dateTime);
					}
					else if (Operators.CompareString(A_0, "S", true) == 0)
					{
						dateTime = DateAndTime.DateSerial(dateValue.Year, dateValue.Month, dateValue.Day);
						dateTime = DateAndTime.DateAdd(DateInterval.Hour, (double)dateValue.Hour, dateTime);
						dateTime = DateAndTime.DateAdd(DateInterval.Minute, (double)dateValue.Minute, dateTime);
						dateTime = DateAndTime.DateAdd(DateInterval.Second, (double)dateValue.Second, dateTime);
						a_ = DateAndTime.DateAdd(DateInterval.Second, 1.0, dateTime);
					}
					Filter.Ooo_.o_0.(table, name, dateTime, a_, false);
				}
			}
		}

		/// <summary>
		/// 筛选同一年的数据
		/// </summary>
		// Token: 0x06005A78 RID: 23160 RVA: 0x002671A3 File Offset: 0x002653A3
		public static void SameYear()
		{
			Filter.OoO.ooo0Oo_00.("Y");
		}

		/// <summary>
		/// 筛选同一季度的数据
		/// </summary>
		// Token: 0x06005A79 RID: 23161 RVA: 0x002671AF File Offset: 0x002653AF
		public static void SameQuarter()
		{
			Filter.OoO.ooo0Oo_00.("Q");
		}

		/// <summary>
		/// 筛选同一月份的数据
		/// </summary>
		// Token: 0x06005A7A RID: 23162 RVA: 0x002671BB File Offset: 0x002653BB
		public static void SameMonth()
		{
			Filter.OoO.ooo0Oo_00.("M");
		}

		/// <summary>
		/// 筛选同一天的数据
		/// </summary>
		// Token: 0x06005A7B RID: 23163 RVA: 0x002671C7 File Offset: 0x002653C7
		public static void SameDay()
		{
			Filter.OoO.ooo0Oo_00.("D");
		}

		/// <summary>
		/// 筛选同一星期的数据
		/// </summary>
		// Token: 0x06005A7C RID: 23164 RVA: 0x002671D3 File Offset: 0x002653D3
		public static void SameWeek()
		{
			Filter.OoO.ooo0Oo_00.("W");
		}

		/// <summary>
		/// 筛选同一小时的数据
		/// </summary>
		// Token: 0x06005A7D RID: 23165 RVA: 0x002671DF File Offset: 0x002653DF
		public static void SameHour()
		{
			Filter.OoO.ooo0Oo_00.("H");
		}

		/// <summary>
		/// 筛选同一分钟的数据
		/// </summary>
		// Token: 0x06005A7E RID: 23166 RVA: 0x002671EB File Offset: 0x002653EB
		public static void SameMinute()
		{
			Filter.OoO.ooo0Oo_00.("N");
		}

		/// <summary>
		/// 筛选同一秒的数据
		/// </summary>
		// Token: 0x06005A7F RID: 23167 RVA: 0x002671F7 File Offset: 0x002653F7
		public static void SameSecond()
		{
			Filter.OoO.ooo0Oo_00.("S");
		}

		/// <summary>
		/// 按值筛选
		/// </summary>
		// Token: 0x06005A80 RID: 23168 RVA: 0x00267204 File Offset: 0x00265404
		[o_00__("0118")]
		public static void Values()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && !table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name].IsBoolean())
			{
				new o\u3002\u3002\u3002\u3002\u3002\u3000\u3000(table, table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name]).ShowDialog();
			}
		}

		/// <summary>
		/// 表达式筛选
		/// </summary>
		// Token: 0x06005A81 RID: 23169 RVA: 0x00267284 File Offset: 0x00265484
		[o_00__("0127")]
		public static void Expression()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new o\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000(table).ShowDialog();
			}
		}

		/// <summary>
		/// 取消筛选
		/// </summary>
		// Token: 0x06005A82 RID: 23170 RVA: 0x002672A8 File Offset: 0x002654A8
		public static void UnFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.ClearEditInfos();
				if (table.DataTable.InBackEndFilterMode)
				{
					table.DataTable.O.ooO0O0.();
					return;
				}
				table.Filter = "";
				table.StateFilter = StateFilterEnum.Default;
			}
		}

		/// <summary>
		/// 筛选开头是指定字符的行
		/// </summary>
		// Token: 0x06005A83 RID: 23171 RVA: 0x002672EF File Offset: 0x002654EF
		public static void StartsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头是);
		}

		/// <summary>
		/// 筛选开头不是指定字符的行
		/// </summary>
		// Token: 0x06005A84 RID: 23172 RVA: 0x002672F7 File Offset: 0x002654F7
		public static void NotStartsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头不是);
		}

		/// <summary>
		/// 筛选结尾是指定字符的行
		/// </summary>
		// Token: 0x06005A85 RID: 23173 RVA: 0x002672FF File Offset: 0x002654FF
		public static void EndsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾是);
		}

		/// <summary>
		/// 筛选结尾不是指定字符的行
		/// </summary>
		// Token: 0x06005A86 RID: 23174 RVA: 0x00267307 File Offset: 0x00265507
		public static void NotEndsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾不是);
		}

		/// <summary>
		/// 筛选包含指定内容的行
		/// </summary>
		// Token: 0x06005A87 RID: 23175 RVA: 0x00267310 File Offset: 0x00265510
		public static void Contains()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.包含);
		}

		/// <summary>
		/// 筛选不包含指定内容的行
		/// </summary>
		// Token: 0x06005A88 RID: 23176 RVA: 0x00267318 File Offset: 0x00265518
		public static void NotContains()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不包含);
		}

		/// <summary>
		/// 筛选类似指定内容的行
		/// </summary>
		// Token: 0x06005A89 RID: 23177 RVA: 0x00267320 File Offset: 0x00265520
		public static void Like()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.类似);
		}

		/// <summary>
		/// 筛选不类似指定内容的行
		/// </summary>
		// Token: 0x06005A8A RID: 23178 RVA: 0x00267328 File Offset: 0x00265528
		public static void NotLike()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不类似);
		}

		/// <summary>
		/// 筛选值在某个范围内的行
		/// </summary>
		// Token: 0x06005A8B RID: 23179 RVA: 0x00267330 File Offset: 0x00265530
		public static void Between()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					new O\u3000\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002(table, col, false).ShowDialog();
					return;
				}
				if (col.IsDate())
				{
					new O\u3002\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000(table, col, false).ShowDialog();
				}
			}
		}

		/// <summary>
		/// 筛选值不在某个范围内的行
		/// </summary>
		// Token: 0x06005A8C RID: 23180 RVA: 0x002673BC File Offset: 0x002655BC
		public static void NotBetween()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					new O\u3000\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002(table, col, true).ShowDialog();
					return;
				}
				if (col.IsDate())
				{
					new O\u3002\u3002\u3000\u3002\u3000\u3000\u3000\u3002\u3000(table, col, true).ShowDialog();
				}
			}
		}

		/// <summary>
		/// 排除重复值
		/// </summary>
		// Token: 0x06005A8D RID: 23181 RVA: 0x00267448 File Offset: 0x00265648
		[o_00__("1478")]
		public static void HideSameValues()
		{
			Filter.Ooo_.o_0.(0);
		}

		/// <summary>
		/// 显示冗余值
		/// </summary>
		// Token: 0x06005A8E RID: 23182 RVA: 0x00267450 File Offset: 0x00265650
		[o_00__("1478")]
		public static void ShowRedundantValues()
		{
			Filter.Ooo_.o_0.(1);
		}

		// Token: 0x06005A8F RID: 23183 RVA: 0x00267458 File Offset: 0x00265658
		private static void <<EMPTY_NAME>>(int A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				bool backFilter = OooOOoOOo.Oo._oOo0Oo__oo.(table);
				if (table.View.Count > 1)
				{
					table.ClearEditInfos();
					string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
					table.RepeatFilter(name, A_0 + 1, backFilter);
				}
			}
		}

		/// <summary>
		/// 显示重复值
		/// </summary>
		// Token: 0x06005A90 RID: 23184 RVA: 0x002674B8 File Offset: 0x002656B8
		[o_00__("1478")]
		public static void ShowSameValues()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				bool backFilter = OooOOoOOo.Oo._oOo0Oo__oo.(table);
				if (table.View.Count > 1)
				{
					string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
					table.RepeatFilter(name, 0, backFilter);
				}
			}
		}

		/// <summary>
		/// 显示唯一值
		/// </summary>
		// Token: 0x06005A91 RID: 23185 RVA: 0x00267510 File Offset: 0x00265710
		[o_00__("1478")]
		public static void ShowUnqiueValues()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				bool backFilter = OooOOoOOo.Oo._oOo0Oo__oo.(table);
				if (table.View.Count > 1)
				{
					string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
					table.RepeatFilter(name, 3, backFilter);
				}
			}
		}

		/// <summary>
		/// 关联筛选
		/// </summary>
		// Token: 0x06005A92 RID: 23186 RVA: 0x00267567 File Offset: 0x00265767
		[o_00__("1479")]
		public static void RelationFilter()
		{
			if (O00O0_oo_.o0._OO.().Tables.Count > 1)
			{
				new o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000().ShowDialog();
			}
		}

		// Token: 0x06005A93 RID: 23187 RVA: 0x00267588 File Offset: 0x00265788
		private static void <<EMPTY_NAME>>(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsString())
				{
					new o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000(table, col, A_0).ShowDialog();
				}
			}
		}

		// Token: 0x06005A94 RID: 23188 RVA: 0x00267600 File Offset: 0x00265800
		private static void <<EMPTY_NAME>>(O\u3000o\u3000\u3002.FilterModeEnum A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsNumeric())
				{
					new O\u3000o\u3000\u3002(table, col, A_0).ShowDialog();
				}
			}
		}

		// Token: 0x06005A95 RID: 23189 RVA: 0x00267678 File Offset: 0x00265878
		private static void <<EMPTY_NAME>>(O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002.FilterModeEnum A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				Col col = table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name];
				if (col.IsDate())
				{
					new O\u3000\u3002\u3000\u3002\u3002\u3000o\u3002(table, col, A_0).ShowDialog();
				}
			}
		}

		/// <summary>
		/// 行状态筛选
		/// </summary>
		/// <param name="Value">行状态</param>
		// Token: 0x06005A96 RID: 23190 RVA: 0x002676F0 File Offset: 0x002658F0
		[o_00__("0112")]
		public static void StateFilter(StateFilterEnum Value)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.ClearEditInfos();
				table.StateFilter = Value;
			}
		}

		// Token: 0x06005A97 RID: 23191 RVA: 0x00267714 File Offset: 0x00265914
		private static void <<EMPTY_NAME>>(bool A_0)
		{
			string text = "";
			Table table = OO_00oOO.CurrentTable;
			if (table != null && table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
			{
				string name = table.foxGrid.Cols[table.foxGrid.Col].Name;
				string str;
				if (OooOOoOOo.Oo._oOo0Oo__oo.(table))
				{
					str = OooOOoOOo.O0Oo.o_0.(name, table);
				}
				else
				{
					str = "[" + name + "]";
				}
				if (A_0)
				{
					text = text + str + " Is Null";
				}
				else
				{
					text = text + str + " Is Not Null";
				}
				Filter.OoO.ooo0Oo_00.(table, text, true);
			}
		}

		/// <summary>
		/// 多列重复值筛选
		/// </summary>
		// Token: 0x06005A98 RID: 23192 RVA: 0x002677BC File Offset: 0x002659BC
		[o_00__("3330")]
		public static void DuplicateValuesFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new O\u3000\u3002\u3002\u3000\u3002\u3000\u3000\u3002\u3002(table).ShowDialog();
			}
		}

		/// <summary>
		/// 循环引用筛选
		/// </summary>
		// Token: 0x06005A99 RID: 23193 RVA: 0x002677E0 File Offset: 0x002659E0
		[o_00__("3331")]
		public static void CircularFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new O\u3002\u3002(table).ShowDialog();
			}
		}

		/// <summary>
		/// 筛选空值
		/// </summary>
		// Token: 0x06005A9A RID: 23194 RVA: 0x00267802 File Offset: 0x00265A02
		public static void Null()
		{
			Filter.Ooo_.o_0.(true);
		}

		/// <summary>
		/// 筛选非空值
		/// </summary>
		// Token: 0x06005A9B RID: 23195 RVA: 0x0026780A File Offset: 0x00265A0A
		public static void NotNull()
		{
			Filter.Ooo_.o_0.(false);
		}
	}
}
