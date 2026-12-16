using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using C1.Win.C1Chart;
using C1.Win.C1Command;
using C1.Win.C1Input;
using C1.Win.FlexViewer;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D5 RID: 981
	[StandardModule]
	internal sealed class oooO0
	{
		// Token: 0x06004019 RID: 16409 RVA: 0x001D27DC File Offset: 0x001D09DC
		internal static Foxtable.WinForm.Control <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			Foxtable.WinForm.Control result;
			if (A_0 is O_0Oo_00o)
			{
				result = new CheckedComboBox((O_0Oo_00o)A_0);
			}
			else if (A_0 is oo00o0o_00O)
			{
				result = new Foxtable.WinForm.ComboBox((oo00o0o_00O)A_0);
			}
			else if (A_0 is OoOO_O__oo)
			{
				result = new DropDownBox((OoOO_O__oo)A_0);
			}
			else if (A_0 is ooOo_)
			{
				result = new NumericComboBox((ooOo_)A_0);
			}
			else if (A_0 is o0O0o0Oo)
			{
				result = new Foxtable.WinForm.DateTimePicker((o0O0o0Oo)A_0);
			}
			else if (A_0 is Ooo_0ooo_)
			{
				result = new Foxtable.WinForm.TextBox((Ooo_0ooo_)A_0);
			}
			else if (A_0 is o0_0)
			{
				result = new TimeSpanBox((o0_0)A_0);
			}
			else if (A_0 is CustomCheckedListBox)
			{
				result = new Foxtable.WinForm.CheckedListBox((CustomCheckedListBox)A_0);
			}
			else if (A_0 is CustomListBox)
			{
				result = new Foxtable.WinForm.ListBox((CustomListBox)A_0);
			}
			else if (A_0 is CustomCheckBox)
			{
				result = new Foxtable.WinForm.CheckBox((CustomCheckBox)A_0);
			}
			else if (A_0 is O0o0oOooOo_)
			{
				result = new Foxtable.WinForm.RadioButton((O0o0oOooOo_)A_0);
			}
			else if (A_0 is CustomColorLabel)
			{
				result = new ColorLabel((CustomColorLabel)A_0);
			}
			else if (A_0 is C1Label)
			{
				result = new Foxtable.WinForm.Label((oOoOO_0o_O0)A_0);
			}
			else if (A_0 is LineControl)
			{
				result = new Line((LineControl)A_0);
			}
			else if (A_0 is C1Button)
			{
				result = new Foxtable.WinForm.Button((C1Button)A_0);
			}
			else if (A_0 is System.Windows.Forms.GroupBox)
			{
				result = new Foxtable.WinForm.GroupBox((System.Windows.Forms.GroupBox)A_0);
			}
			else if (A_0 is CustomPictureBox)
			{
				result = new Foxtable.WinForm.PictureBox((CustomPictureBox)A_0);
			}
			else if (A_0 is System.Windows.Forms.Panel)
			{
				result = new Foxtable.WinForm.Panel((System.Windows.Forms.Panel)A_0);
			}
			else if (A_0 is System.Windows.Forms.SplitContainer)
			{
				result = new Foxtable.WinForm.SplitContainer((System.Windows.Forms.SplitContainer)A_0);
			}
			else if (A_0 is C1DockingTab)
			{
				result = new Foxtable.WinForm.TabControl((C1DockingTab)A_0);
			}
			else if (A_0 is o_0O0O_o_)
			{
				result = new FilterTree((o_0O0O_o_)A_0);
			}
			else if (A_0 is O_oooO_ooOO)
			{
				result = new LoadTree((O_oooO_ooOO)A_0);
			}
			else if (A_0 is o__OO__O0_ooO)
			{
				result = new InlineTree((o__OO__O0_ooO)A_0);
			}
			else if (A_0 is O00_0o0)
			{
				result = new LayersTree((O00_0o0)A_0);
			}
			else if (A_0 is System.Windows.Forms.TreeView)
			{
				result = new Foxtable.WinForm.TreeView((System.Windows.Forms.TreeView)A_0);
			}
			else if (A_0 is OO_O)
			{
				result = new Foxtable.WinForm.ProgressBar((OO_O)A_0);
			}
			else if (A_0 is O0_00_OO)
			{
				result = new Foxtable.WinForm.TrackBar((O0_00_OO)A_0);
			}
			else if (A_0 is FileManager)
			{
				result = new FileManager((FileManager)A_0);
			}
			else if (A_0 is PictureViewer)
			{
				result = new PictureViewer((PictureViewer)A_0);
			}
			else if (A_0 is oO0__0Oo0)
			{
				result = new Table((oO0__0Oo0)A_0);
			}
			else if (A_0 is Oooo0o___)
			{
				result = new TopicBar((Oooo0o___)A_0);
			}
			else if (A_0 is oo_0oo00_)
			{
				result = new NavBar((oo_0oo00_)A_0);
			}
			else if (A_0 is C1Chart)
			{
				result = new Chart((C1Chart)A_0);
			}
			else if (A_0 is O0o__o_0O_)
			{
				result = new Foxtable.WinForm.ListView((O0o__o_0O_)A_0);
			}
			else if (A_0 is O00_o0)
			{
				result = new Foxtable.WinForm.WebBrowser((O00_o0)A_0);
			}
			else if (A_0 is WebViewer)
			{
				result = new WebViewer((WebViewer)A_0);
			}
			else if (A_0 is Oo0oO)
			{
				result = new Painter((Oo0oO)A_0);
			}
			else if (A_0 is C1FlexViewer)
			{
				result = new PDFViewer((C1FlexViewer)A_0);
			}
			else if (A_0 is O_00_0)
			{
				result = new BarCode((O_00_0)A_0);
			}
			else if (A_0 is MonthCalendar)
			{
				result = new Calendar((MonthCalendar)A_0);
			}
			else if (A_0 is O0_OooO_o__)
			{
				result = new RecordGrid((O0_OooO_o__)A_0);
			}
			else if (A_0 is o_O00O____o0_)
			{
				result = new ColorPicker((o_O00O____o0_)A_0);
			}
			else if (A_0 is o00)
			{
				result = new FontPicker((o00)A_0);
			}
			else if (A_0 is oO0O)
			{
				result = new Gauges((oO0O)A_0);
			}
			else if (A_0 is GanttView)
			{
				result = new GanttView((GanttView)A_0);
			}
			else if (A_0 is GeoMap)
			{
				result = new Map((GeoMap)A_0);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600401A RID: 16410 RVA: 0x001D2C58 File Offset: 0x001D0E58
		internal static bool <<EMPTY_NAME>>(ControlTypeEnum A_0, string A_1, DataCol A_2 = null)
		{
			bool result;
			if (Operators.CompareString(A_1, "", true) == 0 || A_1.IndexOf('.') <= 0)
			{
				result = false;
			}
			else
			{
				if (A_1.StartsWith("全局变量"))
				{
					string text = A_1.Substring(A_1.LastIndexOf('.') + 1);
					if (Operators.CompareString(text, "", true) == 0)
					{
						return false;
					}
					if (!OO_00oOO.Vars.VariableTable.Columns.Contains(text))
					{
						return false;
					}
					Type dataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
					if (A_0 <= ControlTypeEnum.TrackBar)
					{
						switch (A_0)
						{
						case ControlTypeEnum.CheckBox:
						case ControlTypeEnum.RadioButton:
							if (dataType != typeof(bool))
							{
								return false;
							}
							goto IL_381;
						case ControlTypeEnum.ComboBox:
						case ControlTypeEnum.TopicBar:
						case ControlTypeEnum.ListBox:
							goto IL_381;
						case ControlTypeEnum.NumericComboBox:
							break;
						case ControlTypeEnum.DateTimePicker:
							if (dataType != typeof(DateTime))
							{
								return false;
							}
							goto IL_381;
						case ControlTypeEnum.CheckedListBox:
							goto IL_158;
						default:
							switch (A_0)
							{
							case ControlTypeEnum.ProgressBar:
							case ControlTypeEnum.ColorLabel:
								break;
							case ControlTypeEnum.Chart:
								goto IL_381;
							case ControlTypeEnum.PictureViewer:
							case ControlTypeEnum.FileManager:
							case ControlTypeEnum.CheckedComboBox:
								goto IL_158;
							default:
								if (A_0 != ControlTypeEnum.TrackBar)
								{
									goto IL_381;
								}
								break;
							}
							break;
						}
					}
					else if (A_0 != ControlTypeEnum.TimeSpanBox)
					{
						if (A_0 == ControlTypeEnum.FontPicker)
						{
							goto IL_158;
						}
						if (A_0 != ControlTypeEnum.ColorPicker)
						{
							goto IL_381;
						}
					}
					if (dataType == typeof(string) || dataType == typeof(DateTime) || dataType == typeof(bool))
					{
						return false;
					}
					goto IL_381;
					IL_158:
					if (dataType != typeof(string))
					{
						return false;
					}
				}
				else
				{
					string text2 = A_1.Substring(0, A_1.LastIndexOf('.'));
					string text3 = A_1.Substring(A_1.LastIndexOf('.') + 1);
					DataColumn dataColumn;
					if (A_2 != null)
					{
						dataColumn = A_2.BaseColumn;
					}
					else
					{
						if (Operators.CompareString(text3, "", true) == 0)
						{
							return false;
						}
						if (!OO_00oOO.Tables.get_Contains(text2))
						{
							return false;
						}
						if (!OO_00oOO.Tables[text2].DataTable.BaseTable.Columns.Contains(text3))
						{
							return false;
						}
						dataColumn = OO_00oOO.Tables[text2].DataTable.BaseTable.Columns[text3];
					}
					if (dataColumn != null)
					{
						string name = Enum.GetName(typeof(ControlTypeEnum), A_0);
						if (A_0 <= ControlTypeEnum.TrackBar)
						{
							switch (A_0)
							{
							case ControlTypeEnum.CheckBox:
							case ControlTypeEnum.RadioButton:
								if (dataColumn.DataType != typeof(bool))
								{
									MessageBox.Show(name + "控件只能绑定到逻辑列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									return false;
								}
								goto IL_381;
							case ControlTypeEnum.ComboBox:
							case ControlTypeEnum.TopicBar:
							case ControlTypeEnum.ListBox:
								goto IL_381;
							case ControlTypeEnum.NumericComboBox:
								break;
							case ControlTypeEnum.DateTimePicker:
								if (dataColumn.DataType != typeof(DateTime))
								{
									MessageBox.Show(name + "控件只能绑定到日期列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									return false;
								}
								goto IL_381;
							case ControlTypeEnum.CheckedListBox:
								goto IL_350;
							default:
								switch (A_0)
								{
								case ControlTypeEnum.ProgressBar:
								case ControlTypeEnum.ColorLabel:
									break;
								case ControlTypeEnum.Chart:
									goto IL_381;
								case ControlTypeEnum.PictureViewer:
								case ControlTypeEnum.FileManager:
								case ControlTypeEnum.CheckedComboBox:
									goto IL_350;
								default:
									if (A_0 != ControlTypeEnum.TrackBar)
									{
										goto IL_381;
									}
									break;
								}
								break;
							}
						}
						else if (A_0 != ControlTypeEnum.TimeSpanBox)
						{
							if (A_0 == ControlTypeEnum.FontPicker)
							{
								goto IL_350;
							}
							if (A_0 != ControlTypeEnum.ColorPicker)
							{
								goto IL_381;
							}
						}
						if (!O__OO0__O.O_0.Oooo.(dataColumn.DataType))
						{
							MessageBox.Show(name + "控件只能绑定到数值列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return false;
						}
						goto IL_381;
						IL_350:
						if (dataColumn.DataType != typeof(string))
						{
							MessageBox.Show(name + "控件只能绑定到字符列或备注列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return false;
						}
					}
				}
				IL_381:
				result = true;
			}
			return result;
		}

		// Token: 0x0600401B RID: 16411 RVA: 0x001D2FE9 File Offset: 0x001D11E9
		internal static oooO0.BindindField <<EMPTY_NAME>>(DataRow A_0)
		{
			oooO0.BindindField bindindField = new oooO0.BindindField();
			O__OO0__O.oO_OO0.OOoOO.(bindindField, Conversions.ToString(A_0["Property"]), '\v');
			return bindindField;
		}

		// Token: 0x0600401C RID: 16412 RVA: 0x001D3008 File Offset: 0x001D1208
		internal static TempBindingTable <<EMPTY_NAME>>(DataRow A_0)
		{
			TempBindingTable tempBindingTable = new TempBindingTable();
			O__OO0__O.oO_OO0.OOoOO.(tempBindingTable, Conversions.ToString(A_0["Property"]), '\v');
			return tempBindingTable;
		}

		// Token: 0x0600401D RID: 16413 RVA: 0x001D3028 File Offset: 0x001D1228
		internal static void <<EMPTY_NAME>>(C1TextBox A_0, BooleanEnum A_1)
		{
			switch (A_1)
			{
			case BooleanEnum.Default:
				if (A_0.DataBindings.Count == 0)
				{
					A_0.ReadOnly = false;
					return;
				}
				if (A_0.DataBindings.Count > 0)
				{
					BindingMemberInfo bindingMemberInfo = A_0.DataBindings[0].BindingMemberInfo;
					if (A_0.DataBindings[0].DataSource is OOOoO__0_o0)
					{
						string text = ((OOOoO__0_o0)A_0.DataBindings[0].DataSource).oo0O.oo_O0__O.();
						if (OO_00oOO.Tables.get_Contains(text))
						{
							OO_00oOO.Tables[text];
							if (OO_00oOO.Tables[text].Cols.Contains(bindingMemberInfo.BindingField))
							{
								if (!OO_00oOO.Tables[text].AllowEdit)
								{
									A_0.ReadOnly = true;
								}
								else if (!OO_00oOO.Tables[text].Cols[bindingMemberInfo.BindingField].AllowEdit)
								{
									A_0.ReadOnly = true;
								}
								else if (OO_00oOO.Tables[text].Current != null && OO_00oOO.Tables[text].Current.Locked)
								{
									A_0.ReadOnly = true;
								}
								else
								{
									A_0.ReadOnly = false;
								}
							}
							else
							{
								DataTable dataTable = OO_00oOO.Tables[text].DataTable;
								if (!dataTable.AllowEdit)
								{
									A_0.ReadOnly = true;
								}
								else if (!dataTable.DataCols.Contains(bindingMemberInfo.BindingField) || !dataTable.DataCols[bindingMemberInfo.BindingField].AllowEdit)
								{
									A_0.ReadOnly = true;
								}
								else if (OO_00oOO.Tables[text].Current != null && OO_00oOO.Tables[text].Current.Locked)
								{
									A_0.ReadOnly = true;
								}
								else
								{
									A_0.ReadOnly = false;
								}
							}
							bindingMemberInfo = default(BindingMemberInfo);
							return;
						}
					}
				}
				break;
			case BooleanEnum.True:
				A_0.ReadOnly = true;
				return;
			case BooleanEnum.False:
				A_0.ReadOnly = false;
				break;
			default:
				return;
			}
		}

		// Token: 0x0600401E RID: 16414 RVA: 0x001D3230 File Offset: 0x001D1430
		internal static void <<EMPTY_NAME>>(TreeNodeCollection A_0, List<Foxtable.WinForm.TreeNode> A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					oOOoO_ oOOoO_ = (oOOoO_)obj;
					A_1.Add(new Foxtable.WinForm.TreeNode(oOOoO_));
					if (oOOoO_.Nodes.Count > 0)
					{
						oooO0.o_0o_.oOOoo0o.(oOOoO_.Nodes, A_1);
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
		}

		// Token: 0x020003D6 RID: 982
		internal class BindindField
		{
			// Token: 0x17000D92 RID: 3474
			// (get) Token: 0x06004020 RID: 16416 RVA: 0x001D32B0 File Offset: 0x001D14B0
			// (set) Token: 0x06004021 RID: 16417 RVA: 0x001D32B8 File Offset: 0x001D14B8
			public string BindingField
			{
				get
				{
					return this.O_0.Oo_00.;
				}
				set
				{
					this.O_0.Oo_00. = value;
				}
			}

			// Token: 0x040019FD RID: 6653
			private string <<EMPTY_NAME>>;
		}
	}
}
