using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003CC RID: 972
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OOoO0 : IEnumerator<TabPage>
	{
		// Token: 0x06003FA4 RID: 16292 RVA: 0x001D1878 File Offset: 0x001CFA78
		public OOoO0(C1DockingTabPages A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Pages = A_0;
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x001D1895 File Offset: 0x001CFA95
		public TabPage get_Current()
		{
			return (TabPage)this.Pages[this.Index];
		}

		// Token: 0x06003FA6 RID: 16294 RVA: 0x001D18AD File Offset: 0x001CFAAD
		public object get_Current1()
		{
			return (TabPage)this.Pages[this.Index];
		}

		// Token: 0x06003FA7 RID: 16295 RVA: 0x001D18C8 File Offset: 0x001CFAC8
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Pages.Count;
		}

		// Token: 0x06003FA8 RID: 16296 RVA: 0x001D18FD File Offset: 0x001CFAFD
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003FA9 RID: 16297 RVA: 0x001D1906 File Offset: 0x001CFB06
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003FAA RID: 16298 RVA: 0x001D1919 File Offset: 0x001CFB19
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040019E8 RID: 6632
		private C1DockingTabPages Pages;

		// Token: 0x040019E9 RID: 6633
		private int Index;

		// Token: 0x040019EA RID: 6634
		private bool disposedValue;
	}
}
