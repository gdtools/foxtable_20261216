using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000521 RID: 1313
	[o_00__("0793")]
	[ComVisible(true)]
	public class ProgressBar : Control, O_OooOo0_
	{
		// Token: 0x0600562E RID: 22062 RVA: 0x00223048 File Offset: 0x00221248
		internal ProgressBar(OO_O A_0) : base(A_0, ControlTypeEnum.ProgressBar)
		{
			this.oO.000o_oOO. = A_0;
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x0600562F RID: 22063 RVA: 0x0022305A File Offset: 0x0022125A
		// (set) Token: 0x06005630 RID: 22064 RVA: 0x00223064 File Offset: 0x00221264
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO.000o_oOO..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.BaseControl.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.ProgressBar, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO.000o_oOO..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
								this.oO.000o_oOO..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06005631 RID: 22065 RVA: 0x0022313C File Offset: 0x0022133C
		// (set) Token: 0x06005632 RID: 22066 RVA: 0x00223149 File Offset: 0x00221349
		public object Value
		{
			get
			{
				return this.oO.000o_oOO..Value;
			}
			set
			{
				this.oO.000o_oOO..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06005633 RID: 22067 RVA: 0x0022315C File Offset: 0x0022135C
		// (set) Token: 0x06005634 RID: 22068 RVA: 0x00223169 File Offset: 0x00221369
		public int Maximum
		{
			get
			{
				return this.oO.000o_oOO..Maximum;
			}
			set
			{
				this.oO.000o_oOO..Maximum = value;
			}
		}

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x06005635 RID: 22069 RVA: 0x00223177 File Offset: 0x00221377
		// (set) Token: 0x06005636 RID: 22070 RVA: 0x00223184 File Offset: 0x00221384
		public int Minimum
		{
			get
			{
				return this.oO.000o_oOO..Minimum;
			}
			set
			{
			}
		}

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x06005637 RID: 22071 RVA: 0x00223186 File Offset: 0x00221386
		// (set) Token: 0x06005638 RID: 22072 RVA: 0x00223193 File Offset: 0x00221393
		public ProgressBarStyle Style
		{
			get
			{
				return this.oO.000o_oOO..Style;
			}
			set
			{
				this.oO.000o_oOO..Style = value;
			}
		}

		// Token: 0x06005639 RID: 22073 RVA: 0x002231A1 File Offset: 0x002213A1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x04002237 RID: 8759
		private OO_O <<EMPTY_NAME>>;
	}
}
