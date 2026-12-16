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
	/// <summary>
	/// 日期输入框
	/// </summary>
	// Token: 0x0200051F RID: 1311
	[ComVisible(true)]
	public class DateTimePicker : Control, O_OooOo0_
	{
		// Token: 0x060057B4 RID: 22452 RVA: 0x0025D3B6 File Offset: 0x0025B5B6
		internal DateTimePicker(o0O0o0Oo A_0) : base(A_0, ControlTypeEnum.DateTimePicker)
		{
			this.O0.__O_ooo. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x060057B5 RID: 22453 RVA: 0x0025D3C7 File Offset: 0x0025B5C7
		// (set) Token: 0x060057B6 RID: 22454 RVA: 0x0025D3D4 File Offset: 0x0025B5D4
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

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x17001431 RID: 5169
		// (get) Token: 0x060057B7 RID: 22455 RVA: 0x0025D3E2 File Offset: 0x0025B5E2
		// (set) Token: 0x060057B8 RID: 22456 RVA: 0x0025D3F0 File Offset: 0x0025B5F0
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

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060057B9 RID: 22457 RVA: 0x0025D43E File Offset: 0x0025B63E
		// (set) Token: 0x060057BA RID: 22458 RVA: 0x0025D44B File Offset: 0x0025B64B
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

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060057BB RID: 22459 RVA: 0x0025D459 File Offset: 0x0025B659
		// (set) Token: 0x060057BC RID: 22460 RVA: 0x0025D464 File Offset: 0x0025B664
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

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x17001434 RID: 5172
		// (get) Token: 0x060057BD RID: 22461 RVA: 0x0025D540 File Offset: 0x0025B740
		// (set) Token: 0x060057BE RID: 22462 RVA: 0x0025D54E File Offset: 0x0025B74E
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

		/// <summary>
		/// 设置日期时间格式
		/// </summary>
		// Token: 0x17001435 RID: 5173
		// (get) Token: 0x060057BF RID: 22463 RVA: 0x0025D550 File Offset: 0x0025B750
		// (set) Token: 0x060057C0 RID: 22464 RVA: 0x0025D55D File Offset: 0x0025B75D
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

		/// <summary>
		/// 文本对齐方式
		/// </summary>
		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060057C1 RID: 22465 RVA: 0x0025D56B File Offset: 0x0025B76B
		// (set) Token: 0x060057C2 RID: 22466 RVA: 0x0025D578 File Offset: 0x0025B778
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

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060057C3 RID: 22467 RVA: 0x0025D586 File Offset: 0x0025B786
		// (set) Token: 0x060057C4 RID: 22468 RVA: 0x0025D593 File Offset: 0x0025B793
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

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001438 RID: 5176
		// (get) Token: 0x060057C5 RID: 22469 RVA: 0x0025D5A1 File Offset: 0x0025B7A1
		// (set) Token: 0x060057C6 RID: 22470 RVA: 0x0025D5AE File Offset: 0x0025B7AE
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

		// Token: 0x17001439 RID: 5177
		// (get) Token: 0x060057C7 RID: 22471 RVA: 0x0025D5BC File Offset: 0x0025B7BC
		// (set) Token: 0x060057C8 RID: 22472 RVA: 0x0025D5C9 File Offset: 0x0025B7C9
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

		/// <summary>
		/// 是否在下拉日历中显示周数
		/// </summary>
		// Token: 0x1700143A RID: 5178
		// (get) Token: 0x060057C9 RID: 22473 RVA: 0x0025D5D7 File Offset: 0x0025B7D7
		// (set) Token: 0x060057CA RID: 22474 RVA: 0x0025D5E4 File Offset: 0x0025B7E4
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

		/// <summary>
		/// 是否显示下拉按钮
		/// </summary>
		// Token: 0x1700143B RID: 5179
		// (get) Token: 0x060057CB RID: 22475 RVA: 0x0025D5F2 File Offset: 0x0025B7F2
		// (set) Token: 0x060057CC RID: 22476 RVA: 0x0025D5FF File Offset: 0x0025B7FF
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

		/// <summary>
		/// 下拉日历维数
		/// </summary>
		// Token: 0x1700143C RID: 5180
		// (get) Token: 0x060057CD RID: 22477 RVA: 0x0025D60D File Offset: 0x0025B80D
		// (set) Token: 0x060057CE RID: 22478 RVA: 0x0025D61A File Offset: 0x0025B81A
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

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x1700143D RID: 5181
		// (get) Token: 0x060057CF RID: 22479 RVA: 0x0025D628 File Offset: 0x0025B828
		// (set) Token: 0x060057D0 RID: 22480 RVA: 0x0025D635 File Offset: 0x0025B835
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

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x1700143E RID: 5182
		// (get) Token: 0x060057D1 RID: 22481 RVA: 0x0025D643 File Offset: 0x0025B843
		// (set) Token: 0x060057D2 RID: 22482 RVA: 0x0025D650 File Offset: 0x0025B850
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

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x060057D3 RID: 22483 RVA: 0x0025D65E File Offset: 0x0025B85E
		public void SelectAll()
		{
			this.O0.__O_ooo..SelectAll();
		}

		// Token: 0x060057D4 RID: 22484 RVA: 0x0025D66B File Offset: 0x0025B86B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022D5 RID: 8917
		private new o0O0o0Oo <<EMPTY_NAME>>;
	}
}
