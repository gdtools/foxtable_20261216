using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x020001A6 RID: 422
	[ComVisible(true)]
	public class ListViewGroup
	{
		// Token: 0x060013F1 RID: 5105 RVA: 0x00080339 File Offset: 0x0007E539
		public ListViewGroup(ListViewGroup A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00080348 File Offset: 0x0007E548
		// (set) Token: 0x060013F3 RID: 5107 RVA: 0x00080355 File Offset: 0x0007E555
		public string Name
		{
			get
			{
				return this.O__o.O__..Name;
			}
			set
			{
				this.O__o.O__..Name = value;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00080363 File Offset: 0x0007E563
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x00080370 File Offset: 0x0007E570
		public string Text
		{
			get
			{
				return this.O__o.O__..Header;
			}
			set
			{
				this.O__o.O__..Header = value;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x0008037E File Offset: 0x0007E57E
		internal ListViewGroup BaseGroup
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x00080386 File Offset: 0x0007E586
		public ListViewRowCollections Rows
		{
			get
			{
				return new ListViewRowCollections(this.O__o.O__..Items);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x00080398 File Offset: 0x0007E598
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x000803A5 File Offset: 0x0007E5A5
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

		// Token: 0x040007CC RID: 1996
		private ListViewGroup <<EMPTY_NAME>>;
	}
}
