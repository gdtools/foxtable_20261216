using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200000D RID: 13
	[ComVisible(true)]
	public class DatePicker : RibbonItem
	{
		// Token: 0x0600004E RID: 78 RVA: 0x000028EF File Offset: 0x00000AEF
		internal DatePicker(RibbonDatePicker A_0) : base(A_0)
		{
			this.OO._0. = A_0;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000028FF File Offset: 0x00000AFF
		public DatePicker(string A_0)
		{
			this.OO._0. = new RibbonDatePicker();
			this.o_0O.O_ooo_O0. = this.OO._0.;
			this.OO._0..ID = A_0;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000292C File Offset: 0x00000B2C
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002957 File Offset: 0x00000B57
		public object value
		{
			get
			{
				object result;
				if (this.ValueIsNull)
				{
					result = null;
				}
				else
				{
					result = this.OO._0..Value;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.OO._0..ValueIsNull = true;
					return;
				}
				this.OO._0..Value = Conversions.ToDate(value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000297A File Offset: 0x00000B7A
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002987 File Offset: 0x00000B87
		public string Label
		{
			get
			{
				return this.OO._0..Label;
			}
			set
			{
				this.OO._0..Label = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002995 File Offset: 0x00000B95
		// (set) Token: 0x06000055 RID: 85 RVA: 0x000029A2 File Offset: 0x00000BA2
		public int TextAreaWidth
		{
			get
			{
				return this.OO._0..TextAreaWidth;
			}
			set
			{
				this.OO._0..TextAreaWidth = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000029B0 File Offset: 0x00000BB0
		public bool ValueIsNull
		{
			get
			{
				return this.OO._0..ValueIsNull;
			}
		}

		// Token: 0x04000012 RID: 18
		internal RibbonDatePicker <<EMPTY_NAME>>;
	}
}
