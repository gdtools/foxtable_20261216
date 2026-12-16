using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000313 RID: 787
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_0O_oo_0o00 : IEnumerator<Relation>
	{
		// Token: 0x06002A84 RID: 10884 RVA: 0x0012E007 File Offset: 0x0012C207
		public o_0O_oo_0o00()
		{
			this.index = -1;
			this.disposedValue = false;
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x0012E01D File Offset: 0x0012C21D
		public Relation get_Current()
		{
			return new Relation(O00O0_oo_.o0._OO.().Relations[this.index]);
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x0012E039 File Offset: 0x0012C239
		public object get_Current1()
		{
			return new Relation(O00O0_oo_.o0._OO.().Relations[this.index]);
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x0012E055 File Offset: 0x0012C255
		public bool MoveNext()
		{
			this.index++;
			return O00O0_oo_.o0._OO.().Relations.Count > this.index;
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0012E07C File Offset: 0x0012C27C
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x0012E085 File Offset: 0x0012C285
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x0012E098 File Offset: 0x0012C298
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400118F RID: 4495
		private int index;

		// Token: 0x04001190 RID: 4496
		private bool disposedValue;
	}
}
