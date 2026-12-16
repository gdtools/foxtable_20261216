using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200000C RID: 12
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class LineControl : Control
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002A48 File Offset: 0x00000C48
		public LineControl()
		{
			this.ThicknessValue = 1;
			this.DashStyleValue = DashStyleEnum.Solid;
			base.Width = 100;
			base.Height = 30;
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.BackColor = Color.Transparent;
			this.DoubleBuffered = true;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002AA3 File Offset: 0x00000CA3
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002AAB File Offset: 0x00000CAB
		public int Thickness
		{
			get
			{
				return this.ThicknessValue;
			}
			set
			{
				this.ThicknessValue = Math.Max(1, value);
				base.Invalidate();
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002AC0 File Offset: 0x00000CC0
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002AC8 File Offset: 0x00000CC8
		public LineDirectionEnum Direction
		{
			get
			{
				return this.DirectionValue;
			}
			set
			{
				this.DirectionValue = value;
				base.Invalidate();
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002AD7 File Offset: 0x00000CD7
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002ADF File Offset: 0x00000CDF
		public DashStyleEnum DashStyle
		{
			get
			{
				return this.DashStyleValue;
			}
			set
			{
				this.DashStyleValue = value;
				base.Invalidate();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002AF0 File Offset: 0x00000CF0
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			GraphicsPath graphicsPath = new GraphicsPath();
			Pen pen = new Pen(this.ForeColor, (float)this.Thickness);
			pen.DashStyle = (DashStyle)this.DashStyleValue;
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			switch (this.Direction)
			{
			case LineDirectionEnum.Horizontal:
			{
				int num = base.ClientSize.Height / 2;
				graphicsPath.AddRectangle(new Rectangle(0, num - this.Thickness / 2, base.ClientSize.Width, this.Thickness));
				e.Graphics.DrawLine(pen, 0, num, base.ClientSize.Width, num);
				break;
			}
			case LineDirectionEnum.Vertical:
			{
				int num2 = base.ClientSize.Width / 2;
				e.Graphics.DrawLine(pen, num2, 0, num2, base.ClientSize.Height);
				graphicsPath.AddRectangle(new Rectangle(num2 - this.Thickness / 2, 0, this.Thickness, base.Height));
				break;
			}
			case LineDirectionEnum.DiagonalDescending:
			{
				double num3 = Math.Pow(Math.Pow((double)base.ClientSize.Height, 2.0) + Math.Pow((double)base.ClientSize.Width, 2.0), 0.5);
				double num4 = (double)this.Thickness / 2.0 * num3 / (double)base.ClientSize.Height;
				double num5 = (double)this.Thickness / 2.0 * num3 / (double)base.ClientSize.Width;
				Point[] array = new Point[]
				{
					new Point((int)Math.Round(num4), 0),
					new Point(base.ClientSize.Width, (int)Math.Round((double)base.ClientSize.Height - num5)),
					new Point(base.ClientSize.Width, base.ClientSize.Height),
					new Point((int)Math.Round((double)base.ClientSize.Width - num4), base.ClientSize.Height),
					new Point(0, (int)Math.Round(num5)),
					new Point(0, 0)
				};
				e.Graphics.DrawLine(pen, array[5], array[2]);
				graphicsPath.AddPolygon(array);
				break;
			}
			case LineDirectionEnum.DiagonalAscending:
			{
				double num6 = Math.Pow(Math.Pow((double)base.ClientSize.Height, 2.0) + Math.Pow((double)base.ClientSize.Width, 2.0), 0.5);
				double num7 = (double)this.Thickness / 2.0 * num6 / (double)base.ClientSize.Height;
				double num8 = (double)this.Thickness / 2.0 * num6 / (double)base.ClientSize.Width;
				Point[] array2 = new Point[]
				{
					new Point((int)Math.Round(num7), base.ClientSize.Height),
					new Point(base.ClientSize.Width, (int)Math.Round(num8)),
					new Point(base.ClientSize.Width, 0),
					new Point((int)Math.Round((double)base.ClientSize.Width - num7), 0),
					new Point(0, (int)Math.Round((double)base.ClientSize.Height - num8)),
					new Point(0, base.ClientSize.Height)
				};
				e.Graphics.DrawLine(pen, array2[5], array2[2]);
				graphicsPath.AddPolygon(array2);
				break;
			}
			}
			e.Graphics.DrawPath(new Pen(Color.Transparent), graphicsPath);
			base.Region = new Region(graphicsPath);
		}

		// Token: 0x0400002C RID: 44
		private LineDirectionEnum DirectionValue;

		// Token: 0x0400002D RID: 45
		private int ThicknessValue;

		// Token: 0x0400002E RID: 46
		private DashStyleEnum DashStyleValue;
	}
}
