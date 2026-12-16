using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000527 RID: 1319
	[ComVisible(true)]
	public class TextBox : Control, O_OooOo0_
	{
		// Token: 0x060056BF RID: 22207 RVA: 0x00223DF2 File Offset: 0x00221FF2
		internal TextBox(Ooo_0ooo_ A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.Ooo_.o. = A_0;
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x060056C0 RID: 22208 RVA: 0x00223E03 File Offset: 0x00222003
		// (set) Token: 0x060056C1 RID: 22209 RVA: 0x00223E10 File Offset: 0x00222010
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.Ooo_.o..Text;
			}
			set
			{
				this.Ooo_.o..Value = value;
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x060056C2 RID: 22210 RVA: 0x00223E20 File Offset: 0x00222020
		// (set) Token: 0x060056C3 RID: 22211 RVA: 0x00223E5B File Offset: 0x0022205B
		[o_00__("0751")]
		public object Value
		{
			get
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.Ooo_.o..Value);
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
				this.Ooo_.o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x060056C4 RID: 22212 RVA: 0x00223E6E File Offset: 0x0022206E
		// (set) Token: 0x060056C5 RID: 22213 RVA: 0x00223E7B File Offset: 0x0022207B
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.Ooo_.o..ooo0.oo_.();
			}
			set
			{
				this.Ooo_.o..ooo0.oo_.(value);
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x060056C6 RID: 22214 RVA: 0x00223E89 File Offset: 0x00222089
		// (set) Token: 0x060056C7 RID: 22215 RVA: 0x00223E94 File Offset: 0x00222094
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.Ooo_.o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.TextBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.Ooo_.o..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.Ooo_.o..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.Ooo_.o..DataBindings.Add(binding);
								if (this.Ooo_.o..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									if (this.Ooo_.o..DataType != OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType)
									{
										this.Ooo_.o..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
										base.ReadValue();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x060056C8 RID: 22216 RVA: 0x0022403C File Offset: 0x0022223C
		// (set) Token: 0x060056C9 RID: 22217 RVA: 0x0022404A File Offset: 0x0022224A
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

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x0022404C File Offset: 0x0022224C
		// (set) Token: 0x060056CB RID: 22219 RVA: 0x00224059 File Offset: 0x00222259
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.Ooo_.o..TextAlign;
			}
			set
			{
				this.Ooo_.o..TextAlign = value;
			}
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x060056CC RID: 22220 RVA: 0x00224067 File Offset: 0x00222267
		// (set) Token: 0x060056CD RID: 22221 RVA: 0x00224074 File Offset: 0x00222274
		public VerticalAlignEnum VeticalAlign
		{
			get
			{
				return this.Ooo_.o..VerticalAlign;
			}
			set
			{
				this.Ooo_.o..VerticalAlign = value;
			}
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x060056CE RID: 22222 RVA: 0x00224082 File Offset: 0x00222282
		// (set) Token: 0x060056CF RID: 22223 RVA: 0x00224090 File Offset: 0x00222290
		[o_00__("1862")]
		public bool MultiLine
		{
			get
			{
				return this.Ooo_.o..Multiline;
			}
			set
			{
				this.Ooo_.o..Multiline = value;
				if (value)
				{
					this.Ooo_.o..VerticalAlign = VerticalAlignEnum.Top;
				}
				else
				{
					this.Ooo_.o..VerticalAlign = VerticalAlignEnum.Top;
				}
				this.Ooo_.o..AcceptsReturn = value;
				this.Ooo_.o..TrimEnd = false;
			}
		}

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x060056D0 RID: 22224 RVA: 0x002240DE File Offset: 0x002222DE
		// (set) Token: 0x060056D1 RID: 22225 RVA: 0x002240EB File Offset: 0x002222EB
		public bool WordWrap
		{
			get
			{
				return this.Ooo_.o..WordWrap;
			}
			set
			{
				this.Ooo_.o..WordWrap = value;
			}
		}

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x060056D2 RID: 22226 RVA: 0x002240F9 File Offset: 0x002222F9
		// (set) Token: 0x060056D3 RID: 22227 RVA: 0x00224106 File Offset: 0x00222306
		public ScrollBars ScrollBars
		{
			get
			{
				return this.Ooo_.o..ScrollBars;
			}
			set
			{
				this.Ooo_.o..ScrollBars = value;
			}
		}

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x060056D4 RID: 22228 RVA: 0x00224114 File Offset: 0x00222314
		// (set) Token: 0x060056D5 RID: 22229 RVA: 0x00224121 File Offset: 0x00222321
		[o_00__("3098")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.Ooo_.o..BorderStyle;
			}
			set
			{
				this.Ooo_.o..BorderStyle = value;
			}
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x060056D6 RID: 22230 RVA: 0x0022412F File Offset: 0x0022232F
		// (set) Token: 0x060056D7 RID: 22231 RVA: 0x0022413C File Offset: 0x0022233C
		[o_00__("3097")]
		public Color BorderColor
		{
			get
			{
				return this.Ooo_.o..BorderColor;
			}
			set
			{
				this.Ooo_.o..BorderColor = value;
			}
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x060056D8 RID: 22232 RVA: 0x0022414A File Offset: 0x0022234A
		// (set) Token: 0x060056D9 RID: 22233 RVA: 0x00224157 File Offset: 0x00222357
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.Ooo_.o..CharacterCasing;
			}
			set
			{
				this.Ooo_.o..CharacterCasing = value;
			}
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x060056DA RID: 22234 RVA: 0x00224165 File Offset: 0x00222365
		// (set) Token: 0x060056DB RID: 22235 RVA: 0x00224172 File Offset: 0x00222372
		public int MaxLength
		{
			get
			{
				return this.Ooo_.o..MaxLength;
			}
			set
			{
				this.Ooo_.o..MaxLength = value;
			}
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x060056DC RID: 22236 RVA: 0x00224180 File Offset: 0x00222380
		// (set) Token: 0x060056DD RID: 22237 RVA: 0x0022418D File Offset: 0x0022238D
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.Ooo_.o..PasswordChar;
			}
			set
			{
				this.Ooo_.o..PasswordChar = value;
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x060056DE RID: 22238 RVA: 0x0022419B File Offset: 0x0022239B
		// (set) Token: 0x060056DF RID: 22239 RVA: 0x002241A8 File Offset: 0x002223A8
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.Ooo_.o..EditMask;
			}
			set
			{
				this.Ooo_.o..EditMask = value;
			}
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x060056E0 RID: 22240 RVA: 0x002241B6 File Offset: 0x002223B6
		// (set) Token: 0x060056E1 RID: 22241 RVA: 0x002241C8 File Offset: 0x002223C8
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.Ooo_.o..DisplayFormat.CustomFormat;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = this.Ooo_.o.;
				}
				this.Ooo_.o..DisplayFormat.CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.Ooo_.o..DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.Ooo_.o..DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x060056E2 RID: 22242 RVA: 0x0022422E File Offset: 0x0022242E
		// (set) Token: 0x060056E3 RID: 22243 RVA: 0x0022423B File Offset: 0x0022243B
		public bool TrimStart
		{
			get
			{
				return this.Ooo_.o..TrimStart;
			}
			set
			{
				this.Ooo_.o..TrimStart = value;
			}
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x060056E4 RID: 22244 RVA: 0x00224249 File Offset: 0x00222449
		// (set) Token: 0x060056E5 RID: 22245 RVA: 0x00224256 File Offset: 0x00222456
		public bool TrimEnd
		{
			get
			{
				return this.Ooo_.o..TrimStart;
			}
			set
			{
				this.Ooo_.o..TrimEnd = value;
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x060056E6 RID: 22246 RVA: 0x00224264 File Offset: 0x00222464
		// (set) Token: 0x060056E7 RID: 22247 RVA: 0x00224271 File Offset: 0x00222471
		[o_00__("0720")]
		public override Color BackColor
		{
			get
			{
				return this.Ooo_.o..BackColor;
			}
			set
			{
				this.Ooo_.o..BackColor = value;
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x060056E8 RID: 22248 RVA: 0x0022427F File Offset: 0x0022247F
		// (set) Token: 0x060056E9 RID: 22249 RVA: 0x0022428C File Offset: 0x0022248C
		[o_00__("0721")]
		public override Color ForeColor
		{
			get
			{
				return this.Ooo_.o..ForeColor;
			}
			set
			{
				this.Ooo_.o..ForeColor = value;
				this.Ooo_.o..NegativeForeColor = value;
			}
		}

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x060056EA RID: 22250 RVA: 0x002242A6 File Offset: 0x002224A6
		// (set) Token: 0x060056EB RID: 22251 RVA: 0x002242B3 File Offset: 0x002224B3
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.Ooo_.o..InitialSelection;
			}
			set
			{
				this.Ooo_.o..InitialSelection = value;
			}
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x060056EC RID: 22252 RVA: 0x002242C1 File Offset: 0x002224C1
		// (set) Token: 0x060056ED RID: 22253 RVA: 0x002242CE File Offset: 0x002224CE
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.Ooo_.o..SelectedText;
			}
			set
			{
				this.Ooo_.o..SelectedText = value;
			}
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x060056EE RID: 22254 RVA: 0x002242DC File Offset: 0x002224DC
		// (set) Token: 0x060056EF RID: 22255 RVA: 0x002242E9 File Offset: 0x002224E9
		public int SelectionStart
		{
			get
			{
				return this.Ooo_.o..SelectionStart;
			}
			set
			{
				this.Ooo_.o..SelectionStart = value;
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x060056F0 RID: 22256 RVA: 0x002242F7 File Offset: 0x002224F7
		// (set) Token: 0x060056F1 RID: 22257 RVA: 0x00224304 File Offset: 0x00222504
		public int SelectionLength
		{
			get
			{
				return this.Ooo_.o..SelectionLength;
			}
			set
			{
				this.Ooo_.o..SelectionLength = value;
			}
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x060056F2 RID: 22258 RVA: 0x00224312 File Offset: 0x00222512
		[o_00__("0760")]
		public string[] Lines
		{
			get
			{
				return this.Ooo_.o..Lines;
			}
		}

		// Token: 0x060056F3 RID: 22259 RVA: 0x0022431F File Offset: 0x0022251F
		public void SelectAll()
		{
			this.Ooo_.o..SelectAll();
		}

		// Token: 0x060056F4 RID: 22260 RVA: 0x0022432C File Offset: 0x0022252C
		public void Copy()
		{
			this.Ooo_.o..Copy();
		}

		// Token: 0x060056F5 RID: 22261 RVA: 0x00224339 File Offset: 0x00222539
		public void Cut()
		{
			this.Ooo_.o..Cut();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		// Token: 0x060056F6 RID: 22262 RVA: 0x00224352 File Offset: 0x00222552
		public void Paste()
		{
			this.Ooo_.o..Paste();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		// Token: 0x060056F7 RID: 22263 RVA: 0x0022436B File Offset: 0x0022256B
		public void Undo()
		{
			this.Ooo_.o..Undo();
			this.Ooo_.o..UpdateValueWithCurrentText();
		}

		// Token: 0x060056F8 RID: 22264 RVA: 0x00224384 File Offset: 0x00222584
		public void ResetText()
		{
			this.Ooo_.o..ResetText();
		}

		// Token: 0x060056F9 RID: 22265 RVA: 0x00224391 File Offset: 0x00222591
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x060056FA RID: 22266 RVA: 0x0022439A File Offset: 0x0022259A
		public void AppendText(string text)
		{
			this.Ooo_.o..AppendText(text);
		}

		// Token: 0x04002242 RID: 8770
		private Ooo_0ooo_ <<EMPTY_NAME>>;

		// Token: 0x04002243 RID: 8771
		private string <<EMPTY_NAME>>;
	}
}
