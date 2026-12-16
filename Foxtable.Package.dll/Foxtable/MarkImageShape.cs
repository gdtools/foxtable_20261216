using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x02000158 RID: 344
	[ComVisible(true)]
	public class MarkImageShape : CustomShape
	{
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x000691DA File Offset: 0x000673DA
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x000691E2 File Offset: 0x000673E2
		public Image Image { get; set; }

		// Token: 0x06000FCA RID: 4042 RVA: 0x000691EB File Offset: 0x000673EB
		public MarkImageShape(Image A_0)
		{
			this.Image = A_0;
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x000691FC File Offset: 0x000673FC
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

		// Token: 0x04000609 RID: 1545
		[CompilerGenerated]
		private Image <<EMPTY_NAME>>;
	}
}
