using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D7 RID: 471
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class IMBuddyCollections : IEnumerable<IMBuddy>
	{
		// Token: 0x060016CB RID: 5835 RVA: 0x000A5DF8 File Offset: 0x000A3FF8
		public IMBuddyCollections()
		{
			this.O_0__o00._O0o0. = new Dictionary<string, IMBuddy>();
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x000A5E0B File Offset: 0x000A400B
		internal void <<EMPTY_NAME>>(IMBuddy A_0)
		{
			this.O_0__o00._O0o0..Add(A_0.Name, A_0);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000A5E1F File Offset: 0x000A401F
		internal void <<EMPTY_NAME>>()
		{
			this.O_0__o00._O0o0..Clear();
		}

		// Token: 0x060016CE RID: 5838 RVA: 0x000A5E2C File Offset: 0x000A402C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O_0__o00._O0o0..Remove(A_0);
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x000A5E3B File Offset: 0x000A403B
		internal void <<EMPTY_NAME>>(IMBuddy A_0)
		{
			this.O_0__o00._O0o0..Remove(A_0.Name);
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000A5E4F File Offset: 0x000A404F
		public bool Contains(string Name)
		{
			return this.O_0__o00._O0o0..ContainsKey(Name);
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000A5E5D File Offset: 0x000A405D
		internal bool <<EMPTY_NAME>>(IMBuddy A_0)
		{
			return this.O_0__o00._O0o0..ContainsKey(A_0.Name);
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x000A5E70 File Offset: 0x000A4070
		public int Count
		{
			get
			{
				return this.O_0__o00._O0o0..Count;
			}
		}

		// Token: 0x1700049A RID: 1178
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

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x000A5EB6 File Offset: 0x000A40B6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMBuddy Item
		{
			get
			{
				return this.O_0__o00._O0o0.[Name];
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x000A5EC4 File Offset: 0x000A40C4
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

		// Token: 0x060016D6 RID: 5846 RVA: 0x000A5F34 File Offset: 0x000A4134
		public IEnumerator<IMBuddy> GetEnumerator()
		{
			return (IEnumerator<IMBuddy>)this.O_0__o00._O0o0..Values.GetEnumerator();
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000A5F50 File Offset: 0x000A4150
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O_0__o00._O0o0..Values.GetEnumerator();
		}

		// Token: 0x04000944 RID: 2372
		private Dictionary<string, IMBuddy> <<EMPTY_NAME>>;
	}
}
