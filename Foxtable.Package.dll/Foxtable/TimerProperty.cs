using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200032E RID: 814
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class TimerProperty
	{
		// Token: 0x06003060 RID: 12384 RVA: 0x001383FC File Offset: 0x001365FC
		public TimerProperty()
		{
			this.ooOO_O.o. = 2000;
			this.ooOO_O.o. = true;
			this.o0_O.o000_oO. = true;
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06003061 RID: 12385 RVA: 0x0013841D File Offset: 0x0013661D
		// (set) Token: 0x06003062 RID: 12386 RVA: 0x00138425 File Offset: 0x00136625
		[ooOO_0o__oO(true)]
		[Category("基本属性")]
		[o_oo_oOo__(1.0)]
		[DisplayName("名称")]
		public string Name
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06003063 RID: 12387 RVA: 0x0013842E File Offset: 0x0013662E
		// (set) Token: 0x06003064 RID: 12388 RVA: 0x00138436 File Offset: 0x00136636
		[DefaultValue(0)]
		[o_oo_oOo__(2.0)]
		[Category("基本属性")]
		[DisplayName("间隔")]
		[Description("计划执行间隔，单位为1/1000秒。")]
		public int Interval
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				if (value < 1)
				{
					value = 1;
				}
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x00138446 File Offset: 0x00136646
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x0013844E File Offset: 0x0013664E
		[DisplayName("执行")]
		[o_oo_oOo__(3.0)]
		[Category("基本属性")]
		[Description("是否执行计划")]
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x00138457 File Offset: 0x00136657
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x0013845F File Offset: 0x0013665F
		[Category("基本属性")]
		[DisplayName("允许暂停")]
		[Description("是否允许用户暂停计划的执行")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(true)]
		public bool CanPause
		{
			get
			{
				return this.o0_O.o000_oO.;
			}
			set
			{
				this.o0_O.o000_oO. = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x00138468 File Offset: 0x00136668
		// (set) Token: 0x0600306A RID: 12394 RVA: 0x00138470 File Offset: 0x00136670
		[Description("定期执行的代码")]
		[DisplayName("代码")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
		[Category("基本属性")]
		public EventString Tick
		{
			get
			{
				return this.ooOO_O.o.;
			}
			set
			{
				this.ooOO_O.o. = value;
			}
		}

		// Token: 0x04001368 RID: 4968
		private string <<EMPTY_NAME>>;

		// Token: 0x04001369 RID: 4969
		private int <<EMPTY_NAME>>;

		// Token: 0x0400136A RID: 4970
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400136B RID: 4971
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400136C RID: 4972
		private EventString <<EMPTY_NAME>>;
	}
}
