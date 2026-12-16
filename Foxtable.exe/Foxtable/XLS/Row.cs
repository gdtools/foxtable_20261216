using System;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004FA RID: 1274
	[o_00__("1158")]
	public class Row
	{
		// Token: 0x06005362 RID: 21346 RVA: 0x002564A0 File Offset: 0x002546A0
		internal Row(XLRow A_0)
		{
			this.O.O_oo0o0_0o. = A_0;
		}

		/// <summary>
		/// 行高
		/// </summary>
		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06005363 RID: 21347 RVA: 0x002564AF File Offset: 0x002546AF
		// (set) Token: 0x06005364 RID: 21348 RVA: 0x002564C2 File Offset: 0x002546C2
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

		/// <summary>
		/// 是否在该行强制换页
		/// </summary>
		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06005365 RID: 21349 RVA: 0x002564D6 File Offset: 0x002546D6
		// (set) Token: 0x06005366 RID: 21350 RVA: 0x002564E3 File Offset: 0x002546E3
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

		/// <summary>
		/// 是否显示该行
		/// </summary>
		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06005367 RID: 21351 RVA: 0x002564F1 File Offset: 0x002546F1
		// (set) Token: 0x06005368 RID: 21352 RVA: 0x002564FE File Offset: 0x002546FE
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

		/// <summary>
		/// 设置行的样式
		/// </summary>
		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06005369 RID: 21353 RVA: 0x0025650C File Offset: 0x0025470C
		// (set) Token: 0x0600536A RID: 21354 RVA: 0x0025651E File Offset: 0x0025471E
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

		// Token: 0x040022A0 RID: 8864
		internal XLRow <<EMPTY_NAME>>;
	}
}
