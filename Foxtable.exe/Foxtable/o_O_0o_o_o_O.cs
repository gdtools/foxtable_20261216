using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003C9 RID: 969
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_O_0o_o_o_O : IEnumerator<NavPage>
	{
		// Token: 0x06003F87 RID: 16263 RVA: 0x001D1440 File Offset: 0x001CF640
		public o_O_0o_o_o_O(C1NavBarPanel.PanelCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.panels = A_0;
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x001D145D File Offset: 0x001CF65D
		public NavPage get_Current()
		{
			return (NavPage)this.panels[this.Index];
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x001D1475 File Offset: 0x001CF675
		public object get_Current1()
		{
			return (NavPage)this.panels[this.Index];
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x001D1490 File Offset: 0x001CF690
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.panels.Count;
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x001D14C5 File Offset: 0x001CF6C5
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x001D14CE File Offset: 0x001CF6CE
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x001D14E1 File Offset: 0x001CF6E1
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040019E3 RID: 6627
		private C1NavBarPanel.PanelCollection panels;

		// Token: 0x040019E4 RID: 6628
		private int Index;

		// Token: 0x040019E5 RID: 6629
		private bool disposedValue;
	}
}
