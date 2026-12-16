using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001DD RID: 477
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HttpDictionary
	{
		// Token: 0x0600170F RID: 5903 RVA: 0x0009454A File Offset: 0x0009274A
		public HttpDictionary()
		{
			this.Oo.0_o0. = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x170004F1 RID: 1265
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

		// Token: 0x06001712 RID: 5906 RVA: 0x000945AE File Offset: 0x000927AE
		public void Add(string key, string value)
		{
			this.Oo.0_o0..Add(key, value);
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000945BD File Offset: 0x000927BD
		public void Clear()
		{
			this.Oo.0_o0..Clear();
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x000945CA File Offset: 0x000927CA
		public bool ContainsKey(string key)
		{
			return this.Oo.0_o0..ContainsKey(key);
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000945D8 File Offset: 0x000927D8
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

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001716 RID: 5910 RVA: 0x00094644 File Offset: 0x00092844
		public Dictionary<string, string>.KeyCollection Keys
		{
			get
			{
				return this.Oo.0_o0..Keys;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x00094651 File Offset: 0x00092851
		public Dictionary<string, string>.ValueCollection Values
		{
			get
			{
				return this.Oo.0_o0..Values;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06001718 RID: 5912 RVA: 0x0009465E File Offset: 0x0009285E
		public int Count
		{
			get
			{
				return this.Oo.0_o0..Count;
			}
		}

		// Token: 0x04000941 RID: 2369
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
