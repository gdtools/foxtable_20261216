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
	// Token: 0x0200050C RID: 1292
	[ComVisible(true)]
	public class DateTimePicker : Control, O_OooOo0_
	{
		// Token: 0x060054CA RID: 21706 RVA: 0x002204FE File Offset: 0x0021E6FE
		internal DateTimePicker(o0O0o0Oo A_0) : base(A_0, ControlTypeEnum.DateTimePicker)
		{
			this.O0.__O_ooo. = A_0;
		}

		// Token: 0x1700142B RID: 5163
		// (get) Token: 0x060054CB RID: 21707 RVA: 0x0022050F File Offset: 0x0021E70F
		// (set) Token: 0x060054CC RID: 21708 RVA: 0x0022051C File Offset: 0x0021E71C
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

		// Token: 0x1700142C RID: 5164
		// (get) Token: 0x060054CD RID: 21709 RVA: 0x0022052A File Offset: 0x0021E72A
		// (set) Token: 0x060054CE RID: 21710 RVA: 0x00220538 File Offset: 0x0021E738
		public object Value
		{
			get
			{
				return this.O0.__O_ooo..Value;
			}
			set
			{
				if (value == null)
				{
					this.O0.__O_ooo..Value = null;
					return;
				}
				if (Operators.CompareString(value.ToString(), "0:00:00", true) == 0)
				{
					this.O0.__O_ooo..Value = null;
					return;
				}
				this.O0.__O_ooo..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x1700142D RID: 5165
		// (get) Token: 0x060054CF RID: 21711 RVA: 0x00220586 File Offset: 0x0021E786
		// (set) Token: 0x060054D0 RID: 21712 RVA: 0x00220593 File Offset: 0x0021E793
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O0.__O_ooo..o_o.O.();
			}
			set
			{
				this.O0.__O_ooo..O0O.Oo0oO0o.(value);
			}
		}

		// Token: 0x1700142E RID: 5166
		// (get) Token: 0x060054D1 RID: 21713 RVA: 0x002205A1 File Offset: 0x0021E7A1
		// (set) Token: 0x060054D2 RID: 21714 RVA: 0x002205AC File Offset: 0x0021E7AC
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
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.DateTimePicker, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0.__O_ooo..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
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
							}
						}
					}
				}
			}
		}

		// Token: 0x1700142F RID: 5167
		// (get) Token: 0x060054D3 RID: 21715 RVA: 0x00220688 File Offset: 0x0021E888
		// (set) Token: 0x060054D4 RID: 21716 RVA: 0x00220696 File Offset: 0x0021E896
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

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x060054D5 RID: 21717 RVA: 0x00220698 File Offset: 0x0021E898
		// (set) Token: 0x060054D6 RID: 21718 RVA: 0x002206A5 File Offset: 0x0021E8A5
		[o_00__("2033")]
		public DateTimeFormatEnum DateTimeFormat
		{
			get
			{
				return this.O0.__O_ooo..o_o.O.();
			}
			set
			{
				this.O0.__O_ooo..O0O.Oo0oO0o.(value);
			}
		}

		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060054D7 RID: 21719 RVA: 0x002206B3 File Offset: 0x0021E8B3
		// (set) Token: 0x060054D8 RID: 21720 RVA: 0x002206C0 File Offset: 0x0021E8C0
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

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060054D9 RID: 21721 RVA: 0x002206CE File Offset: 0x0021E8CE
		// (set) Token: 0x060054DA RID: 21722 RVA: 0x002206DB File Offset: 0x0021E8DB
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

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060054DB RID: 21723 RVA: 0x002206E9 File Offset: 0x0021E8E9
		// (set) Token: 0x060054DC RID: 21724 RVA: 0x002206F6 File Offset: 0x0021E8F6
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

		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060054DD RID: 21725 RVA: 0x00220704 File Offset: 0x0021E904
		// (set) Token: 0x060054DE RID: 21726 RVA: 0x00220711 File Offset: 0x0021E911
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060054DF RID: 21727 RVA: 0x0022071F File Offset: 0x0021E91F
		// (set) Token: 0x060054E0 RID: 21728 RVA: 0x0022072C File Offset: 0x0021E92C
		public bool ShowWeekNumbers
		{
			get
			{
				return this.O0.__O_ooo..o_o.O.();
			}
			set
			{
				this.O0.__O_ooo..oO0_____oO.o_0.(value);
			}
		}

		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060054E1 RID: 21729 RVA: 0x0022073A File Offset: 0x0021E93A
		// (set) Token: 0x060054E2 RID: 21730 RVA: 0x00220747 File Offset: 0x0021E947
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

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060054E3 RID: 21731 RVA: 0x00220755 File Offset: 0x0021E955
		// (set) Token: 0x060054E4 RID: 21732 RVA: 0x00220762 File Offset: 0x0021E962
		public Size CalendarDimensions
		{
			get
			{
				return this.O0.__O_ooo..o_o.O.();
			}
			set
			{
				this.O0.__O_ooo..O0O.Oo0oO0o.(value);
			}
		}

		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060054E5 RID: 21733 RVA: 0x00220770 File Offset: 0x0021E970
		// (set) Token: 0x060054E6 RID: 21734 RVA: 0x0022077D File Offset: 0x0021E97D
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

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060054E7 RID: 21735 RVA: 0x0022078B File Offset: 0x0021E98B
		// (set) Token: 0x060054E8 RID: 21736 RVA: 0x00220798 File Offset: 0x0021E998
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

		// Token: 0x060054E9 RID: 21737 RVA: 0x002207A6 File Offset: 0x0021E9A6
		public void SelectAll()
		{
			this.O0.__O_ooo..SelectAll();
		}

		// Token: 0x060054EA RID: 21738 RVA: 0x002207B3 File Offset: 0x0021E9B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021E3 RID: 8675
		private new o0O0o0Oo <<EMPTY_NAME>>;
	}
}
