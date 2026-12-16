using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003BC RID: 956
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OOoO0 : IEnumerator<TabPage>
	{
		// Token: 0x06003D37 RID: 15671 RVA: 0x001ABED4 File Offset: 0x001AA0D4
		public OOoO0(C1DockingTabPages A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Pages = A_0;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x001ABEF1 File Offset: 0x001AA0F1
		public TabPage get_Current()
		{
			return (TabPage)this.Pages[this.Index];
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x001ABF09 File Offset: 0x001AA109
		public object get_Current1()
		{
			return (TabPage)this.Pages[this.Index];
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x001ABF24 File Offset: 0x001AA124
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.Pages.Count;
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x001ABF59 File Offset: 0x001AA159
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x001ABF62 File Offset: 0x001AA162
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x001ABF75 File Offset: 0x001AA175
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001918 RID: 6424
		private C1DockingTabPages Pages;

		// Token: 0x04001919 RID: 6425
		private int Index;

		// Token: 0x0400191A RID: 6426
		private bool disposedValue;
	}
}
