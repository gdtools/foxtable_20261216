using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 滑动条
	/// </summary>
	// Token: 0x02000513 RID: 1299
	[o_00__("2268")]
	[ComVisible(true)]
	public class TrackBar : Control, O_OooOo0_
	{
		// Token: 0x06005546 RID: 21830 RVA: 0x002598ED File Offset: 0x00257AED
		public TrackBar(TrackBar A_0) : base(A_0, ControlTypeEnum.TrackBar)
		{
			this.oO00_Oo.o00. = A_0;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06005547 RID: 21831 RVA: 0x002598FF File Offset: 0x00257AFF
		// (set) Token: 0x06005548 RID: 21832 RVA: 0x00259908 File Offset: 0x00257B08
		[o_00__("1860")]
		public virtual string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO00_Oo.o00..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.TrackBar, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO00_Oo.o00..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.oO00_Oo.o00..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 返回或设置滑动条的最大值
		/// </summary>
		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06005549 RID: 21833 RVA: 0x002599DE File Offset: 0x00257BDE
		// (set) Token: 0x0600554A RID: 21834 RVA: 0x002599EB File Offset: 0x00257BEB
		public int Maximum
		{
			get
			{
				return this.oO00_Oo.o00..Maximum;
			}
			set
			{
				this.oO00_Oo.o00..Maximum = value;
			}
		}

		/// <summary>
		/// 返回或设置滑动条的最小值
		/// </summary>
		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x0600554B RID: 21835 RVA: 0x002599F9 File Offset: 0x00257BF9
		// (set) Token: 0x0600554C RID: 21836 RVA: 0x00259A06 File Offset: 0x00257C06
		public int Minimum
		{
			get
			{
				return this.oO00_Oo.o00..Minimum;
			}
			set
			{
				this.oO00_Oo.o00..Minimum = value;
			}
		}

		/// <summary>
		/// 返回或设置滑动条的当前值
		/// </summary>
		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x0600554D RID: 21837 RVA: 0x00259A14 File Offset: 0x00257C14
		// (set) Token: 0x0600554E RID: 21838 RVA: 0x00259A21 File Offset: 0x00257C21
		public int Value
		{
			get
			{
				return this.oO00_Oo.o00..Value;
			}
			set
			{
				this.oO00_Oo.o00..Value = value;
			}
		}

		/// <summary>
		/// "按下PageUp、PageDown时，滑块移动的位置数
		/// </summary>
		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x0600554F RID: 21839 RVA: 0x00259A2F File Offset: 0x00257C2F
		// (set) Token: 0x06005550 RID: 21840 RVA: 0x00259A3C File Offset: 0x00257C3C
		public int LargeChange
		{
			get
			{
				return this.oO00_Oo.o00..LargeChange;
			}
			set
			{
				this.oO00_Oo.o00..LargeChange = value;
			}
		}

		/// <summary>
		/// 按下箭头键时，滑块移动的位置数
		/// </summary>
		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06005551 RID: 21841 RVA: 0x00259A4A File Offset: 0x00257C4A
		// (set) Token: 0x06005552 RID: 21842 RVA: 0x00259A57 File Offset: 0x00257C57
		public int SmallChange
		{
			get
			{
				return this.oO00_Oo.o00..SmallChange;
			}
			set
			{
				this.oO00_Oo.o00..SmallChange = value;
			}
		}

		/// <summary>
		/// 刻度间隔
		/// </summary>
		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06005553 RID: 21843 RVA: 0x00259A65 File Offset: 0x00257C65
		// (set) Token: 0x06005554 RID: 21844 RVA: 0x00259A72 File Offset: 0x00257C72
		public int TickFrequency
		{
			get
			{
				return this.oO00_Oo.o00..TickFrequency;
			}
			set
			{
				this.oO00_Oo.o00..TickFrequency = value;
			}
		}

		/// <summary>
		/// 刻度样式
		/// </summary>
		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06005555 RID: 21845 RVA: 0x00259A80 File Offset: 0x00257C80
		// (set) Token: 0x06005556 RID: 21846 RVA: 0x00259A8D File Offset: 0x00257C8D
		public TickStyle TickStyle
		{
			get
			{
				return this.oO00_Oo.o00..TickStyle;
			}
			set
			{
				this.oO00_Oo.o00..TickStyle = value;
			}
		}

		/// <summary>
		/// 方向
		/// </summary>
		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06005557 RID: 21847 RVA: 0x00259A9B File Offset: 0x00257C9B
		// (set) Token: 0x06005558 RID: 21848 RVA: 0x00259AA8 File Offset: 0x00257CA8
		public Orientation Orientation
		{
			get
			{
				return this.oO00_Oo.o00..Orientation;
			}
			set
			{
				this.oO00_Oo.o00..Orientation = value;
			}
		}

		// Token: 0x06005559 RID: 21849 RVA: 0x00259AB6 File Offset: 0x00257CB6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040022C2 RID: 8898
		private TrackBar <<EMPTY_NAME>>;
	}
}
