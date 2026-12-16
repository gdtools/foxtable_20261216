using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1FlexGrid;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000301 RID: 769
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawCellEventArgs
	{
		// Token: 0x060029C5 RID: 10693 RVA: 0x0012B444 File Offset: 0x00129644
		public DrawCellEventArgs(Table A_0, Row A_1, Col A_2, OwnerDrawCellEventArgs A_3, C1FlexGrid A_4, bool A_5)
		{
			this.OOO.o. = A_0;
			this.OOO.o. = A_1;
			this.oO0OOO.O0_0. = A_2;
			this.OOO.o. = A_3;
			this.OOO.o. = A_4;
			this.OOO.o. = A_5;
		}

		/// <summary>
		/// 鼠标是否悬停在此单元格
		/// </summary>
		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060029C6 RID: 10694 RVA: 0x0012B47C File Offset: 0x0012967C
		public bool MouseHover
		{
			get
			{
				bool result;
				if (this.OOO.o..MouseRow == this.OOO.o..Row && this.OOO.o..MouseCol == this.OOO.o..Col)
				{
					result = true;
				}
				return result;
			}
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060029C7 RID: 10695 RVA: 0x0012B4BC File Offset: 0x001296BC
		public Table Table
		{
			get
			{
				return this.OOO.o.;
			}
		}

		/// <summary>
		/// 触发事件的Row
		/// </summary>
		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060029C8 RID: 10696 RVA: 0x0012B4C4 File Offset: 0x001296C4
		public Row Row
		{
			get
			{
				return this.OOO.o.;
			}
		}

		/// <summary>
		/// 触发事件的Col
		/// </summary>
		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060029C9 RID: 10697 RVA: 0x0012B4CC File Offset: 0x001296CC
		public Col Col
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
		}

		/// <summary>
		/// 获取或者设置要绘制的文本内容
		/// </summary>
		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060029CA RID: 10698 RVA: 0x0012B4D4 File Offset: 0x001296D4
		// (set) Token: 0x060029CB RID: 10699 RVA: 0x0012B4E1 File Offset: 0x001296E1
		public string Text
		{
			get
			{
				return this.OOO.o..Text;
			}
			set
			{
				this.OOO.o..Text = value;
			}
		}

		/// <summary>
		/// 是否是因为打印表而触发了DrawCell事件
		/// </summary>
		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060029CC RID: 10700 RVA: 0x0012B4EF File Offset: 0x001296EF
		public bool IsPrint
		{
			get
			{
				return this.OOO.o.;
			}
		}

		/// <summary>
		/// 获取或设置要打印的Image对象
		/// </summary>
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060029CD RID: 10701 RVA: 0x0012B4F7 File Offset: 0x001296F7
		// (set) Token: 0x060029CE RID: 10702 RVA: 0x0012B504 File Offset: 0x00129704
		public Image Image
		{
			get
			{
				return this.OOO.o..Image;
			}
			set
			{
				this.OOO.o..Image = value;
			}
		}

		/// <summary>
		/// 设置自定义样式的名称
		/// </summary>
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060029CF RID: 10703 RVA: 0x0012B512 File Offset: 0x00129712
		// (set) Token: 0x060029D0 RID: 10704 RVA: 0x0012B51A File Offset: 0x0012971A
		public string Style
		{
			get
			{
				return this.OOO.o.;
			}
			set
			{
				this.OOO.o. = value;
			}
		}

		/// <summary>
		/// 回一个Graphics对象，通过这个对象可以在单元格中绘制图形
		/// </summary>
		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060029D1 RID: 10705 RVA: 0x0012B523 File Offset: 0x00129723
		public Graphics Graphics
		{
			get
			{
				return this.OOO.o..Graphics;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x0012B530 File Offset: 0x00129730
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Rectangle Bounds
		{
			get
			{
				return this.OOO.o..Bounds;
			}
		}

		/// <summary>
		///  要绘制单元格的水平坐标位置，单位为像素
		/// </summary>
		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060029D3 RID: 10707 RVA: 0x0012B540 File Offset: 0x00129740
		public int X
		{
			get
			{
				return this.Bounds.X;
			}
		}

		/// <summary>
		///  要绘制单元格的水平垂直坐标位置，单位为像素
		/// </summary>
		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x0012B55C File Offset: 0x0012975C
		public int Y
		{
			get
			{
				return this.Bounds.Y;
			}
		}

		/// <summary>
		/// 要绘制单元格的宽度，单位为像素
		/// </summary>
		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060029D5 RID: 10709 RVA: 0x0012B578 File Offset: 0x00129778
		public int Width
		{
			get
			{
				return this.Bounds.Width;
			}
		}

		/// <summary>
		/// 要绘制单元格的高度，单位为像素
		/// </summary>
		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x0012B594 File Offset: 0x00129794
		public int Height
		{
			get
			{
				return this.Bounds.Height;
			}
		}

		/// <summary>
		/// 开始绘图
		/// </summary>
		// Token: 0x060029D7 RID: 10711 RVA: 0x0012B5AF File Offset: 0x001297AF
		public void StartDraw()
		{
			if (!this.OOO.o.)
			{
				this.OOO.o..DrawCell(DrawCellFlags.Background | DrawCellFlags.Border);
			}
			this.OO0O_O0000_.o. = true;
		}

		/// <summary>
		/// 结束绘图
		/// </summary>
		// Token: 0x060029D8 RID: 10712 RVA: 0x0012B5CC File Offset: 0x001297CC
		public void EndDraw()
		{
			if (Operators.CompareString(this.Text, "", true) > 0)
			{
				this.OOO.o..Text = this.Text;
			}
			if (!this.OOO.o.)
			{
				if (Operators.CompareString(this.Style, "", true) > 0 && this.OOO.o..Styles.Contains("User" + this.Style))
				{
					this.OOO.o..Style = this.OOO.o..Styles["User" + this.Style];
				}
				this.OOO.o..DrawCell(DrawCellFlags.Content);
				this.OOO.o..Handled = true;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060029D9 RID: 10713 RVA: 0x0012B67F File Offset: 0x0012987F
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		/// <summary>
		/// 单元格图表
		/// </summary>
		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060029DA RID: 10714 RVA: 0x0012B68C File Offset: 0x0012988C
		[o_00__("3740")]
		public CellChart Chart
		{
			get
			{
				if (this.oO0OOO.O0_0. == null)
				{
					this.oO0OOO.O0_0. = new CellChart();
				}
				return this.oO0OOO.O0_0.;
			}
		}

		/// <summary>
		/// 绘制单元格图表
		/// </summary>
		// Token: 0x060029DB RID: 10715 RVA: 0x0012B6A8 File Offset: 0x001298A8
		[o_00__("3740")]
		public void DrawChart()
		{
			this.Text = "";
			if (this.oO0OOO.O0_0..Values.Count < 2 || this.OOO.o..Bounds.Width <= 0 || this.OOO.o..Bounds.Height <= 0 || this.OOO.o..Bounds.Width < this.oO0OOO.O0_0..Space * 2 || this.OOO.o..Bounds.Height < this.oO0OOO.O0_0..Space * 2)
			{
				this.OOO.o..DrawCell();
				this.OOO.o..SetUserData(this.OOO.o..Row, this.OOO.o..Col, null);
				return;
			}
			this.OOO.o..SetUserData(this.OOO.o..Row, this.OOO.o..Col, string.Concat(new string[]
			{
				"@{",
				Conversions.ToString(this.oO0OOO.O0_0..Values.Count),
				",",
				Conversions.ToString(this.oO0OOO.O0_0..Space),
				"}"
			}));
			Rectangle rectangle;
			if (this.oO0OOO.O0_0..StartingValue == -1.7976931348623157E+308)
			{
				rectangle = this.OOO.o..Bounds;
			}
			else
			{
				rectangle = this.Table.ooo00o.O__o0.(this.OOO.o..Bounds, this.OOO.o..Row, this.OOO.o..Col);
				int num = this.oO0OOO.O0_0..Values.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					this.oO0OOO.O0_0..Values[i] = this.oO0OOO.O0_0..Values[i] - this.oO0OOO.O0_0..StartingValue;
				}
				this.oO0OOO.O0_0..AddValues(new object[]
				{
					0
				});
			}
			rectangle.Inflate(-this.Chart.Space, -this.Chart.Space);
			this.oO0OOO.O0_0..Width = rectangle.Width;
			this.oO0OOO.O0_0..Height = rectangle.Height;
			this.oO0OOO.O0_0..BackColor = Color.White;
			this.StartDraw();
			this.Chart.Data = this.Chart.Values;
			Bitmap bitmap = new Bitmap(this.oO0OOO.O0_0..Width, this.oO0OOO.O0_0..Height);
			this.Chart.DrawToBitmap(bitmap, this.Chart.Bounds);
			this.OOO.o..Graphics.DrawImageUnscaled(bitmap, new Point(this.OOO.o..Bounds.X + this.Chart.Space, this.OOO.o..Bounds.Y + this.Chart.Space));
			this.EndDraw();
			this.oO0OOO.O0_0..Values.Clear();
			this.oO0OOO.O0_0..Dispose();
		}

		// Token: 0x04001147 RID: 4423
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001148 RID: 4424
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001149 RID: 4425
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400114A RID: 4426
		private string <<EMPTY_NAME>>;

		// Token: 0x0400114B RID: 4427
		private OwnerDrawCellEventArgs <<EMPTY_NAME>>;

		// Token: 0x0400114C RID: 4428
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400114D RID: 4429
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400114E RID: 4430
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400114F RID: 4431
		private CellChart <<EMPTY_NAME>>;
	}
}
