using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x02000321 RID: 801
	[o_00__("0656")]
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CellStyle
	{
		// Token: 0x06002B64 RID: 11108 RVA: 0x0012FC86 File Offset: 0x0012DE86
		public CellStyle(DataTable A_0, string A_1)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x0012FC9C File Offset: 0x0012DE9C
		// (set) Token: 0x06002B66 RID: 11110 RVA: 0x0012FD08 File Offset: 0x0012DF08
		public Color BackColor
		{
			get
			{
				Color backColor;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					backColor = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].BackColor;
				}
				return backColor;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							table.foxGrid.Styles[this.OO00.00.].BackColor = value;
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x0012FD90 File Offset: 0x0012DF90
		// (set) Token: 0x06002B68 RID: 11112 RVA: 0x0012FDFC File Offset: 0x0012DFFC
		public Color ForeColor
		{
			get
			{
				Color foreColor;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					foreColor = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].ForeColor;
				}
				return foreColor;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							table.foxGrid.Styles[this.OO00.00.].ForeColor = value;
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06002B69 RID: 11113 RVA: 0x0012FE84 File Offset: 0x0012E084
		// (set) Token: 0x06002B6A RID: 11114 RVA: 0x0012FEF4 File Offset: 0x0012E0F4
		public Color BorderColor
		{
			get
			{
				Color color;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					color = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Border.Color;
				}
				return color;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							table.foxGrid.Styles[this.OO00.00.].Border.Color = value;
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002B6B RID: 11115 RVA: 0x0012FF80 File Offset: 0x0012E180
		// (set) Token: 0x06002B6C RID: 11116 RVA: 0x0012FFF0 File Offset: 0x0012E1F0
		public bool FontBold
		{
			get
			{
				bool bold;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					bold = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Font.Bold;
				}
				return bold;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							CellStyle cellStyle = table.foxGrid.Styles[this.OO00.00.];
							if (value)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style | FontStyle.Bold);
							}
							else if ((cellStyle.Font.Style & FontStyle.Bold) == FontStyle.Bold)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style ^ FontStyle.Bold);
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06002B6D RID: 11117 RVA: 0x001300D0 File Offset: 0x0012E2D0
		// (set) Token: 0x06002B6E RID: 11118 RVA: 0x00130140 File Offset: 0x0012E340
		public bool FontItalic
		{
			get
			{
				bool italic;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					italic = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Font.Italic;
				}
				return italic;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							CellStyle cellStyle = table.foxGrid.Styles[this.OO00.00.];
							if (value)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style | FontStyle.Italic);
							}
							else if ((cellStyle.Font.Style & FontStyle.Italic) == FontStyle.Italic)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style ^ FontStyle.Italic);
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x00130220 File Offset: 0x0012E420
		// (set) Token: 0x06002B70 RID: 11120 RVA: 0x00130290 File Offset: 0x0012E490
		public bool FontUnderline
		{
			get
			{
				bool underline;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					underline = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Font.Underline;
				}
				return underline;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							CellStyle cellStyle = table.foxGrid.Styles[this.OO00.00.];
							if (value)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style | FontStyle.Underline);
							}
							else if ((cellStyle.Font.Style & FontStyle.Underline) == FontStyle.Underline)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style ^ FontStyle.Underline);
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002B71 RID: 11121 RVA: 0x00130370 File Offset: 0x0012E570
		// (set) Token: 0x06002B72 RID: 11122 RVA: 0x001303E0 File Offset: 0x0012E5E0
		public bool FontStrikeout
		{
			get
			{
				bool strikeout;
				if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
				{
					strikeout = OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Font.Strikeout;
				}
				return strikeout;
			}
			set
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this.OO00.00. && table.foxGrid.Styles.Contains(this.OO00.00.))
						{
							CellStyle cellStyle = table.foxGrid.Styles[this.OO00.00.];
							if (value)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style | FontStyle.Strikeout);
							}
							else if ((cellStyle.Font.Style & FontStyle.Strikeout) == FontStyle.Strikeout)
							{
								cellStyle.Font = new Font(cellStyle.Font, cellStyle.Font.Style ^ FontStyle.Strikeout);
							}
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x001304C0 File Offset: 0x0012E6C0
		public void Clear()
		{
			if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
			{
				OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Clear();
			}
		}

		// Token: 0x040011A0 RID: 4512
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040011A1 RID: 4513
		private string <<EMPTY_NAME>>;
	}
}
