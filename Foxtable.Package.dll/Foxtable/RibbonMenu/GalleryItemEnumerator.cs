using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200002D RID: 45
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GalleryItemEnumerator : IEnumerator
	{
		// Token: 0x06000160 RID: 352 RVA: 0x00003F7E File Offset: 0x0000217E
		public GalleryItemEnumerator(GalleryItemCollection A_0)
		{
			this.ooO0O0o.O. = -1;
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00003F94 File Offset: 0x00002194
		public object Current
		{
			get
			{
				return this.ooO0O0o.O.[this.ooO0O0o.O.];
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00003FA8 File Offset: 0x000021A8
		public bool MoveNext()
		{
			this.ooO0O0o.O.++;
			return this.ooO0O0o.O. < this.ooO0O0o.O..Count;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00003FDD File Offset: 0x000021DD
		public void Reset()
		{
			this.ooO0O0o.O. = -1;
		}

		// Token: 0x0400004A RID: 74
		private GalleryItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400004B RID: 75
		private int <<EMPTY_NAME>>;
	}
}
