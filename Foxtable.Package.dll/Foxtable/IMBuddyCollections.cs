using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001CA RID: 458
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMBuddyCollections : IEnumerable<IMBuddy>
	{
		// Token: 0x0600157C RID: 5500 RVA: 0x0008D9D0 File Offset: 0x0008BBD0
		public IMBuddyCollections()
		{
			this.O_0__o00._O0o0. = new Dictionary<string, IMBuddy>();
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0008D9E3 File Offset: 0x0008BBE3
		internal void <<EMPTY_NAME>>(IMBuddy A_0)
		{
			this.O_0__o00._O0o0..Add(A_0.Name, A_0);
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x0008D9F7 File Offset: 0x0008BBF7
		internal void <<EMPTY_NAME>>()
		{
			this.O_0__o00._O0o0..Clear();
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x0008DA04 File Offset: 0x0008BC04
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O_0__o00._O0o0..Remove(A_0);
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x0008DA13 File Offset: 0x0008BC13
		internal void <<EMPTY_NAME>>(IMBuddy A_0)
		{
			this.O_0__o00._O0o0..Remove(A_0.Name);
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x0008DA27 File Offset: 0x0008BC27
		public bool Contains(string Name)
		{
			return this.O_0__o00._O0o0..ContainsKey(Name);
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x0008DA35 File Offset: 0x0008BC35
		internal bool <<EMPTY_NAME>>(IMBuddy A_0)
		{
			return this.O_0__o00._O0o0..ContainsKey(A_0.Name);
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001583 RID: 5507 RVA: 0x0008DA48 File Offset: 0x0008BC48
		public int Count
		{
			get
			{
				return this.O_0__o00._O0o0..Count;
			}
		}

		// Token: 0x17000499 RID: 1177
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMBuddy this[object A_0]
		{
			get
			{
				int a_ = -1;
				IMBuddy result;
				if (int.TryParse(A_0.ToString(), out a_))
				{
					result = this.oO._Ooo.(a_);
				}
				else
				{
					result = this.get_Item(Conversions.ToString(A_0));
				}
				return result;
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001585 RID: 5509 RVA: 0x0008DA8E File Offset: 0x0008BC8E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMBuddy Item
		{
			get
			{
				return this.O_0__o00._O0o0.[Name];
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0008DA9C File Offset: 0x0008BC9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMBuddy Item
		{
			get
			{
				int num = 0;
				try
				{
					foreach (string key in this.O_0__o00._O0o0..Keys)
					{
						if (num == A_0)
						{
							return this.O_0__o00._O0o0.[key];
						}
						num++;
					}
				}
				finally
				{
					Dictionary<string, IMBuddy>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return null;
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x0008DB0C File Offset: 0x0008BD0C
		public IEnumerator<IMBuddy> GetEnumerator()
		{
			return (IEnumerator<IMBuddy>)this.O_0__o00._O0o0..Values.GetEnumerator();
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x0008DB28 File Offset: 0x0008BD28
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O_0__o00._O0o0..Values.GetEnumerator();
		}

		// Token: 0x040008B7 RID: 2231
		private Dictionary<string, IMBuddy> <<EMPTY_NAME>>;
	}
}
