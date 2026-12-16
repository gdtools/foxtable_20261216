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
	/// 字体选择框
	/// </summary>
	// Token: 0x02000508 RID: 1288
	[ComVisible(true)]
	[o_00__("3104")]
	public class FontPicker : Control, O_OooOo0_
	{
		// Token: 0x06005411 RID: 21521 RVA: 0x002574F6 File Offset: 0x002556F6
		public FontPicker(o00 A_0) : base(A_0, ControlTypeEnum.FontPicker)
		{
			this.ooO_O0.OOOoo_. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06005412 RID: 21522 RVA: 0x00257508 File Offset: 0x00255708
		public string Text
		{
			get
			{
				return this.ooO_O0.OOOoo_..Text;
			}
		}

		/// <summary>
		/// 返回或设置字体名称
		/// </summary>
		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06005413 RID: 21523 RVA: 0x00257515 File Offset: 0x00255715
		// (set) Token: 0x06005414 RID: 21524 RVA: 0x00257522 File Offset: 0x00255722
		public object Value
		{
			get
			{
				return this.ooO_O0.OOOoo_..Value;
			}
			set
			{
				this.ooO_O0.OOOoo_..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06005415 RID: 21525 RVA: 0x00257535 File Offset: 0x00255735
		// (set) Token: 0x06005416 RID: 21526 RVA: 0x00257542 File Offset: 0x00255742
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.ooO_O0.OOOoo_..oOOO_00_0.0o.();
			}
			set
			{
				this.ooO_O0.OOOoo_..oOOO_00_0.0o.(value);
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06005417 RID: 21527 RVA: 0x00257550 File Offset: 0x00255750
		// (set) Token: 0x06005418 RID: 21528 RVA: 0x00257558 File Offset: 0x00255758
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.ooO_O0.OOOoo_..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.FontPicker, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.ooO_O0.OOOoo_..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.ooO_O0.OOOoo_..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06005419 RID: 21529 RVA: 0x00257630 File Offset: 0x00255830
		// (set) Token: 0x0600541A RID: 21530 RVA: 0x0025763E File Offset: 0x0025583E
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
		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x0600541B RID: 21531 RVA: 0x00257640 File Offset: 0x00255840
		// (set) Token: 0x0600541C RID: 21532 RVA: 0x0025764D File Offset: 0x0025584D
		public BorderStyle BorderStyle
		{
			get
			{
				return this.ooO_O0.OOOoo_..BorderStyle;
			}
			set
			{
				this.ooO_O0.OOOoo_..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x0600541D RID: 21533 RVA: 0x0025765B File Offset: 0x0025585B
		// (set) Token: 0x0600541E RID: 21534 RVA: 0x00257668 File Offset: 0x00255868
		public Color BorderColor
		{
			get
			{
				return this.ooO_O0.OOOoo_..BorderColor;
			}
			set
			{
				this.ooO_O0.OOOoo_..BorderColor = value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x0600541F RID: 21535 RVA: 0x00257676 File Offset: 0x00255876
		// (set) Token: 0x06005420 RID: 21536 RVA: 0x00257683 File Offset: 0x00255883
		public override Color BackColor
		{
			get
			{
				return this.ooO_O0.OOOoo_..BackColor;
			}
			set
			{
				this.ooO_O0.OOOoo_..BackColor = value;
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x06005421 RID: 21537 RVA: 0x00257691 File Offset: 0x00255891
		// (set) Token: 0x06005422 RID: 21538 RVA: 0x0025769E File Offset: 0x0025589E
		public override Color ForeColor
		{
			get
			{
				return this.ooO_O0.OOOoo_..ForeColor;
			}
			set
			{
				this.ooO_O0.OOOoo_..ForeColor = value;
			}
		}

		// Token: 0x06005423 RID: 21539 RVA: 0x002576AC File Offset: 0x002558AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022B5 RID: 8885
		private o00 <<EMPTY_NAME>>;
	}
}
