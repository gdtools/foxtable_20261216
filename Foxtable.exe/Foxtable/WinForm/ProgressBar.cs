using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 进度条
	/// </summary>
	// Token: 0x02000534 RID: 1332
	[o_00__("0793")]
	[ComVisible(true)]
	public class ProgressBar : Control, O_OooOo0_
	{
		// Token: 0x06005918 RID: 22808 RVA: 0x0025FF00 File Offset: 0x0025E100
		internal ProgressBar(OO_O A_0) : base(A_0, ControlTypeEnum.ProgressBar)
		{
			this.oO.000o_oOO. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x06005919 RID: 22809 RVA: 0x0025FF12 File Offset: 0x0025E112
		// (set) Token: 0x0600591A RID: 22810 RVA: 0x0025FF1C File Offset: 0x0025E11C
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

		/// <summary>
		/// 返回或设置进度条的当前值
		/// </summary>
		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x0600591B RID: 22811 RVA: 0x0025FFF4 File Offset: 0x0025E1F4
		// (set) Token: 0x0600591C RID: 22812 RVA: 0x00260001 File Offset: 0x0025E201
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

		/// <summary>
		/// 返回或设置进度条的最大值
		/// </summary>
		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x0600591D RID: 22813 RVA: 0x00260014 File Offset: 0x0025E214
		// (set) Token: 0x0600591E RID: 22814 RVA: 0x00260021 File Offset: 0x0025E221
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

		/// <summary>
		/// 返回或设置进度条的最小值
		/// </summary>
		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x0600591F RID: 22815 RVA: 0x0026002F File Offset: 0x0025E22F
		// (set) Token: 0x06005920 RID: 22816 RVA: 0x0026003C File Offset: 0x0025E23C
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

		/// <summary>
		/// 进度条样式
		/// </summary>
		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06005921 RID: 22817 RVA: 0x0026003E File Offset: 0x0025E23E
		// (set) Token: 0x06005922 RID: 22818 RVA: 0x0026004B File Offset: 0x0025E24B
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

		// Token: 0x06005923 RID: 22819 RVA: 0x00260059 File Offset: 0x0025E259
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x04002329 RID: 9001
		private OO_O <<EMPTY_NAME>>;
	}
}
