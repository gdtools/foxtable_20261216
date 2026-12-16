using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200050A RID: 1290
	[ComVisible(true)]
	public class ColorLabel : Control, O_OooOo0_
	{
		// Token: 0x06005464 RID: 21604 RVA: 0x0021FA31 File Offset: 0x0021DC31
		internal ColorLabel(CustomColorLabel A_0) : base(A_0, ControlTypeEnum.ColorLabel)
		{
			this.OO_Oo0o.o_o. = A_0;
		}

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x06005465 RID: 21605 RVA: 0x0021FA43 File Offset: 0x0021DC43
		// (set) Token: 0x06005466 RID: 21606 RVA: 0x0021FA4C File Offset: 0x0021DC4C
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

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x06005467 RID: 21607 RVA: 0x0021FB22 File Offset: 0x0021DD22
		// (set) Token: 0x06005468 RID: 21608 RVA: 0x0021FB2F File Offset: 0x0021DD2F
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

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x06005469 RID: 21609 RVA: 0x0021FB42 File Offset: 0x0021DD42
		// (set) Token: 0x0600546A RID: 21610 RVA: 0x0021FB4F File Offset: 0x0021DD4F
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

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x0600546B RID: 21611 RVA: 0x0021FB5D File Offset: 0x0021DD5D
		// (set) Token: 0x0600546C RID: 21612 RVA: 0x0021FB6A File Offset: 0x0021DD6A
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

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x0021FB78 File Offset: 0x0021DD78
		// (set) Token: 0x0600546E RID: 21614 RVA: 0x0021FB85 File Offset: 0x0021DD85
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

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x0600546F RID: 21615 RVA: 0x0021FB93 File Offset: 0x0021DD93
		// (set) Token: 0x06005470 RID: 21616 RVA: 0x0021FBA0 File Offset: 0x0021DDA0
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

		// Token: 0x06005471 RID: 21617 RVA: 0x0021FBAE File Offset: 0x0021DDAE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021E1 RID: 8673
		private CustomColorLabel <<EMPTY_NAME>>;
	}
}
