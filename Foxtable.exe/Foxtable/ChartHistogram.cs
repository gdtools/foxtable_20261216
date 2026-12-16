using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable
{
	// Token: 0x020003BB RID: 955
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ChartHistogram
	{
		// Token: 0x06003E2D RID: 15917 RVA: 0x001C0736 File Offset: 0x001BE936
		public ChartHistogram(ChartDataSeries A_0)
		{
			this.oO__o00Oo0_.O. = A_0;
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x001C0745 File Offset: 0x001BE945
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x001C0757 File Offset: 0x001BE957
		[o_00__("0981")]
		public double IntervalStart
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.IntervalStart;
			}
			set
			{
				this.oO__o00Oo0_.O..Histogram.IntervalStart = value;
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x001C076A File Offset: 0x001BE96A
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x001C077C File Offset: 0x001BE97C
		[o_00__("0981")]
		public double IntervalWidth
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.IntervalWidth;
			}
			set
			{
				this.oO__o00Oo0_.O..Histogram.IntervalWidth = value;
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06003E32 RID: 15922 RVA: 0x001C078F File Offset: 0x001BE98F
		// (set) Token: 0x06003E33 RID: 15923 RVA: 0x001C07A1 File Offset: 0x001BE9A1
		[o_00__("0981")]
		public int IntervalNumber
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.IntervalNumber;
			}
			set
			{
				this.oO__o00Oo0_.O..Histogram.IntervalNumber = value;
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06003E34 RID: 15924 RVA: 0x001C07B4 File Offset: 0x001BE9B4
		[o_00__("0981")]
		public double AboveIntervalCount
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.AboveIntervalCount;
			}
		}

		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06003E35 RID: 15925 RVA: 0x001C07C6 File Offset: 0x001BE9C6
		[o_00__("0981")]
		public double BelowIntervalCount
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.BelowIntervalCount;
			}
		}

		// Token: 0x0400195A RID: 6490
		private ChartDataSeries <<EMPTY_NAME>>;
	}
}
