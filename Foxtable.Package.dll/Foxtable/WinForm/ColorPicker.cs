using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F0 RID: 1264
	[o_00__("3105")]
	[ComVisible(true)]
	public class ColorPicker : Control, O_OooOo0_
	{
		// Token: 0x06005106 RID: 20742 RVA: 0x0021A06B File Offset: 0x0021826B
		public ColorPicker(o_O00O____o0_ A_0) : base(A_0, ControlTypeEnum.ColorPicker)
		{
			this.O0_.__0o. = A_0;
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x06005107 RID: 20743 RVA: 0x0021A07D File Offset: 0x0021827D
		// (set) Token: 0x06005108 RID: 20744 RVA: 0x0021A08A File Offset: 0x0021828A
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

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06005109 RID: 20745 RVA: 0x0021A098 File Offset: 0x00218298
		public string Text
		{
			get
			{
				return this.O0_.__0o..Text;
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x0600510A RID: 20746 RVA: 0x0021A0A5 File Offset: 0x002182A5
		// (set) Token: 0x0600510B RID: 20747 RVA: 0x0021A0B2 File Offset: 0x002182B2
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

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x0600510C RID: 20748 RVA: 0x0021A0C0 File Offset: 0x002182C0
		// (set) Token: 0x0600510D RID: 20749 RVA: 0x0021A0CD File Offset: 0x002182CD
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

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x0600510E RID: 20750 RVA: 0x0021A0DB File Offset: 0x002182DB
		// (set) Token: 0x0600510F RID: 20751 RVA: 0x0021A0E4 File Offset: 0x002182E4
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

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06005110 RID: 20752 RVA: 0x0021A1BC File Offset: 0x002183BC
		// (set) Token: 0x06005111 RID: 20753 RVA: 0x0021A1CA File Offset: 0x002183CA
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

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x06005112 RID: 20754 RVA: 0x0021A1CC File Offset: 0x002183CC
		// (set) Token: 0x06005113 RID: 20755 RVA: 0x0021A1D9 File Offset: 0x002183D9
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

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x06005114 RID: 20756 RVA: 0x0021A1E7 File Offset: 0x002183E7
		// (set) Token: 0x06005115 RID: 20757 RVA: 0x0021A1F4 File Offset: 0x002183F4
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

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x06005116 RID: 20758 RVA: 0x0021A202 File Offset: 0x00218402
		// (set) Token: 0x06005117 RID: 20759 RVA: 0x0021A20F File Offset: 0x0021840F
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

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06005118 RID: 20760 RVA: 0x0021A21D File Offset: 0x0021841D
		// (set) Token: 0x06005119 RID: 20761 RVA: 0x0021A22A File Offset: 0x0021842A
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

		// Token: 0x0600511A RID: 20762 RVA: 0x0021A238 File Offset: 0x00218438
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021BE RID: 8638
		private new o_O00O____o0_ <<EMPTY_NAME>>;
	}
}
