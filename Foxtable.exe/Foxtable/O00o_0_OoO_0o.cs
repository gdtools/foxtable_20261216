using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002A5 RID: 677
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O00o_0_OoO_0o : IEnumerator<Connection>
	{
		// Token: 0x06002285 RID: 8837 RVA: 0x000F76E4 File Offset: 0x000F58E4
		public O00o_0_OoO_0o()
		{
			this.index = -1;
			this.disposedValue = false;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000F76FA File Offset: 0x000F58FA
		public Connection get_Current()
		{
			return OO_00oOO.Connections[this.index];
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000F7711 File Offset: 0x000F5911
		public object get_Current1()
		{
			return OO_00oOO.Connections[this.index];
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000F7728 File Offset: 0x000F5928
		public bool MoveNext()
		{
			this.index++;
			return this.index < OO_00oOO.Connections.Count;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000F774A File Offset: 0x000F594A
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000F7753 File Offset: 0x000F5953
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000F7766 File Offset: 0x000F5966
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000E50 RID: 3664
		private int index;

		// Token: 0x04000E51 RID: 3665
		private bool disposedValue;
	}
}
