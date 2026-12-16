using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000464 RID: 1124
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class tempDataTableCollection
	{
		// Token: 0x06004BB3 RID: 19379 RVA: 0x00223EC9 File Offset: 0x002220C9
		public tempDataTableCollection()
		{
			this._List = new Dictionary<string, DataTable>();
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00223EDC File Offset: 0x002220DC
		internal void add(string name, DataTable dt)
		{
			this._List.Add(name, dt);
		}

		// Token: 0x1700105E RID: 4190
		public DataTable this[string A_0]
		{
			get
			{
				try
				{
					foreach (string text in this._List.Keys)
					{
						if (Operators.CompareString(text, A_0, true) == 0)
						{
							return this._List[text];
						}
					}
				}
				finally
				{
					Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return null;
			}
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00223F5C File Offset: 0x0022215C
		public bool Contains(string name)
		{
			try
			{
				Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator = this._List.Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(enumerator.Current, name, true) == 0)
					{
						return true;
					}
				}
			}
			finally
			{
				Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return false;
		}

		// Token: 0x04001EC3 RID: 7875
		internal Dictionary<string, DataTable> _List;
	}
}
