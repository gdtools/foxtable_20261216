using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x02000159 RID: 345
	[ComVisible(true)]
	public class MarkTextShape : CustomShape
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x000692B8 File Offset: 0x000674B8
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x000692C0 File Offset: 0x000674C0
		public string Text { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x000692C9 File Offset: 0x000674C9
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x000692D1 File Offset: 0x000674D1
		public int Margin { get; set; }

		// Token: 0x06000FD0 RID: 4048 RVA: 0x000692DA File Offset: 0x000674DA
		internal MarkTextShape(string A_0)
		{
			this.Margin = 1;
			this.Text = A_0;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x000692F0 File Offset: 0x000674F0
		internal MarkTextShape(string A_0, int A_1)
		{
			this.Margin = 1;
			this.Text = A_0;
			this.Margin = A_1;
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x00069310 File Offset: 0x00067510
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

		// Token: 0x06000FD3 RID: 4051 RVA: 0x00069448 File Offset: 0x00067648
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

		// Token: 0x0400060A RID: 1546
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400060B RID: 1547
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;
	}
}
