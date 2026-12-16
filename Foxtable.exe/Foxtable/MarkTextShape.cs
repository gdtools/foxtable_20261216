using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x02000166 RID: 358
	[ComVisible(true)]
	public class MarkTextShape : CustomShape
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0007E6EC File Offset: 0x0007C8EC
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x0007E6F4 File Offset: 0x0007C8F4
		public string Text { get; set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0007E6FD File Offset: 0x0007C8FD
		// (set) Token: 0x060010D5 RID: 4309 RVA: 0x0007E705 File Offset: 0x0007C905
		public int Margin { get; set; }

		// Token: 0x060010D6 RID: 4310 RVA: 0x0007E70E File Offset: 0x0007C90E
		internal MarkTextShape(string A_0)
		{
			this.Margin = 1;
			this.Text = A_0;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0007E724 File Offset: 0x0007C924
		internal MarkTextShape(string A_0, int A_1)
		{
			this.Margin = 1;
			this.Text = A_0;
			this.Margin = A_1;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0007E744 File Offset: 0x0007C944
		public override RectangleF GetDrawingBounds(Graphics g, RectangleF bounds, Style style)
		{
			SizeF sizeF = g.MeasureString(this.Text, style.Font);
			bounds.Height = sizeF.Height + (float)(this.Margin * 2);
			bounds.Width = sizeF.Width + (float)(this.Margin * 2);
			float? width = style.Border.Width;
			if (((width != null) ? new bool?(width.GetValueOrDefault() > 0f) : null).GetValueOrDefault() && style.Border.Style != null)
			{
				bounds.Width += style.Border.Width.Value * 2f;
				bounds.Height += style.Border.Width.Value * 2f;
			}
			bounds.X = bounds.X - bounds.Width / 2f + 5f;
			bounds.Y = bounds.Y - bounds.Height / 2f + 5f;
			return bounds;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0007E87C File Offset: 0x0007CA7C
		public override void Draw(Graphics g, RectangleF bounds, Style style)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			if (style.BackColor.ToArgb() != 0)
			{
				SolidBrush brush = new SolidBrush(style.BackColor);
				g.FillRectangle(brush, bounds);
			}
			SolidBrush brush2 = new SolidBrush(style.ForeColor);
			g.DrawString(this.Text, style.Font, brush2, bounds, stringFormat);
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

		// Token: 0x0400067E RID: 1662
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400067F RID: 1663
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;
	}
}
