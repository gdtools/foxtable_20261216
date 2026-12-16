using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200050B RID: 1291
	[ComVisible(true)]
	public class ComboBox : Control, O_OooOo0_
	{
		// Token: 0x06005472 RID: 21618 RVA: 0x0021FBB7 File Offset: 0x0021DDB7
		internal ComboBox(oo00o0o_00O A_0) : base(A_0, ControlTypeEnum.ComboBox)
		{
			this.O0_.__0o. = A_0;
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06005473 RID: 21619 RVA: 0x0021FBC8 File Offset: 0x0021DDC8
		// (set) Token: 0x06005474 RID: 21620 RVA: 0x0021FBD5 File Offset: 0x0021DDD5
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O0_.__0o..Text;
			}
			set
			{
				this.O0_.__0o..Value = value;
			}
		}

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06005475 RID: 21621 RVA: 0x0021FBE4 File Offset: 0x0021DDE4
		// (set) Token: 0x06005476 RID: 21622 RVA: 0x0021FC1F File Offset: 0x0021DE1F
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.O0_.__0o..Value);
				object result;
				if (objectValue != null && Operators.CompareString(objectValue.ToString(), "", true) == 0)
				{
					result = null;
				}
				else
				{
					result = objectValue;
				}
				return result;
			}
			set
			{
				this.O0_.__0o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06005477 RID: 21623 RVA: 0x0021FC32 File Offset: 0x0021DE32
		// (set) Token: 0x06005478 RID: 21624 RVA: 0x0021FC3F File Offset: 0x0021DE3F
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0_.__0o..o.O0.();
			}
			set
			{
				this.O0_.__0o..o.__O0.(value);
			}
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06005479 RID: 21625 RVA: 0x0021FC4D File Offset: 0x0021DE4D
		// (set) Token: 0x0600547A RID: 21626 RVA: 0x0021FC58 File Offset: 0x0021DE58
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O0_.__0o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ComboBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0_.__0o..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O0_.__0o..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O0_.__0o..DataBindings.Add(binding);
								if (this.O0_.__0o..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.O0_.__0o..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x0600547B RID: 21627 RVA: 0x0021FDC0 File Offset: 0x0021DFC0
		// (set) Token: 0x0600547C RID: 21628 RVA: 0x0021FDCD File Offset: 0x0021DFCD
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O0_.__0o..TextAlign;
			}
			set
			{
				this.O0_.__0o..TextAlign = value;
			}
		}

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600547D RID: 21629 RVA: 0x0021FDDB File Offset: 0x0021DFDB
		// (set) Token: 0x0600547E RID: 21630 RVA: 0x0021FDE8 File Offset: 0x0021DFE8
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O0_.__0o..CharacterCasing;
			}
			set
			{
				this.O0_.__0o..CharacterCasing = value;
			}
		}

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600547F RID: 21631 RVA: 0x0021FDF8 File Offset: 0x0021DFF8
		// (set) Token: 0x06005480 RID: 21632 RVA: 0x0021FE06 File Offset: 0x0021E006
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x06005481 RID: 21633 RVA: 0x0021FE08 File Offset: 0x0021E008
		// (set) Token: 0x06005482 RID: 21634 RVA: 0x0021FE15 File Offset: 0x0021E015
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0_.__0o..BorderStyle;
			}
			set
			{
				this.O0_.__0o..BorderStyle = value;
			}
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06005483 RID: 21635 RVA: 0x0021FE23 File Offset: 0x0021E023
		// (set) Token: 0x06005484 RID: 21636 RVA: 0x0021FE30 File Offset: 0x0021E030
		public Color BorderColor
		{
			get
			{
				return this.O0_.__0o..BorderColor;
			}
			set
			{
				this.O0_.__0o..BorderColor = value;
			}
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06005485 RID: 21637 RVA: 0x0021FE3E File Offset: 0x0021E03E
		// (set) Token: 0x06005486 RID: 21638 RVA: 0x0021FE4B File Offset: 0x0021E04B
		public int MaxLength
		{
			get
			{
				return this.O0_.__0o..MaxLength;
			}
			set
			{
				this.O0_.__0o..MaxLength = value;
			}
		}

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06005487 RID: 21639 RVA: 0x0021FE59 File Offset: 0x0021E059
		// (set) Token: 0x06005488 RID: 21640 RVA: 0x0021FE66 File Offset: 0x0021E066
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O0_.__0o..PasswordChar;
			}
			set
			{
				this.O0_.__0o..PasswordChar = value;
			}
		}

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06005489 RID: 21641 RVA: 0x0021FE74 File Offset: 0x0021E074
		// (set) Token: 0x0600548A RID: 21642 RVA: 0x0021FE81 File Offset: 0x0021E081
		public override Color BackColor
		{
			get
			{
				return this.O0_.__0o..BackColor;
			}
			set
			{
				this.O0_.__0o..BackColor = value;
			}
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x0600548B RID: 21643 RVA: 0x0021FE8F File Offset: 0x0021E08F
		// (set) Token: 0x0600548C RID: 21644 RVA: 0x0021FE9C File Offset: 0x0021E09C
		public override Color ForeColor
		{
			get
			{
				return this.O0_.__0o..ForeColor;
			}
			set
			{
				this.O0_.__0o..ForeColor = value;
			}
		}

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x0600548D RID: 21645 RVA: 0x0021FEAA File Offset: 0x0021E0AA
		// (set) Token: 0x0600548E RID: 21646 RVA: 0x0021FEB7 File Offset: 0x0021E0B7
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O0_.__0o..EditMask;
			}
			set
			{
				this.O0_.__0o..EditMask = value;
			}
		}

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x0600548F RID: 21647 RVA: 0x0021FEC5 File Offset: 0x0021E0C5
		// (set) Token: 0x06005490 RID: 21648 RVA: 0x0021FED8 File Offset: 0x0021E0D8
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O0_.__0o..DisplayFormat.CustomFormat;
			}
			set
			{
				this.O0_.__0o..DisplayFormat.CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O0_.__0o..DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O0_.__0o..DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06005491 RID: 21649 RVA: 0x0021FF28 File Offset: 0x0021E128
		// (set) Token: 0x06005492 RID: 21650 RVA: 0x0021FF35 File Offset: 0x0021E135
		public bool TrimStart
		{
			get
			{
				return this.O0_.__0o..TrimStart;
			}
			set
			{
				this.O0_.__0o..TrimStart = value;
			}
		}

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x06005493 RID: 21651 RVA: 0x0021FF43 File Offset: 0x0021E143
		// (set) Token: 0x06005494 RID: 21652 RVA: 0x0021FF50 File Offset: 0x0021E150
		public bool TrimEnd
		{
			get
			{
				return this.O0_.__0o..TrimStart;
			}
			set
			{
				this.O0_.__0o..TrimEnd = value;
			}
		}

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x06005495 RID: 21653 RVA: 0x0021FF5E File Offset: 0x0021E15E
		// (set) Token: 0x06005496 RID: 21654 RVA: 0x0021FF6B File Offset: 0x0021E16B
		public bool AllowEditValue
		{
			get
			{
				return this.O0_.__0o..Ooo.oO0_O_.();
			}
			set
			{
				this.O0_.__0o..O.OOo.(value);
			}
		}

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x06005497 RID: 21655 RVA: 0x0021FF79 File Offset: 0x0021E179
		// (set) Token: 0x06005498 RID: 21656 RVA: 0x0021FF89 File Offset: 0x0021E189
		[o_00__("0943")]
		public bool AutoComplete
		{
			get
			{
				return this.O0_.__0o..AutoCompleteMode == AutoCompleteMode.SuggestAppend;
			}
			set
			{
				if (value)
				{
					this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					return;
				}
				this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.None;
			}
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06005499 RID: 21657 RVA: 0x0021FFA7 File Offset: 0x0021E1A7
		// (set) Token: 0x0600549A RID: 21658 RVA: 0x0021FFB4 File Offset: 0x0021E1B4
		public int DropDownWidth
		{
			get
			{
				return this.O0_.__0o..O___0.O00.();
			}
			set
			{
				this.O0_.__0o..oo0OO_0oo.o_Oo.(value);
			}
		}

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x0600549B RID: 21659 RVA: 0x0021FFC2 File Offset: 0x0021E1C2
		// (set) Token: 0x0600549C RID: 21660 RVA: 0x0021FFCF File Offset: 0x0021E1CF
		public int DropDownHeight
		{
			get
			{
				return this.O0_.__0o..Ooo._OO0oo0_0o.();
			}
			set
			{
				this.O0_.__0o..OoO0oo.OO_oO.(value);
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x0600549D RID: 21661 RVA: 0x0021FFDD File Offset: 0x0021E1DD
		// (set) Token: 0x0600549E RID: 21662 RVA: 0x0021FFEA File Offset: 0x0021E1EA
		public int MaxDropDownItems
		{
			get
			{
				return this.O0_.__0o..O.o_O_.();
			}
			set
			{
				this.O0_.__0o..o.__O0.(value);
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x0600549F RID: 21663 RVA: 0x0021FFF8 File Offset: 0x0021E1F8
		// (set) Token: 0x060054A0 RID: 21664 RVA: 0x0022007C File Offset: 0x0021E27C
		[o_00__("0925")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.O0_.__0o..o.O0.())
					{
						string str = Conversions.ToString(value);
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "|";
						}
						text += str;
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
				return text;
			}
			set
			{
				this.O0_.__0o..o.O0.().Clear();
				this.O0_.__0o..OoO0o0O.o__. = false;
				if (Operators.CompareString(value, "", true) > 0)
				{
					string[] array = value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					this.O0_.__0o..o.O0.().AddRange(array);
					if (this.AutoComplete && this.AllowEditValue)
					{
						this.O0_.__0o..AutoCompleteSource = AutoCompleteSource.CustomSource;
						this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
						this.O0_.__0o..AutoCompleteCustomSource.Clear();
						this.O0_.__0o..AutoCompleteCustomSource.AddRange(array);
					}
				}
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x060054A1 RID: 21665 RVA: 0x00220128 File Offset: 0x0021E328
		// (set) Token: 0x060054A2 RID: 21666 RVA: 0x00220135 File Offset: 0x0021E335
		[o_00__("0927")]
		public string DisplayMember
		{
			get
			{
				return this.O0_.__0o..Ooo._OO0oo0_0o.();
			}
			set
			{
				this.O0_.__0o..O0.ooo.(value);
			}
		}

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x060054A3 RID: 21667 RVA: 0x00220143 File Offset: 0x0021E343
		// (set) Token: 0x060054A4 RID: 21668 RVA: 0x00220150 File Offset: 0x0021E350
		[o_00__("0928")]
		public string ValueMember
		{
			get
			{
				return this.O0_.__0o..O__._Oo00_.();
			}
			set
			{
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					DataView dataView = (DataView)this.O0_.__0o..ooOO_00___O.o.();
					if (dataView.Table.Columns.Contains(value))
					{
						dataView.Sort = value;
					}
				}
				this.O0_.__0o..o0.O0__O.(value);
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x060054A5 RID: 21669 RVA: 0x002201A4 File Offset: 0x0021E3A4
		// (set) Token: 0x060054A6 RID: 21670 RVA: 0x002201E4 File Offset: 0x0021E3E4
		[o_00__("0926")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					result = ((DataView)this.O0_.__0o..ooOO_00___O.o.()).Table.TableName;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				this.O0_.__0o..OoO0o0O.o__. = false;
				if (Operators.CompareString(value, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(value))
				{
					DataTable dataTable = O00O0_oo_.o0._OO.().Tables[value];
					if (Operators.CompareString(this.ValueMember, "", true) == 0 || !dataTable.Columns.Contains(this.ValueMember))
					{
						this.O0_.__0o..O__._Oo00_.(null);
					}
					else
					{
						DataView a_ = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, this.ValueMember, DataViewRowState.CurrentRows);
						this.O0_.__0o..O__._Oo00_.(a_);
						if (this.AutoComplete && this.AllowEditValue)
						{
							this.O0_.__0o..AutoCompleteSource = AutoCompleteSource.CustomSource;
							this.O0_.__0o..AutoCompleteMode = AutoCompleteMode.SuggestAppend;
							this.O0_.__0o..OoO0o0O.o__. = true;
						}
					}
					return;
				}
				this.O0_.__0o..O__._Oo00_.(null);
			}
		}

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x060054A7 RID: 21671 RVA: 0x002202E0 File Offset: 0x0021E4E0
		// (set) Token: 0x060054A8 RID: 21672 RVA: 0x00220315 File Offset: 0x0021E515
		public string DataFilter
		{
			get
			{
				string result;
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					result = ((DataView)this.O0_.__0o..ooOO_00___O.o.()).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O0_.__0o..ooOO_00___O.o.() != null)
				{
					((DataView)this.O0_.__0o..ooOO_00___O.o.()).RowFilter = value;
				}
			}
		}

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x060054A9 RID: 21673 RVA: 0x0022033A File Offset: 0x0021E53A
		// (set) Token: 0x060054AA RID: 21674 RVA: 0x00220349 File Offset: 0x0021E549
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string DataSort
		{
			get
			{
				this.O0_.__0o..ooOO_00___O.o.();
				return null;
			}
			set
			{
				this.O0_.__0o..ooOO_00___O.o.();
			}
		}

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x060054AB RID: 21675 RVA: 0x00220357 File Offset: 0x0021E557
		// (set) Token: 0x060054AC RID: 21676 RVA: 0x00220364 File Offset: 0x0021E564
		[o_00__("0946")]
		public bool MultiColumn
		{
			get
			{
				return this.O0_.__0o..O.o_O_.();
			}
			set
			{
				this.O0_.__0o..O00_o__ooO_.0.(value);
			}
		}

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x060054AD RID: 21677 RVA: 0x00220372 File Offset: 0x0021E572
		// (set) Token: 0x060054AE RID: 21678 RVA: 0x0022037F File Offset: 0x0021E57F
		[o_00__("0946")]
		public int ColumnWidth
		{
			get
			{
				return this.O0_.__0o..O_o0_.o_.();
			}
			set
			{
				if (value > 0)
				{
					this.O0_.__0o..O__._Oo00_.(value);
				}
			}
		}

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x060054AF RID: 21679 RVA: 0x00220391 File Offset: 0x0021E591
		// (set) Token: 0x060054B0 RID: 21680 RVA: 0x0022039E File Offset: 0x0021E59E
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O0_.__0o..InitialSelection;
			}
			set
			{
				this.O0_.__0o..InitialSelection = value;
			}
		}

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x060054B1 RID: 21681 RVA: 0x002203AC File Offset: 0x0021E5AC
		[o_00__("0934")]
		public ListBox.ObjectCollection Items
		{
			get
			{
				return this.O0_.__0o..o.O0.();
			}
		}

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x060054B2 RID: 21682 RVA: 0x002203B9 File Offset: 0x0021E5B9
		// (set) Token: 0x060054B3 RID: 21683 RVA: 0x002203C6 File Offset: 0x0021E5C6
		[o_00__("0930")]
		public int SelectedIndex
		{
			get
			{
				return this.O0_.__0o..oO_O.O_0o0O.();
			}
			set
			{
				this.O0_.__0o..oO.0o0.(value);
			}
		}

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x060054B4 RID: 21684 RVA: 0x002203D4 File Offset: 0x0021E5D4
		// (set) Token: 0x060054B5 RID: 21685 RVA: 0x002203E1 File Offset: 0x0021E5E1
		[o_00__("0932")]
		public object SelectedItem
		{
			get
			{
				return this.O0_.__0o..O__._Oo00_.();
			}
			set
			{
				this.O0_.__0o..o.O0OoO0.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x060054B6 RID: 21686 RVA: 0x002203F4 File Offset: 0x0021E5F4
		// (set) Token: 0x060054B7 RID: 21687 RVA: 0x00220401 File Offset: 0x0021E601
		[o_00__("0933")]
		public object SelectedValue
		{
			get
			{
				return this.O0_.__0o..OO_o.oo0.();
			}
			set
			{
				this.O0_.__0o..o0.O0__O.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x060054B8 RID: 21688 RVA: 0x00220414 File Offset: 0x0021E614
		// (set) Token: 0x060054B9 RID: 21689 RVA: 0x00220421 File Offset: 0x0021E621
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O0_.__0o..SelectedText;
			}
			set
			{
				this.O0_.__0o..SelectedText = value;
			}
		}

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x060054BA RID: 21690 RVA: 0x0022042F File Offset: 0x0021E62F
		// (set) Token: 0x060054BB RID: 21691 RVA: 0x0022043C File Offset: 0x0021E63C
		public int SelectionStart
		{
			get
			{
				return this.O0_.__0o..SelectionStart;
			}
			set
			{
				this.O0_.__0o..SelectionStart = value;
			}
		}

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x060054BC RID: 21692 RVA: 0x0022044A File Offset: 0x0021E64A
		// (set) Token: 0x060054BD RID: 21693 RVA: 0x00220457 File Offset: 0x0021E657
		public int SelectionLength
		{
			get
			{
				return this.O0_.__0o..SelectionLength;
			}
			set
			{
				this.O0_.__0o..SelectionLength = value;
			}
		}

		// Token: 0x060054BE RID: 21694 RVA: 0x00220465 File Offset: 0x0021E665
		public void SelectAll()
		{
			this.O0_.__0o..SelectAll();
		}

		// Token: 0x060054BF RID: 21695 RVA: 0x00220472 File Offset: 0x0021E672
		public void Copy()
		{
			this.O0_.__0o..Copy();
		}

		// Token: 0x060054C0 RID: 21696 RVA: 0x0022047F File Offset: 0x0021E67F
		public void Cut()
		{
			this.O0_.__0o..Cut();
		}

		// Token: 0x060054C1 RID: 21697 RVA: 0x0022048C File Offset: 0x0021E68C
		public void Paste()
		{
			this.O0_.__0o..Paste();
		}

		// Token: 0x060054C2 RID: 21698 RVA: 0x00220499 File Offset: 0x0021E699
		public void Undo()
		{
			this.O0_.__0o..Undo();
		}

		// Token: 0x060054C3 RID: 21699 RVA: 0x002204A6 File Offset: 0x0021E6A6
		public void ResetText()
		{
			this.O0_.__0o..ResetText();
		}

		// Token: 0x060054C4 RID: 21700 RVA: 0x002204B3 File Offset: 0x0021E6B3
		public void OpenDropDown()
		{
			this.O0_.__0o..OpenDropDown();
		}

		// Token: 0x17001429 RID: 5161
		// (get) Token: 0x060054C5 RID: 21701 RVA: 0x002204C0 File Offset: 0x0021E6C0
		public bool DroppedDown
		{
			get
			{
				return this.O0_.__0o..DroppedDown;
			}
		}

		// Token: 0x060054C6 RID: 21702 RVA: 0x002204CD File Offset: 0x0021E6CD
		public void CloseDropDown()
		{
			this.O0_.__0o..CloseDropDown();
		}

		// Token: 0x060054C7 RID: 21703 RVA: 0x002204DA File Offset: 0x0021E6DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x1700142A RID: 5162
		// (get) Token: 0x060054C8 RID: 21704 RVA: 0x002204E3 File Offset: 0x0021E6E3
		// (set) Token: 0x060054C9 RID: 21705 RVA: 0x002204F0 File Offset: 0x0021E6F0
		public int ItemSpacing
		{
			get
			{
				return this.O0_.__0o..O00O0.O_o__.();
			}
			set
			{
				this.O0_.__0o..ooO0o0.o_.(value);
			}
		}

		// Token: 0x040021E2 RID: 8674
		private new oo00o0o_00O <<EMPTY_NAME>>;
	}
}
