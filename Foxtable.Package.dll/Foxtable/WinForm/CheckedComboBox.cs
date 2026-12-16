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
	// Token: 0x02000508 RID: 1288
	[ComVisible(true)]
	public class CheckedComboBox : Control, O_OooOo0_
	{
		// Token: 0x060053E4 RID: 21476 RVA: 0x0021EB94 File Offset: 0x0021CD94
		internal CheckedComboBox(O_0Oo_00o A_0) : base(A_0, ControlTypeEnum.CheckedComboBox)
		{
			this.O_0.OoOOo0_. = A_0;
			this.O_0.OoOOo0_..InitialSelection = InitialSelectionEnum.CaretAtStart;
		}

		// Token: 0x170013C1 RID: 5057
		// (get) Token: 0x060053E5 RID: 21477 RVA: 0x0021EBB2 File Offset: 0x0021CDB2
		// (set) Token: 0x060053E6 RID: 21478 RVA: 0x0021EBBF File Offset: 0x0021CDBF
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O_0.OoOOo0_..Text;
			}
			set
			{
				this.O_0.OoOOo0_..Value = value;
			}
		}

		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x060053E7 RID: 21479 RVA: 0x0021EBD0 File Offset: 0x0021CDD0
		// (set) Token: 0x060053E8 RID: 21480 RVA: 0x0021EC0B File Offset: 0x0021CE0B
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.O_0.OoOOo0_..Value);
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
				this.O_0.OoOOo0_..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x060053E9 RID: 21481 RVA: 0x0021EC1E File Offset: 0x0021CE1E
		// (set) Token: 0x060053EA RID: 21482 RVA: 0x0021EC2B File Offset: 0x0021CE2B
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x060053EB RID: 21483 RVA: 0x0021EC39 File Offset: 0x0021CE39
		// (set) Token: 0x060053EC RID: 21484 RVA: 0x0021EC44 File Offset: 0x0021CE44
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O_0.OoOOo0_..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.CheckedComboBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O_0.OoOOo0_..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O_0.OoOOo0_..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O_0.OoOOo0_..DataBindings.Add(binding);
							}
							this.O_0.OoOOo0_..DataType = base.BindCol.DataCol.BaseColumn.DataType;
						}
					}
				}
			}
		}

		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060053ED RID: 21485 RVA: 0x0021ED6C File Offset: 0x0021CF6C
		// (set) Token: 0x060053EE RID: 21486 RVA: 0x0021ED79 File Offset: 0x0021CF79
		public bool AllowEditValue
		{
			get
			{
				return this.O_0.OoOOo0_..O0O0oO._oo_.();
			}
			set
			{
				this.O_0.OoOOo0_..oO_OO._.(value);
			}
		}

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060053EF RID: 21487 RVA: 0x0021ED87 File Offset: 0x0021CF87
		// (set) Token: 0x060053F0 RID: 21488 RVA: 0x0021ED94 File Offset: 0x0021CF94
		public int DropDownWidth
		{
			get
			{
				return this.O_0.OoOOo0_..o_o_.0_O0oOO__.();
			}
			set
			{
				this.O_0.OoOOo0_..o.0o.(value);
			}
		}

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060053F1 RID: 21489 RVA: 0x0021EDA2 File Offset: 0x0021CFA2
		// (set) Token: 0x060053F2 RID: 21490 RVA: 0x0021EDAF File Offset: 0x0021CFAF
		public int DropDownHeight
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..oO_OO._.(value);
			}
		}

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060053F3 RID: 21491 RVA: 0x0021EDBD File Offset: 0x0021CFBD
		// (set) Token: 0x060053F4 RID: 21492 RVA: 0x0021EDCA File Offset: 0x0021CFCA
		public int MaxDropDownItems
		{
			get
			{
				return this.O_0.OoOOo0_..O___O_OO_0.0.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060053F5 RID: 21493 RVA: 0x0021EDD8 File Offset: 0x0021CFD8
		// (set) Token: 0x060053F6 RID: 21494 RVA: 0x0021EE5C File Offset: 0x0021D05C
		[o_00__("0925")]
		public string ComboList
		{
			get
			{
				string text = "";
				try
				{
					foreach (object value in this.O_0.OoOOo0_..oo_oOO_._.())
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
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() == null)
				{
					this.O_0.OoOOo0_..oo_oOO_._.().Clear();
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O_0.OoOOo0_..oo_oOO_._.().AddRange(value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries));
				}
			}
		}

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060053F7 RID: 21495 RVA: 0x0021EEBD File Offset: 0x0021D0BD
		// (set) Token: 0x060053F8 RID: 21496 RVA: 0x0021EECA File Offset: 0x0021D0CA
		[o_00__("0927")]
		public string DisplayMember
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
			set
			{
				this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(value);
			}
		}

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060053F9 RID: 21497 RVA: 0x0021EED8 File Offset: 0x0021D0D8
		// (set) Token: 0x060053FA RID: 21498 RVA: 0x0021EEE8 File Offset: 0x0021D0E8
		[o_00__("0928")]
		public string ValueMember
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					DataView dataView = (DataView)this.O_0.OoOOo0_..O_OO_0O.oo.();
					if (dataView.Table.Columns.Contains(value))
					{
						dataView.Sort = value;
					}
				}
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060053FB RID: 21499 RVA: 0x0021EF3C File Offset: 0x0021D13C
		// (set) Token: 0x060053FC RID: 21500 RVA: 0x0021EF7C File Offset: 0x0021D17C
		[o_00__("0926")]
		public string DataSource
		{
			get
			{
				string result;
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() == null)
				{
					result = "";
				}
				else
				{
					result = ((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).Table.TableName;
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(value))
				{
					DataTable dataTable = O00O0_oo_.o0._OO.().Tables[value];
					if (Operators.CompareString(this.ValueMember, "", true) == 0 || !dataTable.Columns.Contains(this.ValueMember))
					{
						this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(null);
					}
					else
					{
						DataView a_ = new DataView(O00O0_oo_.o0._OO.().Tables[value], this.DataFilter, this.ValueMember, DataViewRowState.CurrentRows);
						this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(a_);
					}
					return;
				}
				this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(null);
			}
		}

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060053FD RID: 21501 RVA: 0x0021F034 File Offset: 0x0021D234
		// (set) Token: 0x060053FE RID: 21502 RVA: 0x0021F069 File Offset: 0x0021D269
		public string DataFilter
		{
			get
			{
				string result;
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					result = ((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).RowFilter;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.O_0.OoOOo0_..O_OO_0O.oo.() != null)
				{
					((DataView)this.O_0.OoOOo0_..O_OO_0O.oo.()).RowFilter = value;
				}
			}
		}

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060053FF RID: 21503 RVA: 0x0021F08E File Offset: 0x0021D28E
		// (set) Token: 0x06005400 RID: 21504 RVA: 0x0021F09B File Offset: 0x0021D29B
		[o_00__("0946")]
		public bool MultiColumn
		{
			get
			{
				return this.O_0.OoOOo0_..O_OO_0O.oo.();
			}
			set
			{
				this.O_0.OoOOo0_..OO_oo.0.(value);
			}
		}

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x06005401 RID: 21505 RVA: 0x0021F0A9 File Offset: 0x0021D2A9
		// (set) Token: 0x06005402 RID: 21506 RVA: 0x0021F0B6 File Offset: 0x0021D2B6
		[o_00__("0946")]
		public int ColumnWidth
		{
			get
			{
				return this.O_0.OoOOo0_..o0.__o0ooo.();
			}
			set
			{
				if (value > 0)
				{
					this.O_0.OoOOo0_..Oo0.O00Oo0O_0o.(value);
				}
			}
		}

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x06005403 RID: 21507 RVA: 0x0021F0C8 File Offset: 0x0021D2C8
		// (set) Token: 0x06005404 RID: 21508 RVA: 0x0021F0D5 File Offset: 0x0021D2D5
		[o_00__("3103")]
		public bool CheckOnClick
		{
			get
			{
				return this.O_0.OoOOo0_..oo__0Oo_o.o_0.();
			}
			set
			{
				this.O_0.OoOOo0_..oO__O_0.O.(value);
			}
		}

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x06005405 RID: 21509 RVA: 0x0021F0E3 File Offset: 0x0021D2E3
		// (set) Token: 0x06005406 RID: 21510 RVA: 0x0021F0F0 File Offset: 0x0021D2F0
		[o_00__("0945")]
		public char Separator
		{
			get
			{
				return this.O_0.OoOOo0_..o__oo.0_0_oO_O.();
			}
			set
			{
				if (Operators.CompareString(Conversions.ToString(value), "", true) == 0)
				{
					this.O_0.OoOOo0_..O_Oo0.O.(',');
					return;
				}
				this.O_0.OoOOo0_..O_Oo0.O.(value);
			}
		}

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x06005407 RID: 21511 RVA: 0x0021F120 File Offset: 0x0021D320
		// (set) Token: 0x06005408 RID: 21512 RVA: 0x0021F12E File Offset: 0x0021D32E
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

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x06005409 RID: 21513 RVA: 0x0021F130 File Offset: 0x0021D330
		// (set) Token: 0x0600540A RID: 21514 RVA: 0x0021F13D File Offset: 0x0021D33D
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O_0.OoOOo0_..TextAlign;
			}
			set
			{
				this.O_0.OoOOo0_..TextAlign = value;
			}
		}

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x0600540B RID: 21515 RVA: 0x0021F14B File Offset: 0x0021D34B
		// (set) Token: 0x0600540C RID: 21516 RVA: 0x0021F158 File Offset: 0x0021D358
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O_0.OoOOo0_..CharacterCasing;
			}
			set
			{
				this.O_0.OoOOo0_..CharacterCasing = value;
			}
		}

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x0600540D RID: 21517 RVA: 0x0021F166 File Offset: 0x0021D366
		// (set) Token: 0x0600540E RID: 21518 RVA: 0x0021F173 File Offset: 0x0021D373
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O_0.OoOOo0_..BorderStyle;
			}
			set
			{
				this.O_0.OoOOo0_..BorderStyle = value;
			}
		}

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x0600540F RID: 21519 RVA: 0x0021F181 File Offset: 0x0021D381
		// (set) Token: 0x06005410 RID: 21520 RVA: 0x0021F18E File Offset: 0x0021D38E
		public Color BorderColor
		{
			get
			{
				return this.O_0.OoOOo0_..BorderColor;
			}
			set
			{
				this.O_0.OoOOo0_..BorderColor = value;
			}
		}

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x06005411 RID: 21521 RVA: 0x0021F19C File Offset: 0x0021D39C
		// (set) Token: 0x06005412 RID: 21522 RVA: 0x0021F1A9 File Offset: 0x0021D3A9
		public override Color BackColor
		{
			get
			{
				return this.O_0.OoOOo0_..BackColor;
			}
			set
			{
				this.O_0.OoOOo0_..BackColor = value;
			}
		}

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x06005413 RID: 21523 RVA: 0x0021F1B7 File Offset: 0x0021D3B7
		// (set) Token: 0x06005414 RID: 21524 RVA: 0x0021F1C4 File Offset: 0x0021D3C4
		public override Color ForeColor
		{
			get
			{
				return this.O_0.OoOOo0_..ForeColor;
			}
			set
			{
				this.O_0.OoOOo0_..ForeColor = value;
			}
		}

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x06005415 RID: 21525 RVA: 0x0021F1D2 File Offset: 0x0021D3D2
		// (set) Token: 0x06005416 RID: 21526 RVA: 0x0021F1DF File Offset: 0x0021D3DF
		public int MaxLength
		{
			get
			{
				return this.O_0.OoOOo0_..MaxLength;
			}
			set
			{
				this.O_0.OoOOo0_..MaxLength = value;
			}
		}

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x06005417 RID: 21527 RVA: 0x0021F1ED File Offset: 0x0021D3ED
		// (set) Token: 0x06005418 RID: 21528 RVA: 0x0021F1FA File Offset: 0x0021D3FA
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O_0.OoOOo0_..PasswordChar;
			}
			set
			{
				this.O_0.OoOOo0_..PasswordChar = value;
			}
		}

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x06005419 RID: 21529 RVA: 0x0021F208 File Offset: 0x0021D408
		// (set) Token: 0x0600541A RID: 21530 RVA: 0x0021F215 File Offset: 0x0021D415
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O_0.OoOOo0_..EditMask;
			}
			set
			{
				this.O_0.OoOOo0_..EditMask = value;
			}
		}

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x0021F223 File Offset: 0x0021D423
		// (set) Token: 0x0600541C RID: 21532 RVA: 0x0021F230 File Offset: 0x0021D430
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O_0.OoOOo0_..CustomFormat;
			}
			set
			{
				this.O_0.OoOOo0_..CustomFormat = value;
				this.O_0.OoOOo0_..EditFormat.CustomFormat = null;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O_0.OoOOo0_..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O_0.OoOOo0_..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x0600541D RID: 21533 RVA: 0x0021F282 File Offset: 0x0021D482
		// (set) Token: 0x0600541E RID: 21534 RVA: 0x0021F28F File Offset: 0x0021D48F
		public bool TrimStart
		{
			get
			{
				return this.O_0.OoOOo0_..TrimStart;
			}
			set
			{
				this.O_0.OoOOo0_..TrimStart = value;
			}
		}

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x0021F29D File Offset: 0x0021D49D
		// (set) Token: 0x06005420 RID: 21536 RVA: 0x0021F2AA File Offset: 0x0021D4AA
		public bool TrimEnd
		{
			get
			{
				return this.O_0.OoOOo0_..TrimStart;
			}
			set
			{
				this.O_0.OoOOo0_..TrimEnd = value;
			}
		}

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06005421 RID: 21537 RVA: 0x0021F2B8 File Offset: 0x0021D4B8
		// (set) Token: 0x06005422 RID: 21538 RVA: 0x0021F2C5 File Offset: 0x0021D4C5
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O_0.OoOOo0_..InitialSelection;
			}
			set
			{
				this.O_0.OoOOo0_..InitialSelection = value;
			}
		}

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06005423 RID: 21539 RVA: 0x0021F2D3 File Offset: 0x0021D4D3
		[o_00__("0934")]
		public CheckedListBox.ObjectCollection Items
		{
			get
			{
				return this.O_0.OoOOo0_..oo_oOO_._.();
			}
		}

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06005424 RID: 21540 RVA: 0x0021F2E0 File Offset: 0x0021D4E0
		// (set) Token: 0x06005425 RID: 21541 RVA: 0x0021F2ED File Offset: 0x0021D4ED
		[o_00__("0930")]
		public int SelectedIndex
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				this.O_0.OoOOo0_..o_o.oOOOO0Oo_.(value);
			}
		}

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x06005426 RID: 21542 RVA: 0x0021F2FB File Offset: 0x0021D4FB
		// (set) Token: 0x06005427 RID: 21543 RVA: 0x0021F308 File Offset: 0x0021D508
		[o_00__("0932")]
		public object SelectedItem
		{
			get
			{
				return this.O_0.OoOOo0_..oo0o.o.();
			}
			set
			{
				this.O_0.OoOOo0_..oOO0OOoo_._0__.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06005428 RID: 21544 RVA: 0x0021F31B File Offset: 0x0021D51B
		// (set) Token: 0x06005429 RID: 21545 RVA: 0x0021F328 File Offset: 0x0021D528
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O_0.OoOOo0_..SelectedText;
			}
			set
			{
				this.O_0.OoOOo0_..SelectedText = value;
			}
		}

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x0600542A RID: 21546 RVA: 0x0021F336 File Offset: 0x0021D536
		// (set) Token: 0x0600542B RID: 21547 RVA: 0x0021F343 File Offset: 0x0021D543
		[o_00__("0933")]
		public object SelectedValue
		{
			get
			{
				return this.O_0.OoOOo0_..o__oo.0_0_oO_O.();
			}
			set
			{
				this.O_0.OoOOo0_..O_Oo0.O.(RuntimeHelpers.GetObjectValue(value));
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x0600542C RID: 21548 RVA: 0x0021F356 File Offset: 0x0021D556
		// (set) Token: 0x0600542D RID: 21549 RVA: 0x0021F363 File Offset: 0x0021D563
		public int SelectionStart
		{
			get
			{
				return this.O_0.OoOOo0_..SelectionStart;
			}
			set
			{
				this.O_0.OoOOo0_..SelectionStart = value;
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x0600542E RID: 21550 RVA: 0x0021F371 File Offset: 0x0021D571
		// (set) Token: 0x0600542F RID: 21551 RVA: 0x0021F37E File Offset: 0x0021D57E
		public int SelectionLength
		{
			get
			{
				return this.O_0.OoOOo0_..SelectionLength;
			}
			set
			{
				this.O_0.OoOOo0_..SelectionLength = value;
			}
		}

		// Token: 0x06005430 RID: 21552 RVA: 0x0021F38C File Offset: 0x0021D58C
		public void SelectAll()
		{
			this.O_0.OoOOo0_..SelectAll();
		}

		// Token: 0x06005431 RID: 21553 RVA: 0x0021F399 File Offset: 0x0021D599
		public void Copy()
		{
			this.O_0.OoOOo0_..Copy();
		}

		// Token: 0x06005432 RID: 21554 RVA: 0x0021F3A6 File Offset: 0x0021D5A6
		public void Cut()
		{
			this.O_0.OoOOo0_..Cut();
		}

		// Token: 0x06005433 RID: 21555 RVA: 0x0021F3B3 File Offset: 0x0021D5B3
		public void Paste()
		{
			this.O_0.OoOOo0_..Paste();
		}

		// Token: 0x06005434 RID: 21556 RVA: 0x0021F3C0 File Offset: 0x0021D5C0
		public void Undo()
		{
			this.O_0.OoOOo0_..Undo();
		}

		// Token: 0x06005435 RID: 21557 RVA: 0x0021F3CD File Offset: 0x0021D5CD
		public void ResetText()
		{
			this.O_0.OoOOo0_..ResetText();
		}

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06005436 RID: 21558 RVA: 0x0021F3DA File Offset: 0x0021D5DA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string[] Lines
		{
			get
			{
				return this.O_0.OoOOo0_..Lines;
			}
		}

		// Token: 0x06005437 RID: 21559 RVA: 0x0021F3E7 File Offset: 0x0021D5E7
		public void OpenDropDown()
		{
			this.O_0.OoOOo0_..OpenDropDown();
		}

		// Token: 0x06005438 RID: 21560 RVA: 0x0021F3F4 File Offset: 0x0021D5F4
		public void CloseDropDown()
		{
			this.O_0.OoOOo0_..CloseDropDown();
		}

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06005439 RID: 21561 RVA: 0x0021F401 File Offset: 0x0021D601
		public bool DroppedDown
		{
			get
			{
				return this.O_0.OoOOo0_..DroppedDown;
			}
		}

		// Token: 0x0600543A RID: 21562 RVA: 0x0021F40E File Offset: 0x0021D60E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021DF RID: 8671
		private O_0Oo_00o <<EMPTY_NAME>>;
	}
}
