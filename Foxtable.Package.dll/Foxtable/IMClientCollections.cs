using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C8 RID: 456
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMClientCollections : Dictionary<string, IMClient>, IEnumerable<IMClient>
	{
		// Token: 0x06001520 RID: 5408 RVA: 0x000883BC File Offset: 0x000865BC
		public IMClientCollections()
		{
			this.O0o0__0__OO._. = "jsn3DUSsXEPZuuflGGv9gzvJFXsmNjC4JEPCOTHL/1hyPIJjPJ1BaA==";
			this.O0o0__0__OO._. = RuntimeHelpers.GetObjectValue(new object());
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x000883E0 File Offset: 0x000865E0
		internal void Add(string Name)
		{
			IMClient value = new IMClient(Name);
			base.Add(Name, value);
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x000883FC File Offset: 0x000865FC
		internal new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0008840F File Offset: 0x0008660F
		public bool Contains(string ClientName)
		{
			return base.ContainsKey(ClientName);
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x00088418 File Offset: 0x00086618
		public IEnumerator<IMClient> GetEnumerator1()
		{
			return (IEnumerator<IMClient>)base.Values.GetEnumerator();
		}

		// Token: 0x04000878 RID: 2168
		private string <<EMPTY_NAME>>;

		// Token: 0x04000879 RID: 2169
		internal object <<EMPTY_NAME>>;
	}
}
