using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x020004FC RID: 1276
	[ComVisible(true)]
	[o_00__("2119")]
	public class Calendar : Control
	{
		// Token: 0x060051C6 RID: 20934 RVA: 0x0021BDE1 File Offset: 0x00219FE1
		public Calendar(MonthCalendar A_0) : base(A_0, ControlTypeEnum.Calendar)
		{
			this.OO_.0oO00oo_. = A_0;
		}

		// Token: 0x170012C4 RID: 4804
		// (get) Token: 0x060051C7 RID: 20935 RVA: 0x0021BDF3 File Offset: 0x00219FF3
		// (set) Token: 0x060051C8 RID: 20936 RVA: 0x0021BE00 File Offset: 0x0021A000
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

		// Token: 0x170012C5 RID: 4805
		// (get) Token: 0x060051C9 RID: 20937 RVA: 0x0021BE0E File Offset: 0x0021A00E
		// (set) Token: 0x060051CA RID: 20938 RVA: 0x0021BE1B File Offset: 0x0021A01B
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

		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x060051CB RID: 20939 RVA: 0x0021BE29 File Offset: 0x0021A029
		// (set) Token: 0x060051CC RID: 20940 RVA: 0x0021BE36 File Offset: 0x0021A036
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

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x060051CD RID: 20941 RVA: 0x0021BE44 File Offset: 0x0021A044
		// (set) Token: 0x060051CE RID: 20942 RVA: 0x0021BE51 File Offset: 0x0021A051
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

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x060051CF RID: 20943 RVA: 0x0021BE5F File Offset: 0x0021A05F
		// (set) Token: 0x060051D0 RID: 20944 RVA: 0x0021BE6C File Offset: 0x0021A06C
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

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x060051D1 RID: 20945 RVA: 0x0021BE7C File Offset: 0x0021A07C
		// (set) Token: 0x060051D2 RID: 20946 RVA: 0x0021BE9C File Offset: 0x0021A09C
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

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x060051D3 RID: 20947 RVA: 0x0021BED0 File Offset: 0x0021A0D0
		// (set) Token: 0x060051D4 RID: 20948 RVA: 0x0021BEF0 File Offset: 0x0021A0F0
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

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x060051D5 RID: 20949 RVA: 0x0021BF21 File Offset: 0x0021A121
		// (set) Token: 0x060051D6 RID: 20950 RVA: 0x0021BF2E File Offset: 0x0021A12E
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

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x060051D7 RID: 20951 RVA: 0x0021BF3C File Offset: 0x0021A13C
		// (set) Token: 0x060051D8 RID: 20952 RVA: 0x0021BF49 File Offset: 0x0021A149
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

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x060051D9 RID: 20953 RVA: 0x0021BF57 File Offset: 0x0021A157
		// (set) Token: 0x060051DA RID: 20954 RVA: 0x0021BF64 File Offset: 0x0021A164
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

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x060051DB RID: 20955 RVA: 0x0021BF72 File Offset: 0x0021A172
		// (set) Token: 0x060051DC RID: 20956 RVA: 0x0021BF7F File Offset: 0x0021A17F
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

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x060051DD RID: 20957 RVA: 0x0021BF81 File Offset: 0x0021A181
		// (set) Token: 0x060051DE RID: 20958 RVA: 0x0021BF8E File Offset: 0x0021A18E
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

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x060051DF RID: 20959 RVA: 0x0021BF90 File Offset: 0x0021A190
		// (set) Token: 0x060051E0 RID: 20960 RVA: 0x0021BF9D File Offset: 0x0021A19D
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

		// Token: 0x040021CA RID: 8650
		private MonthCalendar <<EMPTY_NAME>>;
	}
}
