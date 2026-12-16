using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000015 RID: 21
	[ComVisible(true)]
	public class MenuButton : RibbonItem
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00002E8F File Offset: 0x0000108F
		internal MenuButton(RibbonMenu A_0) : base(A_0)
		{
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002E9F File Offset: 0x0000109F
		public MenuButton(string A_0)
		{
			this.ooO0O0o.O. = new RibbonMenu();
			this.o_0O.O_ooo_O0. = this.ooO0O0o.O.;
			this.ooO0O0o.O..ID = A_0;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002ECA File Offset: 0x000010CA
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002ED7 File Offset: 0x000010D7
		public string Text
		{
			get
			{
				return this.ooO0O0o.O..Text;
			}
			set
			{
				this.ooO0O0o.O..Text = value;
			}
		}

		// Token: 0x17000041 RID: 65
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002EF3 File Offset: 0x000010F3
		public RibbonItemCollection Items
		{
			get
			{
				if (this.ooO0O0o.O. == null)
				{
					this.ooO0O0o.O. = new RibbonItemCollection(this.ooO0O0o.O..Items);
				}
				return this.ooO0O0o.O.;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00002F19 File Offset: 0x00001119
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00002F26 File Offset: 0x00001126
		public bool ArrowVisible
		{
			get
			{
				return this.ooO0O0o.O..ArrowVisible;
			}
			set
			{
				this.ooO0O0o.O..ArrowVisible = value;
			}
		}

		// Token: 0x0400001B RID: 27
		internal RibbonMenu <<EMPTY_NAME>>;

		// Token: 0x0400001C RID: 28
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
