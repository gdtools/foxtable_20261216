using System;
using System.Collections.Generic;
using System.ComponentModel;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003B9 RID: 953
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_O_0o_o_o_O : IEnumerator<NavPage>
	{
		// Token: 0x06003D1A RID: 15642 RVA: 0x001ABA9C File Offset: 0x001A9C9C
		public o_O_0o_o_o_O(C1NavBarPanel.PanelCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.panels = A_0;
		}

		// Token: 0x06003D1B RID: 15643 RVA: 0x001ABAB9 File Offset: 0x001A9CB9
		public NavPage get_Current()
		{
			return (NavPage)this.panels[this.Index];
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x001ABAD1 File Offset: 0x001A9CD1
		public object get_Current1()
		{
			return (NavPage)this.panels[this.Index];
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x001ABAEC File Offset: 0x001A9CEC
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.panels.Count;
		}

		// Token: 0x06003D1E RID: 15646 RVA: 0x001ABB21 File Offset: 0x001A9D21
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06003D1F RID: 15647 RVA: 0x001ABB2A File Offset: 0x001A9D2A
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06003D20 RID: 15648 RVA: 0x001ABB3D File Offset: 0x001A9D3D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001913 RID: 6419
		private C1NavBarPanel.PanelCollection panels;

		// Token: 0x04001914 RID: 6420
		private int Index;

		// Token: 0x04001915 RID: 6421
		private bool disposedValue;
	}
}
