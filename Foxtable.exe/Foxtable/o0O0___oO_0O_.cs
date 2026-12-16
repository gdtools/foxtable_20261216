using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003CF RID: 975
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O0___oO_0O_ : IEnumerator<TopicLink>
	{
		// Token: 0x06003FC8 RID: 16328 RVA: 0x001D1CD4 File Offset: 0x001CFED4
		public o0O0___oO_0O_(C1TopicLinkCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Links = A_0;
		}

		// Token: 0x06003FC9 RID: 16329 RVA: 0x001D1CF1 File Offset: 0x001CFEF1
		public TopicLink get_Current()
		{
			return new TopicLink(this.Links[this.Index]);
		}

		// Token: 0x06003FCA RID: 16330 RVA: 0x001D1D09 File Offset: 0x001CFF09
		public object get_Current1()
		{
			return new TopicLink(this.Links[this.Index]);
		}

		// Token: 0x06003FCB RID: 16331 RVA: 0x001D1D24 File Offset: 0x001CFF24
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Links.Count;
		}

		// Token: 0x06003FCC RID: 16332 RVA: 0x001D1D59 File Offset: 0x001CFF59
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003FCD RID: 16333 RVA: 0x001D1D62 File Offset: 0x001CFF62
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x001D1D75 File Offset: 0x001CFF75
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040019ED RID: 6637
		private C1TopicLinkCollection Links;

		// Token: 0x040019EE RID: 6638
		private int Index;

		// Token: 0x040019EF RID: 6639
		private bool disposedValue;
	}
}
