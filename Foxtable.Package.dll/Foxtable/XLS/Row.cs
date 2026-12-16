using System;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004E7 RID: 1255
	[o_00__("1158")]
	public class Row
	{
		// Token: 0x06005078 RID: 20600 RVA: 0x002195E8 File Offset: 0x002177E8
		internal Row(XLRow A_0)
		{
			this.O.O_oo0o0_0o. = A_0;
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06005079 RID: 20601 RVA: 0x002195F7 File Offset: 0x002177F7
		// (set) Token: 0x0600507A RID: 20602 RVA: 0x0021960A File Offset: 0x0021780A
		public int Height
		{
			get
			{
				return C1XLBook.TwipsToPixels((double)this.O.O_oo0o0_0o..Height);
			}
			set
			{
				this.O.O_oo0o0_0o..Height = C1XLBook.PixelsToTwips((double)value);
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x0600507B RID: 20603 RVA: 0x0021961E File Offset: 0x0021781E
		// (set) Token: 0x0600507C RID: 20604 RVA: 0x0021962B File Offset: 0x0021782B
		public bool PageBreak
		{
			get
			{
				return this.O.O_oo0o0_0o..PageBreak;
			}
			set
			{
				this.O.O_oo0o0_0o..PageBreak = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x0600507D RID: 20605 RVA: 0x00219639 File Offset: 0x00217839
		// (set) Token: 0x0600507E RID: 20606 RVA: 0x00219646 File Offset: 0x00217846
		public bool Visible
		{
			get
			{
				return this.O.O_oo0o0_0o..Visible;
			}
			set
			{
				this.O.O_oo0o0_0o..Visible = value;
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x0600507F RID: 20607 RVA: 0x00219654 File Offset: 0x00217854
		// (set) Token: 0x06005080 RID: 20608 RVA: 0x00219666 File Offset: 0x00217866
		public Style Style
		{
			get
			{
				return new Style(this.O.O_oo0o0_0o..Style);
			}
			set
			{
				if (value == null)
				{
					this.O.O_oo0o0_0o..Style = null;
					return;
				}
				this.O.O_oo0o0_0o..Style = value.o.o0__O_0oO.;
			}
		}

		// Token: 0x040021AE RID: 8622
		internal XLRow <<EMPTY_NAME>>;
	}
}
