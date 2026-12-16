using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000518 RID: 1304
	[ComVisible(true)]
	public class Label : Control, O_OooOo0_
	{
		// Token: 0x0600553E RID: 21822 RVA: 0x002216C1 File Offset: 0x0021F8C1
		public Label(oOoOO_0o_O0 A_0) : base(A_0, ControlTypeEnum.Label)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x0600553F RID: 21823 RVA: 0x002216D2 File Offset: 0x0021F8D2
		// (set) Token: 0x06005540 RID: 21824 RVA: 0x002216DF File Offset: 0x0021F8DF
		public string Text
		{
			get
			{
				return this.oO_o0oO0O.oO..Text;
			}
			set
			{
				this.oO_o0oO0O.oO..Value = value;
			}
		}

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06005541 RID: 21825 RVA: 0x002216ED File Offset: 0x0021F8ED
		// (set) Token: 0x06005542 RID: 21826 RVA: 0x002216F8 File Offset: 0x0021F8F8
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO_o0oO0O.oO..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.Label, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO_o0oO0O.oO..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								this.oO_o0oO0O.oO..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.oO_o0oO0O.oO..DataBindings.Add(binding);
								if (this.oO_o0oO0O.oO..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.oO_o0oO0O.oO..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06005543 RID: 21827 RVA: 0x00221859 File Offset: 0x0021FA59
		// (set) Token: 0x06005544 RID: 21828 RVA: 0x00221868 File Offset: 0x0021FA68
		public bool AutoSize
		{
			get
			{
				return this.oO_o0oO0O.oO..AutoSize;
			}
			set
			{
				int width = this.oO_o0oO0O.oO..Width;
				int height = this.oO_o0oO0O.oO..Height;
				this.oO_o0oO0O.oO..AutoSize = value;
				this.oO_o0oO0O.oO..Width = width;
				this.oO_o0oO0O.oO..Height = height;
			}
		}

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06005545 RID: 21829 RVA: 0x002218B1 File Offset: 0x0021FAB1
		// (set) Token: 0x06005546 RID: 21830 RVA: 0x002218BE File Offset: 0x0021FABE
		public override int Width
		{
			get
			{
				return this.oO_o0oO0O.oO..Width;
			}
			set
			{
				this.oO_o0oO0O.oO..Width = value;
			}
		}

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06005547 RID: 21831 RVA: 0x002218CC File Offset: 0x0021FACC
		// (set) Token: 0x06005548 RID: 21832 RVA: 0x002218D9 File Offset: 0x0021FAD9
		public override int Height
		{
			get
			{
				return this.oO_o0oO0O.oO..Height;
			}
			set
			{
				this.oO_o0oO0O.oO..Height = value;
			}
		}

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06005549 RID: 21833 RVA: 0x002218E7 File Offset: 0x0021FAE7
		// (set) Token: 0x0600554A RID: 21834 RVA: 0x002218F4 File Offset: 0x0021FAF4
		[o_00__("3096")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.oO_o0oO0O.oO..BorderStyle;
			}
			set
			{
				if (this.oO_o0oO0O.oO..VisualStyleBaseStyle != VisualStyle.Office2010Blue)
				{
					Main.O0.oOO00..O.O_____00.(new object[]
					{
						this.oO_o0oO0O.oO.
					});
					this.oO_o0oO0O.oO..VisualStyleBaseStyle = VisualStyle.Office2007Blue;
				}
				this.oO_o0oO0O.oO..BorderStyle = value;
			}
		}

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x0600554B RID: 21835 RVA: 0x00221940 File Offset: 0x0021FB40
		// (set) Token: 0x0600554C RID: 21836 RVA: 0x00221950 File Offset: 0x0021FB50
		[o_00__("3095")]
		public Color BorderColor
		{
			get
			{
				return this.oO_o0oO0O.oO..BorderColor;
			}
			set
			{
				if (this.oO_o0oO0O.oO..VisualStyleBaseStyle != VisualStyle.Office2010Blue)
				{
					Main.O0.oOO00..O.O_____00.(new object[]
					{
						this.oO_o0oO0O.oO.
					});
					this.oO_o0oO0O.oO..VisualStyleBaseStyle = VisualStyle.Office2010Blue;
				}
				this.oO_o0oO0O.oO..BorderColor = value;
			}
		}

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x0600554D RID: 21837 RVA: 0x0022199C File Offset: 0x0021FB9C
		// (set) Token: 0x0600554E RID: 21838 RVA: 0x002219A9 File Offset: 0x0021FBA9
		[o_00__("1859")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.oO_o0oO0O.oO..TextAlign;
			}
			set
			{
				this.oO_o0oO0O.oO..TextAlign = value;
			}
		}

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x0600554F RID: 21839 RVA: 0x002219B7 File Offset: 0x0021FBB7
		// (set) Token: 0x06005550 RID: 21840 RVA: 0x002219C4 File Offset: 0x0021FBC4
		[o_00__("3099")]
		public string FormatString
		{
			get
			{
				return this.oO_o0oO0O.oO..CustomFormat;
			}
			set
			{
				this.oO_o0oO0O.oO..CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.oO_o0oO0O.oO..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.oO_o0oO0O.oO..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x06005551 RID: 21841 RVA: 0x002219FA File Offset: 0x0021FBFA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x04002218 RID: 8728
		private oOoOO_0o_O0 <<EMPTY_NAME>>;
	}
}
