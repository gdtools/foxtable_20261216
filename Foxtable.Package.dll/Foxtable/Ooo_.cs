using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000433 RID: 1075
	[StandardModule]
	internal sealed class Ooo_
	{
		// Token: 0x060046DC RID: 18140 RVA: 0x001CADEC File Offset: 0x001C8FEC
		private static void <<EMPTY_NAME>>(List<DataRow> A_0, DataRow A_1)
		{
			A_0.Add(A_1);
			foreach (DataRow a_ in A_1.GetChildRows("Component"))
			{
				Ooo_.O._00o.(A_0, a_);
			}
		}

		// Token: 0x060046DD RID: 18141 RVA: 0x001CAE28 File Offset: 0x001C9028
		public static void <<EMPTY_NAME>>(DataTable A_0, string A_1)
		{
			Regex regex = new Regex("(\\b)(?<!System.)(Windows\\.Forms\\.)", RegexOptions.IgnoreCase);
			foreach (DataRow dataRow in A_0.Select("[Type] = " + Conversions.ToString(19)))
			{
				if (!dataRow.IsNull("Config"))
				{
					string text = dataRow["Config"].ToString();
					string a_ = A_1;
					if (text.StartsWith("[") && text.EndsWith("]"))
					{
						text = text.TrimStart(new char[]
						{
							'['
						}).TrimEnd(new char[]
						{
							']'
						});
						a_ = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., A_1.Substring(0, 5)).Substring(0, 5);
					}
					text = o__Oo__OOO0_.oo00__O0_._oO.(text, "API", a_);
					string text2 = regex.Replace(text, "$1System.$2");
					if (text.Length != text2.Length)
					{
						a_ = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., A_1.Substring(0, 5)).Substring(0, 5);
						dataRow["Config"] = "[" + o__Oo__OOO0_.o__0__.o0o0O_.(text2, "API", a_) + "]";
					}
				}
			}
			OooOOoOOo.OoO_0_OoO_._.(A_0, false);
		}

		// Token: 0x060046DE RID: 18142 RVA: 0x001CAF6C File Offset: 0x001C916C
		internal static void <<EMPTY_NAME>>(DataTable A_0)
		{
			Regex regex = new Regex("(\\b)(?<!System.)(Windows\\.Forms\\.)", RegexOptions.IgnoreCase);
			foreach (DataRow dataRow in A_0.Select("[Column] = '' And [Code] Is Not Null"))
			{
				new DataTableProperty();
				string text = DataTable.o_o.0O_0OoOO__.(Conversions.ToString(dataRow["Code"]));
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = regex.Replace(text, "$1System.$2");
					if (text.Length != text2.Length)
					{
						dataRow["Code"] = o__Oo__OOO0_.o__0__.o0o0O_.(text2, O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o0.0oo0_.());
					}
				}
			}
			OooOOoOOo.OoO_0_OoO_._.(A_0, false);
		}

		// Token: 0x060046DF RID: 18143 RVA: 0x001CB00C File Offset: 0x001C920C
		internal static void <<EMPTY_NAME>>(DataTable A_0)
		{
			Regex regex = new Regex("(\\b)(?<!System.)(Windows\\.Forms\\.)", RegexOptions.IgnoreCase);
			string text = o0oO0O0_0__.o0.oO_oo_o.();
			try
			{
				foreach (object obj in A_0.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (!dataRow.IsNull("Code"))
					{
						string text2 = Conversions.ToString(dataRow["Code"]);
						string a_ = text;
						bool flag = false;
						if (text2.StartsWith("{") && text2.EndsWith("}"))
						{
							text2 = text2.TrimStart(new char[]
							{
								'{'
							}).TrimEnd(new char[]
							{
								'}'
							});
							a_ = OooOOoOOo.OoO___._O0.();
							flag = true;
						}
						text2 = o__Oo__OOO0_.oo00__O0_._oO.(text2, text, a_);
						if (!string.IsNullOrEmpty(text2))
						{
							string text3 = regex.Replace(text2, "$1System.$2");
							if (text2.Length != text3.Length)
							{
								text2 = o__Oo__OOO0_.o__0__.o0o0O_.(text3, text, a_);
								if (flag)
								{
									text2 = "{" + text2 + "}";
								}
								dataRow["Code"] = text2;
							}
						}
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
			OooOOoOOo.OoO_0_OoO_._.(A_0, false);
		}

		// Token: 0x060046E0 RID: 18144 RVA: 0x001CB164 File Offset: 0x001C9364
		internal static Assembly <<EMPTY_NAME>>(DataTable A_0, string A_1, string A_2, string[] A_3, string A_4, string A_5, DataTable A_6, DataRow A_7 = null)
		{
			int num;
			Assembly result;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				StringBuilder stringBuilder = new StringBuilder();
				IL_10:
				num2 = 3;
				if (Operators.CompareString(A_2, "", true) <= 0)
				{
					goto IL_36;
				}
				IL_21:
				num2 = 4;
				stringBuilder.Append(A_2 + "\r\n");
				IL_36:
				num2 = 5;
				if (A_7 != null)
				{
					goto IL_50;
				}
				IL_3C:
				num2 = 6;
				DataRow[] array = A_0.Select(A_1, "", DataViewRowState.CurrentRows);
				goto IL_71;
				IL_50:
				num2 = 8;
				List<DataRow> list = new List<DataRow>();
				IL_59:
				num2 = 9;
				Ooo_.O._00o.(list, A_7);
				IL_65:
				num2 = 10;
				array = list.ToArray();
				IL_71:
				num2 = 11;
				DataRow[] array2 = array;
				int i = 0;
				while (i < array2.Length)
				{
					DataRow dataRow = array2[i];
					IL_87:
					num2 = 12;
					if (Conversions.ToInteger(dataRow["Type"]) != 231)
					{
						goto IL_196;
					}
					IL_A5:
					num2 = 13;
					if (Operators.CompareString(A_4, "WinForm", true) != 0)
					{
						goto IL_196;
					}
					IL_BA:
					num2 = 14;
					string text = string.Concat(new string[]
					{
						OO_00oOO.FileSys.GetParentPath(A_5),
						"\\",
						OooOOo.ooo_O.0.(""),
						".Table.",
						Conversions.ToString(dataRow["Key"]),
						".dll"
					});
					IL_112:
					num2 = 15;
					if (dataRow.IsNull("Code"))
					{
						IL_123:
						num2 = 16;
						if (OO_00oOO.FileSys.FileExists(text))
						{
							IL_137:
							num2 = 17;
							OO_00oOO.FileSys.DeleteFile(text);
						}
					}
					else
					{
						IL_14B:
						num2 = 19;
						if (OO_00oOO.FileSys.FileExists(text))
						{
							IL_15C:
							num2 = 20;
							OO_00oOO.FileSys.DeleteFile(text);
						}
						IL_16B:
						num2 = 21;
						DataTableProperty a_ = new DataTableProperty();
						IL_175:
						num2 = 22;
						O__OO0__O.oO_OO0.OOoOO.(a_, dataRow, true);
						IL_182:
						num2 = 23;
						Ooo_.O0O0.o_.(a_, text, A_6);
					}
					IL_956:
					num2 = 134;
					string text2;
					checked
					{
						i++;
						continue;
						IL_196:
						num2 = 25;
						text2 = "";
						IL_1A0:
						num2 = 26;
						string a_2 = o0oO0O0_0__.o0.oO_oo_o.();
						IL_1AA:
						num2 = 27;
						if (!dataRow.IsNull("Code"))
						{
							IL_1BE:
							num2 = 28;
							text2 = Conversions.ToString(dataRow["Code"]);
							IL_1D4:
							num2 = 29;
							if (text2.StartsWith("{") && text2.EndsWith("}"))
							{
								IL_1F3:
								num2 = 30;
								text2 = text2.TrimStart(new char[]
								{
									'{'
								}).TrimEnd(new char[]
								{
									'}'
								});
								IL_21A:
								num2 = 31;
								a_2 = OooOOoOOo.OoO___._O0.();
							}
							else
							{
								IL_226:
								num2 = 33;
								if (text2.StartsWith(" ") && text2.EndsWith(" "))
								{
									IL_245:
									num2 = 34;
									text2 = text2.Trim();
									IL_251:
									num2 = 35;
									a_2 = O__OO0__O.O.__.(o0oO0O0_0__.o0.oO_oo_o.());
								}
							}
							IL_260:
							num2 = 36;
							text2 = o__Oo__OOO0_.oo00__O0_._oO.(text2, o0oO0O0_0__.o0.oO_oo_o.(), a_2);
						}
						IL_273:
						num2 = 37;
					}
					if (Operators.CompareString(text2, "", true) != 0)
					{
						IL_288:
						num2 = 39;
						string[] array3 = text2.Split(new char[]
						{
							'\v'
						});
						IL_29F:
						num2 = 40;
						int num3 = array3.Length - 2;
						for (int j = 0; j <= num3; j += 2)
						{
							IL_2B2:
							num2 = 41;
							string text3 = "";
							IL_2BC:
							num2 = 42;
							string text4 = "";
							IL_2C6:
							num2 = 43;
							string text5 = array3[j + 1];
							IL_2D2:
							num2 = 44;
							if (Operators.CompareString(text5, "", true) > 0)
							{
								IL_2E5:
								num2 = 45;
								text5 = text5.Trim(new char[]
								{
									' ',
									'\n',
									'\r',
									'\t',
									'\u3000'
								});
							}
							IL_302:
							num2 = 46;
							if (Operators.CompareString(text5, "", true) != 0)
							{
								IL_317:
								num2 = 48;
								bool flag = false;
								IL_31D:
								num2 = 49;
								if (text5.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
								{
									IL_32F:
									num2 = 50;
									flag = true;
								}
								IL_335:
								num2 = 51;
								if (Operators.CompareString(A_4, "Ribbon", true) == 0)
								{
									IL_34A:
									num2 = 52;
									RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(dataRow["Type"]);
									switch (ribbonItemTypeEnum)
									{
									case RibbonItemTypeEnum.Ribbon:
										IL_411:
										num2 = 54;
										text4 = Ooo_.O._00o.("Ribbon", array3[j], false);
										break;
									case RibbonItemTypeEnum.ApplicationMenu:
									case RibbonItemTypeEnum.QAT:
									case RibbonItemTypeEnum.ConfigBar:
									case RibbonItemTypeEnum.PaperList:
									case RibbonItemTypeEnum.WindowList:
									case RibbonItemTypeEnum.TableViewList:
									case RibbonItemTypeEnum.GroupTableList:
									case RibbonItemTypeEnum.CrossTableList:
									case RibbonItemTypeEnum.SubtotalModeList:
									case RibbonItemTypeEnum.ExcelReportList:
									case RibbonItemTypeEnum.CodeReportList:
									case RibbonItemTypeEnum.WordReportList:
									case RibbonItemTypeEnum.GalleryItem:
										break;
									case RibbonItemTypeEnum.Tab:
										IL_5CB:
										num2 = 88;
										text4 = Ooo_.O._00o.("RibbonTab", array3[j], false);
										break;
									case RibbonItemTypeEnum.Group:
										IL_549:
										num2 = 78;
										text4 = Ooo_.O._00o.("RibbonGroup", array3[j], false);
										break;
									case RibbonItemTypeEnum.ToggleGroup:
										IL_5FF:
										num2 = 92;
										text4 = Ooo_.O._00o.("RibbonToggleGroup", array3[j], false);
										break;
									case RibbonItemTypeEnum.ToolBar:
										IL_619:
										num2 = 94;
										text4 = Ooo_.O._00o.("RibbonToolBar", array3[j], false);
										break;
									case RibbonItemTypeEnum.Button:
										IL_42B:
										num2 = 56;
										text4 = Ooo_.O._00o.("RibbonButton", array3[j], false);
										break;
									case RibbonItemTypeEnum.CheckBox:
										IL_445:
										num2 = 58;
										text4 = Ooo_.O._00o.("RibbonCheckBox", array3[j], false);
										break;
									case RibbonItemTypeEnum.ColorPicker:
										IL_45F:
										num2 = 60;
										text4 = Ooo_.O._00o.("RibbonColorPicker", array3[j], false);
										break;
									case RibbonItemTypeEnum.ComboBox:
										IL_479:
										num2 = 62;
										text4 = Ooo_.O._00o.("RibbonComboBox", array3[j], false);
										break;
									case RibbonItemTypeEnum.TextBox:
										IL_493:
										num2 = 64;
										text4 = Ooo_.O._00o.("RibbonTextBox", array3[j], false);
										break;
									case RibbonItemTypeEnum.FontComboBox:
										IL_52F:
										num2 = 76;
										text4 = Ooo_.O._00o.("RibbonFontComboBox", array3[j], false);
										break;
									case RibbonItemTypeEnum.Label:
										IL_563:
										num2 = 80;
										text4 = Ooo_.O._00o.("RibbonLabel", array3[j], false);
										break;
									case RibbonItemTypeEnum.MenuButton:
										IL_57D:
										num2 = 82;
										text4 = Ooo_.O._00o.("RibbonMenuButton", array3[j], false);
										break;
									case RibbonItemTypeEnum.Separator:
										IL_597:
										num2 = 84;
										text4 = Ooo_.O._00o.("RibbonSeparator", array3[j], false);
										break;
									case RibbonItemTypeEnum.SplitButton:
										IL_5B1:
										num2 = 86;
										text4 = Ooo_.O._00o.("RibbonSplitButton", array3[j], false);
										break;
									case RibbonItemTypeEnum.ToggleButton:
										IL_5E5:
										num2 = 90;
										text4 = Ooo_.O._00o.("RibbonToggleButton", array3[j], false);
										break;
									case RibbonItemTypeEnum.DatePicker:
										IL_4E1:
										num2 = 70;
										text4 = Ooo_.O._00o.("RibbonDatePicker", array3[j], false);
										break;
									case RibbonItemTypeEnum.NumericBox:
										IL_4FB:
										num2 = 72;
										text4 = Ooo_.O._00o.("RibbonNumericBox", array3[j], false);
										break;
									case RibbonItemTypeEnum.ProgressBar:
										IL_515:
										num2 = 74;
										text4 = Ooo_.O._00o.("RibbonProgressBar", array3[j], false);
										break;
									case RibbonItemTypeEnum.Gallery:
										IL_633:
										num2 = 96;
										text4 = Ooo_.O._00o.("RibbonGallery", array3[j], false);
										break;
									case RibbonItemTypeEnum.TimePicker:
										IL_4AD:
										num2 = 66;
										text4 = Ooo_.O._00o.("RibbonTimePicker", array3[j], false);
										break;
									case RibbonItemTypeEnum.TrackBar:
										IL_4C7:
										num2 = 68;
										text4 = Ooo_.O._00o.("RibbonTrackBar", array3[j], false);
										break;
									default:
										switch (ribbonItemTypeEnum)
										{
										case RibbonItemTypeEnum.ContextMenu:
											IL_64D:
											num2 = 98;
											text4 = Ooo_.O._00o.("ContextMenu", array3[j], false);
											break;
										case RibbonItemTypeEnum.ContextCommand:
											IL_667:
											num2 = 100;
											text4 = Ooo_.O._00o.("ContextCommand", array3[j], false);
											break;
										case RibbonItemTypeEnum.ContextCommandMenu:
											IL_681:
											num2 = 102;
											text4 = Ooo_.O._00o.("ContextCommandMenu", array3[j], false);
											break;
										}
										break;
									}
								}
								else
								{
									IL_69B:
									num2 = 105;
									if (Operators.CompareString(A_4, "WinForm", true) == 0)
									{
										IL_6AD:
										num2 = 106;
										if (Conversions.ToInteger(dataRow["Type"]) == 229 || Conversions.ToInteger(dataRow["Type"]) == 233)
										{
											IL_6E0:
											num2 = 107;
											text4 = Ooo_.O._00o.("Form", array3[j], false);
										}
										else
										{
											IL_6F7:
											num2 = 109;
											text4 = Ooo_.O._00o.("Control", array3[j], false);
										}
									}
									else
									{
										IL_70E:
										num2 = 111;
										text4 = Ooo_.O._00o.(A_4, array3[j], false);
									}
								}
								IL_720:
								num2 = 112;
								int num4 = A_3.Length - 1;
								for (int k = 0; k <= num4; k++)
								{
									IL_72F:
									num2 = 113;
									if (!dataRow.IsNull(A_3[k]))
									{
										IL_73F:
										num2 = 114;
										if (Operators.CompareString(text3, "", true) > 0)
										{
											IL_752:
											num2 = 115;
											text3 += "_";
										}
										IL_763:
										num2 = 116;
										text3 += Conversions.ToString(dataRow[A_3[k]]);
									}
									IL_77F:
									num2 = 117;
								}
								IL_78E:
								num2 = 118;
								if (Operators.CompareString(text3, "", true) > 0)
								{
									IL_7A4:
									num2 = 119;
									if (O00O0_oo_.o0oOO00.0OOO.)
									{
										IL_7AE:
										num2 = 120;
										if (O00O0_oo_.O__o00o0.Ooo..CompileCode && o00O_O.O_o_O0000.O0_o.(1, 6) == 3)
										{
											IL_7C7:
											num2 = 121;
											text3 += text3.Substring(1, 1);
										}
									}
									IL_7DC:
									num2 = 122;
									if (flag)
									{
										IL_7E3:
										num2 = 123;
										stringBuilder.Append(string.Concat(new string[]
										{
											"Public Async Sub ",
											OooOOo.o_o_.O_.(array3[j] + "_" + text3),
											"(",
											text4,
											")\r\n"
										}));
									}
									else
									{
										IL_834:
										num2 = 125;
										stringBuilder.Append(string.Concat(new string[]
										{
											"Public Sub ",
											OooOOo.o_o_.O_.(array3[j] + "_" + text3),
											"(",
											text4,
											")\r\n"
										}));
									}
								}
								else
								{
									IL_885:
									num2 = 127;
									if (flag)
									{
										IL_88C:
										num2 = 128;
										stringBuilder.Append(string.Concat(new string[]
										{
											"Public Async Sub ",
											OooOOo.o_o_.O_.(array3[j]),
											"(",
											text4,
											")\r\n"
										}));
									}
									else
									{
										IL_8D1:
										num2 = 130;
										stringBuilder.Append(string.Concat(new string[]
										{
											"Public Sub ",
											OooOOo.o_o_.O_.(array3[j]),
											"(",
											text4,
											")\r\n"
										}));
									}
								}
								IL_914:
								num2 = 131;
								stringBuilder.Append(text5 + "\r\n");
								IL_92E:
								num2 = 132;
								stringBuilder.Append("End Sub\r\n");
							}
							IL_941:
							num2 = 133;
						}
						goto IL_956;
					}
					goto IL_956;
				}
				IL_96D:
				num2 = 135;
				if (Operators.CompareString(A_4, "WinForm", true) != 0 || !O00O0_oo_.O_._0o_Oo0.().HasChanges())
				{
					goto IL_9AE;
				}
				IL_98E:
				num2 = 136;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false);
				IL_9AE:
				num2 = 137;
				string left = stringBuilder.ToString();
				IL_9BD:
				num2 = 138;
				if (!O00O0_oo_.o0oOO00.0OOO.)
				{
					goto IL_9E9;
				}
				IL_9CA:
				num2 = 139;
				if (Operators.CompareString(left, "", true) != 0)
				{
					goto IL_9E9;
				}
				IL_9DF:
				num2 = 140;
				result = null;
				goto IL_A07;
				IL_9E9:
				num2 = 141;
				result = Ooo_.O._00o.(stringBuilder.ToString(), A_5, A_6, false, "", true);
				IL_A07:
				goto IL_C91;
				IL_A0C:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_C52:
				goto IL_C86;
				IL_C54:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_C64:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_C54;
			}
			IL_C86:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_C91:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x001CBE28 File Offset: 0x001CA028
		internal static Assembly <<EMPTY_NAME>>(DataTableProperty A_0, string A_1, DataTable A_2)
		{
			int num;
			Assembly result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				StringBuilder stringBuilder = new StringBuilder();
				IL_10:
				num2 = 3;
				PropertyInfo[] properties = A_0.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
				IL_21:
				num2 = 4;
				foreach (PropertyInfo propertyInfo in properties)
				{
					IL_36:
					num2 = 5;
					if (propertyInfo.GetSetMethod() != null && !oo0_0OO00O.O0oo.0.(propertyInfo))
					{
						IL_50:
						num2 = 6;
						if (oo0_0OO00O.o_O.o_OOo_O0o0.(propertyInfo))
						{
							IL_5E:
							num2 = 7;
							string text = "";
							IL_67:
							num2 = 8;
							EventString eventString = (EventString)propertyInfo.GetValue(A_0, null);
							IL_79:
							num2 = 9;
							if (eventString != null && eventString.Count > 0)
							{
								IL_8A:
								num2 = 10;
								text = eventString[0].Trim();
							}
							IL_9C:
							num2 = 11;
							if (Operators.CompareString(text, "", true) != 0)
							{
								IL_B1:
								num2 = 14;
								string text2 = Ooo_.O._00o.("Table", propertyInfo.Name, false);
								IL_C8:
								num2 = 15;
								if (Operators.CompareString(text, "", true) > 0)
								{
									IL_DB:
									num2 = 16;
									text = text.Trim(new char[]
									{
										' ',
										'\n',
										'\r',
										'\t',
										'\u3000'
									});
								}
								IL_F8:
								num2 = 17;
								if (text.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
								{
									IL_10A:
									num2 = 18;
									stringBuilder.Append(string.Concat(new string[]
									{
										"Public Async Sub ",
										propertyInfo.Name,
										"(",
										text2,
										")\r\n"
									}));
								}
								else
								{
									IL_149:
									num2 = 20;
									stringBuilder.Append(string.Concat(new string[]
									{
										"Public Sub ",
										propertyInfo.Name,
										"(",
										text2,
										")\r\n"
									}));
								}
								IL_186:
								num2 = 21;
								stringBuilder.Append(text + "\r\n");
								IL_19D:
								num2 = 22;
								stringBuilder.Append("End Sub\r\n");
							}
						}
					}
					IL_1AD:
					num2 = 23;
				}
				IL_1C1:
				num2 = 24;
				result = Ooo_.O._00o.(stringBuilder.ToString(), A_1, A_2, false, "", true);
				IL_1DA:
				goto IL_290;
				IL_1DF:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_251:
				goto IL_285;
				IL_253:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_263:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_253;
			}
			IL_285:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_290:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x001CC0EC File Offset: 0x001CA2EC
		internal static Assembly <<EMPTY_NAME>>(ProjectProperty A_0, DataTable A_1, string A_2, string A_3, DataTable A_4)
		{
			int num;
			Assembly result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Ooo_.o.00. = true;
				IL_0F:
				num2 = 3;
				StringBuilder stringBuilder = new StringBuilder();
				IL_18:
				num2 = 4;
				PropertyInfo[] properties = A_0.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
				IL_29:
				num2 = 5;
				foreach (PropertyInfo propertyInfo in properties)
				{
					IL_3E:
					num2 = 6;
					if (propertyInfo.GetSetMethod() != null && !oo0_0OO00O.O0oo.0.(propertyInfo))
					{
						IL_58:
						num2 = 7;
						if (oo0_0OO00O.o_O.o_OOo_O0o0.(propertyInfo))
						{
							IL_66:
							num2 = 8;
							string text = "";
							IL_6F:
							num2 = 9;
							EventString eventString = (EventString)propertyInfo.GetValue(A_0, null);
							IL_82:
							num2 = 10;
							if (eventString != null && eventString.Count > 0)
							{
								IL_93:
								num2 = 11;
								text = eventString[0].Trim();
								IL_A5:
								num2 = 12;
								string name = propertyInfo.Name;
								IL_B1:
								num2 = 14;
								if (Operators.CompareString(name, "AfterOpenProject", true) != 0)
								{
									Operators.CompareString(name, "LoadUserSetting", true);
								}
							}
							IL_D1:
							num2 = 15;
							if (Operators.CompareString(o__Oo__OOO0_.O0OO_00oo.OOoo.(propertyInfo.Name), Ooo_.O._00o.(), true) == 0)
							{
								IL_ED:
								num2 = 16;
								text = OooOOo.o_o_.O_.() + "\r\n" + text;
							}
							IL_103:
							num2 = 17;
							if (Operators.CompareString(text, "", true) != 0)
							{
								IL_118:
								num2 = 20;
								string text2 = Ooo_.O._00o.("Project", propertyInfo.Name, false);
								IL_12F:
								num2 = 21;
								text = text.Trim(new char[]
								{
									' ',
									'\n',
									'\r',
									'\t',
									'\u3000'
								});
								IL_14C:
								num2 = 22;
								string text3 = propertyInfo.Name;
								IL_158:
								num2 = 23;
								string left = text3;
								IL_15F:
								num2 = 25;
								if (Operators.CompareString(left, "BeforeConnectOuterDataSource", true) == 0 || Operators.CompareString(left, "BeforeLoadInnerTable", true) == 0 || Operators.CompareString(left, "BeforeLoadOuterTable", true) == 0 || Operators.CompareString(left, "Initialize", true) == 0 || Operators.CompareString(left, "AfterOpenProject", true) == 0 || Operators.CompareString(left, "BeforeOpenProject", true) == 0 || Operators.CompareString(left, "LoadUserSetting", true) == 0)
								{
									IL_1CB:
									num2 = 26;
									text3 = OooOOo.o_o_.O_.(text3);
								}
								else
								{
									IL_1D9:
									num2 = 28;
									if (Operators.CompareString(left, Ooo_.o__O.O., true) == 0)
									{
										IL_1EB:
										num2 = 29;
										if (!o_0_oOO__.o0.0oO0.())
										{
											goto IL_2A3;
										}
									}
								}
								IL_1F8:
								num2 = 31;
								if (text.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
								{
									IL_20A:
									num2 = 32;
									stringBuilder.Append(string.Concat(new string[]
									{
										"Public Async Sub ",
										text3,
										"(",
										text2,
										")\r\n"
									}));
								}
								else
								{
									IL_244:
									num2 = 34;
									stringBuilder.Append(string.Concat(new string[]
									{
										"Public Sub ",
										text3,
										"(",
										text2,
										")\r\n"
									}));
								}
								IL_27C:
								num2 = 35;
								stringBuilder.Append(text + "\r\n");
								IL_293:
								num2 = 36;
								stringBuilder.Append("End Sub\r\n");
							}
						}
					}
					IL_2A3:
					num2 = 37;
				}
				IL_2B7:
				num2 = 38;
				OO_00oOO.MyTimers.Clear();
				IL_2C4:
				num2 = 39;
				if (stringBuilder.Length <= 0)
				{
					goto IL_2E1;
				}
				IL_2D1:
				num2 = 40;
				stringBuilder.Append("\r\n");
				IL_2E1:
				num2 = 41;
				DataRow[] array2 = A_1.Select("[Type] = " + Conversions.ToString(3));
				IL_2FC:
				num2 = 42;
				foreach (DataRow dataRow in array2)
				{
					IL_312:
					num2 = 43;
					TimerProperty timerProperty = new TimerProperty();
					IL_31C:
					num2 = 44;
					Timer timer = new Timer();
					IL_326:
					num2 = 45;
					if (!dataRow.IsNull("Config"))
					{
						IL_337:
						num2 = 46;
						O__OO0__O.oO_OO0.OOoOO.(timerProperty, o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow["Config"]), "Timer", A_2), '\v');
					}
					IL_35F:
					num2 = 47;
					timer.Name = Conversions.ToString(dataRow["Name"]);
					IL_37A:
					num2 = 48;
					string text4 = "Timer_" + timer.Name;
					IL_390:
					num2 = 49;
					timer.Tag = text4;
					IL_39C:
					num2 = 50;
					timer.Interval = timerProperty.Interval;
					IL_3AD:
					num2 = 51;
					timer.Enabled = timerProperty.Enabled;
					IL_3BE:
					num2 = 52;
					timer.CanPause = timerProperty.CanPause;
					IL_3CF:
					num2 = 53;
					if (timerProperty.Tick != null && timerProperty.Tick.Count > 0)
					{
						IL_3F0:
						num2 = 54;
						string text5 = timerProperty.Tick[0];
						IL_402:
						num2 = 55;
						if (Operators.CompareString(text5, "", true) > 0)
						{
							IL_415:
							num2 = 56;
							text5 = text5.Trim(new char[]
							{
								' ',
								'\n',
								'\r',
								'\t',
								'\u3000'
							});
						}
						IL_432:
						num2 = 57;
						if (text5.StartsWith("'''async", StringComparison.OrdinalIgnoreCase))
						{
							IL_444:
							num2 = 58;
							stringBuilder.Append("Public Async Sub " + text4 + "()\r\n");
						}
						else
						{
							IL_462:
							num2 = 60;
							stringBuilder.Append("Public Sub " + text4 + "()\r\n");
						}
						IL_47E:
						num2 = 61;
						stringBuilder.Append(text5 + "\r\n");
						IL_495:
						num2 = 62;
						stringBuilder.Append("End Sub\r\n");
					}
					IL_4A5:
					num2 = 63;
					OO_00oOO.MyTimers.Add(Conversions.ToString(dataRow["Name"]), timer);
					IL_4C5:
					num2 = 64;
				}
				IL_4D9:
				num2 = 65;
				Assembly assembly = Ooo_.O._00o.(stringBuilder.ToString(), A_3, A_4, false, A_2, true);
				IL_4F0:
				num2 = 66;
				Ooo_.o.00. = false;
				IL_4F9:
				num2 = 67;
				result = assembly;
				IL_4FF:
				goto IL_661;
				IL_504:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_622:
				goto IL_656;
				IL_624:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_634:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_624;
			}
			IL_656:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_661:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x001CC780 File Offset: 0x001CA980
		private static Assembly <<EMPTY_NAME>>(string A_0)
		{
			Assembly result;
			return result;
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x001CC790 File Offset: 0x001CA990
		static Ooo_()
		{
			int a_ = 12;
			Ooo_.o__O.O. = o__Oo__OOO0_.DecryptText(oo0_0OO00O.b("솚\uda9c꺞躠\udda4좦蒪怜욮\udfb0솴襁膸謁\ud9beꋀ駂菄鋆마蛊꫌뻎飐諒뫖默", a_), oo0_0OO00O.b("ﶚ", a_), oo0_0OO00O.b("ﲜﶞ춠욢", a_));
			Ooo_.O.OO0_o. = oo0_0OO00O.b("출좠펤쎦蚨ﲪ鶬莰膴\udfb6ﾼ좾ꫀ蓄陼", a_);
			Ooo_.o__O.O. = RuntimeHelpers.GetObjectValue(new object());
			Ooo_.OOO.oO. = oo0_0OO00O.b("횚즠첢솤骨", a_);
			int num;
			int num17;
			object obj;
			try
			{
				IL_72:
				ProjectData.ClearProjectError();
				num = 1;
				IL_79:
				int num2 = 2;
				byte[] array = new byte[]
				{
					1,
					2,
					3,
					4,
					5
				};
				IL_8D:
				num2 = 3;
				int num3 = array.Length;
				IL_94:
				num2 = 4;
				int num4 = Environment.TickCount ^ num3;
				IL_A0:
				num2 = 5;
				uint num5 = (uint)num4;
				IL_A6:
				num2 = 6;
				byte[] array2 = new byte[256];
				IL_B4:
				num2 = 7;
				int num6 = 0;
				do
				{
					IL_B9:
					num2 = 8;
					uint num7 = (uint)num6;
					IL_BF:
					num2 = 9;
					num7 = num7 * 1103515245u + 12345u;
					IL_D2:
					num2 = 10;
					array2[num6] = (byte)(num7 >> 16 & 255u);
					IL_E6:
					num2 = 11;
					num6++;
				}
				while (num6 <= 255);
				IL_F8:
				num2 = 12;
				int num8 = num3 - 1;
				for (int i = 0; i <= num8; i++)
				{
					IL_106:
					num2 = 13;
					byte b = array[i];
					IL_10F:
					num2 = 14;
					byte b2 = (byte)((uint)b >> 4) & 15;
					IL_11D:
					num2 = 15;
					byte b3 = b & 15;
					IL_128:
					num2 = 16;
					byte b4 = (byte)(b3 << 4) | b2;
					IL_135:
					num2 = 17;
					byte b5 = array2[(int)b4];
					byte b6 = array2[(int)b];
					IL_144:
					num2 = 18;
					array[i] = b;
					IL_14D:
					num2 = 19;
				}
				IL_15C:
				num2 = 20;
				uint num9 = uint.MaxValue;
				IL_162:
				num2 = 21;
				int num10 = num3 - 1;
				for (int j = 0; j <= num10; j++)
				{
					IL_170:
					num2 = 22;
					num9 ^= (uint)array[j];
					IL_17C:
					num2 = 23;
					int num11 = 0;
					do
					{
						IL_182:
						num2 = 24;
						if (((ulong)num9 & 1UL) != 0UL)
						{
							IL_18D:
							num2 = 25;
							num9 = (num9 >> 1 ^ 3988292384u);
						}
						else
						{
							IL_19E:
							num2 = 27;
							num9 >>= 1;
						}
						IL_1A7:
						num2 = 28;
						num11++;
					}
					while (num11 <= 7);
					IL_1B5:
					num2 = 29;
				}
				IL_1C4:
				num2 = 30;
				GC.KeepAlive(num9);
				IL_1D3:
				num2 = 31;
				int num12 = num3 / 2 - 1;
				for (int k = 0; k <= num12; k++)
				{
					IL_1E3:
					num2 = 32;
					int num13 = num3 - 1 - k;
					IL_1EF:
					num2 = 33;
					byte b7 = array[k];
					IL_1F8:
					num2 = 34;
					array[k] = array[num13];
					IL_203:
					num2 = 35;
					array[num13] = b7;
					IL_20C:
					num2 = 36;
					b7 = array[k];
					IL_215:
					num2 = 37;
					array[k] = array[num13];
					IL_220:
					num2 = 38;
					array[num13] = b7;
					IL_229:
					num2 = 39;
				}
				IL_238:
				num2 = 40;
				long num14 = 0L;
				IL_23F:
				num2 = 41;
				int num15 = num3 - 1;
				for (int l = 0; l <= num15; l++)
				{
					IL_24D:
					num2 = 42;
					num5 = num5 * 1664525u + 1013904223u;
					IL_260:
					num2 = 43;
					byte b8 = (byte)((ulong)(num5 >> 24) & 255UL);
					IL_273:
					num2 = 44;
					num14 += (long)((ulong)(array[l] ^ b8));
					IL_283:
					num2 = 45;
				}
				IL_292:
				num2 = 46;
				GC.KeepAlive(num14);
				IL_2A1:
				goto IL_3AF;
				IL_2A6:
				int num16 = num17 + 1;
				num17 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num16);
				IL_370:
				goto IL_3A4;
				IL_372:
				num17 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_382:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num17 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_372;
			}
			IL_3A4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3AF:
			if (num17 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x001CCB70 File Offset: 0x001CAD70
		internal static Assembly <<EMPTY_NAME>>(string A_0, string A_1, DataTable A_2, bool A_3 = false, string A_4 = "", bool A_5 = true)
		{
			int num;
			Assembly result;
			int num6;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(A_0, "", true) != 0)
				{
					goto IL_AD;
				}
				IL_1A:
				num2 = 3;
				string text = O00O0_oo_.Ooo_Oo.O0ooO.() + "Bin\\Foxtable.Blank.dll";
				IL_2D:
				num2 = 4;
				if (!OO_00oOO.FileSys.FileExists(A_1))
				{
					goto IL_49;
				}
				IL_3C:
				num2 = 5;
				OO_00oOO.FileSys.DeleteFile(A_1);
				IL_49:
				num2 = 6;
				if (OO_00oOO.FileSys.FileExists(text))
				{
					goto IL_70;
				}
				IL_59:
				num2 = 7;
				Ooo_.O._00o.("    ", text, null, false, "", true);
				IL_70:
				num2 = 8;
				if (Operators.CompareString(A_1, "", true) <= 0)
				{
					goto IL_91;
				}
				IL_81:
				num2 = 9;
				OO_00oOO.FileSys.CopyFile(text, A_1);
				IL_91:
				num2 = 10;
				byte[] rawAssembly = File.ReadAllBytes(text);
				IL_9D:
				num2 = 11;
				result = Assembly.Load(rawAssembly);
				goto IL_AF8;
				IL_AD:
				num2 = 13;
				if (Operators.CompareString(A_4, "", true) != 0 || Operators.CompareString(A_0.Trim(), "", true) <= 0 || A_3)
				{
					goto IL_E0;
				}
				IL_D6:
				num2 = 14;
				A_4 = O00O0_oo_.O.oO__o.();
				IL_E0:
				num2 = 15;
				VBCodeProvider vbcodeProvider = new VBCodeProvider();
				IL_EA:
				num2 = 16;
				CompilerParameters compilerParameters = new CompilerParameters();
				IL_F4:
				num2 = 17;
				StringBuilder stringBuilder = new StringBuilder();
				IL_FE:
				num2 = 18;
				stringBuilder.Append("Option Strict Off\r\n");
				IL_10E:
				num2 = 19;
				stringBuilder.Append("Option Compare Text\r\n");
				IL_11E:
				num2 = 20;
				if (OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "Bin\\TempFiles"))
				{
					goto IL_158;
				}
				IL_13C:
				num2 = 21;
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + "Bin\\TempFiles");
				IL_158:
				num2 = 22;
				compilerParameters.TempFiles = new TempFileCollection(OO_00oOO.ProjectPath + "Bin\\TempFiles", true);
				IL_177:
				num2 = 23;
				foreach (string text2 in SysInfo.spaceNames.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					IL_1A6:
					num2 = 24;
					string[] array2 = text2.Split(new char[]
					{
						'(',
						')'
					}, StringSplitOptions.RemoveEmptyEntries);
					IL_1C3:
					num2 = 25;
					if (!array2[0].StartsWith("'"))
					{
						IL_1D6:
						num2 = 27;
						if (array2.Length == 1)
						{
							IL_1E0:
							num2 = 28;
							stringBuilder.Append("Imports " + array2[0] + "\r\n");
						}
						else
						{
							IL_200:
							num2 = 30;
							stringBuilder.Append(string.Concat(new string[]
							{
								"Imports ",
								array2[1],
								" = ",
								array2[0],
								"\r\n"
							}));
						}
					}
					IL_23C:
					num2 = 31;
				}
				IL_250:
				num2 = 32;
				if (A_2 == null)
				{
					goto IL_373;
				}
				IL_259:
				num2 = 33;
				DataRow dataRow = A_2.Rows.Find(new object[]
				{
					"Space",
					oooOo.O_oO.ooO_O.
				});
				IL_281:
				num2 = 34;
				if (dataRow == null || dataRow.IsNull("Config"))
				{
					goto IL_373;
				}
				IL_29C:
				num2 = 35;
				string[] array3 = dataRow["Config"].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_2C8:
				num2 = 36;
				int num3 = array3.Length - 1;
				for (int j = 0; j <= num3; j++)
				{
					IL_2DB:
					num2 = 37;
					string[] array4 = array3[j].Split(new char[]
					{
						'(',
						')'
					}, StringSplitOptions.RemoveEmptyEntries);
					IL_2FB:
					num2 = 38;
					if (array4.Length == 1)
					{
						IL_305:
						num2 = 39;
						stringBuilder.Append("Imports " + array4[0] + "\r\n");
					}
					else
					{
						IL_325:
						num2 = 41;
						stringBuilder.Append(string.Concat(new string[]
						{
							"Imports ",
							array4[1],
							" = ",
							array4[0],
							"\r\n"
						}));
					}
					IL_361:
					num2 = 42;
				}
				IL_373:
				num2 = 43;
				stringBuilder.Append(SysInfo.ImportsStrings + "\r\n");
				IL_38D:
				num2 = 44;
				stringBuilder.Append("Public Module UserCode\r\n");
				IL_39D:
				num2 = 45;
				stringBuilder.Append(A_0 + "\r\n");
				IL_3B3:
				num2 = 46;
				stringBuilder.Append("End Module");
				IL_3C3:
				num2 = 47;
				CompilerParameters compilerParameters2 = compilerParameters;
				IL_3CA:
				num2 = 48;
				compilerParameters2.GenerateExecutable = false;
				IL_3D5:
				num2 = 49;
				compilerParameters2.IncludeDebugInformation = false;
				IL_3E0:
				num2 = 50;
				foreach (string text3 in SysInfo.referFiles.Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					IL_40F:
					num2 = 51;
					if (text3.StartsWith("System.", StringComparison.CurrentCultureIgnoreCase))
					{
						IL_421:
						num2 = 52;
						compilerParameters2.ReferencedAssemblies.Add(text3);
					}
					else
					{
						IL_438:
						num2 = 54;
						if (Operators.CompareString(text3, "Office.dll", true) == 0 || Operators.CompareString(text3, "Neodynamic.WinControls.BarcodeProfessional.dll", true) == 0 || Operators.CompareString(text3, "Microsoft.Office.Interop.Excel.dll", true) == 0)
						{
							IL_468:
							num2 = 55;
							if (!O__OO0__O.O.__.())
							{
								IL_475:
								num2 = 56;
								compilerParameters2.ReferencedAssemblies.Add(O00O0_oo_.Ooo_Oo.O0ooO.() + text3);
							}
						}
						else
						{
							IL_493:
							num2 = 58;
							if (Operators.CompareString(text3, o__Oo__OOO0_.DecryptText("gjA/WO8lyyoZND23CfLzDLMGOObohTz0LwbTD2GaXMs=", "table", "grid"), true) == 0)
							{
								IL_4B4:
								num2 = 59;
								if (Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..O0.OO0_00o0., "", true) > 0)
								{
									IL_4CF:
									num2 = 60;
									text3 = O00O0_oo_.O__o00o0.Ooo..O0.OO0_00o0. + ".exe";
								}
							}
							IL_4E8:
							num2 = 61;
							compilerParameters2.ReferencedAssemblies.Add(O00O0_oo_.Ooo_Oo.O0ooO.() + text3);
						}
					}
					IL_504:
					num2 = 62;
				}
				IL_518:
				num2 = 63;
				if (A_3 || Operators.CompareString(A_4, "", true) <= 0)
				{
					goto IL_686;
				}
				IL_534:
				num2 = 64;
				if (Operators.CompareString(A_1, "", true) <= 0)
				{
					goto IL_562;
				}
				IL_546:
				num2 = 65;
				string text4 = OO_00oOO.FileSys.GetParentPath(A_1) + "\\";
				goto IL_576;
				IL_562:
				num2 = 67;
				text4 = OO_00oOO.ProjectPath + "Bin\\";
				IL_576:
				num2 = 68;
				if (Operators.CompareString(text4, O00O0_oo_.Ooo_Oo.O0ooO.() + "Bin\\", true) == 0)
				{
					goto IL_686;
				}
				IL_595:
				num2 = 69;
				if (Operators.CompareString(A_1, "", true) != 0)
				{
					goto IL_5BC;
				}
				IL_5A6:
				num2 = 70;
				string text5 = OO_00oOO.FileSys.GetName(OO_00oOO.ProjectFile);
				goto IL_5CC;
				IL_5BC:
				num2 = 72;
				text5 = OO_00oOO.FileSys.GetName(A_1);
				IL_5CC:
				num2 = 73;
				text5 = text5.Substring(0, text5.IndexOf("."));
				IL_5E5:
				num2 = 74;
				text5 = text4 + text5 + ".Public.dll";
				IL_5F8:
				num2 = 75;
				if (OO_00oOO.FileSys.FileExists(text5))
				{
					goto IL_674;
				}
				IL_609:
				num2 = 76;
				string a_ = Ooo_.O._00o.(A_2, "");
				IL_619:
				num2 = 77;
				Ooo_.O._00o.(a_, text5, null, true, "", true);
				IL_62E:
				num2 = 78;
				O00O0_oo_.O__o00o0.Ooo..AsmAPICrcString = o__Oo__OOO0_.CRCCheckFile(text5);
				IL_642:
				num2 = 79;
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
				{
					goto IL_674;
				}
				IL_657:
				num2 = 80;
				O00O0_oo_.O__o00o0.Ooo..O0_.O0OO0. = true;
				IL_665:
				num2 = 81;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_674:
				num2 = 82;
				compilerParameters2.ReferencedAssemblies.Add(text5);
				IL_686:
				num2 = 83;
				if (A_2 == null)
				{
					goto IL_786;
				}
				IL_68F:
				num2 = 84;
				DataRow dataRow2 = A_2.Rows.Find(new object[]
				{
					"Refrence",
					oooOo.OOoOoO.OO.
				});
				IL_6B7:
				num2 = 85;
				if (dataRow2 == null || dataRow2.IsNull("Config"))
				{
					goto IL_786;
				}
				IL_6D2:
				num2 = 86;
				string[] array6 = dataRow2["Config"].ToString().Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_6FE:
				num2 = 87;
				int num4 = array6.Length - 1;
				for (int l = 0; l <= num4; l++)
				{
					IL_70E:
					num2 = 88;
					if (array6[l].StartsWith("System.", StringComparison.CurrentCultureIgnoreCase))
					{
						IL_723:
						num2 = 89;
						compilerParameters2.ReferencedAssemblies.Add(array6[l]);
					}
					else
					{
						IL_73A:
						num2 = 91;
						if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + array6[l]))
						{
							IL_758:
							num2 = 92;
							compilerParameters2.ReferencedAssemblies.Add(O00O0_oo_.Ooo_Oo.O0ooO.() + array6[l]);
						}
					}
					IL_777:
					num2 = 93;
				}
				IL_786:
				num2 = 94;
				if (Operators.CompareString(A_1, "", true) <= 0)
				{
					goto IL_7E2;
				}
				IL_798:
				num2 = 95;
				compilerParameters2.OutputAssembly = A_1;
				IL_7A3:
				num2 = 96;
				compilerParameters2.GenerateInMemory = false;
				IL_7AE:
				num2 = 97;
				if (OO_00oOO.FileSys.DirectoryExists(OO_00oOO.FileSys.GetParentPath(A_1)))
				{
					goto IL_7ED;
				}
				IL_7C8:
				num2 = 98;
				OO_00oOO.FileSys.CreateDirectory(OO_00oOO.FileSys.GetParentPath(A_1));
				goto IL_7ED;
				IL_7E2:
				num2 = 100;
				compilerParameters2.GenerateInMemory = true;
				IL_7ED:
				compilerParameters2 = null;
				IL_7F0:
				num2 = 102;
				object obj = Ooo_.o__O.O.;
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				CompilerResults compilerResults;
				lock (obj)
				{
					bool a_2 = OO_00oOO.SystemReady;
					OO_00oOO.SystemReady = false;
					compilerResults = vbcodeProvider.CompileAssemblyFromSource(compilerParameters, new string[]
					{
						stringBuilder.ToString()
					});
					OO_00oOO.SystemReady = a_2;
				}
				IL_84A:
				num2 = 103;
				if (!compilerResults.Errors.HasErrors)
				{
					goto IL_A32;
				}
				IL_85E:
				num2 = 104;
				if (A_5)
				{
					goto IL_898;
				}
				IL_865:
				num2 = 105;
				result = Ooo_.O._00o.("", "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				goto IL_AF8;
				IL_898:
				num2 = 106;
				string text6 = "";
				IL_8A2:
				num2 = 107;
				IEnumerator enumerator = compilerResults.Errors.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj2 = enumerator.Current;
					CompilerError compilerError = (CompilerError)obj2;
					IL_8C6:
					num2 = 108;
					if (!compilerError.IsWarning)
					{
						IL_8D2:
						num2 = 110;
						text6 = text6 + "编译错误:" + compilerError.ErrorText + "\r\n\r\n";
						IL_8EF:
						num2 = 111;
						TextBox textBox = new TextBox();
						IL_8F9:
						num2 = 112;
						textBox.Text = stringBuilder.ToString();
						IL_90A:
						num2 = 113;
						text6 = "\r\n" + text6 + "错误代码：" + textBox.Lines[compilerError.Line - 1].Trim();
						break;
					}
					IL_938:
					num2 = 115;
				}
				IL_947:
				num2 = 116;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_95F:
				num2 = 117;
				text6 = text6.Replace("Foxtable.", "").Trim();
				IL_97A:
				num2 = 118;
				if (Operators.CompareString(text6, "", true) <= 0)
				{
					goto IL_9A5;
				}
				IL_98D:
				num2 = 119;
				MessageBox.Show(text6, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				goto IL_A25;
				IL_9A5:
				num2 = 121;
				if (!O__OO0__O.O.__.())
				{
					goto IL_A0C;
				}
				IL_9AF:
				num2 = 122;
				MessageBox.Show("本机的.NET Framework 2.0版本过低，无法正常编译代码，建议升级到.NET Framework 2.0 SP2。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_9C5:
				num2 = 123;
				string text7 = O00O0_oo_.Ooo_Oo.O0ooO.() + "downloadnetsp2.htm";
				IL_9D9:
				num2 = 124;
				if (!OO_00oOO.FileSys.FileExists(text7))
				{
					goto IL_A25;
				}
				IL_9EA:
				num2 = 125;
				Process process = new Process();
				IL_9F4:
				num2 = 126;
				process.File = text7;
				IL_A00:
				num2 = 127;
				process.Start();
				goto IL_A25;
				IL_A0C:
				num2 = 129;
				MessageBox.Show("未知编译错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				IL_A25:
				num2 = 130;
				result = null;
				goto IL_AF8;
				IL_A32:
				num2 = 131;
				IEnumerator enumerator2 = compilerResults.TempFiles.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object value = enumerator2.Current;
					string text8 = Conversions.ToString(value);
					IL_A56:
					num2 = 132;
					if (Operators.CompareString(Path.GetExtension(text8), ".vb", true) == 0)
					{
						IL_A70:
						num2 = 133;
						OO_00oOO.FileSys.DeleteFile(text8);
					}
					IL_A82:
					num2 = 134;
				}
				IL_A91:
				num2 = 135;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_AAC:
				num2 = 136;
				if (Operators.CompareString(A_1, "", true) <= 0)
				{
					goto IL_AE0;
				}
				IL_AC1:
				num2 = 137;
				byte[] rawAssembly2 = File.ReadAllBytes(A_1);
				IL_ACF:
				num2 = 138;
				Assembly assembly = Assembly.Load(rawAssembly2);
				goto IL_AEF;
				IL_AE0:
				num2 = 140;
				assembly = compilerResults.CompiledAssembly;
				IL_AEF:
				num2 = 141;
				result = assembly;
				IL_AF8:
				goto IL_D82;
				IL_AFD:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_D43:
				goto IL_D77;
				IL_D45:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_D55:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_D45;
			}
			IL_D77:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_D82:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x001CD93C File Offset: 0x001CBB3C
		internal static string <<EMPTY_NAME>>(DataTable A_0, string A_1 = "")
		{
			string text = "";
			foreach (DataRow dataRow in A_0.Select("[Type] = " + Conversions.ToString(19)))
			{
				if (!dataRow.IsNull("Config") && Operators.CompareString(dataRow["Name"].ToString(), A_1, true) != 0)
				{
					string text2 = O00O0_oo_.oO_0_O.0OoOo.(A_0.DataSet);
					string text3 = dataRow["Config"].ToString();
					if (text3.StartsWith("[") && text3.EndsWith("]"))
					{
						text3 = text3.TrimStart(new char[]
						{
							'['
						}).TrimEnd(new char[]
						{
							']'
						});
						text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., text2.Substring(0, 5)).Substring(0, 5);
					}
					else if (text3.StartsWith("{") && text3.EndsWith("}"))
					{
						text3 = text3.TrimStart(new char[]
						{
							'{'
						}).TrimEnd(new char[]
						{
							'}'
						});
						text2 = text2.Substring(0, 5);
					}
					text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, "API", text2);
					text = text + "\r\n" + text3;
				}
			}
			return text;
		}

		// Token: 0x060046E7 RID: 18151 RVA: 0x001CDA94 File Offset: 0x001CBC94
		internal static string <<EMPTY_NAME>>(string A_0, string A_1, bool A_2 = false)
		{
			string text = Ooo_.O._00o.(A_0, A_1);
			string result;
			if (Operators.CompareString(text, "", true) > 0)
			{
				if (A_2)
				{
					result = text;
				}
				else
				{
					result = "ByVal e As " + text;
				}
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x060046E8 RID: 18152 RVA: 0x001CDAD4 File Offset: 0x001CBCD4
		internal static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			int num;
			string result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (Operators.CompareString(A_0, "Form", true) != 0 || (Operators.CompareString(A_1, "SizeChanged", true) != 0 && Operators.CompareString(A_1, "AfterShow", true) != 0))
				{
					goto IL_3C;
				}
				IL_33:
				num2 = 3;
				A_1 = "AfterLoad";
				IL_3C:
				num2 = 4;
				if (Operators.CompareString(A_0, "Control", true) != 0)
				{
					goto IL_738;
				}
				IL_4F:
				num2 = 5;
				string left = A_1;
				IL_54:
				num2 = 7;
				if (Operators.CompareString(left, "RetrieveVirtualRow", true) != 0 && Operators.CompareString(left, "BeforeDragRow", true) != 0 && Operators.CompareString(left, "RowSelectionChanged", true) != 0 && Operators.CompareString(left, "RowChecking", true) != 0 && Operators.CompareString(left, "RowChecked", true) != 0)
				{
					goto IL_AE;
				}
				IL_A1:
				num2 = 8;
				result = "ListViewRowEventArgs";
				goto IL_E7C;
				IL_AE:
				num2 = 10;
				if (Operators.CompareString(left, "BeforeDropRow", true) != 0)
				{
					goto IL_CE;
				}
				IL_C0:
				num2 = 11;
				result = "DropListViewRowEventArgs";
				goto IL_E7C;
				IL_CE:
				num2 = 13;
				if (Operators.CompareString(left, "RowActivate", true) != 0)
				{
					goto IL_EE;
				}
				IL_E0:
				num2 = 14;
				result = "ControlEventArgs";
				goto IL_E7C;
				IL_EE:
				num2 = 16;
				if (Operators.CompareString(left, "BeforeEdit", true) != 0 && Operators.CompareString(left, "AfterEdit", true) != 0)
				{
					goto IL_11D;
				}
				IL_10F:
				num2 = 17;
				result = "ListViewEditEventArgs";
				goto IL_E7C;
				IL_11D:
				num2 = 19;
				if (Operators.CompareString(left, "DrawViewCell", true) != 0)
				{
					goto IL_13D;
				}
				IL_12F:
				num2 = 20;
				result = "ListViewDrawCellEventArgs";
				goto IL_E7C;
				IL_13D:
				num2 = 22;
				if (Operators.CompareString(left, "DataFormat", true) != 0)
				{
					goto IL_15D;
				}
				IL_14F:
				num2 = 23;
				result = "FormattingEventArgs";
				goto IL_E7C;
				IL_15D:
				num2 = 25;
				if (Operators.CompareString(left, "DataParse", true) != 0)
				{
					goto IL_17D;
				}
				IL_16F:
				num2 = 26;
				result = "ParsingEventArgs";
				goto IL_E7C;
				IL_17D:
				num2 = 28;
				if (Operators.CompareString(left, "AfterCollapseNode", true) != 0)
				{
					goto IL_19D;
				}
				IL_18F:
				num2 = 29;
				result = "TreeViewEventArgs";
				goto IL_E7C;
				IL_19D:
				num2 = 31;
				if (Operators.CompareString(left, "GaugeItemClick", true) != 0 && Operators.CompareString(left, "GaugeItemDoubleClick", true) != 0 && Operators.CompareString(left, "GaugeItemStateChanged", true) != 0 && Operators.CompareString(left, "GaugeItemMouseEnter", true) != 0 && Operators.CompareString(left, "GaugeItemMouseLeave", true) != 0)
				{
					goto IL_1F9;
				}
				IL_1EB:
				num2 = 32;
				result = "GaugeItemEventArgs";
				goto IL_E7C;
				IL_1F9:
				num2 = 34;
				if (Operators.CompareString(left, "GaugeItemMouseMove", true) != 0 && Operators.CompareString(left, "GaugeItemMouseDown", true) != 0 && Operators.CompareString(left, "GaugeItemMouseUp", true) != 0)
				{
					goto IL_237;
				}
				IL_229:
				num2 = 35;
				result = "GaugeItemMouseEventArgs";
				goto IL_E7C;
				IL_237:
				num2 = 37;
				if (Operators.CompareString(left, "PointerDragMove", true) != 0 && Operators.CompareString(left, "PointerDragCancel", true) != 0 && Operators.CompareString(left, "PointerDragBegin", true) != 0 && Operators.CompareString(left, "PointerDragEnd", true) != 0)
				{
					goto IL_284;
				}
				IL_276:
				num2 = 38;
				result = "GaugePointerDragEventArgs";
				goto IL_E7C;
				IL_284:
				num2 = 40;
				if (Operators.CompareString(left, "GaugeFormatLabel", true) != 0)
				{
					goto IL_2A4;
				}
				IL_296:
				num2 = 41;
				result = "GaugeFormatLabelEventArgs";
				goto IL_E7C;
				IL_2A4:
				num2 = 43;
				if (Operators.CompareString(left, "GaugePointerValueChanged", true) != 0)
				{
					goto IL_2C4;
				}
				IL_2B6:
				num2 = 44;
				result = "GaugePointerValueChangedEventArgs";
				goto IL_E7C;
				IL_2C4:
				num2 = 46;
				if (Operators.CompareString(left, "GannttStripItemClik", true) != 0)
				{
					goto IL_2E4;
				}
				IL_2D6:
				num2 = 47;
				result = "GannttStripItemClikEventArgs";
				goto IL_E7C;
				IL_2E4:
				num2 = 49;
				if (Operators.CompareString(left, "BeforeEditTask", true) != 0 && Operators.CompareString(left, "AfterEditTask", true) != 0 && Operators.CompareString(left, "BeforeRemoveTask", true) != 0 && Operators.CompareString(left, "BeforeAddTask", true) != 0)
				{
					goto IL_331;
				}
				IL_323:
				num2 = 50;
				result = "GanttTaskEventArgs";
				goto IL_E7C;
				IL_331:
				num2 = 52;
				if (Operators.CompareString(left, "BeforeMoveTasks", true) != 0)
				{
					goto IL_351;
				}
				IL_343:
				num2 = 53;
				result = "GanttTasksEventArgs";
				goto IL_E7C;
				IL_351:
				num2 = 55;
				if (Operators.CompareString(left, "TaskBarTooltip", true) != 0)
				{
					goto IL_371;
				}
				IL_363:
				num2 = 56;
				result = "GanttTaskBarTooltipEventArgs";
				goto IL_E7C;
				IL_371:
				num2 = 58;
				if (Operators.CompareString(left, "TaskBarClick", true) != 0)
				{
					goto IL_391;
				}
				IL_383:
				num2 = 59;
				result = "GanttTaskBarClickEventArgs";
				goto IL_E7C;
				IL_391:
				num2 = 61;
				if (Operators.CompareString(left, "PaintDay", true) != 0)
				{
					goto IL_3B1;
				}
				IL_3A3:
				num2 = 62;
				result = "GanttPaintDayEventArgs";
				goto IL_E7C;
				IL_3B1:
				num2 = 64;
				if (Operators.CompareString(left, "ChartClick", true) != 0 && Operators.CompareString(left, "ChartDoubleClick", true) != 0 && Operators.CompareString(left, "ChartMouseHover", true) != 0)
				{
					goto IL_3EF;
				}
				IL_3E1:
				num2 = 65;
				result = "ChartEventArgs";
				goto IL_E7C;
				IL_3EF:
				num2 = 67;
				if (Operators.CompareString(left, "GetMapTile", true) != 0)
				{
					goto IL_40F;
				}
				IL_401:
				num2 = 68;
				result = "GetMapTileEventArgs";
				goto IL_E7C;
				IL_40F:
				num2 = 70;
				if (Operators.CompareString(left, "GetVirtualItems", true) != 0)
				{
					goto IL_42F;
				}
				IL_421:
				num2 = 71;
				result = "GetVirtualItemsEventArgs";
				goto IL_E7C;
				IL_42F:
				num2 = 73;
				if (Operators.CompareString(left, "OwerDrawMark", true) != 0 && Operators.CompareString(left, "GetDrawingBounds", true) != 0)
				{
					goto IL_45E;
				}
				IL_450:
				num2 = 74;
				result = "OwerDrawMarkEventArgs";
				goto IL_E7C;
				IL_45E:
				num2 = 76;
				if (Operators.CompareString(left, "ChartMouseDown", true) != 0 && Operators.CompareString(left, "ChartMouseUp", true) != 0 && Operators.CompareString(left, "ChartMouseMove", true) != 0)
				{
					goto IL_49C;
				}
				IL_48E:
				num2 = 77;
				result = "ChartMouseEventArgs";
				goto IL_E7C;
				IL_49C:
				num2 = 79;
				if (Operators.CompareString(left, "ChartShowTooltip", true) != 0)
				{
					goto IL_4BC;
				}
				IL_4AE:
				num2 = 80;
				result = "ChartToolTipEventArgs";
				goto IL_E7C;
				IL_4BC:
				num2 = 82;
				if (Operators.CompareString(left, "MouseClick", true) != 0)
				{
					goto IL_4DC;
				}
				IL_4CE:
				num2 = 83;
				result = "ControlMouseEventArgs";
				goto IL_E7C;
				IL_4DC:
				num2 = 85;
				if (Operators.CompareString(left, "CenterChanged", true) != 0 && Operators.CompareString(left, "ZoomChanged", true) != 0)
				{
					goto IL_50B;
				}
				IL_4FD:
				num2 = 86;
				result = "ControlEventArgs";
				goto IL_E7C;
				IL_50B:
				num2 = 88;
				if (Operators.CompareString(left, "InitializationCompleted", true) != 0)
				{
					goto IL_52B;
				}
				IL_51D:
				num2 = 89;
				result = "InitializationCompletedEventArgs";
				goto IL_E7C;
				IL_52B:
				num2 = 91;
				if (Operators.CompareString(left, "NavigationStarting", true) != 0)
				{
					goto IL_54B;
				}
				IL_53D:
				num2 = 92;
				result = "NavigationStartingEventArgs";
				goto IL_E7C;
				IL_54B:
				num2 = 94;
				if (Operators.CompareString(left, "NavigationCompleted", true) != 0)
				{
					goto IL_56B;
				}
				IL_55D:
				num2 = 95;
				result = "NavigationCompletedEventArgs";
				goto IL_E7C;
				IL_56B:
				num2 = 97;
				if (Operators.CompareString(left, "SourceChanged", true) != 0)
				{
					goto IL_58B;
				}
				IL_57D:
				num2 = 98;
				result = "SourceChangedEventArgs";
				goto IL_E7C;
				IL_58B:
				num2 = 100;
				if (Operators.CompareString(left, "ContextMenuRequested", true) != 0)
				{
					goto IL_5AB;
				}
				IL_59D:
				num2 = 101;
				result = "ContextMenuRequestedEventArgs";
				goto IL_E7C;
				IL_5AB:
				num2 = 103;
				if (Operators.CompareString(left, "DOMContentLoaded", true) != 0)
				{
					goto IL_5CB;
				}
				IL_5BD:
				num2 = 104;
				result = "DOMContentLoadedEventArgs";
				goto IL_E7C;
				IL_5CB:
				num2 = 106;
				if (Operators.CompareString(left, "ContentLoading", true) != 0)
				{
					goto IL_5EB;
				}
				IL_5DD:
				num2 = 107;
				result = "ContentLoadingEventArgs";
				goto IL_E7C;
				IL_5EB:
				num2 = 109;
				if (Operators.CompareString(left, "ZoomFactorChanged", true) != 0 && Operators.CompareString(left, "HistoryChanged", true) != 0)
				{
					goto IL_61A;
				}
				IL_60C:
				num2 = 110;
				result = "ControlEventArgs";
				goto IL_E7C;
				IL_61A:
				num2 = 112;
				if (Operators.CompareString(left, "WebMessageReceived", true) != 0)
				{
					goto IL_63A;
				}
				IL_62C:
				num2 = 113;
				result = "WebMessageReceivedEventArgs";
				goto IL_E7C;
				IL_63A:
				num2 = 115;
				if (Operators.CompareString(left, "NewWindowRequested", true) != 0)
				{
					goto IL_65A;
				}
				IL_64C:
				num2 = 116;
				result = "NewWindowRequestedEventArgs";
				goto IL_E7C;
				IL_65A:
				num2 = 118;
				if (Operators.CompareString(left, "WebResourceRequested", true) != 0)
				{
					goto IL_67A;
				}
				IL_66C:
				num2 = 119;
				result = "WebResourceRequestedEventArgs";
				goto IL_E7C;
				IL_67A:
				num2 = 121;
				if (Operators.CompareString(left, "WebResourceResponseReceived", true) != 0)
				{
					goto IL_69A;
				}
				IL_68C:
				num2 = 122;
				result = "WebResourceResponseReceivedEventArgs";
				goto IL_E7C;
				IL_69A:
				num2 = 124;
				if (Operators.CompareString(left, "StatusBarTextChanged", true) != 0)
				{
					goto IL_6BA;
				}
				IL_6AC:
				num2 = 125;
				result = "ControlEventArgs";
				goto IL_E7C;
				IL_6BA:
				num2 = 127;
				if (Operators.CompareString(left, "ScriptDialogOpening", true) != 0)
				{
					goto IL_6DD;
				}
				IL_6CC:
				num2 = 128;
				result = "ScriptDialogOpeningEventArgs";
				goto IL_E7C;
				IL_6DD:
				num2 = 130;
				if (Operators.CompareString(left, "DownloadStarting", true) != 0)
				{
					goto IL_703;
				}
				IL_6F2:
				num2 = 131;
				result = "DownloadStartingEventArgs";
				goto IL_E7C;
				IL_703:
				num2 = 133;
				if (Operators.CompareString(left, "DownloadStateChanged", true) != 0 && Operators.CompareString(left, "DownloadProgressChanged", true) != 0)
				{
					goto IL_738;
				}
				IL_727:
				num2 = 134;
				result = "DownloadStateChangedEventArgs";
				goto IL_E7C;
				IL_738:
				num2 = 135;
				if (Operators.CompareString(A_0, "Project", true) != 0)
				{
					goto IL_BBB;
				}
				IL_74F:
				num2 = 136;
				string left2 = A_1;
				IL_758:
				num2 = 138;
				if (Operators.CompareString(left2, "Server_UserLogging", true) != 0)
				{
					goto IL_77E;
				}
				IL_76D:
				num2 = 139;
				result = "Server_UserLoggingEventArgs";
				goto IL_E7C;
				IL_77E:
				num2 = 141;
				if (Operators.CompareString(left2, "Server_UserLogged", true) != 0)
				{
					goto IL_7A4;
				}
				IL_793:
				num2 = 142;
				result = "Server_UserEventArgs";
				goto IL_E7C;
				IL_7A4:
				num2 = 144;
				if (Operators.CompareString(left2, "Server_UserLogout", true) != 0)
				{
					goto IL_7CA;
				}
				IL_7B9:
				num2 = 145;
				result = "Server_UserLogoutEventArgs";
				goto IL_E7C;
				IL_7CA:
				num2 = 147;
				if (Operators.CompareString(left2, "Server_ReceivedMessage", true) != 0)
				{
					goto IL_7F0;
				}
				IL_7DF:
				num2 = 148;
				result = "Server_MessageEventargs";
				goto IL_E7C;
				IL_7F0:
				num2 = 150;
				if (Operators.CompareString(left2, "Server_UserChangePassword", true) != 0)
				{
					goto IL_816;
				}
				IL_805:
				num2 = 151;
				result = "Server_ChangeUserPasswordEventArgs";
				goto IL_E7C;
				IL_816:
				num2 = 153;
				if (Operators.CompareString(left2, "Server_WeMessageReceived", true) != 0)
				{
					goto IL_83C;
				}
				IL_82B:
				num2 = 154;
				result = "WeChatMessageReceived";
				goto IL_E7C;
				IL_83C:
				num2 = 156;
				if (Operators.CompareString(left2, "Client_BuddyLogin", true) != 0)
				{
					goto IL_862;
				}
				IL_851:
				num2 = 157;
				result = "Client_BuddyLoginEventArgs";
				goto IL_E7C;
				IL_862:
				num2 = 159;
				if (Operators.CompareString(left2, "Client_BuddyLogout", true) != 0)
				{
					goto IL_888;
				}
				IL_877:
				num2 = 160;
				result = "Client_BuddyLogoutEventArgs";
				goto IL_E7C;
				IL_888:
				num2 = 162;
				if (Operators.CompareString(left2, "Client_ReceivedMessage", true) != 0)
				{
					goto IL_8AE;
				}
				IL_89D:
				num2 = 163;
				result = "Client_MessageEventargs";
				goto IL_E7C;
				IL_8AE:
				num2 = 165;
				if (Operators.CompareString(left2, "Disconnected", true) != 0)
				{
					goto IL_8D4;
				}
				IL_8C3:
				num2 = 166;
				result = "Client_LogoutEventArgs";
				goto IL_E7C;
				IL_8D4:
				num2 = 168;
				if (Operators.CompareString(left2, "Client_UserChangePassword", true) != 0)
				{
					goto IL_8FA;
				}
				IL_8E9:
				num2 = 169;
				result = "Client_ChangeUserPasswordEventArgs";
				goto IL_E7C;
				IL_8FA:
				num2 = 171;
				if (Operators.CompareString(left2, "Connected", true) != 0)
				{
					goto IL_920;
				}
				IL_90F:
				num2 = 172;
				result = "Client_UserEventArgs";
				goto IL_E7C;
				IL_920:
				num2 = 174;
				if (Operators.CompareString(left2, "Client_AfterSendFile", true) != 0 && Operators.CompareString(left2, "Server_AfterSendFile", true) != 0)
				{
					goto IL_955;
				}
				IL_944:
				num2 = 175;
				result = "AfterSendFileEventArgs";
				goto IL_E7C;
				IL_955:
				num2 = 177;
				if (Operators.CompareString(left2, "Client_AfterReveiveFile", true) != 0 && Operators.CompareString(left2, "Server_AfterReveiveFile", true) != 0)
				{
					goto IL_98A;
				}
				IL_979:
				num2 = 178;
				result = "AfterReceiveFileEventArgs";
				goto IL_E7C;
				IL_98A:
				num2 = 180;
				if (Operators.CompareString(left2, "Client_WeMessageReceived", true) != 0)
				{
					goto IL_9B0;
				}
				IL_99F:
				num2 = 181;
				result = "weMessageReceived";
				goto IL_E7C;
				IL_9B0:
				num2 = 183;
				if (Operators.CompareString(left2, "Client_NewWeChatUser", true) != 0)
				{
					goto IL_9D6;
				}
				IL_9C5:
				num2 = 184;
				result = "NewWeChatUser";
				goto IL_E7C;
				IL_9D6:
				num2 = 186;
				if (Operators.CompareString(left2, "BeforeShowMenu", true) != 0)
				{
					goto IL_9FC;
				}
				IL_9EB:
				num2 = 187;
				result = "OpenQQMenuEventArgs";
				goto IL_E7C;
				IL_9FC:
				num2 = 189;
				if (Operators.CompareString(left2, "CustomMenuClick", true) != 0)
				{
					goto IL_A22;
				}
				IL_A11:
				num2 = 190;
				result = "CustomMenuClickEventArgs";
				goto IL_E7C;
				IL_A22:
				num2 = 192;
				if (Operators.CompareString(left2, "UDPClient_ReceivedMessage", true) != 0)
				{
					goto IL_A48;
				}
				IL_A37:
				num2 = 193;
				result = "UDPClient_MessageReceived";
				goto IL_E7C;
				IL_A48:
				num2 = 195;
				if (Operators.CompareString(left2, "HttpRequest", true) != 0 && Operators.CompareString(left2, "BeforeHttpRequest", true) != 0)
				{
					goto IL_A7D;
				}
				IL_A6C:
				num2 = 196;
				result = "RequestEventArgs";
				goto IL_E7C;
				IL_A7D:
				num2 = 198;
				if (Operators.CompareString(left2, "BeforeRename", true) != 0 && Operators.CompareString(left2, "AfterRename", true) != 0)
				{
					goto IL_AB2;
				}
				IL_AA1:
				num2 = 199;
				result = "FTPRenameEventArgs";
				goto IL_E7C;
				IL_AB2:
				num2 = 201;
				if (Operators.CompareString(left2, "BeforeDelete", true) != 0 && Operators.CompareString(left2, "AfterDelete", true) != 0)
				{
					goto IL_AE7;
				}
				IL_AD6:
				num2 = 202;
				result = "FTPDeleteEventargs";
				goto IL_E7C;
				IL_AE7:
				num2 = 204;
				if (Operators.CompareString(left2, "BeforeEnterFolder", true) != 0 && Operators.CompareString(left2, "BeforeCreateFolder", true) != 0 && Operators.CompareString(left2, "AfterCreateFolder", true) != 0)
				{
					goto IL_B2B;
				}
				IL_B1A:
				num2 = 205;
				result = "FTPFolderEventArgs";
				goto IL_E7C;
				IL_B2B:
				num2 = 207;
				if (Operators.CompareString(left2, "BeforeDownload", true) != 0 && Operators.CompareString(left2, "AfterDownload", true) != 0)
				{
					goto IL_B60;
				}
				IL_B4F:
				num2 = 208;
				result = "FTPDownloadEventArgs";
				goto IL_E7C;
				IL_B60:
				num2 = 210;
				if (Operators.CompareString(left2, "BeforeUpload", true) != 0 && Operators.CompareString(left2, "AfterUpload", true) != 0)
				{
					goto IL_B95;
				}
				IL_B84:
				num2 = 211;
				result = "FTPUploadEventArgs";
				goto IL_E7C;
				IL_B95:
				num2 = 213;
				if (Operators.CompareString(left2, "BeforeListDetails", true) != 0)
				{
					goto IL_BBB;
				}
				IL_BAA:
				num2 = 214;
				result = "FTPBeforeListDetailsEventArgs";
				goto IL_E7C;
				IL_BBB:
				num2 = 215;
				if (Operators.CompareString(A_0, "Table", true) != 0 && Operators.CompareString(A_0, "Project", true) != 0)
				{
					goto IL_C9E;
				}
				IL_BE0:
				num2 = 216;
				if (Operators.CompareString(A_1, "TableAllowEditChanged", true) != 0 && Operators.CompareString(A_1, "BeforeUnhideColumn", true) != 0)
				{
					goto IL_C13;
				}
				IL_C02:
				num2 = 217;
				result = "TableEventArgs";
				goto IL_E7C;
				IL_C13:
				num2 = 218;
				if (Operators.CompareString(A_1, "Click", true) != 0 && Operators.CompareString(A_1, "DoubleClick", true) != 0 && Operators.CompareString(A_1, "DoubleClickRowHeader", true) != 0)
				{
					goto IL_C54;
				}
				IL_C43:
				num2 = 219;
				result = "CellClickEventArgs";
				goto IL_E7C;
				IL_C54:
				num2 = 220;
				if (Operators.CompareString(A_1, "MouseHoverCell", true) != 0)
				{
					goto IL_C79;
				}
				IL_C68:
				num2 = 221;
				result = "MouseHoverCellEventArgs";
				goto IL_E7C;
				IL_C79:
				num2 = 222;
				if (Operators.CompareString(A_1, "AfterSaveDataRow", true) != 0)
				{
					goto IL_C9E;
				}
				IL_C8D:
				num2 = 223;
				result = "UpdateRowEventArgs";
				goto IL_E7C;
				IL_C9E:
				num2 = 224;
				if (Operators.CompareString(A_0, "RibbonGallery", true) != 0)
				{
					goto IL_CC3;
				}
				IL_CB2:
				num2 = 225;
				result = "RibbonGalleryEventArgs";
				goto IL_E7C;
				IL_CC3:
				num2 = 227;
				if (Operators.CompareString(A_0, "RibbonTrackBar", true) != 0)
				{
					goto IL_CE8;
				}
				IL_CD7:
				num2 = 228;
				result = "RibbonTrackBarEventArgs";
				goto IL_E7C;
				IL_CE8:
				num2 = 230;
				if (Operators.CompareString(A_0, "RibbonTimePicker", true) != 0)
				{
					goto IL_D0D;
				}
				IL_CFC:
				num2 = 231;
				result = "RibbonTimePickerEventArgs";
				goto IL_E7C;
				IL_D0D:
				num2 = 232;
				if (Operators.CompareString(A_0, "Form", true) != 0)
				{
					goto IL_E2B;
				}
				IL_D24:
				num2 = 233;
				string left3 = A_1;
				IL_D2D:
				num2 = 235;
				if (Operators.CompareString(left3, "ItemClick", true) != 0 && Operators.CompareString(left3, "ItemSelectedIndexChanged", true) != 0 && Operators.CompareString(left3, "ItemEnter", true) != 0 && Operators.CompareString(left3, "ItemLeave", true) != 0 && Operators.CompareString(left3, "ItemMouseEnter", true) != 0 && Operators.CompareString(left3, "ItemMouseLeave", true) != 0 && Operators.CompareString(left3, "ItemMouseHover", true) != 0)
				{
					goto IL_DAD;
				}
				IL_D9C:
				num2 = 236;
				result = "StripItemEventArgs";
				goto IL_E7C;
				IL_DAD:
				num2 = 238;
				if (Operators.CompareString(left3, "DataFormat", true) != 0)
				{
					goto IL_DD3;
				}
				IL_DC2:
				num2 = 239;
				result = "FormattingEventArgs";
				goto IL_E7C;
				IL_DD3:
				num2 = 241;
				if (Operators.CompareString(left3, "DataParse", true) != 0)
				{
					goto IL_DF9;
				}
				IL_DE8:
				num2 = 242;
				result = "ParsingEventArgs";
				goto IL_E7C;
				IL_DF9:
				num2 = 244;
				if (Operators.CompareString(left3, "ResizingControl", true) != 0 && Operators.CompareString(left3, "ResizingFont", true) != 0)
				{
					goto IL_E2B;
				}
				IL_E1D:
				num2 = 245;
				result = "ControlEventArgs";
				goto IL_E7C;
				IL_E2B:
				num2 = 246;
				if (Ooo_.o.00. != null)
				{
					goto IL_E59;
				}
				IL_E38:
				num2 = 247;
				Ooo_.o.00. = new Table.o_o0_();
				IL_E48:
				num2 = 248;
				Ooo_.o.00..OO_OoOO.O0o_.();
				IL_E59:
				num2 = 249;
				result = Ooo_.o.00..OO0.O_.(A_0, A_1).Trim(new char[1]).Trim();
				IL_E7C:
				goto IL_12B6;
				IL_E81:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1277:
				goto IL_12AB;
				IL_1279:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1289:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1279;
			}
			IL_12AB:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_12B6:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x001CEDBC File Offset: 0x001CCFBC
		private static string <<EMPTY_NAME>>()
		{
			return "1ZU9/5j/Mx7bGNZYTZuqfg==";
		}

		// Token: 0x04001D04 RID: 7428
		internal static Table.o_o0_ <<EMPTY_NAME>>;

		// Token: 0x04001D05 RID: 7429
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D06 RID: 7430
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D07 RID: 7431
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D08 RID: 7432
		private static readonly string <<EMPTY_NAME>>;

		// Token: 0x04001D09 RID: 7433
		private static readonly string <<EMPTY_NAME>>;

		// Token: 0x04001D0A RID: 7434
		private static object <<EMPTY_NAME>>;

		// Token: 0x04001D0B RID: 7435
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D0C RID: 7436
		private static readonly int <<EMPTY_NAME>>;

		// Token: 0x04001D0D RID: 7437
		private static readonly int <<EMPTY_NAME>>;

		// Token: 0x04001D0E RID: 7438
		private static readonly int <<EMPTY_NAME>>;
	}
}
