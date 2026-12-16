using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000503 RID: 1283
	[ComVisible(true)]
	public class ChartDataArray
	{
		// Token: 0x06005359 RID: 21337 RVA: 0x0021DF63 File Offset: 0x0021C163
		public ChartDataArray(ChartDataArray A_0)
		{
			this.o0o0_.___Ooo. = A_0;
		}

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x0600535A RID: 21338 RVA: 0x0021DF72 File Offset: 0x0021C172
		// (set) Token: 0x0600535B RID: 21339 RVA: 0x0021DF7F File Offset: 0x0021C17F
		public string DataField
		{
			get
			{
				return this.o0o0_.___Ooo..DataField;
			}
			set
			{
				this.o0o0_.___Ooo..DataField = value;
			}
		}

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x0600535C RID: 21340 RVA: 0x0021DF8D File Offset: 0x0021C18D
		// (set) Token: 0x0600535D RID: 21341 RVA: 0x0021DF9A File Offset: 0x0021C19A
		public Type DataType
		{
			get
			{
				return this.o0o0_.___Ooo..DataType;
			}
			set
			{
				this.o0o0_.___Ooo..DataType = value;
			}
		}

		// Token: 0x1700137E RID: 4990
		public object this[int Index]
		{
			get
			{
				return this.o0o0_.___Ooo.[Index];
			}
			set
			{
				if (value is byte)
				{
					value = Conversions.ToInteger(value);
				}
				this.o0o0_.___Ooo.[Index] = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06005360 RID: 21344 RVA: 0x0021DFDF File Offset: 0x0021C1DF
		public double Mean
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Mean;
			}
		}

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x06005361 RID: 21345 RVA: 0x0021DFF1 File Offset: 0x0021C1F1
		public double Median
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Median;
			}
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06005362 RID: 21346 RVA: 0x0021E003 File Offset: 0x0021C203
		public double StdDev
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.StdDev;
			}
		}

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06005363 RID: 21347 RVA: 0x0021E015 File Offset: 0x0021C215
		public double Variance
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Variance;
			}
		}

		// Token: 0x040021D3 RID: 8659
		private ChartDataArray <<EMPTY_NAME>>;
	}
}
