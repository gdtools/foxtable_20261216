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
	// Token: 0x0200051C RID: 1308
	[ComVisible(true)]
	public class NumericComboBox : Control, O_OooOo0_
	{
		// Token: 0x06005595 RID: 21909 RVA: 0x002221A8 File Offset: 0x002203A8
		internal NumericComboBox(ooOo_ A_0) : base(A_0, ControlTypeEnum.NumericComboBox)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06005596 RID: 21910 RVA: 0x002221B9 File Offset: 0x002203B9
		// (set) Token: 0x06005597 RID: 21911 RVA: 0x002221C6 File Offset: 0x002203C6
		public string Text
		{
			get
			{
				return this.O0__o00_0_.0_..Text;
			}
			set
			{
				this.O0__o00_0_.0_..Value = value;
			}
		}

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06005598 RID: 21912 RVA: 0x002221D4 File Offset: 0x002203D4
		// (set) Token: 0x06005599 RID: 21913 RVA: 0x002221E1 File Offset: 0x002203E1
		public object Value
		{
			get
			{
				return this.O0__o00_0_.0_..Value;
			}
			set
			{
				this.O0__o00_0_.0_..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x0600559A RID: 21914 RVA: 0x002221F4 File Offset: 0x002203F4
		// (set) Token: 0x0600559B RID: 21915 RVA: 0x00222201 File Offset: 0x00220401
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0__o00_0_.0_..OO0o_.o__O_0.();
			}
			set
			{
				this.O0__o00_0_.0_..OO0o_.o__O_0.(value);
			}
		}

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600559C RID: 21916 RVA: 0x0022220F File Offset: 0x0022040F
		// (set) Token: 0x0600559D RID: 21917 RVA: 0x00222218 File Offset: 0x00220418
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O0__o00_0_.0_..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.NumericComboBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0__o00_0_.0_..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							if (binding != null)
							{
								this.O0__o00_0_.0_..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x0600559E RID: 21918 RVA: 0x002222F4 File Offset: 0x002204F4
		// (set) Token: 0x0600559F RID: 21919 RVA: 0x00222302 File Offset: 0x00220502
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

		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x060055A0 RID: 21920 RVA: 0x00222304 File Offset: 0x00220504
		// (set) Token: 0x060055A1 RID: 21921 RVA: 0x00222311 File Offset: 0x00220511
		[o_00__("1861")]
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O0__o00_0_.0_..TextAlign;
			}
			set
			{
				this.O0__o00_0_.0_..TextAlign = value;
			}
		}

		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x060055A2 RID: 21922 RVA: 0x0022231F File Offset: 0x0022051F
		// (set) Token: 0x060055A3 RID: 21923 RVA: 0x0022232C File Offset: 0x0022052C
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0__o00_0_.0_..BorderStyle;
			}
			set
			{
				this.O0__o00_0_.0_..BorderStyle = value;
			}
		}

		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060055A4 RID: 21924 RVA: 0x0022233A File Offset: 0x0022053A
		// (set) Token: 0x060055A5 RID: 21925 RVA: 0x00222347 File Offset: 0x00220547
		public Color BorderColor
		{
			get
			{
				return this.O0__o00_0_.0_..BorderColor;
			}
			set
			{
				this.O0__o00_0_.0_..BorderColor = value;
			}
		}

		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060055A6 RID: 21926 RVA: 0x00222355 File Offset: 0x00220555
		// (set) Token: 0x060055A7 RID: 21927 RVA: 0x00222362 File Offset: 0x00220562
		[EditorBrowsable(EditorBrowsableState.Never)]
		public char PasswordChar
		{
			get
			{
				return this.O0__o00_0_.0_..PasswordChar;
			}
			set
			{
				this.O0__o00_0_.0_..PasswordChar = value;
			}
		}

		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060055A8 RID: 21928 RVA: 0x00222370 File Offset: 0x00220570
		// (set) Token: 0x060055A9 RID: 21929 RVA: 0x00222384 File Offset: 0x00220584
		[o_00__("1873")]
		public string FormatString
		{
			get
			{
				return this.O0__o00_0_.0_..DisplayFormat.CustomFormat;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					value = this.O0__o00_0_.0_.;
				}
				this.O0__o00_0_.0_..DisplayFormat.CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.O0__o00_0_.0_..DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.O0__o00_0_.0_..DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x060055AA RID: 21930 RVA: 0x002223EA File Offset: 0x002205EA
		// (set) Token: 0x060055AB RID: 21931 RVA: 0x002223F7 File Offset: 0x002205F7
		public bool ShowUpDownButtons
		{
			get
			{
				return this.O0__o00_0_.0_..ShowUpDownButtons;
			}
			set
			{
				this.O0__o00_0_.0_..ShowUpDownButtons = value;
			}
		}

		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x060055AC RID: 21932 RVA: 0x00222405 File Offset: 0x00220605
		// (set) Token: 0x060055AD RID: 21933 RVA: 0x00222412 File Offset: 0x00220612
		public bool ShowDropDownButton
		{
			get
			{
				return this.O0__o00_0_.0_..ShowDropDownButton;
			}
			set
			{
				this.O0__o00_0_.0_..ShowDropDownButton = value;
			}
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x060055AE RID: 21934 RVA: 0x00222420 File Offset: 0x00220620
		// (set) Token: 0x060055AF RID: 21935 RVA: 0x0022245E File Offset: 0x0022065E
		public double Increment
		{
			get
			{
				double result;
				if (this.O0__o00_0_.0_..Increment != null)
				{
					result = (double)Convert.ToInt32(RuntimeHelpers.GetObjectValue(this.O0__o00_0_.0_..Increment));
				}
				else
				{
					result = 0.0;
				}
				return result;
			}
			set
			{
				this.O0__o00_0_.0_..Increment = value;
			}
		}

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060055B0 RID: 21936 RVA: 0x00222471 File Offset: 0x00220671
		// (set) Token: 0x060055B1 RID: 21937 RVA: 0x0022247E File Offset: 0x0022067E
		public override Color BackColor
		{
			get
			{
				return this.O0__o00_0_.0_..BackColor;
			}
			set
			{
				this.O0__o00_0_.0_..BackColor = value;
			}
		}

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x060055B2 RID: 21938 RVA: 0x0022248C File Offset: 0x0022068C
		// (set) Token: 0x060055B3 RID: 21939 RVA: 0x00222499 File Offset: 0x00220699
		public override Color ForeColor
		{
			get
			{
				return this.O0__o00_0_.0_..ForeColor;
			}
			set
			{
				this.O0__o00_0_.0_..ForeColor = value;
				this.O0__o00_0_.0_..NegativeForeColor = value;
			}
		}

		// Token: 0x060055B4 RID: 21940 RVA: 0x002224B3 File Offset: 0x002206B3
		public void SelectAll()
		{
			this.O0__o00_0_.0_..SelectAll();
		}

		// Token: 0x060055B5 RID: 21941 RVA: 0x002224C0 File Offset: 0x002206C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400221C RID: 8732
		private ooOo_ <<EMPTY_NAME>>;

		// Token: 0x0400221D RID: 8733
		private string <<EMPTY_NAME>>;
	}
}
