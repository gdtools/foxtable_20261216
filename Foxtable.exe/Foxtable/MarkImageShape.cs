using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x02000165 RID: 357
	[ComVisible(true)]
	public class MarkImageShape : CustomShape
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0007E60E File Offset: 0x0007C80E
		// (set) Token: 0x060010CF RID: 4303 RVA: 0x0007E616 File Offset: 0x0007C816
		public Image Image { get; set; }

		// Token: 0x060010D0 RID: 4304 RVA: 0x0007E61F File Offset: 0x0007C81F
		public MarkImageShape(Image A_0)
		{
			this.Image = A_0;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0007E630 File Offset: 0x0007C830
		public override void Draw(Graphics g, RectangleF bounds, Style style)
		{
			g.DrawImage(this.Image, bounds);
			float? width = style.Border.Width;
			if (((width != null) ? new bool?(width.GetValueOrDefault() > 0f) : null).GetValueOrDefault() && style.Border.Style != null)
			{
				g.DrawRectangle(new Pen(style.Border.Color)
				{
					Width = style.Border.Width.Value,
					DashStyle = (System.Drawing.Drawing2D.DashStyle)style.Border.Style.Value
				}, Rectangle.Round(bounds));
			}
		}

		// Token: 0x0400067D RID: 1661
		[CompilerGenerated]
		private Image <<EMPTY_NAME>>;
	}
}
