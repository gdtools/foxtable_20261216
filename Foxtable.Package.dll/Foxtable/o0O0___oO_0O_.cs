using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003BF RID: 959
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0O0___oO_0O_ : IEnumerator<TopicLink>
	{
		// Token: 0x06003D5B RID: 15707 RVA: 0x001AC330 File Offset: 0x001AA530
		public o0O0___oO_0O_(C1TopicLinkCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Links = A_0;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x001AC34D File Offset: 0x001AA54D
		public TopicLink get_Current()
		{
			return new TopicLink(this.Links[this.Index]);
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x001AC365 File Offset: 0x001AA565
		public object get_Current1()
		{
			return new TopicLink(this.Links[this.Index]);
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x001AC380 File Offset: 0x001AA580
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Links.Count;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x001AC3B5 File Offset: 0x001AA5B5
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x001AC3BE File Offset: 0x001AA5BE
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x001AC3D1 File Offset: 0x001AA5D1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400191D RID: 6429
		private C1TopicLinkCollection Links;

		// Token: 0x0400191E RID: 6430
		private int Index;

		// Token: 0x0400191F RID: 6431
		private bool disposedValue;
	}
}
