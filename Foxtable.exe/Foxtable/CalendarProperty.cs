using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002BE RID: 702
	internal class CalendarProperty : ControlPropertyBase
	{
		// Token: 0x06002645 RID: 9797 RVA: 0x0011ADAF File Offset: 0x00118FAF
		public CalendarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0ooO00o_o.__o. = (MonthCalendar)A_0.ChildControl;
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002646 RID: 9798 RVA: 0x0011ADC9 File Offset: 0x00118FC9
		// (set) Token: 0x06002647 RID: 9799 RVA: 0x0011ADD6 File Offset: 0x00118FD6
		[DisplayName("显示今天")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[Category("外观")]
		[DefaultValue(true)]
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

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002648 RID: 9800 RVA: 0x0011ADE4 File Offset: 0x00118FE4
		// (set) Token: 0x06002649 RID: 9801 RVA: 0x0011ADF1 File Offset: 0x00118FF1
		[DefaultValue(true)]
		[MergableProperty(true)]
		[DisplayName("标出今天")]
		[Category("外观")]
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

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600264A RID: 9802 RVA: 0x0011ADFF File Offset: 0x00118FFF
		// (set) Token: 0x0600264B RID: 9803 RVA: 0x0011AE0C File Offset: 0x0011900C
		[o_oo_oOo__(0.3)]
		[DefaultValue(false)]
		[Category("外观")]
		[DisplayName("显示周数")]
		[MergableProperty(true)]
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

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x0011AE1A File Offset: 0x0011901A
		// (set) Token: 0x0600264D RID: 9805 RVA: 0x0011AE27 File Offset: 0x00119027
		[DisplayName("每周第一天")]
		[o_oo_oOo__(0.5)]
		[DefaultValue(0)]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x0011AE38 File Offset: 0x00119038
		// (set) Token: 0x0600264F RID: 9807 RVA: 0x0011AE58 File Offset: 0x00119058
		[MergableProperty(true)]
		[DefaultValue(1)]
		[o_oo_oOo__(0.6)]
		[Category("外观")]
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

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x0011AE8C File Offset: 0x0011908C
		// (set) Token: 0x06002651 RID: 9809 RVA: 0x0011AEAC File Offset: 0x001190AC
		[DisplayName("垂直月数")]
		[o_oo_oOo__(0.7)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(1)]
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

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0011AEDD File Offset: 0x001190DD
		// (set) Token: 0x06002653 RID: 9811 RVA: 0x0011AEEA File Offset: 0x001190EA
		[o_oo_oOo__(2.1)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(-16777216)]
		[DisplayName("标题背景颜色")]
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

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002654 RID: 9812 RVA: 0x0011AEF8 File Offset: 0x001190F8
		// (set) Token: 0x06002655 RID: 9813 RVA: 0x0011AF05 File Offset: 0x00119105
		[DefaultValue(-16777216)]
		[o_oo_oOo__(2.2)]
		[MergableProperty(true)]
		[Category("外观")]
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

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002656 RID: 9814 RVA: 0x0011AF13 File Offset: 0x00119113
		// (set) Token: 0x06002657 RID: 9815 RVA: 0x0011AF20 File Offset: 0x00119120
		[o_oo_oOo__(2.3)]
		[DefaultValue(-16777216)]
		[Category("外观")]
		[DisplayName("非本月日期颜色")]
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

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002658 RID: 9816 RVA: 0x0011AF2E File Offset: 0x0011912E
		// (set) Token: 0x06002659 RID: 9817 RVA: 0x0011AF36 File Offset: 0x00119136
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选定日期发生变化后执行")]
		[o_00__("2120")]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x0011AF3F File Offset: 0x0011913F
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x0011AF47 File Offset: 0x00119147
		[o_00__("2120")]
		[Description("用鼠标选定日期后执行")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04000FDD RID: 4061
		private MonthCalendar <<EMPTY_NAME>>;

		// Token: 0x04000FDE RID: 4062
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000FDF RID: 4063
		private EventString <<EMPTY_NAME>>;
	}
}
