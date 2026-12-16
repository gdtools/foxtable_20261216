using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 颜色选择框
	/// </summary>
	// Token: 0x02000503 RID: 1283
	[o_00__("3105")]
	[ComVisible(true)]
	public class ColorPicker : Control, O_OooOo0_
	{
		// Token: 0x060053F0 RID: 21488 RVA: 0x00256F23 File Offset: 0x00255123
		public ColorPicker(o_O00O____o0_ A_0) : base(A_0, ControlTypeEnum.ColorPicker)
		{
			this.O0_.__0o. = A_0;
		}

		/// <summary>
		/// 颜色
		/// </summary>
		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x060053F1 RID: 21489 RVA: 0x00256F35 File Offset: 0x00255135
		// (set) Token: 0x060053F2 RID: 21490 RVA: 0x00256F42 File Offset: 0x00255142
		public Color Color
		{
			get
			{
				return this.O0_.__0o..Color;
			}
			set
			{
				this.O0_.__0o..Color = value;
			}
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x060053F3 RID: 21491 RVA: 0x00256F50 File Offset: 0x00255150
		public string Text
		{
			get
			{
				return this.O0_.__0o..Text;
			}
		}

		/// <summary>
		/// 颜色
		/// </summary>
		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x060053F4 RID: 21492 RVA: 0x00256F5D File Offset: 0x0025515D
		// (set) Token: 0x060053F5 RID: 21493 RVA: 0x00256F6A File Offset: 0x0025516A
		public Color Value
		{
			get
			{
				return this.O0_.__0o..Color;
			}
			set
			{
				this.O0_.__0o..Color = value;
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x060053F6 RID: 21494 RVA: 0x00256F78 File Offset: 0x00255178
		// (set) Token: 0x060053F7 RID: 21495 RVA: 0x00256F85 File Offset: 0x00255185
		public virtual BooleanEnum ReadOnly
		{
			get
			{
				return this.O0_.__0o..o._0_0.();
			}
			set
			{
				this.O0_.__0o..o._0_0.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060053F8 RID: 21496 RVA: 0x00256F93 File Offset: 0x00255193
		// (set) Token: 0x060053F9 RID: 21497 RVA: 0x00256F9C File Offset: 0x0025519C
		[o_00__("1860")]
		public virtual string BindingField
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
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ColorPicker, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O0_.__0o..DataBindings.Add("Value2", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value2", value);
							if (binding != null)
							{
								this.O0_.__0o..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x060053FA RID: 21498 RVA: 0x00257074 File Offset: 0x00255274
		// (set) Token: 0x060053FB RID: 21499 RVA: 0x00257082 File Offset: 0x00255282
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
		/// 边框样式
		/// </summary>
		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x060053FC RID: 21500 RVA: 0x00257084 File Offset: 0x00255284
		// (set) Token: 0x060053FD RID: 21501 RVA: 0x00257091 File Offset: 0x00255291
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

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x060053FE RID: 21502 RVA: 0x0025709F File Offset: 0x0025529F
		// (set) Token: 0x060053FF RID: 21503 RVA: 0x002570AC File Offset: 0x002552AC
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

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06005400 RID: 21504 RVA: 0x002570BA File Offset: 0x002552BA
		// (set) Token: 0x06005401 RID: 21505 RVA: 0x002570C7 File Offset: 0x002552C7
		public virtual Color BackColor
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

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06005402 RID: 21506 RVA: 0x002570D5 File Offset: 0x002552D5
		// (set) Token: 0x06005403 RID: 21507 RVA: 0x002570E2 File Offset: 0x002552E2
		public virtual Color ForeColor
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

		// Token: 0x06005404 RID: 21508 RVA: 0x002570F0 File Offset: 0x002552F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022B0 RID: 8880
		private new o_O00O____o0_ <<EMPTY_NAME>>;
	}
}
