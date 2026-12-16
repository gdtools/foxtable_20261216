using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Foxtable.WinForm
{
	// Token: 0x020001B3 RID: 435
	[ComVisible(true)]
	public class ListViewGroup
	{
		// Token: 0x06001540 RID: 5440 RVA: 0x00098761 File Offset: 0x00096961
		public ListViewGroup(ListViewGroup A_0)
		{
			this.O__o.O__. = A_0;
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x00098770 File Offset: 0x00096970
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x0009877D File Offset: 0x0009697D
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

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x0009878B File Offset: 0x0009698B
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x00098798 File Offset: 0x00096998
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

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x000987A6 File Offset: 0x000969A6
		internal ListViewGroup BaseGroup
		{
			get
			{
				return this.O__o.O__.;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x000987AE File Offset: 0x000969AE
		public ListViewRowCollections Rows
		{
			get
			{
				return new ListViewRowCollections(this.O__o.O__..Items);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x000987C0 File Offset: 0x000969C0
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x000987CD File Offset: 0x000969CD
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

		// Token: 0x04000859 RID: 2137
		private ListViewGroup <<EMPTY_NAME>>;
	}
}
