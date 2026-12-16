using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002AE RID: 686
	internal class CalendarProperty : ControlPropertyBase
	{
		// Token: 0x06002421 RID: 9249 RVA: 0x000FB21F File Offset: 0x000F941F
		public CalendarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0ooO00o_o.__o. = (MonthCalendar)A_0.ChildControl;
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x000FB239 File Offset: 0x000F9439
		// (set) Token: 0x06002423 RID: 9251 RVA: 0x000FB246 File Offset: 0x000F9446
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[DefaultValue(true)]
		[DisplayName("显示今天")]
		[Category("外观")]
		public bool ShowToday
		{
			get
			{
				return this.O0ooO00o_o.__o..ShowToday;
			}
			set
			{
				this.O0ooO00o_o.__o..ShowToday = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002424 RID: 9252 RVA: 0x000FB254 File Offset: 0x000F9454
		// (set) Token: 0x06002425 RID: 9253 RVA: 0x000FB261 File Offset: 0x000F9461
		[DisplayName("标出今天")]
		[MergableProperty(true)]
		[Category("外观")]
		[DefaultValue(true)]
		[o_oo_oOo__(0.2)]
		public bool ShowTodayCircle
		{
			get
			{
				return this.O0ooO00o_o.__o..ShowTodayCircle;
			}
			set
			{
				this.O0ooO00o_o.__o..ShowTodayCircle = value;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x000FB26F File Offset: 0x000F946F
		// (set) Token: 0x06002427 RID: 9255 RVA: 0x000FB27C File Offset: 0x000F947C
		[Category("外观")]
		[o_oo_oOo__(0.3)]
		[DisplayName("显示周数")]
		[MergableProperty(true)]
		[DefaultValue(false)]
		public bool ShowWeekNumbers
		{
			get
			{
				return this.O0ooO00o_o.__o..ShowWeekNumbers;
			}
			set
			{
				this.O0ooO00o_o.__o..ShowWeekNumbers = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002428 RID: 9256 RVA: 0x000FB28A File Offset: 0x000F948A
		// (set) Token: 0x06002429 RID: 9257 RVA: 0x000FB297 File Offset: 0x000F9497
		[o_oo_oOo__(0.5)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("每周第一天")]
		public Day FirstDayOfWeek
		{
			get
			{
				return this.O0ooO00o_o.__o..FirstDayOfWeek;
			}
			set
			{
				this.O0ooO00o_o.__o..FirstDayOfWeek = value;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x000FB2A8 File Offset: 0x000F94A8
		// (set) Token: 0x0600242B RID: 9259 RVA: 0x000FB2C8 File Offset: 0x000F94C8
		[Category("外观")]
		[o_oo_oOo__(0.6)]
		[DefaultValue(1)]
		[MergableProperty(true)]
		[DisplayName("水平月数")]
		public int XMonths
		{
			get
			{
				return this.O0ooO00o_o.__o..CalendarDimensions.Width;
			}
			set
			{
				this.O0ooO00o_o.__o..CalendarDimensions = new Size(value, this.O0ooO00o_o.__o..CalendarDimensions.Height);
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x000FB2FC File Offset: 0x000F94FC
		// (set) Token: 0x0600242D RID: 9261 RVA: 0x000FB31C File Offset: 0x000F951C
		[MergableProperty(true)]
		[DefaultValue(1)]
		[Category("外观")]
		[o_oo_oOo__(0.7)]
		[DisplayName("垂直月数")]
		public int YMonths
		{
			get
			{
				return this.O0ooO00o_o.__o..CalendarDimensions.Height;
			}
			set
			{
				this.O0ooO00o_o.__o..CalendarDimensions = new Size(this.O0ooO00o_o.__o..CalendarDimensions.Width, value);
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x0600242E RID: 9262 RVA: 0x000FB34D File Offset: 0x000F954D
		// (set) Token: 0x0600242F RID: 9263 RVA: 0x000FB35A File Offset: 0x000F955A
		[Category("外观")]
		[o_oo_oOo__(2.1)]
		[DisplayName("标题背景颜色")]
		[MergableProperty(true)]
		[DefaultValue(-16777216)]
		public Color TitleBackColor
		{
			get
			{
				return this.O0ooO00o_o.__o..TitleBackColor;
			}
			set
			{
				this.O0ooO00o_o.__o..TitleBackColor = value;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x000FB368 File Offset: 0x000F9568
		// (set) Token: 0x06002431 RID: 9265 RVA: 0x000FB375 File Offset: 0x000F9575
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(2.2)]
		[DefaultValue(-16777216)]
		[DisplayName("标题字体颜色")]
		public Color TitleForeColor
		{
			get
			{
				return this.O0ooO00o_o.__o..TitleForeColor;
			}
			set
			{
				this.O0ooO00o_o.__o..TitleForeColor = value;
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x000FB383 File Offset: 0x000F9583
		// (set) Token: 0x06002433 RID: 9267 RVA: 0x000FB390 File Offset: 0x000F9590
		[o_oo_oOo__(2.3)]
		[DisplayName("非本月日期颜色")]
		[Category("外观")]
		[DefaultValue(-16777216)]
		[MergableProperty(true)]
		public Color TrailingForeColor
		{
			get
			{
				return this.O0ooO00o_o.__o..TrailingForeColor;
			}
			set
			{
				this.O0ooO00o_o.__o..TrailingForeColor = value;
			}
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000FB39E File Offset: 0x000F959E
		// (set) Token: 0x06002435 RID: 9269 RVA: 0x000FB3A6 File Offset: 0x000F95A6
		[Description("选定日期发生变化后执行")]
		[o_00__("2120")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.2)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString DateChanged
		{
			get
			{
				return this.O0ooO00o_o.__o.;
			}
			set
			{
				this.O0ooO00o_o.__o. = value;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000FB3AF File Offset: 0x000F95AF
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x000FB3B7 File Offset: 0x000F95B7
		[Description("用鼠标选定日期后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_00__("2120")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
		public EventString DateSelected
		{
			get
			{
				return this.o._0_oo_Oo0_o0.;
			}
			set
			{
				this.o._0_oo_Oo0_o0. = value;
			}
		}

		// Token: 0x04000EF8 RID: 3832
		private MonthCalendar <<EMPTY_NAME>>;

		// Token: 0x04000EF9 RID: 3833
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000EFA RID: 3834
		private EventString <<EMPTY_NAME>>;
	}
}
