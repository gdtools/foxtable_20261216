using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200033D RID: 829
	[TypeConverter(typeof(oOo0OO_oO))]
	internal class TimerProperty
	{
		// Token: 0x0600327F RID: 12927 RVA: 0x001579F4 File Offset: 0x00155BF4
		public TimerProperty()
		{
			this.ooOO_O.o. = 2000;
			this.ooOO_O.o. = true;
			this.o0_O.o000_oO. = true;
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x00157A15 File Offset: 0x00155C15
		// (set) Token: 0x06003281 RID: 12929 RVA: 0x00157A1D File Offset: 0x00155C1D
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		[Category("基本属性")]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06003282 RID: 12930 RVA: 0x00157A26 File Offset: 0x00155C26
		// (set) Token: 0x06003283 RID: 12931 RVA: 0x00157A2E File Offset: 0x00155C2E
		[Category("基本属性")]
		[DefaultValue(0)]
		[Description("计划执行间隔，单位为1/1000秒。")]
		[o_oo_oOo__(2.0)]
		[DisplayName("间隔")]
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

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06003284 RID: 12932 RVA: 0x00157A3E File Offset: 0x00155C3E
		// (set) Token: 0x06003285 RID: 12933 RVA: 0x00157A46 File Offset: 0x00155C46
		[Category("基本属性")]
		[Description("是否执行计划")]
		[DefaultValue(true)]
		[DisplayName("执行")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x00157A4F File Offset: 0x00155C4F
		// (set) Token: 0x06003287 RID: 12935 RVA: 0x00157A57 File Offset: 0x00155C57
		[o_oo_oOo__(4.0)]
		[Category("基本属性")]
		[DisplayName("允许暂停")]
		[DefaultValue(true)]
		[Description("是否允许用户暂停计划的执行")]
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

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x00157A60 File Offset: 0x00155C60
		// (set) Token: 0x06003289 RID: 12937 RVA: 0x00157A68 File Offset: 0x00155C68
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("定期执行的代码")]
		[Category("基本属性")]
		[O0_O0O(true)]
		[DisplayName("代码")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x04001438 RID: 5176
		private string <<EMPTY_NAME>>;

		// Token: 0x04001439 RID: 5177
		private int <<EMPTY_NAME>>;

		// Token: 0x0400143A RID: 5178
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400143B RID: 5179
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400143C RID: 5180
		private EventString <<EMPTY_NAME>>;
	}
}
