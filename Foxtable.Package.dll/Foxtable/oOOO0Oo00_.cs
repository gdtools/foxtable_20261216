using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003C2 RID: 962
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOOO0Oo00_ : IEnumerator<TopicPage>
	{
		// Token: 0x06003D80 RID: 15744 RVA: 0x001AC779 File Offset: 0x001AA979
		public oOOO0Oo00_(C1TopicPageCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Pages = A_0;
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x001AC796 File Offset: 0x001AA996
		public TopicPage get_Current()
		{
			return new TopicPage(this.Pages[this.Index]);
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x001AC7AE File Offset: 0x001AA9AE
		public object get_Current1()
		{
			return new TopicPage(this.Pages[this.Index]);
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x001AC7C8 File Offset: 0x001AA9C8
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Pages.Count;
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x001AC7FD File Offset: 0x001AA9FD
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x001AC806 File Offset: 0x001AAA06
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x001AC819 File Offset: 0x001AAA19
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001924 RID: 6436
		private C1TopicPageCollection Pages;

		// Token: 0x04001925 RID: 6437
		private int Index;

		// Token: 0x04001926 RID: 6438
		private bool disposedValue;
	}
}
