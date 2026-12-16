using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AF RID: 1199
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonGalleryEventArgs
	{
		// Token: 0x0600504C RID: 20556 RVA: 0x0023991D File Offset: 0x00237B1D
		public RibbonGalleryEventArgs(Gallery A_0, GalleryItem A_1)
		{
			this.Oo.00_OoO__o. = A_0;
			this.Oo.00_OoO__o. = A_1;
		}

		/// <summary>
		/// 返回触发事件的Gallery
		/// </summary>
		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x0600504D RID: 20557 RVA: 0x00239933 File Offset: 0x00237B33
		public Gallery Gallery
		{
			get
			{
				return this.Oo.00_OoO__o.;
			}
		}

		/// <summary>
		/// 返回所单击的项目
		/// </summary>
		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x0600504E RID: 20558 RVA: 0x0023993B File Offset: 0x00237B3B
		public GalleryItem GalleryItem
		{
			get
			{
				return this.Oo.00_OoO__o.;
			}
		}

		// Token: 0x04002106 RID: 8454
		private Gallery <<EMPTY_NAME>>;

		// Token: 0x04002107 RID: 8455
		private GalleryItem <<EMPTY_NAME>>;
	}
}
