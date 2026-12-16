using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 颜色标签
	/// </summary>
	// Token: 0x0200051D RID: 1309
	[ComVisible(true)]
	public class ColorLabel : Control, O_OooOo0_
	{
		// Token: 0x0600574E RID: 22350 RVA: 0x0025C8E9 File Offset: 0x0025AAE9
		internal ColorLabel(CustomColorLabel A_0) : base(A_0, ControlTypeEnum.ColorLabel)
		{
			this.OO_Oo0o.o_o. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x0600574F RID: 22351 RVA: 0x0025C8FB File Offset: 0x0025AAFB
		// (set) Token: 0x06005750 RID: 22352 RVA: 0x0025C904 File Offset: 0x0025AB04
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.OO_Oo0o.o_o..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ColorLabel, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.OO_Oo0o.o_o..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.OO_Oo0o.o_o..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 返回或者设置ColorLabel的颜色
		/// </summary>
		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06005751 RID: 22353 RVA: 0x0025C9DA File Offset: 0x0025ABDA
		// (set) Token: 0x06005752 RID: 22354 RVA: 0x0025C9E7 File Offset: 0x0025ABE7
		[o_00__("0789")]
		public object Value
		{
			get
			{
				return this.OO_Oo0o.o_o..Value;
			}
			set
			{
				this.OO_Oo0o.o_o..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		/// <summary>
		/// 返回或者设置ColorLabel的颜色
		/// </summary>
		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06005753 RID: 22355 RVA: 0x0025C9FA File Offset: 0x0025ABFA
		// (set) Token: 0x06005754 RID: 22356 RVA: 0x0025CA07 File Offset: 0x0025AC07
		[o_00__("0790")]
		public Color Color
		{
			get
			{
				return this.OO_Oo0o.o_o..BackColor;
			}
			set
			{
				this.OO_Oo0o.o_o..BackColor = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06005755 RID: 22357 RVA: 0x0025CA15 File Offset: 0x0025AC15
		// (set) Token: 0x06005756 RID: 22358 RVA: 0x0025CA22 File Offset: 0x0025AC22
		public BorderStyle BorderStyle
		{
			get
			{
				return this.OO_Oo0o.o_o..BorderStyle;
			}
			set
			{
				this.OO_Oo0o.o_o..BorderStyle = value;
			}
		}

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06005757 RID: 22359 RVA: 0x0025CA30 File Offset: 0x0025AC30
		// (set) Token: 0x06005758 RID: 22360 RVA: 0x0025CA3D File Offset: 0x0025AC3D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.OO_Oo0o.o_o..TextAlign;
			}
			set
			{
				this.OO_Oo0o.o_o..TextAlign = value;
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06005759 RID: 22361 RVA: 0x0025CA4B File Offset: 0x0025AC4B
		// (set) Token: 0x0600575A RID: 22362 RVA: 0x0025CA58 File Offset: 0x0025AC58
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.OO_Oo0o.o_o..ReadOnly;
			}
			set
			{
				this.OO_Oo0o.o_o..ReadOnly = value;
			}
		}

		// Token: 0x0600575B RID: 22363 RVA: 0x0025CA66 File Offset: 0x0025AC66
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022D3 RID: 8915
		private CustomColorLabel <<EMPTY_NAME>>;
	}
}
