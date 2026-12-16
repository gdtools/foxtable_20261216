using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020002E5 RID: 741
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMUserCollections : IEnumerable<IMUser>
	{
		// Token: 0x06002748 RID: 10056 RVA: 0x0010B99E File Offset: 0x00109B9E
		public IMUserCollections()
		{
			this.oO.O00. = new Dictionary<string, IMUser>();
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x0010B9B1 File Offset: 0x00109BB1
		internal void <<EMPTY_NAME>>(IMUser A_0)
		{
			this.oO.O00..Add(A_0.Name, A_0);
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x0010B9C5 File Offset: 0x00109BC5
		internal void <<EMPTY_NAME>>()
		{
			this.oO.O00..Clear();
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0010B9D4 File Offset: 0x00109BD4
		internal void <<EMPTY_NAME>>(string A_0)
		{
			lock (this)
			{
				this.oO.O00..Remove(A_0);
			}
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x0010BA18 File Offset: 0x00109C18
		internal void <<EMPTY_NAME>>(IMUser A_0)
		{
			lock (this)
			{
				this.oO.O00..Remove(A_0.Name);
			}
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x0010BA60 File Offset: 0x00109C60
		public bool Contains(string Name)
		{
			return this.oO.O00..ContainsKey(Name);
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x0010BA6E File Offset: 0x00109C6E
		internal bool <<EMPTY_NAME>>(IMUser A_0)
		{
			return this.oO.O00..ContainsKey(A_0.Name);
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x0010BA81 File Offset: 0x00109C81
		public int Count
		{
			get
			{
				return this.oO.O00..Count;
			}
		}

		// Token: 0x170008CB RID: 2251
		public IMUser this[string Name]
		{
			get
			{
				return this.oO.O00.[Name];
			}
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x0010BA9C File Offset: 0x00109C9C
		public IEnumerator<IMUser> GetEnumerator()
		{
			return (IEnumerator<IMUser>)this.oO.O00..Values.GetEnumerator();
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x0010BAB8 File Offset: 0x00109CB8
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.oO.O00..Values.GetEnumerator();
		}

		// Token: 0x0400104A RID: 4170
		private Dictionary<string, IMUser> <<EMPTY_NAME>>;
	}
}
