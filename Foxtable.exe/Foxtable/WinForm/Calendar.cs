using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 月历
	/// </summary>
	// Token: 0x0200050F RID: 1295
	[ComVisible(true)]
	[o_00__("2119")]
	public class Calendar : Control
	{
		// Token: 0x060054B0 RID: 21680 RVA: 0x00258C99 File Offset: 0x00256E99
		public Calendar(MonthCalendar A_0) : base(A_0, ControlTypeEnum.Calendar)
		{
			this.OO_.0oO00oo_. = A_0;
		}

		/// <summary>
		/// 是否在月历的底部显示今天的日期
		/// </summary>
		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x060054B1 RID: 21681 RVA: 0x00258CAB File Offset: 0x00256EAB
		// (set) Token: 0x060054B2 RID: 21682 RVA: 0x00258CB8 File Offset: 0x00256EB8
		public bool ShowToday
		{
			get
			{
				return this.OO_.0oO00oo_..ShowToday;
			}
			set
			{
				this.OO_.0oO00oo_..ShowToday = value;
			}
		}

		/// <summary>
		/// 是否在月历中用一个圆圈标出今天的日期
		/// </summary>
		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x060054B3 RID: 21683 RVA: 0x00258CC6 File Offset: 0x00256EC6
		// (set) Token: 0x060054B4 RID: 21684 RVA: 0x00258CD3 File Offset: 0x00256ED3
		public bool ShowTodayCircle
		{
			get
			{
				return this.OO_.0oO00oo_..ShowTodayCircle;
			}
			set
			{
				this.OO_.0oO00oo_..ShowTodayCircle = value;
			}
		}

		/// <summary>
		/// 是否在月历的左边显示周数
		/// </summary>
		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060054B5 RID: 21685 RVA: 0x00258CE1 File Offset: 0x00256EE1
		// (set) Token: 0x060054B6 RID: 21686 RVA: 0x00258CEE File Offset: 0x00256EEE
		public bool ShowWeekNumbers
		{
			get
			{
				return this.OO_.0oO00oo_..ShowWeekNumbers;
			}
			set
			{
				this.OO_.0oO00oo_..ShowWeekNumbers = value;
			}
		}

		/// <summary>
		/// 设置在月历中可选择的最大天数
		/// </summary>
		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060054B7 RID: 21687 RVA: 0x00258CFC File Offset: 0x00256EFC
		// (set) Token: 0x060054B8 RID: 21688 RVA: 0x00258D09 File Offset: 0x00256F09
		public int MaxSelectionCount
		{
			get
			{
				return this.OO_.0oO00oo_..MaxSelectionCount;
			}
			set
			{
				this.OO_.0oO00oo_..MaxSelectionCount = value;
			}
		}

		/// <summary>
		/// 设置月历中每周的第一天
		/// </summary>
		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x060054B9 RID: 21689 RVA: 0x00258D17 File Offset: 0x00256F17
		// (set) Token: 0x060054BA RID: 21690 RVA: 0x00258D24 File Offset: 0x00256F24
		public Day FirstDayOfWeek
		{
			get
			{
				return this.OO_.0oO00oo_..FirstDayOfWeek;
			}
			set
			{
				this.OO_.0oO00oo_..FirstDayOfWeek = value;
			}
		}

		/// <summary>
		/// 设置月历水平方向显示的月数
		/// </summary>
		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x060054BB RID: 21691 RVA: 0x00258D34 File Offset: 0x00256F34
		// (set) Token: 0x060054BC RID: 21692 RVA: 0x00258D54 File Offset: 0x00256F54
		public int XMonths
		{
			get
			{
				return this.OO_.0oO00oo_..CalendarDimensions.Width;
			}
			set
			{
				this.OO_.0oO00oo_..CalendarDimensions = new Size(value, this.OO_.0oO00oo_..CalendarDimensions.Height);
			}
		}

		/// <summary>
		/// 设置月历垂直方向显示的月数
		/// </summary>
		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x060054BD RID: 21693 RVA: 0x00258D88 File Offset: 0x00256F88
		// (set) Token: 0x060054BE RID: 21694 RVA: 0x00258DA8 File Offset: 0x00256FA8
		public int YMonths
		{
			get
			{
				return this.OO_.0oO00oo_..CalendarDimensions.Height;
			}
			set
			{
				this.OO_.0oO00oo_..CalendarDimensions = new Size(this.OO_.0oO00oo_..CalendarDimensions.Width, value);
			}
		}

		/// <summary>
		/// 设置月历标题区域的背景颜色
		/// </summary>
		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x060054BF RID: 21695 RVA: 0x00258DD9 File Offset: 0x00256FD9
		// (set) Token: 0x060054C0 RID: 21696 RVA: 0x00258DE6 File Offset: 0x00256FE6
		public Color TitleBackColor
		{
			get
			{
				return this.OO_.0oO00oo_..TitleBackColor;
			}
			set
			{
				this.OO_.0oO00oo_..TitleBackColor = value;
			}
		}

		/// <summary>
		/// 设置月历标题的字体颜色
		/// </summary>
		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x060054C1 RID: 21697 RVA: 0x00258DF4 File Offset: 0x00256FF4
		// (set) Token: 0x060054C2 RID: 21698 RVA: 0x00258E01 File Offset: 0x00257001
		public Color TitleForeColor
		{
			get
			{
				return this.OO_.0oO00oo_..TitleForeColor;
			}
			set
			{
				this.OO_.0oO00oo_..TitleForeColor = value;
			}
		}

		/// <summary>
		/// 在月历中出现的非本月日期的字体颜色
		/// </summary>
		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x060054C3 RID: 21699 RVA: 0x00258E0F File Offset: 0x0025700F
		// (set) Token: 0x060054C4 RID: 21700 RVA: 0x00258E1C File Offset: 0x0025701C
		public Color TrailingForeColor
		{
			get
			{
				return this.OO_.0oO00oo_..TrailingForeColor;
			}
			set
			{
				this.OO_.0oO00oo_..TrailingForeColor = value;
			}
		}

		/// <summary>
		/// 返回控件宽度
		/// </summary>
		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x060054C5 RID: 21701 RVA: 0x00258E2A File Offset: 0x0025702A
		// (set) Token: 0x060054C6 RID: 21702 RVA: 0x00258E37 File Offset: 0x00257037
		public virtual int Width
		{
			get
			{
				return this.OO_.0oO00oo_..Width;
			}
			set
			{
			}
		}

		/// <summary>
		/// 返回控件高度
		/// </summary>
		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x060054C7 RID: 21703 RVA: 0x00258E39 File Offset: 0x00257039
		// (set) Token: 0x060054C8 RID: 21704 RVA: 0x00258E46 File Offset: 0x00257046
		public virtual int Height
		{
			get
			{
				return this.OO_.0oO00oo_..Height;
			}
			set
			{
			}
		}

		/// <summary>
		/// 返回或设置Calendar选择的日期
		/// </summary>
		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x060054C9 RID: 21705 RVA: 0x00258E48 File Offset: 0x00257048
		// (set) Token: 0x060054CA RID: 21706 RVA: 0x00258E55 File Offset: 0x00257055
		public DateTime Value
		{
			get
			{
				return this.OO_.0oO00oo_..SelectionStart;
			}
			set
			{
				this.OO_.0oO00oo_..SelectionStart = value;
			}
		}

		// Token: 0x040022BC RID: 8892
		private MonthCalendar <<EMPTY_NAME>>;
	}
}
