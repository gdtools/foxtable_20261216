using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200000C RID: 12
	[ComVisible(true)]
	public class TimePicker : RibbonItem
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00002828 File Offset: 0x00000A28
		internal TimePicker(RibbonTimePicker A_0) : base(A_0)
		{
			this.oOoo.oO__OO_O. = A_0;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002838 File Offset: 0x00000A38
		public TimePicker(string A_0)
		{
			this.oOoo.oO__OO_O. = new RibbonTimePicker();
			this.o_0O.O_ooo_O0. = this.oOoo.oO__OO_O.;
			this.oOoo.oO__OO_O..ID = A_0;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002863 File Offset: 0x00000A63
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002870 File Offset: 0x00000A70
		public TimeSpan Value
		{
			get
			{
				return this.oOoo.oO__OO_O..Value;
			}
			set
			{
				this.oOoo.oO__OO_O..Value = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000287E File Offset: 0x00000A7E
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000288B File Offset: 0x00000A8B
		public string Label
		{
			get
			{
				return this.oOoo.oO__OO_O..Label;
			}
			set
			{
				this.oOoo.oO__OO_O..Label = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002899 File Offset: 0x00000A99
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000028A6 File Offset: 0x00000AA6
		public int TextAreaWidth
		{
			get
			{
				return this.oOoo.oO__OO_O..TextAreaWidth;
			}
			set
			{
				this.oOoo.oO__OO_O..TextAreaWidth = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000028B4 File Offset: 0x00000AB4
		public bool ValueIsNull
		{
			get
			{
				return this.oOoo.oO__OO_O..ValueIsNull;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000028C1 File Offset: 0x00000AC1
		// (set) Token: 0x0600004D RID: 77 RVA: 0x000028D1 File Offset: 0x00000AD1
		public bool LongTimeFormat
		{
			get
			{
				return this.oOoo.oO__OO_O..StandardFormat == RibbonTimeFormat.LongTime;
			}
			set
			{
				if (value)
				{
					this.oOoo.oO__OO_O..StandardFormat = RibbonTimeFormat.LongTime;
					return;
				}
				this.oOoo.oO__OO_O..StandardFormat = RibbonTimeFormat.ShortTime;
			}
		}

		// Token: 0x04000011 RID: 17
		internal RibbonTimePicker <<EMPTY_NAME>>;
	}
}
