using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000516 RID: 1302
	[ComVisible(true)]
	public class ChartDataArray
	{
		// Token: 0x06005643 RID: 22083 RVA: 0x0025AE1B File Offset: 0x0025901B
		public ChartDataArray(ChartDataArray A_0)
		{
			this.o0o0_.___Ooo. = A_0;
		}

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06005644 RID: 22084 RVA: 0x0025AE2A File Offset: 0x0025902A
		// (set) Token: 0x06005645 RID: 22085 RVA: 0x0025AE37 File Offset: 0x00259037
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

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06005646 RID: 22086 RVA: 0x0025AE45 File Offset: 0x00259045
		// (set) Token: 0x06005647 RID: 22087 RVA: 0x0025AE52 File Offset: 0x00259052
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

		// Token: 0x17001383 RID: 4995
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

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x0600564A RID: 22090 RVA: 0x0025AE97 File Offset: 0x00259097
		public double Mean
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Mean;
			}
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x0600564B RID: 22091 RVA: 0x0025AEA9 File Offset: 0x002590A9
		public double Median
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Median;
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x0600564C RID: 22092 RVA: 0x0025AEBB File Offset: 0x002590BB
		public double StdDev
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.StdDev;
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x0600564D RID: 22093 RVA: 0x0025AECD File Offset: 0x002590CD
		public double Variance
		{
			get
			{
				return this.o0o0_.___Ooo..Statistics.Variance;
			}
		}

		// Token: 0x040022C5 RID: 8901
		private ChartDataArray <<EMPTY_NAME>>;
	}
}
