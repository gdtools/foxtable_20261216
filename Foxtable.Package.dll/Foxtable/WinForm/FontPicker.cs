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
	// Token: 0x020004F5 RID: 1269
	[ComVisible(true)]
	[o_00__("3104")]
	public class FontPicker : Control, O_OooOo0_
	{
		// Token: 0x06005127 RID: 20775 RVA: 0x0021A63E File Offset: 0x0021883E
		public FontPicker(o00 A_0) : base(A_0, ControlTypeEnum.FontPicker)
		{
			this.ooO_O0.OOOoo_. = A_0;
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06005128 RID: 20776 RVA: 0x0021A650 File Offset: 0x00218850
		public string Text
		{
			get
			{
				return this.ooO_O0.OOOoo_..Text;
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06005129 RID: 20777 RVA: 0x0021A65D File Offset: 0x0021885D
		// (set) Token: 0x0600512A RID: 20778 RVA: 0x0021A66A File Offset: 0x0021886A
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

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x0600512B RID: 20779 RVA: 0x0021A67D File Offset: 0x0021887D
		// (set) Token: 0x0600512C RID: 20780 RVA: 0x0021A68A File Offset: 0x0021888A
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

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x0600512D RID: 20781 RVA: 0x0021A698 File Offset: 0x00218898
		// (set) Token: 0x0600512E RID: 20782 RVA: 0x0021A6A0 File Offset: 0x002188A0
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

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x0600512F RID: 20783 RVA: 0x0021A778 File Offset: 0x00218978
		// (set) Token: 0x06005130 RID: 20784 RVA: 0x0021A786 File Offset: 0x00218986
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

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x06005131 RID: 20785 RVA: 0x0021A788 File Offset: 0x00218988
		// (set) Token: 0x06005132 RID: 20786 RVA: 0x0021A795 File Offset: 0x00218995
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

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x06005133 RID: 20787 RVA: 0x0021A7A3 File Offset: 0x002189A3
		// (set) Token: 0x06005134 RID: 20788 RVA: 0x0021A7B0 File Offset: 0x002189B0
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

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x06005135 RID: 20789 RVA: 0x0021A7BE File Offset: 0x002189BE
		// (set) Token: 0x06005136 RID: 20790 RVA: 0x0021A7CB File Offset: 0x002189CB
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

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06005137 RID: 20791 RVA: 0x0021A7D9 File Offset: 0x002189D9
		// (set) Token: 0x06005138 RID: 20792 RVA: 0x0021A7E6 File Offset: 0x002189E6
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

		// Token: 0x06005139 RID: 20793 RVA: 0x0021A7F4 File Offset: 0x002189F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021C3 RID: 8643
		private o00 <<EMPTY_NAME>>;
	}
}
