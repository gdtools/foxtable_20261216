using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	// Token: 0x0200052F RID: 1327
	[StandardModule]
	public sealed class Filter
	{
		// Token: 0x0600577F RID: 22399 RVA: 0x00228398 File Offset: 0x00226598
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

		// Token: 0x06005780 RID: 22400 RVA: 0x00228418 File Offset: 0x00226618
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

		// Token: 0x06005781 RID: 22401 RVA: 0x002284B4 File Offset: 0x002266B4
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

		// Token: 0x06005782 RID: 22402 RVA: 0x00228550 File Offset: 0x00226750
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

		// Token: 0x06005783 RID: 22403 RVA: 0x002285DC File Offset: 0x002267DC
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

		// Token: 0x06005784 RID: 22404 RVA: 0x00228668 File Offset: 0x00226868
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

		// Token: 0x06005785 RID: 22405 RVA: 0x002286F4 File Offset: 0x002268F4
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

		// Token: 0x06005786 RID: 22406 RVA: 0x00228780 File Offset: 0x00226980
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

		// Token: 0x06005787 RID: 22407 RVA: 0x00228834 File Offset: 0x00226A34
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

		// Token: 0x06005788 RID: 22408 RVA: 0x00228B2C File Offset: 0x00226D2C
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

		// Token: 0x06005789 RID: 22409 RVA: 0x00228CDC File Offset: 0x00226EDC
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

		// Token: 0x0600578A RID: 22410 RVA: 0x00228D90 File Offset: 0x00226F90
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

		// Token: 0x0600578B RID: 22411 RVA: 0x00228F0C File Offset: 0x0022710C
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

		// Token: 0x0600578C RID: 22412 RVA: 0x00229080 File Offset: 0x00227280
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

		// Token: 0x0600578D RID: 22413 RVA: 0x00229378 File Offset: 0x00227578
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

		// Token: 0x0600578E RID: 22414 RVA: 0x002296FB File Offset: 0x002278FB
		public static void SameYear()
		{
			Filter.OoO.ooo0Oo_00.("Y");
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x00229707 File Offset: 0x00227907
		public static void SameQuarter()
		{
			Filter.OoO.ooo0Oo_00.("Q");
		}

		// Token: 0x06005790 RID: 22416 RVA: 0x00229713 File Offset: 0x00227913
		public static void SameMonth()
		{
			Filter.OoO.ooo0Oo_00.("M");
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x0022971F File Offset: 0x0022791F
		public static void SameDay()
		{
			Filter.OoO.ooo0Oo_00.("D");
		}

		// Token: 0x06005792 RID: 22418 RVA: 0x0022972B File Offset: 0x0022792B
		public static void SameWeek()
		{
			Filter.OoO.ooo0Oo_00.("W");
		}

		// Token: 0x06005793 RID: 22419 RVA: 0x00229737 File Offset: 0x00227937
		public static void SameHour()
		{
			Filter.OoO.ooo0Oo_00.("H");
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x00229743 File Offset: 0x00227943
		public static void SameMinute()
		{
			Filter.OoO.ooo0Oo_00.("N");
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x0022974F File Offset: 0x0022794F
		public static void SameSecond()
		{
			Filter.OoO.ooo0Oo_00.("S");
		}

		// Token: 0x06005796 RID: 22422 RVA: 0x0022975C File Offset: 0x0022795C
		[o_00__("0118")]
		public static void Values()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && !table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name].IsBoolean())
			{
				new o\u3002\u3002\u3002\u3002\u3002\u3000\u3000(table, table.Cols[table.foxGrid.Cols[table.foxGrid.Col].Name]).ShowDialog();
			}
		}

		// Token: 0x06005797 RID: 22423 RVA: 0x002297DC File Offset: 0x002279DC
		[o_00__("0127")]
		public static void Expression()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new o\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000(table).ShowDialog();
			}
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x00229800 File Offset: 0x00227A00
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

		// Token: 0x06005799 RID: 22425 RVA: 0x00229847 File Offset: 0x00227A47
		public static void StartsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头是);
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x0022984F File Offset: 0x00227A4F
		public static void NotStartsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.开头不是);
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x00229857 File Offset: 0x00227A57
		public static void EndsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾是);
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x0022985F File Offset: 0x00227A5F
		public static void NotEndsWith()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.结尾不是);
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x00229868 File Offset: 0x00227A68
		public static void Contains()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.包含);
		}

		// Token: 0x0600579E RID: 22430 RVA: 0x00229870 File Offset: 0x00227A70
		public static void NotContains()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不包含);
		}

		// Token: 0x0600579F RID: 22431 RVA: 0x00229878 File Offset: 0x00227A78
		public static void Like()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.类似);
		}

		// Token: 0x060057A0 RID: 22432 RVA: 0x00229880 File Offset: 0x00227A80
		public static void NotLike()
		{
			Filter.Ooo_.o_0.(o\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3000\u3000.FilterModeEnum.不类似);
		}

		// Token: 0x060057A1 RID: 22433 RVA: 0x00229888 File Offset: 0x00227A88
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

		// Token: 0x060057A2 RID: 22434 RVA: 0x00229914 File Offset: 0x00227B14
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

		// Token: 0x060057A3 RID: 22435 RVA: 0x002299A0 File Offset: 0x00227BA0
		[o_00__("1478")]
		public static void HideSameValues()
		{
			Filter.Ooo_.o_0.(0);
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x002299A8 File Offset: 0x00227BA8
		[o_00__("1478")]
		public static void ShowRedundantValues()
		{
			Filter.Ooo_.o_0.(1);
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x002299B0 File Offset: 0x00227BB0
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

		// Token: 0x060057A6 RID: 22438 RVA: 0x00229A10 File Offset: 0x00227C10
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

		// Token: 0x060057A7 RID: 22439 RVA: 0x00229A68 File Offset: 0x00227C68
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

		// Token: 0x060057A8 RID: 22440 RVA: 0x00229ABF File Offset: 0x00227CBF
		[o_00__("1479")]
		public static void RelationFilter()
		{
			if (O00O0_oo_.o0._OO.().Tables.Count > 1)
			{
				new o\u3000\u3000\u3000\u3002\u3002\u3002\u3000\u3002\u3002\u3002\u3002\u3000().ShowDialog();
			}
		}

		// Token: 0x060057A9 RID: 22441 RVA: 0x00229AE0 File Offset: 0x00227CE0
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

		// Token: 0x060057AA RID: 22442 RVA: 0x00229B58 File Offset: 0x00227D58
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

		// Token: 0x060057AB RID: 22443 RVA: 0x00229BD0 File Offset: 0x00227DD0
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

		// Token: 0x060057AC RID: 22444 RVA: 0x00229C48 File Offset: 0x00227E48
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

		// Token: 0x060057AD RID: 22445 RVA: 0x00229C6C File Offset: 0x00227E6C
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

		// Token: 0x060057AE RID: 22446 RVA: 0x00229D14 File Offset: 0x00227F14
		[o_00__("3330")]
		public static void DuplicateValuesFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new O\u3000\u3002\u3002\u3000\u3002\u3000\u3000\u3002\u3002(table).ShowDialog();
			}
		}

		// Token: 0x060057AF RID: 22447 RVA: 0x00229D38 File Offset: 0x00227F38
		[o_00__("3331")]
		public static void CircularFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				new O\u3002\u3002(table).ShowDialog();
			}
		}

		// Token: 0x060057B0 RID: 22448 RVA: 0x00229D5A File Offset: 0x00227F5A
		public static void Null()
		{
			Filter.Ooo_.o_0.(true);
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x00229D62 File Offset: 0x00227F62
		public static void NotNull()
		{
			Filter.Ooo_.o_0.(false);
		}
	}
}
