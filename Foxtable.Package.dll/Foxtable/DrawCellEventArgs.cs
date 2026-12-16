using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1FlexGrid;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002F2 RID: 754
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawCellEventArgs
	{
		// Token: 0x060027A6 RID: 10150 RVA: 0x0010BFA0 File Offset: 0x0010A1A0
		public DrawCellEventArgs(Table A_0, Row A_1, Col A_2, OwnerDrawCellEventArgs A_3, C1FlexGrid A_4, bool A_5)
		{
			this.OOO.o. = A_0;
			this.OOO.o. = A_1;
			this.oO0OOO.O0_0. = A_2;
			this.OOO.o. = A_3;
			this.OOO.o. = A_4;
			this.OOO.o. = A_5;
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x0010BFD8 File Offset: 0x0010A1D8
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

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060027A8 RID: 10152 RVA: 0x0010C018 File Offset: 0x0010A218
		public Table Table
		{
			get
			{
				return this.OOO.o.;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x0010C020 File Offset: 0x0010A220
		public Row Row
		{
			get
			{
				return this.OOO.o.;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x0010C028 File Offset: 0x0010A228
		public Col Col
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x0010C030 File Offset: 0x0010A230
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x0010C03D File Offset: 0x0010A23D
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

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x0010C04B File Offset: 0x0010A24B
		public bool IsPrint
		{
			get
			{
				return this.OOO.o.;
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060027AE RID: 10158 RVA: 0x0010C053 File Offset: 0x0010A253
		// (set) Token: 0x060027AF RID: 10159 RVA: 0x0010C060 File Offset: 0x0010A260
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

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060027B0 RID: 10160 RVA: 0x0010C06E File Offset: 0x0010A26E
		// (set) Token: 0x060027B1 RID: 10161 RVA: 0x0010C076 File Offset: 0x0010A276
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

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060027B2 RID: 10162 RVA: 0x0010C07F File Offset: 0x0010A27F
		public Graphics Graphics
		{
			get
			{
				return this.OOO.o..Graphics;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x0010C08C File Offset: 0x0010A28C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Rectangle Bounds
		{
			get
			{
				return this.OOO.o..Bounds;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060027B4 RID: 10164 RVA: 0x0010C09C File Offset: 0x0010A29C
		public int X
		{
			get
			{
				return this.Bounds.X;
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x0010C0B8 File Offset: 0x0010A2B8
		public int Y
		{
			get
			{
				return this.Bounds.Y;
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x0010C0D4 File Offset: 0x0010A2D4
		public int Width
		{
			get
			{
				return this.Bounds.Width;
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x0010C0F0 File Offset: 0x0010A2F0
		public int Height
		{
			get
			{
				return this.Bounds.Height;
			}
		}

		// Token: 0x060027B8 RID: 10168 RVA: 0x0010C10B File Offset: 0x0010A30B
		public void StartDraw()
		{
			if (!this.OOO.o.)
			{
				this.OOO.o..DrawCell(DrawCellFlags.Background | DrawCellFlags.Border);
			}
			this.OO0O_O0000_.o. = true;
		}

		// Token: 0x060027B9 RID: 10169 RVA: 0x0010C128 File Offset: 0x0010A328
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

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060027BA RID: 10170 RVA: 0x0010C1DB File Offset: 0x0010A3DB
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x0010C1E8 File Offset: 0x0010A3E8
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

		// Token: 0x060027BC RID: 10172 RVA: 0x0010C204 File Offset: 0x0010A404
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

		// Token: 0x04001077 RID: 4215
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001078 RID: 4216
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001079 RID: 4217
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400107A RID: 4218
		private string <<EMPTY_NAME>>;

		// Token: 0x0400107B RID: 4219
		private OwnerDrawCellEventArgs <<EMPTY_NAME>>;

		// Token: 0x0400107C RID: 4220
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x0400107D RID: 4221
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400107E RID: 4222
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400107F RID: 4223
		private CellChart <<EMPTY_NAME>>;
	}
}
