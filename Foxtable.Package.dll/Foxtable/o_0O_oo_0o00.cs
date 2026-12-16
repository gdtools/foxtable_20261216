using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000304 RID: 772
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_0O_oo_0o00 : IEnumerator<Relation>
	{
		// Token: 0x06002865 RID: 10341 RVA: 0x0010EB63 File Offset: 0x0010CD63
		public o_0O_oo_0o00()
		{
			this.index = -1;
			this.disposedValue = false;
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x0010EB79 File Offset: 0x0010CD79
		public Relation get_Current()
		{
			return new Relation(O00O0_oo_.o0._OO.().Relations[this.index]);
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x0010EB95 File Offset: 0x0010CD95
		public object get_Current1()
		{
			return new Relation(O00O0_oo_.o0._OO.().Relations[this.index]);
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x0010EBB1 File Offset: 0x0010CDB1
		public bool MoveNext()
		{
			this.index++;
			return O00O0_oo_.o0._OO.().Relations.Count > this.index;
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x0010EBD8 File Offset: 0x0010CDD8
		public void Reset()
		{
			this.index = -1;
		}

		// Token: 0x0600286A RID: 10346 RVA: 0x0010EBE1 File Offset: 0x0010CDE1
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x0600286B RID: 10347 RVA: 0x0010EBF4 File Offset: 0x0010CDF4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040010BF RID: 4287
		private int index;

		// Token: 0x040010C0 RID: 4288
		private bool disposedValue;
	}
}
