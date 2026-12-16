using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020002F4 RID: 756
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class IMUserCollections : IEnumerable<IMUser>
	{
		// Token: 0x06002967 RID: 10599 RVA: 0x0012AE42 File Offset: 0x00129042
		public IMUserCollections()
		{
			this.oO.O00. = new Dictionary<string, IMUser>();
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0012AE55 File Offset: 0x00129055
		internal void <<EMPTY_NAME>>(IMUser A_0)
		{
			this.oO.O00..Add(A_0.Name, A_0);
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0012AE69 File Offset: 0x00129069
		internal void <<EMPTY_NAME>>()
		{
			this.oO.O00..Clear();
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0012AE78 File Offset: 0x00129078
		internal void <<EMPTY_NAME>>(string A_0)
		{
			lock (this)
			{
				this.oO.O00..Remove(A_0);
			}
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x0012AEBC File Offset: 0x001290BC
		internal void <<EMPTY_NAME>>(IMUser A_0)
		{
			lock (this)
			{
				this.oO.O00..Remove(A_0.Name);
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0012AF04 File Offset: 0x00129104
		public bool Contains(string Name)
		{
			return this.oO.O00..ContainsKey(Name);
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0012AF12 File Offset: 0x00129112
		internal bool <<EMPTY_NAME>>(IMUser A_0)
		{
			return this.oO.O00..ContainsKey(A_0.Name);
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x0012AF25 File Offset: 0x00129125
		public int Count
		{
			get
			{
				return this.oO.O00..Count;
			}
		}

		// Token: 0x170008D0 RID: 2256
		public IMUser this[string Name]
		{
			get
			{
				return this.oO.O00.[Name];
			}
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0012AF40 File Offset: 0x00129140
		public IEnumerator<IMUser> GetEnumerator()
		{
			return (IEnumerator<IMUser>)this.oO.O00..Values.GetEnumerator();
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x0012AF5C File Offset: 0x0012915C
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.oO.O00..Values.GetEnumerator();
		}

		// Token: 0x0400111A RID: 4378
		private Dictionary<string, IMUser> <<EMPTY_NAME>>;
	}
}
