using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003D2 RID: 978
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOOO0Oo00_ : IEnumerator<TopicPage>
	{
		// Token: 0x06003FED RID: 16365 RVA: 0x001D211D File Offset: 0x001D031D
		public oOOO0Oo00_(C1TopicPageCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Pages = A_0;
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x001D213A File Offset: 0x001D033A
		public TopicPage get_Current()
		{
			return new TopicPage(this.Pages[this.Index]);
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x001D2152 File Offset: 0x001D0352
		public object get_Current1()
		{
			return new TopicPage(this.Pages[this.Index]);
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x001D216C File Offset: 0x001D036C
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Pages.Count;
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x001D21A1 File Offset: 0x001D03A1
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003FF2 RID: 16370 RVA: 0x001D21AA File Offset: 0x001D03AA
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003FF3 RID: 16371 RVA: 0x001D21BD File Offset: 0x001D03BD
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040019F4 RID: 6644
		private C1TopicPageCollection Pages;

		// Token: 0x040019F5 RID: 6645
		private int Index;

		// Token: 0x040019F6 RID: 6646
		private bool disposedValue;
	}
}
