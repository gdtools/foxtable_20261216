using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020001B0 RID: 432
	[ComVisible(true)]
	public class ListViewColumn
	{
		// Token: 0x0600151D RID: 5405 RVA: 0x000983C2 File Offset: 0x000965C2
		public ListViewColumn(ColumnHeader A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600151E RID: 5406 RVA: 0x000983D1 File Offset: 0x000965D1
		internal ColumnHeader BaseColumn
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600151F RID: 5407 RVA: 0x000983DC File Offset: 0x000965DC
		// (set) Token: 0x06001520 RID: 5408 RVA: 0x0009842C File Offset: 0x0009662C
		public string Name
		{
			get
			{
				string result;
				if (this.O__o.O__. == this.O__o.O__..ListView.Columns[0])
				{
					result = ((O0o__o_0O_)this.O__o.O__..ListView).OO.0O.();
				}
				else
				{
					result = this.O__o.O__..Name;
				}
				return result;
			}
			set
			{
				if (this.O__o.O__. == this.O__o.O__..ListView.Columns[0])
				{
					((O0o__o_0O_)this.O__o.O__..ListView).OO.0O.(value);
				}
				else
				{
					this.O__o.O__..Name = value;
				}
				if (Operators.CompareString(this.O__o.O__..Text, "", true) == 0)
				{
					this.O__o.O__..Text = value;
				}
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x0009849F File Offset: 0x0009669F
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x000984AC File Offset: 0x000966AC
		public string Text
		{
			get
			{
				return this.O__o.O__..Text;
			}
			set
			{
				this.O__o.O__..Text = value;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x000984BA File Offset: 0x000966BA
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x000984C7 File Offset: 0x000966C7
		public HorizontalAlignment TextAlign
		{
			get
			{
				return this.O__o.O__..TextAlign;
			}
			set
			{
				this.O__o.O__..TextAlign = value;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x000984D5 File Offset: 0x000966D5
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x000984E2 File Offset: 0x000966E2
		public int Width
		{
			get
			{
				return this.O__o.O__..Width;
			}
			set
			{
				this.O__o.O__..Width = value;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x000984F0 File Offset: 0x000966F0
		// (set) Token: 0x06001528 RID: 5416 RVA: 0x000984FD File Offset: 0x000966FD
		public int Index
		{
			get
			{
				return this.O__o.O__..DisplayIndex;
			}
			set
			{
				this.O__o.O__..DisplayIndex = value;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0009850B File Offset: 0x0009670B
		// (set) Token: 0x0600152A RID: 5418 RVA: 0x00098518 File Offset: 0x00096718
		public object Tag
		{
			get
			{
				return this.O__o.O__..Tag;
			}
			set
			{
				this.O__o.O__..Tag = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0009852B File Offset: 0x0009672B
		public void AutoResize(ColumnHeaderAutoResizeStyle mode = ColumnHeaderAutoResizeStyle.ColumnContent)
		{
			this.O__o.O__..AutoResize(mode);
		}

		// Token: 0x04000854 RID: 2132
		private ColumnHeader <<EMPTY_NAME>>;
	}
}
