using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D5 RID: 469
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMClientCollections : Dictionary<string, IMClient>, IEnumerable<IMClient>
	{
		// Token: 0x0600166F RID: 5743 RVA: 0x000A07E4 File Offset: 0x0009E9E4
		public IMClientCollections()
		{
			this.O0o0__0__OO._. = "jsn3DUSsXEPZuuflGGv9gzvJFXsmNjC4JEPCOTHL/1hyPIJjPJ1BaA==";
			this.O0o0__0__OO._. = RuntimeHelpers.GetObjectValue(new object());
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x000A0808 File Offset: 0x0009EA08
		internal void Add(string Name)
		{
			IMClient value = new IMClient(Name);
			base.Add(Name, value);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x000A0824 File Offset: 0x0009EA24
		internal new void Remove(string Name)
		{
			if (base.ContainsKey(Name))
			{
				base.Remove(Name);
			}
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x000A0837 File Offset: 0x0009EA37
		public bool Contains(string ClientName)
		{
			return base.ContainsKey(ClientName);
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000A0840 File Offset: 0x0009EA40
		public IEnumerator<IMClient> GetEnumerator1()
		{
			return (IEnumerator<IMClient>)base.Values.GetEnumerator();
		}

		// Token: 0x04000905 RID: 2309
		private string <<EMPTY_NAME>>;

		// Token: 0x04000906 RID: 2310
		internal object <<EMPTY_NAME>>;
	}
}
