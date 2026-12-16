using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000452 RID: 1106
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class tempDataTableCollection
	{
		// Token: 0x060048FA RID: 18682 RVA: 0x001ECF01 File Offset: 0x001EB101
		public tempDataTableCollection()
		{
			this._List = new Dictionary<string, DataTable>();
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x001ECF14 File Offset: 0x001EB114
		internal void add(string name, DataTable dt)
		{
			this._List.Add(name, dt);
		}

		// Token: 0x17001059 RID: 4185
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

		// Token: 0x060048FD RID: 18685 RVA: 0x001ECF94 File Offset: 0x001EB194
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

		// Token: 0x04001DD3 RID: 7635
		internal Dictionary<string, DataTable> _List;
	}
}
