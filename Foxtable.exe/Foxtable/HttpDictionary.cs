using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001EA RID: 490
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HttpDictionary
	{
		// Token: 0x0600185E RID: 6238 RVA: 0x000AC972 File Offset: 0x000AAB72
		public HttpDictionary()
		{
			this.Oo.0_o0. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170004F2 RID: 1266
		public string this[string key]
		{
			get
			{
				string result;
				if (this.Oo.0_o0..ContainsKey(key))
				{
					result = this.Oo.0_o0.[key];
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.Oo.0_o0..ContainsKey(key))
				{
					this.Oo.0_o0.[key] = value;
				}
			}
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x000AC9D6 File Offset: 0x000AABD6
		public void Add(string key, string value)
		{
			this.Oo.0_o0..Add(key, value);
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x000AC9E5 File Offset: 0x000AABE5
		public void Clear()
		{
			this.Oo.0_o0..Clear();
		}

		// Token: 0x06001863 RID: 6243 RVA: 0x000AC9F2 File Offset: 0x000AABF2
		public bool ContainsKey(string key)
		{
			return this.Oo.0_o0..ContainsKey(key);
		}

		// Token: 0x06001864 RID: 6244 RVA: 0x000ACA00 File Offset: 0x000AAC00
		public bool ContainsValue(string value)
		{
			bool result;
			try
			{
				foreach (string key in this.Oo.0_o0..Keys)
				{
					if (Operators.CompareString(this.Oo.0_o0.[key], value, true) == 0)
					{
						result = true;
						break;
					}
				}
			}
			finally
			{
				Dictionary<string, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return result;
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x000ACA6C File Offset: 0x000AAC6C
		public Dictionary<string, string>.KeyCollection Keys
		{
			get
			{
				return this.Oo.0_o0..Keys;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x000ACA79 File Offset: 0x000AAC79
		public Dictionary<string, string>.ValueCollection Values
		{
			get
			{
				return this.Oo.0_o0..Values;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06001867 RID: 6247 RVA: 0x000ACA86 File Offset: 0x000AAC86
		public int Count
		{
			get
			{
				return this.Oo.0_o0..Count;
			}
		}

		// Token: 0x040009CE RID: 2510
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
