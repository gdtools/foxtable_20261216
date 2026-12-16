using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.My;

namespace Foxtable.WinForm
{
	// Token: 0x0200051D RID: 1309
	[ComVisible(true)]
	[o_00__("1481")]
	public class Painter : Control
	{
		// Token: 0x060055B6 RID: 21942 RVA: 0x002224C9 File Offset: 0x002206C9
		internal Painter(Oo0oO A_0) : base(A_0, ControlTypeEnum.Painter)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x060055B7 RID: 21943 RVA: 0x002224DB File Offset: 0x002206DB
		// (set) Token: 0x060055B8 RID: 21944 RVA: 0x002224E8 File Offset: 0x002206E8
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0__o00_0_.0_..BorderStyle;
			}
			set
			{
				this.O0__o00_0_.0_..BorderStyle = value;
			}
		}

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060055B9 RID: 21945 RVA: 0x002224F6 File Offset: 0x002206F6
		// (set) Token: 0x060055BA RID: 21946 RVA: 0x00222503 File Offset: 0x00220703
		public bool AutoScroll
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScroll;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScroll = value;
			}
		}

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060055BB RID: 21947 RVA: 0x00222511 File Offset: 0x00220711
		// (set) Token: 0x060055BC RID: 21948 RVA: 0x0022251E File Offset: 0x0022071E
		public Size ExtendSize
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollMinSize;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollMinSize = value;
			}
		}

		// Token: 0x17001496 RID: 5270
		// (get) Token: 0x060055BD RID: 21949 RVA: 0x0022252C File Offset: 0x0022072C
		[o_00__("1482")]
		public Graphics Graphics
		{
			get
			{
				Graphics result;
				if (this.a != null)
				{
					result = this.a;
				}
				else
				{
					if (this.O0__o00_0_.0_..o0O__.0__0.() == null)
					{
						if (this.O0__o00_0_.0_..AutoScrollMinSize.IsEmpty)
						{
							this.O0__o00_0_.0_..OO_ooo.O__O0.(new Bitmap(this.O0__o00_0_.0_..ClientSize.Width, this.O0__o00_0_.0_..ClientSize.Height));
						}
						else
						{
							this.O0__o00_0_.0_..OO_ooo.O__O0.(new Bitmap(this.O0__o00_0_.0_..AutoScrollMinSize.Width, this.O0__o00_0_.0_..AutoScrollMinSize.Height));
						}
					}
					this.a = Graphics.FromImage(this.O0__o00_0_.0_..o0O__.0__0.());
					this.a.SmoothingMode = SmoothingMode.AntiAlias;
					this.a.TextRenderingHint = TextRenderingHint.AntiAlias;
					result = this.a;
				}
				return result;
			}
		}

		// Token: 0x060055BE RID: 21950 RVA: 0x00222616 File Offset: 0x00220816
		public void Repaint()
		{
			this.O0__o00_0_.0_..BackgroundImage = null;
			if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
			{
				this.O0__o00_0_.0_..BackgroundImage = this.O0__o00_0_.0_..o0O__.0__0.();
			}
		}

		// Token: 0x060055BF RID: 21951 RVA: 0x00222647 File Offset: 0x00220847
		public void Save(string FileName)
		{
			if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
			{
				this.O0__o00_0_.0_..o0O__.0__0.().Save(FileName, O00O0_oo_.O_._0o_Oo0.(FileName));
			}
		}

		// Token: 0x17001497 RID: 5271
		// (get) Token: 0x060055C0 RID: 21952 RVA: 0x00222670 File Offset: 0x00220870
		public Image Image
		{
			get
			{
				Image result;
				if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
				{
					result = this.O0__o00_0_.0_..o0O__.0__0.();
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x060055C1 RID: 21953 RVA: 0x0022269B File Offset: 0x0022089B
		public void Copy()
		{
			c.oo0o__o00O._.().Clipboard.SetImage(this.Image);
		}

		// Token: 0x0400221E RID: 8734
		private Oo0oO <<EMPTY_NAME>>;

		// Token: 0x0400221F RID: 8735
		private Graphics a;
	}
}
