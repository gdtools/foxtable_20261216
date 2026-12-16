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
	/// 数值输入组合框
	/// </summary>
	// Token: 0x0200052F RID: 1327
	[ComVisible(true)]
	public class NumericComboBox : Control, O_OooOo0_
	{
		// Token: 0x0600587F RID: 22655 RVA: 0x0025F060 File Offset: 0x0025D260
		internal NumericComboBox(ooOo_ A_0) : base(A_0, ControlTypeEnum.NumericComboBox)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x17001489 RID: 5257
		// (get) Token: 0x06005880 RID: 22656 RVA: 0x0025F071 File Offset: 0x0025D271
		// (set) Token: 0x06005881 RID: 22657 RVA: 0x0025F07E File Offset: 0x0025D27E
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

		/// <summary>
		/// 返回或设置输入框的值
		/// </summary>
		// Token: 0x1700148A RID: 5258
		// (get) Token: 0x06005882 RID: 22658 RVA: 0x0025F08C File Offset: 0x0025D28C
		// (set) Token: 0x06005883 RID: 22659 RVA: 0x0025F099 File Offset: 0x0025D299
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

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x06005884 RID: 22660 RVA: 0x0025F0AC File Offset: 0x0025D2AC
		// (set) Token: 0x06005885 RID: 22661 RVA: 0x0025F0B9 File Offset: 0x0025D2B9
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

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x06005886 RID: 22662 RVA: 0x0025F0C7 File Offset: 0x0025D2C7
		// (set) Token: 0x06005887 RID: 22663 RVA: 0x0025F0D0 File Offset: 0x0025D2D0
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

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x06005888 RID: 22664 RVA: 0x0025F1AC File Offset: 0x0025D3AC
		// (set) Token: 0x06005889 RID: 22665 RVA: 0x0025F1BA File Offset: 0x0025D3BA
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
		/// 文本对齐方式
		/// </summary>
		// Token: 0x1700148E RID: 5262
		// (get) Token: 0x0600588A RID: 22666 RVA: 0x0025F1BC File Offset: 0x0025D3BC
		// (set) Token: 0x0600588B RID: 22667 RVA: 0x0025F1C9 File Offset: 0x0025D3C9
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

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x1700148F RID: 5263
		// (get) Token: 0x0600588C RID: 22668 RVA: 0x0025F1D7 File Offset: 0x0025D3D7
		// (set) Token: 0x0600588D RID: 22669 RVA: 0x0025F1E4 File Offset: 0x0025D3E4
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

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x0600588E RID: 22670 RVA: 0x0025F1F2 File Offset: 0x0025D3F2
		// (set) Token: 0x0600588F RID: 22671 RVA: 0x0025F1FF File Offset: 0x0025D3FF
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

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06005890 RID: 22672 RVA: 0x0025F20D File Offset: 0x0025D40D
		// (set) Token: 0x06005891 RID: 22673 RVA: 0x0025F21A File Offset: 0x0025D41A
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

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x06005892 RID: 22674 RVA: 0x0025F228 File Offset: 0x0025D428
		// (set) Token: 0x06005893 RID: 22675 RVA: 0x0025F23C File Offset: 0x0025D43C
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

		/// <summary>
		/// 是否显示数值输入框的上下微调按钮
		/// </summary>
		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x06005894 RID: 22676 RVA: 0x0025F2A2 File Offset: 0x0025D4A2
		// (set) Token: 0x06005895 RID: 22677 RVA: 0x0025F2AF File Offset: 0x0025D4AF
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

		/// <summary>
		/// 是否显示数值输入框的下拉计算器按钮
		/// </summary>
		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x06005896 RID: 22678 RVA: 0x0025F2BD File Offset: 0x0025D4BD
		// (set) Token: 0x06005897 RID: 22679 RVA: 0x0025F2CA File Offset: 0x0025D4CA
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

		/// <summary>
		/// 置单击上下微调按钮的时候，数值改变的幅度
		/// </summary>
		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x06005898 RID: 22680 RVA: 0x0025F2D8 File Offset: 0x0025D4D8
		// (set) Token: 0x06005899 RID: 22681 RVA: 0x0025F316 File Offset: 0x0025D516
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

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x0600589A RID: 22682 RVA: 0x0025F329 File Offset: 0x0025D529
		// (set) Token: 0x0600589B RID: 22683 RVA: 0x0025F336 File Offset: 0x0025D536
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

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x0600589C RID: 22684 RVA: 0x0025F344 File Offset: 0x0025D544
		// (set) Token: 0x0600589D RID: 22685 RVA: 0x0025F351 File Offset: 0x0025D551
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

		/// <summary>
		/// 选定输入框中的全部内容
		/// </summary>
		// Token: 0x0600589E RID: 22686 RVA: 0x0025F36B File Offset: 0x0025D56B
		public void SelectAll()
		{
			this.O0__o00_0_.0_..SelectAll();
		}

		// Token: 0x0600589F RID: 22687 RVA: 0x0025F378 File Offset: 0x0025D578
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400230E RID: 8974
		private ooOo_ <<EMPTY_NAME>>;

		// Token: 0x0400230F RID: 8975
		private string <<EMPTY_NAME>>;
	}
}
