using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020001A3 RID: 419
	[ComVisible(true)]
	public class ListViewColumn
	{
		// Token: 0x060013CE RID: 5070 RVA: 0x0007FF9A File Offset: 0x0007E19A
		public ListViewColumn(ColumnHeader A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060013CF RID: 5071 RVA: 0x0007FFA9 File Offset: 0x0007E1A9
		internal ColumnHeader BaseColumn
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x0007FFB4 File Offset: 0x0007E1B4
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x00080004 File Offset: 0x0007E204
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

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00080077 File Offset: 0x0007E277
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x00080084 File Offset: 0x0007E284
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x00080092 File Offset: 0x0007E292
		// (set) Token: 0x060013D5 RID: 5077 RVA: 0x0008009F File Offset: 0x0007E29F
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

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x000800AD File Offset: 0x0007E2AD
		// (set) Token: 0x060013D7 RID: 5079 RVA: 0x000800BA File Offset: 0x0007E2BA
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

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x000800C8 File Offset: 0x0007E2C8
		// (set) Token: 0x060013D9 RID: 5081 RVA: 0x000800D5 File Offset: 0x0007E2D5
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

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x000800E3 File Offset: 0x0007E2E3
		// (set) Token: 0x060013DB RID: 5083 RVA: 0x000800F0 File Offset: 0x0007E2F0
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

		// Token: 0x060013DC RID: 5084 RVA: 0x00080103 File Offset: 0x0007E303
		public void AutoResize(ColumnHeaderAutoResizeStyle mode = ColumnHeaderAutoResizeStyle.ColumnContent)
		{
			this.O__o.O__..AutoResize(mode);
		}

		// Token: 0x040007C7 RID: 1991
		private ColumnHeader <<EMPTY_NAME>>;
	}
}
