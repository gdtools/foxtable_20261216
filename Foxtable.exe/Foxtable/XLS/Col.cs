using System;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004F0 RID: 1264
	[o_00__("1159")]
	public class Col
	{
		// Token: 0x06005306 RID: 21254 RVA: 0x00255C76 File Offset: 0x00253E76
		internal Col(XLColumn A_0)
		{
			this.OoO._0_O. = A_0;
		}

		/// <summary>
		/// 列宽
		/// </summary>
		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x00255C85 File Offset: 0x00253E85
		// (set) Token: 0x06005308 RID: 21256 RVA: 0x00255C98 File Offset: 0x00253E98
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

		/// <summary>
		/// 打印工作表时，是否在该列强制水平分页
		/// </summary>
		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x06005309 RID: 21257 RVA: 0x00255CAC File Offset: 0x00253EAC
		// (set) Token: 0x0600530A RID: 21258 RVA: 0x00255CB9 File Offset: 0x00253EB9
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

		/// <summary>
		/// 此列是否可见
		/// </summary>
		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x00255CC7 File Offset: 0x00253EC7
		// (set) Token: 0x0600530C RID: 21260 RVA: 0x00255CD4 File Offset: 0x00253ED4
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

		/// <summary>
		/// 设置列的样式
		/// </summary>
		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600530D RID: 21261 RVA: 0x00255CE2 File Offset: 0x00253EE2
		// (set) Token: 0x0600530E RID: 21262 RVA: 0x00255CF4 File Offset: 0x00253EF4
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

		// Token: 0x0400227D RID: 8829
		internal XLColumn <<EMPTY_NAME>>;
	}
}
