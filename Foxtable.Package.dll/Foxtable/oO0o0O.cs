using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000A8 RID: 168
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oO0o0O : Dictionary<string, object>
	{
		// Token: 0x060006D1 RID: 1745 RVA: 0x00026CF6 File Offset: 0x00024EF6
		public oO0o0O()
		{
			this.ooO00.__. = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			this.O.Ooo0o0. = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00026D1E File Offset: 0x00024F1E
		public new void Clear()
		{
			base.Clear();
			this.ooO00.__..Clear();
			this.O.Ooo0o0..Clear();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00026D3C File Offset: 0x00024F3C
		public new void Remove(string key)
		{
			base.Remove(key);
			this.ooO00.__..Remove(key);
			this.O.Ooo0o0..Remove(key);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00026D60 File Offset: 0x00024F60
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			return this.ooO00.__..ContainsKey(A_0);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00026D6E File Offset: 0x00024F6E
		internal bool <<EMPTY_NAME>>(string A_0)
		{
			return this.O.Ooo0o0..ContainsKey(A_0);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00026D7C File Offset: 0x00024F7C
		public void Add(string Key, object value, bool Output, int Size = 32)
		{
			if (value == null)
			{
				value = DBNull.Value;
			}
			base.Add(Key, RuntimeHelpers.GetObjectValue(value));
			if (Output)
			{
				this.ooO00.__..Add(Key, Size);
				return;
			}
			this.O.Ooo0o0..Add(Key, Size);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00026DB5 File Offset: 0x00024FB5
		public void <<EMPTY_NAME>>(string A_0, object A_1)
		{
			base.Add(A_0, RuntimeHelpers.GetObjectValue(A_1));
		}

		// Token: 0x040001DC RID: 476
		internal Dictionary<string, int> <<EMPTY_NAME>>;

		// Token: 0x040001DD RID: 477
		internal Dictionary<string, int> <<EMPTY_NAME>>;
	}
}
