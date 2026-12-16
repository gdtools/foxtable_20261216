using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000295 RID: 661
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O00o_0_OoO_0o : IEnumerator<Connection>
	{
		// Token: 0x06002060 RID: 8288 RVA: 0x000D7B48 File Offset: 0x000D5D48
		public O00o_0_OoO_0o()
		{
			this.index = -1;
			this.disposedValue = false;
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000D7B5E File Offset: 0x000D5D5E
		public Connection get_Current()
		{
			return OO_00oOO.Connections[this.index];
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000D7B75 File Offset: 0x000D5D75
		public object get_Current1()
		{
			return OO_00oOO.Connections[this.index];
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000D7B8C File Offset: 0x000D5D8C
		public bool MoveNext()
		{
			this.index++;
			return this.index < OO_00oOO.Connections.Count;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000D7BAE File Offset: 0x000D5DAE
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000D7BB7 File Offset: 0x000D5DB7
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000D7BCA File Offset: 0x000D5DCA
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000D6A RID: 3434
		private int index;

		// Token: 0x04000D6B RID: 3435
		private bool disposedValue;
	}
}
