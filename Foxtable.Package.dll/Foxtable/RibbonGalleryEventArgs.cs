using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x0200049D RID: 1181
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonGalleryEventArgs
	{
		// Token: 0x06004D93 RID: 19859 RVA: 0x00202945 File Offset: 0x00200B45
		public RibbonGalleryEventArgs(Gallery A_0, GalleryItem A_1)
		{
			this.Oo.00_OoO__o. = A_0;
			this.Oo.00_OoO__o. = A_1;
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06004D94 RID: 19860 RVA: 0x0020295B File Offset: 0x00200B5B
		public Gallery Gallery
		{
			get
			{
				return this.Oo.00_OoO__o.;
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06004D95 RID: 19861 RVA: 0x00202963 File Offset: 0x00200B63
		public GalleryItem GalleryItem
		{
			get
			{
				return this.Oo.00_OoO__o.;
			}
		}

		// Token: 0x04002016 RID: 8214
		private Gallery <<EMPTY_NAME>>;

		// Token: 0x04002017 RID: 8215
		private GalleryItem <<EMPTY_NAME>>;
	}
}
