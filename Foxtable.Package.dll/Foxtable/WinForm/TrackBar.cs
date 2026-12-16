using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000500 RID: 1280
	[ComVisible(true)]
	[o_00__("2268")]
	public class TrackBar : Control, O_OooOo0_
	{
		// Token: 0x0600525C RID: 21084 RVA: 0x0021CA35 File Offset: 0x0021AC35
		public TrackBar(TrackBar A_0) : base(A_0, ControlTypeEnum.TrackBar)
		{
			this.oO00_Oo.o00. = A_0;
		}

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x0600525D RID: 21085 RVA: 0x0021CA47 File Offset: 0x0021AC47
		// (set) Token: 0x0600525E RID: 21086 RVA: 0x0021CA50 File Offset: 0x0021AC50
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

		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x0600525F RID: 21087 RVA: 0x0021CB26 File Offset: 0x0021AD26
		// (set) Token: 0x06005260 RID: 21088 RVA: 0x0021CB33 File Offset: 0x0021AD33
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

		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06005261 RID: 21089 RVA: 0x0021CB41 File Offset: 0x0021AD41
		// (set) Token: 0x06005262 RID: 21090 RVA: 0x0021CB4E File Offset: 0x0021AD4E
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

		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06005263 RID: 21091 RVA: 0x0021CB5C File Offset: 0x0021AD5C
		// (set) Token: 0x06005264 RID: 21092 RVA: 0x0021CB69 File Offset: 0x0021AD69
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

		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06005265 RID: 21093 RVA: 0x0021CB77 File Offset: 0x0021AD77
		// (set) Token: 0x06005266 RID: 21094 RVA: 0x0021CB84 File Offset: 0x0021AD84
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

		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06005267 RID: 21095 RVA: 0x0021CB92 File Offset: 0x0021AD92
		// (set) Token: 0x06005268 RID: 21096 RVA: 0x0021CB9F File Offset: 0x0021AD9F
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

		// Token: 0x1700130B RID: 4875
		// (get) Token: 0x06005269 RID: 21097 RVA: 0x0021CBAD File Offset: 0x0021ADAD
		// (set) Token: 0x0600526A RID: 21098 RVA: 0x0021CBBA File Offset: 0x0021ADBA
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

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x0600526B RID: 21099 RVA: 0x0021CBC8 File Offset: 0x0021ADC8
		// (set) Token: 0x0600526C RID: 21100 RVA: 0x0021CBD5 File Offset: 0x0021ADD5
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

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x0600526D RID: 21101 RVA: 0x0021CBE3 File Offset: 0x0021ADE3
		// (set) Token: 0x0600526E RID: 21102 RVA: 0x0021CBF0 File Offset: 0x0021ADF0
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

		// Token: 0x0600526F RID: 21103 RVA: 0x0021CBFE File Offset: 0x0021ADFE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021D0 RID: 8656
		private TrackBar <<EMPTY_NAME>>;
	}
}
