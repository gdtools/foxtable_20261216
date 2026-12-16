using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C9 RID: 457
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMFontProperty
	{
		// Token: 0x06001616 RID: 5654 RVA: 0x00099CDA File Offset: 0x00097EDA
		public IMFontProperty(CellStyle A_0, CellStyle A_1)
		{
			this.o_oo_O.O. = SystemColors.WindowText;
			this.OO.0_00O_0. = SystemColors.WindowText;
			this.o_oo_O.O. = A_0;
			this.OO.0_00O_0. = A_1;
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x00099D06 File Offset: 0x00097F06
		// (set) Token: 0x06001618 RID: 5656 RVA: 0x00099D18 File Offset: 0x00097F18
		public string MyFontName
		{
			get
			{
				return this.o_oo_O.O..Font.Name;
			}
			set
			{
				this.o_oo_O.O. = value;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x00099D21 File Offset: 0x00097F21
		// (set) Token: 0x0600161A RID: 5658 RVA: 0x00099D33 File Offset: 0x00097F33
		public float MyFontSize
		{
			get
			{
				return this.o_oo_O.O..Font.Size;
			}
			set
			{
				this.o_oo_O.O. = value;
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00099D3C File Offset: 0x00097F3C
		// (set) Token: 0x0600161C RID: 5660 RVA: 0x00099D4E File Offset: 0x00097F4E
		public int MyFontStyle
		{
			get
			{
				return (int)this.o_oo_O.O..Font.Style;
			}
			set
			{
				this.o_oo_O.O. = value;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600161D RID: 5661 RVA: 0x00099D57 File Offset: 0x00097F57
		// (set) Token: 0x0600161E RID: 5662 RVA: 0x00099D64 File Offset: 0x00097F64
		public Color MyFontColor
		{
			get
			{
				return this.o_oo_O.O..ForeColor;
			}
			set
			{
				this.o_oo_O.O. = value;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600161F RID: 5663 RVA: 0x00099D6D File Offset: 0x00097F6D
		// (set) Token: 0x06001620 RID: 5664 RVA: 0x00099D7F File Offset: 0x00097F7F
		public string budyFontName
		{
			get
			{
				return this.OO.0_00O_0..Font.Name;
			}
			set
			{
				this.OO.0_00O_0. = value;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001621 RID: 5665 RVA: 0x00099D88 File Offset: 0x00097F88
		// (set) Token: 0x06001622 RID: 5666 RVA: 0x00099D9A File Offset: 0x00097F9A
		public float budyFontSize
		{
			get
			{
				return this.OO.0_00O_0..Font.Size;
			}
			set
			{
				this.OO.0_00O_0. = value;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00099DA3 File Offset: 0x00097FA3
		// (set) Token: 0x06001624 RID: 5668 RVA: 0x00099DB5 File Offset: 0x00097FB5
		public int budyFontStyle
		{
			get
			{
				return (int)this.OO.0_00O_0..Font.Style;
			}
			set
			{
				this.OO.0_00O_0. = value;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001625 RID: 5669 RVA: 0x00099DBE File Offset: 0x00097FBE
		// (set) Token: 0x06001626 RID: 5670 RVA: 0x00099DCB File Offset: 0x00097FCB
		public Color budyFontColor
		{
			get
			{
				return this.OO.0_00O_0..ForeColor;
			}
			set
			{
				this.OO.0_00O_0. = value;
			}
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x00099DD4 File Offset: 0x00097FD4
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.o_oo_O.O., "", true) > 0 && this.o_oo_O.O. > 0f)
			{
				Font font = new Font(this.o_oo_O.O., this.o_oo_O.O., (FontStyle)this.o_oo_O.O.);
				this.o_oo_O.O..Font = font;
			}
			this.o_oo_O.O..ForeColor = this.o_oo_O.O.;
			if (Operators.CompareString(this.OO.0_00O_0., "", true) > 0 && this.OO.0_00O_0. > 0f)
			{
				Font font2 = new Font(this.OO.0_00O_0., this.OO.0_00O_0., (FontStyle)this.OO.0_00O_0.);
				this.OO.0_00O_0..Font = font2;
			}
			this.OO.0_00O_0..ForeColor = this.OO.0_00O_0.;
		}

		// Token: 0x040008BA RID: 2234
		private CellStyle <<EMPTY_NAME>>;

		// Token: 0x040008BB RID: 2235
		private CellStyle <<EMPTY_NAME>>;

		// Token: 0x040008BC RID: 2236
		private string <<EMPTY_NAME>>;

		// Token: 0x040008BD RID: 2237
		private float <<EMPTY_NAME>>;

		// Token: 0x040008BE RID: 2238
		private int <<EMPTY_NAME>>;

		// Token: 0x040008BF RID: 2239
		private Color <<EMPTY_NAME>>;

		// Token: 0x040008C0 RID: 2240
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C1 RID: 2241
		private float <<EMPTY_NAME>>;

		// Token: 0x040008C2 RID: 2242
		private int <<EMPTY_NAME>>;

		// Token: 0x040008C3 RID: 2243
		private Color <<EMPTY_NAME>>;
	}
}
