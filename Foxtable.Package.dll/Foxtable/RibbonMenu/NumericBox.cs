using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200000E RID: 14
	[ComVisible(true)]
	public class NumericBox : RibbonItem
	{
		// Token: 0x06000057 RID: 87 RVA: 0x000029BD File Offset: 0x00000BBD
		internal NumericBox(RibbonNumericBox A_0) : base(A_0)
		{
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000029CD File Offset: 0x00000BCD
		public NumericBox(string A_0)
		{
			this.ooO0O0o.O. = new RibbonNumericBox();
			this.o_0O.O_ooo_O0. = this.ooO0O0o.O.;
			this.ooO0O0o.O..ID = A_0;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000029F8 File Offset: 0x00000BF8
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00002A05 File Offset: 0x00000C05
		public decimal Minimum
		{
			get
			{
				return this.ooO0O0o.O..Minimum;
			}
			set
			{
				this.ooO0O0o.O..Minimum = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002A13 File Offset: 0x00000C13
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00002A20 File Offset: 0x00000C20
		public decimal Maximum
		{
			get
			{
				return this.ooO0O0o.O..Maximum;
			}
			set
			{
				this.ooO0O0o.O..Maximum = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00002A5B File Offset: 0x00000C5B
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
					result = this.ooO0O0o.O..Value;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.ooO0O0o.O..ValueIsNull = true;
					return;
				}
				this.ooO0O0o.O..Value = Conversions.ToDecimal(value);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002A7E File Offset: 0x00000C7E
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00002A8B File Offset: 0x00000C8B
		public decimal Increment
		{
			get
			{
				return this.ooO0O0o.O..Increment;
			}
			set
			{
				this.ooO0O0o.O..Increment = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002A99 File Offset: 0x00000C99
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00002AA6 File Offset: 0x00000CA6
		public string Label
		{
			get
			{
				return this.ooO0O0o.O..Label;
			}
			set
			{
				this.ooO0O0o.O..Label = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002AB4 File Offset: 0x00000CB4
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00002AC1 File Offset: 0x00000CC1
		public int TextAreaWidth
		{
			get
			{
				return this.ooO0O0o.O..TextAreaWidth;
			}
			set
			{
				this.ooO0O0o.O..TextAreaWidth = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002ACF File Offset: 0x00000CCF
		public bool ValueIsNull
		{
			get
			{
				return this.ooO0O0o.O..ValueIsNull;
			}
		}

		// Token: 0x04000013 RID: 19
		internal RibbonNumericBox <<EMPTY_NAME>>;
	}
}
