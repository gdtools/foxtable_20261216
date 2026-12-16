using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable
{
	// Token: 0x020003AB RID: 939
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ChartHistogram
	{
		// Token: 0x06003BBF RID: 15295 RVA: 0x0019AD62 File Offset: 0x00198F62
		public ChartHistogram(ChartDataSeries A_0)
		{
			this.oO__o00Oo0_.O. = A_0;
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x0019AD71 File Offset: 0x00198F71
		// (set) Token: 0x06003BC1 RID: 15297 RVA: 0x0019AD83 File Offset: 0x00198F83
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

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06003BC2 RID: 15298 RVA: 0x0019AD96 File Offset: 0x00198F96
		// (set) Token: 0x06003BC3 RID: 15299 RVA: 0x0019ADA8 File Offset: 0x00198FA8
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

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06003BC4 RID: 15300 RVA: 0x0019ADBB File Offset: 0x00198FBB
		// (set) Token: 0x06003BC5 RID: 15301 RVA: 0x0019ADCD File Offset: 0x00198FCD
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

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06003BC6 RID: 15302 RVA: 0x0019ADE0 File Offset: 0x00198FE0
		[o_00__("0981")]
		public double AboveIntervalCount
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.AboveIntervalCount;
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x0019ADF2 File Offset: 0x00198FF2
		[o_00__("0981")]
		public double BelowIntervalCount
		{
			get
			{
				return this.oO__o00Oo0_.O..Histogram.BelowIntervalCount;
			}
		}

		// Token: 0x04001880 RID: 6272
		private ChartDataSeries <<EMPTY_NAME>>;
	}
}
