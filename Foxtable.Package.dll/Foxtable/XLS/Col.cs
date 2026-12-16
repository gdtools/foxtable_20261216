using System;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004DD RID: 1245
	[o_00__("1159")]
	public class Col
	{
		// Token: 0x0600501C RID: 20508 RVA: 0x00218DBE File Offset: 0x00216FBE
		internal Col(XLColumn A_0)
		{
			this.OoO._0_O. = A_0;
		}

		// Token: 0x1700120C RID: 4620
		// (get) Token: 0x0600501D RID: 20509 RVA: 0x00218DCD File Offset: 0x00216FCD
		// (set) Token: 0x0600501E RID: 20510 RVA: 0x00218DE0 File Offset: 0x00216FE0
		public int Width
		{
			get
			{
				return C1XLBook.TwipsToPixels((double)this.OoO._0_O..Width);
			}
			set
			{
				this.OoO._0_O..Width = C1XLBook.PixelsToTwips((double)value);
			}
		}

		// Token: 0x1700120D RID: 4621
		// (get) Token: 0x0600501F RID: 20511 RVA: 0x00218DF4 File Offset: 0x00216FF4
		// (set) Token: 0x06005020 RID: 20512 RVA: 0x00218E01 File Offset: 0x00217001
		public bool PageBreak
		{
			get
			{
				return this.OoO._0_O..PageBreak;
			}
			set
			{
				this.OoO._0_O..PageBreak = value;
			}
		}

		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x06005021 RID: 20513 RVA: 0x00218E0F File Offset: 0x0021700F
		// (set) Token: 0x06005022 RID: 20514 RVA: 0x00218E1C File Offset: 0x0021701C
		public bool Visible
		{
			get
			{
				return this.OoO._0_O..Visible;
			}
			set
			{
				this.OoO._0_O..Visible = value;
			}
		}

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x06005023 RID: 20515 RVA: 0x00218E2A File Offset: 0x0021702A
		// (set) Token: 0x06005024 RID: 20516 RVA: 0x00218E3C File Offset: 0x0021703C
		public Style Style
		{
			get
			{
				return new Style(this.OoO._0_O..Style);
			}
			set
			{
				if (value == null)
				{
					this.OoO._0_O..Style = null;
					return;
				}
				this.OoO._0_O..Style = value.o.o0__O_0oO.;
			}
		}

		// Token: 0x0400218B RID: 8587
		internal XLColumn <<EMPTY_NAME>>;
	}
}
