using System;
using System.ComponentModel;
using System.Drawing;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001BC RID: 444
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMFontProperty
	{
		// Token: 0x060014C7 RID: 5319 RVA: 0x000818B2 File Offset: 0x0007FAB2
		public IMFontProperty(CellStyle A_0, CellStyle A_1)
		{
			this.o_oo_O.O. = SystemColors.WindowText;
			this.OO.0_00O_0. = SystemColors.WindowText;
			this.o_oo_O.O. = A_0;
			this.OO.0_00O_0. = A_1;
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000818DE File Offset: 0x0007FADE
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x000818F0 File Offset: 0x0007FAF0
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

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x000818F9 File Offset: 0x0007FAF9
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x0008190B File Offset: 0x0007FB0B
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

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00081914 File Offset: 0x0007FB14
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x00081926 File Offset: 0x0007FB26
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

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0008192F File Offset: 0x0007FB2F
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x0008193C File Offset: 0x0007FB3C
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

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00081945 File Offset: 0x0007FB45
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x00081957 File Offset: 0x0007FB57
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

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00081960 File Offset: 0x0007FB60
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00081972 File Offset: 0x0007FB72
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

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0008197B File Offset: 0x0007FB7B
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x0008198D File Offset: 0x0007FB8D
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

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00081996 File Offset: 0x0007FB96
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x000819A3 File Offset: 0x0007FBA3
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

		// Token: 0x060014D8 RID: 5336 RVA: 0x000819AC File Offset: 0x0007FBAC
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

		// Token: 0x0400082D RID: 2093
		private CellStyle <<EMPTY_NAME>>;

		// Token: 0x0400082E RID: 2094
		private CellStyle <<EMPTY_NAME>>;

		// Token: 0x0400082F RID: 2095
		private string <<EMPTY_NAME>>;

		// Token: 0x04000830 RID: 2096
		private float <<EMPTY_NAME>>;

		// Token: 0x04000831 RID: 2097
		private int <<EMPTY_NAME>>;

		// Token: 0x04000832 RID: 2098
		private Color <<EMPTY_NAME>>;

		// Token: 0x04000833 RID: 2099
		private string <<EMPTY_NAME>>;

		// Token: 0x04000834 RID: 2100
		private float <<EMPTY_NAME>>;

		// Token: 0x04000835 RID: 2101
		private int <<EMPTY_NAME>>;

		// Token: 0x04000836 RID: 2102
		private Color <<EMPTY_NAME>>;
	}
}
