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
	// Token: 0x020004FD RID: 1277
	[ComVisible(true)]
	public class DropDownBox : Control, O_OooOo0_
	{
		// Token: 0x060051E1 RID: 20961 RVA: 0x0021BFAB File Offset: 0x0021A1AB
		internal DropDownBox(OoOO_O__oo A_0) : base(A_0, ControlTypeEnum.TextBox)
		{
			this.O0.__O_ooo. = A_0;
		}

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x060051E2 RID: 20962 RVA: 0x0021BFBC File Offset: 0x0021A1BC
		// (set) Token: 0x060051E3 RID: 20963 RVA: 0x0021BFCC File Offset: 0x0021A1CC
		[o_00__("2102")]
		public string DropFormName
		{
			get
			{
				return this.O0.__O_ooo..O_.0_0OoO0_.();
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && OO_00oOO.Forms.Contains(value) && Conversions.ToInteger(OO_00oOO.Forms[value].oOOo0OOO_o_.O0.["Type"]) != 233)
				{
					MessageBox.Show(value + "\"不能作为下拉窗口使用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.O0.__O_ooo..O_.0_0OoO0_.(value);
			}
		}

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x060051E4 RID: 20964 RVA: 0x0021C044 File Offset: 0x0021A244
		// (set) Token: 0x060051E5 RID: 20965 RVA: 0x0021C052 File Offset: 0x0021A252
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

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x060051E6 RID: 20966 RVA: 0x0021C054 File Offset: 0x0021A254
		// (set) Token: 0x060051E7 RID: 20967 RVA: 0x0021C061 File Offset: 0x0021A261
		[o_00__("2103")]
		public bool ShowDropDownButton
		{
			get
			{
				return this.O0.__O_ooo..ShowDropDownButton;
			}
			set
			{
				this.O0.__O_ooo..ShowDropDownButton = value;
			}
		}

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x060051E8 RID: 20968 RVA: 0x0021C06F File Offset: 0x0021A26F
		// (set) Token: 0x060051E9 RID: 20969 RVA: 0x0021C07C File Offset: 0x0021A27C
		[o_00__("2104")]
		public bool ShowUpDownButtons
		{
			get
			{
				return this.O0.__O_ooo..ShowUpDownButtons;
			}
			set
			{
				this.O0.__O_ooo..ShowUpDownButtons = value;
			}
		}

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x060051EA RID: 20970 RVA: 0x0021C08A File Offset: 0x0021A28A
		// (set) Token: 0x060051EB RID: 20971 RVA: 0x0021C097 File Offset: 0x0021A297
		[o_00__("2105")]
		public bool ShowModalButton
		{
			get
			{
				return this.O0.__O_ooo..ShowModalButton;
			}
			set
			{
				this.O0.__O_ooo..ShowModalButton = value;
			}
		}

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x060051EC RID: 20972 RVA: 0x0021C0A5 File Offset: 0x0021A2A5
		// (set) Token: 0x060051ED RID: 20973 RVA: 0x0021C0B2 File Offset: 0x0021A2B2
		public InitialSelectionEnum InitialSelection
		{
			get
			{
				return this.O0.__O_ooo..InitialSelection;
			}
			set
			{
				this.O0.__O_ooo..InitialSelection = value;
			}
		}

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x060051EE RID: 20974 RVA: 0x0021C0C0 File Offset: 0x0021A2C0
		// (set) Token: 0x060051EF RID: 20975 RVA: 0x0021C0CD File Offset: 0x0021A2CD
		[o_00__("0750")]
		public string Text
		{
			get
			{
				return this.O0.__O_ooo..Text;
			}
			set
			{
				this.O0.__O_ooo..Value = value;
			}
		}

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x060051F0 RID: 20976 RVA: 0x0021C0DB File Offset: 0x0021A2DB
		// (set) Token: 0x060051F1 RID: 20977 RVA: 0x0021C0E8 File Offset: 0x0021A2E8
		[o_00__("0751")]
		public object Value
		{
			get
			{
				return this.O0.__O_ooo..Value;
			}
			set
			{
				this.O0.__O_ooo..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x060051F2 RID: 20978 RVA: 0x0021C0FB File Offset: 0x0021A2FB
		// (set) Token: 0x060051F3 RID: 20979 RVA: 0x0021C108 File Offset: 0x0021A308
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0.__O_ooo..O_.0_0OoO0_.();
			}
			set
			{
				this.O0.__O_ooo..O_o0oOO.___0.(value);
			}
		}

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x060051F4 RID: 20980 RVA: 0x0021C116 File Offset: 0x0021A316
		// (set) Token: 0x060051F5 RID: 20981 RVA: 0x0021C120 File Offset: 0x0021A320
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O0.__O_ooo..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.DropDownBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0.__O_ooo..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								this.O0.__O_ooo..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O0.__O_ooo..DataBindings.Add(binding);
								if (this.O0.__O_ooo..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.O0.__O_ooo..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x060051F6 RID: 20982 RVA: 0x0021C289 File Offset: 0x0021A489
		// (set) Token: 0x060051F7 RID: 20983 RVA: 0x0021C296 File Offset: 0x0021A496
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O0.__O_ooo..TextAlign;
			}
			set
			{
				this.O0.__O_ooo..TextAlign = value;
			}
		}

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x060051F8 RID: 20984 RVA: 0x0021C2A4 File Offset: 0x0021A4A4
		// (set) Token: 0x060051F9 RID: 20985 RVA: 0x0021C2B1 File Offset: 0x0021A4B1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MultiLine
		{
			get
			{
				return this.O0.__O_ooo..Multiline;
			}
			set
			{
				this.O0.__O_ooo..Multiline = value;
			}
		}

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x060051FA RID: 20986 RVA: 0x0021C2BF File Offset: 0x0021A4BF
		// (set) Token: 0x060051FB RID: 20987 RVA: 0x0021C2CC File Offset: 0x0021A4CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool WordWrap
		{
			get
			{
				return this.O0.__O_ooo..WordWrap;
			}
			set
			{
				this.O0.__O_ooo..WordWrap = value;
			}
		}

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x060051FC RID: 20988 RVA: 0x0021C2DA File Offset: 0x0021A4DA
		// (set) Token: 0x060051FD RID: 20989 RVA: 0x0021C2E7 File Offset: 0x0021A4E7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ScrollBars ScrollBars
		{
			get
			{
				return this.O0.__O_ooo..ScrollBars;
			}
			set
			{
				this.O0.__O_ooo..ScrollBars = value;
			}
		}

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x060051FE RID: 20990 RVA: 0x0021C2F5 File Offset: 0x0021A4F5
		// (set) Token: 0x060051FF RID: 20991 RVA: 0x0021C302 File Offset: 0x0021A502
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0.__O_ooo..BorderStyle;
			}
			set
			{
				this.O0.__O_ooo..BorderStyle = value;
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06005200 RID: 20992 RVA: 0x0021C310 File Offset: 0x0021A510
		// (set) Token: 0x06005201 RID: 20993 RVA: 0x0021C31D File Offset: 0x0021A51D
		public Color BorderColor
		{
			get
			{
				return this.O0.__O_ooo..BorderColor;
			}
			set
			{
				this.O0.__O_ooo..BorderColor = value;
			}
		}

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x06005202 RID: 20994 RVA: 0x0021C32B File Offset: 0x0021A52B
		// (set) Token: 0x06005203 RID: 20995 RVA: 0x0021C338 File Offset: 0x0021A538
		public CharacterCasing CharacterCasing
		{
			get
			{
				return this.O0.__O_ooo..CharacterCasing;
			}
			set
			{
				this.O0.__O_ooo..CharacterCasing = value;
			}
		}

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x06005204 RID: 20996 RVA: 0x0021C346 File Offset: 0x0021A546
		// (set) Token: 0x06005205 RID: 20997 RVA: 0x0021C353 File Offset: 0x0021A553
		public int MaxLength
		{
			get
			{
				return this.O0.__O_ooo..MaxLength;
			}
			set
			{
				this.O0.__O_ooo..MaxLength = value;
			}
		}

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x06005206 RID: 20998 RVA: 0x0021C361 File Offset: 0x0021A561
		// (set) Token: 0x06005207 RID: 20999 RVA: 0x0021C36E File Offset: 0x0021A56E
		[o_00__("1865")]
		public char PasswordChar
		{
			get
			{
				return this.O0.__O_ooo..PasswordChar;
			}
			set
			{
				this.O0.__O_ooo..PasswordChar = value;
			}
		}

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x0021C37C File Offset: 0x0021A57C
		// (set) Token: 0x06005209 RID: 21001 RVA: 0x0021C389 File Offset: 0x0021A589
		[o_00__("1866")]
		public string EditMask
		{
			get
			{
				return this.O0.__O_ooo..EditMask;
			}
			set
			{
				this.O0.__O_ooo..EditMask = value;
			}
		}

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x0600520A RID: 21002 RVA: 0x0021C397 File Offset: 0x0021A597
		// (set) Token: 0x0600520B RID: 21003 RVA: 0x0021C3A4 File Offset: 0x0021A5A4
		[o_00__("1867")]
		public string FormatString
		{
			get
			{
				return this.O0.__O_ooo..CustomFormat;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = this.O0.__O_ooo.;
				}
				this.O0.__O_ooo..CustomFormat = value;
				this.O0.__O_ooo..EditFormat.CustomFormat = null;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O0.__O_ooo..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O0.__O_ooo..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x0600520C RID: 21004 RVA: 0x0021C40C File Offset: 0x0021A60C
		// (set) Token: 0x0600520D RID: 21005 RVA: 0x0021C419 File Offset: 0x0021A619
		public bool TrimStart
		{
			get
			{
				return this.O0.__O_ooo..TrimStart;
			}
			set
			{
				this.O0.__O_ooo..TrimStart = value;
			}
		}

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x0600520E RID: 21006 RVA: 0x0021C427 File Offset: 0x0021A627
		// (set) Token: 0x0600520F RID: 21007 RVA: 0x0021C434 File Offset: 0x0021A634
		public bool TrimEnd
		{
			get
			{
				return this.O0.__O_ooo..TrimStart;
			}
			set
			{
				this.O0.__O_ooo..TrimEnd = value;
			}
		}

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06005210 RID: 21008 RVA: 0x0021C442 File Offset: 0x0021A642
		// (set) Token: 0x06005211 RID: 21009 RVA: 0x0021C44F File Offset: 0x0021A64F
		[o_00__("0720")]
		public override Color BackColor
		{
			get
			{
				return this.O0.__O_ooo..BackColor;
			}
			set
			{
				this.O0.__O_ooo..BackColor = value;
			}
		}

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x0021C45D File Offset: 0x0021A65D
		// (set) Token: 0x06005213 RID: 21011 RVA: 0x0021C46A File Offset: 0x0021A66A
		[o_00__("0721")]
		public override Color ForeColor
		{
			get
			{
				return this.O0.__O_ooo..ForeColor;
			}
			set
			{
				this.O0.__O_ooo..ForeColor = value;
			}
		}

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x0021C478 File Offset: 0x0021A678
		// (set) Token: 0x06005215 RID: 21013 RVA: 0x0021C485 File Offset: 0x0021A685
		[o_00__("0740")]
		public string SelectedText
		{
			get
			{
				return this.O0.__O_ooo..SelectedText;
			}
			set
			{
				this.O0.__O_ooo..SelectedText = value;
			}
		}

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x0021C493 File Offset: 0x0021A693
		// (set) Token: 0x06005217 RID: 21015 RVA: 0x0021C4A0 File Offset: 0x0021A6A0
		public int SelectionStart
		{
			get
			{
				return this.O0.__O_ooo..SelectionStart;
			}
			set
			{
				this.O0.__O_ooo..SelectionStart = value;
			}
		}

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x0021C4AE File Offset: 0x0021A6AE
		// (set) Token: 0x06005219 RID: 21017 RVA: 0x0021C4BB File Offset: 0x0021A6BB
		public int SelectionLength
		{
			get
			{
				return this.O0.__O_ooo..SelectionLength;
			}
			set
			{
				this.O0.__O_ooo..SelectionLength = value;
			}
		}

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x0600521A RID: 21018 RVA: 0x0021C4C9 File Offset: 0x0021A6C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string[] Lines
		{
			get
			{
				return this.O0.__O_ooo..Lines;
			}
		}

		// Token: 0x0600521B RID: 21019 RVA: 0x0021C4D6 File Offset: 0x0021A6D6
		public void SelectAll()
		{
			this.O0.__O_ooo..SelectAll();
		}

		// Token: 0x0600521C RID: 21020 RVA: 0x0021C4E3 File Offset: 0x0021A6E3
		public void Copy()
		{
			this.O0.__O_ooo..Copy();
		}

		// Token: 0x0600521D RID: 21021 RVA: 0x0021C4F0 File Offset: 0x0021A6F0
		public void Cut()
		{
			this.O0.__O_ooo..Cut();
		}

		// Token: 0x0600521E RID: 21022 RVA: 0x0021C4FD File Offset: 0x0021A6FD
		public void Paste()
		{
			this.O0.__O_ooo..Paste();
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x0021C50A File Offset: 0x0021A70A
		public void Undo()
		{
			this.O0.__O_ooo..Undo();
		}

		// Token: 0x06005220 RID: 21024 RVA: 0x0021C517 File Offset: 0x0021A717
		public void ResetText()
		{
			this.O0.__O_ooo..ResetText();
		}

		// Token: 0x06005221 RID: 21025 RVA: 0x0021C524 File Offset: 0x0021A724
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void CloseDropdown()
		{
			this.O0.__O_ooo..CloseDropDown();
		}

		// Token: 0x06005222 RID: 21026 RVA: 0x0021C531 File Offset: 0x0021A731
		public void CloseDropdown(bool doPost)
		{
			this.O0.__O_ooo..CloseDropDown(doPost);
		}

		// Token: 0x06005223 RID: 21027 RVA: 0x0021C53F File Offset: 0x0021A73F
		public void OpenDropDown()
		{
			this.O0.__O_ooo..OpenDropDown();
		}

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06005224 RID: 21028 RVA: 0x0021C54C File Offset: 0x0021A74C
		public bool DroppedDown
		{
			get
			{
				return this.O0.__O_ooo..DroppedDown;
			}
		}

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06005225 RID: 21029 RVA: 0x0021C559 File Offset: 0x0021A759
		// (set) Token: 0x06005226 RID: 21030 RVA: 0x0021C566 File Offset: 0x0021A766
		public bool AllowEditValue
		{
			get
			{
				return this.O0.__O_ooo..o.0O.();
			}
			set
			{
				this.O0.__O_ooo..OoOOo0OO.0_oO.(value);
			}
		}

		// Token: 0x06005227 RID: 21031 RVA: 0x0021C574 File Offset: 0x0021A774
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021CB RID: 8651
		private new OoOO_O__oo <<EMPTY_NAME>>;

		// Token: 0x040021CC RID: 8652
		private new string <<EMPTY_NAME>>;
	}
}
