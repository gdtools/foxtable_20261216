using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001FE RID: 510
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HttpFilleCollection : Dictionary<string, List<string>>
	{
		// Token: 0x0600186B RID: 6251 RVA: 0x0009FB98 File Offset: 0x0009DD98
		public void Add(string id, string FileName)
		{
			if (!base.ContainsKey(id))
			{
				base.Add(id, new List<string>());
			}
			base[id].Add(FileName);
		}
	}
}
