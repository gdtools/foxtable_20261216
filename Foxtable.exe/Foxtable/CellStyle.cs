using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1FlexGrid;

namespace Foxtable
{
	// Token: 0x02000330 RID: 816
	[o_00__("0656")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class CellStyle
	{
		// Token: 0x06002D83 RID: 11651 RVA: 0x0014F14A File Offset: 0x0014D34A
		public CellStyle(DataTable A_0, string A_1)
		{
			this.OO00.00. = A_0;
			this.OO00.00. = A_1;
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x0014F160 File Offset: 0x0014D360
		// (set) Token: 0x06002D85 RID: 11653 RVA: 0x0014F1CC File Offset: 0x0014D3CC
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

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002D86 RID: 11654 RVA: 0x0014F254 File Offset: 0x0014D454
		// (set) Token: 0x06002D87 RID: 11655 RVA: 0x0014F2C0 File Offset: 0x0014D4C0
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

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x0014F348 File Offset: 0x0014D548
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x0014F3B8 File Offset: 0x0014D5B8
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

		/// <summary>
		/// 字体是否加粗
		/// </summary>
		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x0014F444 File Offset: 0x0014D644
		// (set) Token: 0x06002D8B RID: 11659 RVA: 0x0014F4B4 File Offset: 0x0014D6B4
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

		/// <summary>
		/// 字体是否斜体
		/// </summary>
		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x0014F594 File Offset: 0x0014D794
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x0014F604 File Offset: 0x0014D804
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

		/// <summary>
		/// 是否有下划线
		/// </summary>
		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x0014F6E4 File Offset: 0x0014D8E4
		// (set) Token: 0x06002D8F RID: 11663 RVA: 0x0014F754 File Offset: 0x0014D954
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

		/// <summary>
		/// 是否显示删除线
		/// </summary>
		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x0014F834 File Offset: 0x0014DA34
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x0014F8A4 File Offset: 0x0014DAA4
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

		/// <summary>
		/// 初始化样式
		/// </summary>
		// Token: 0x06002D92 RID: 11666 RVA: 0x0014F984 File Offset: 0x0014DB84
		public void Clear()
		{
			if (OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles.Contains(this.OO00.00.))
			{
				OO_00oOO.Tables[this.OO00.00..Name].foxGrid.Styles[this.OO00.00.].Clear();
			}
		}

		// Token: 0x04001270 RID: 4720
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001271 RID: 4721
		private string <<EMPTY_NAME>>;
	}
}
