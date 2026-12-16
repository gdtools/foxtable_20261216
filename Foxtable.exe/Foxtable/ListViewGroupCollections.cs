using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001B2 RID: 434
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewGroupCollections : IEnumerable<Foxtable.WinForm.ListViewGroup>
	{
		// Token: 0x06001533 RID: 5427 RVA: 0x000985EA File Offset: 0x000967EA
		public ListViewGroupCollections(ListViewGroupCollection A_0)
		{
			this.OOO0o0o0__O.o. = A_0;
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x000985F9 File Offset: 0x000967F9
		public int Count
		{
			get
			{
				return this.OOO0o0o0__O.o..Count;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x00098608 File Offset: 0x00096808
		public bool Contains
		{
			get
			{
				try
				{
					IEnumerator enumerator = this.OOO0o0o0__O.o..GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(((System.Windows.Forms.ListViewGroup)enumerator.Current).Name, key, true) == 0)
						{
							return true;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return false;
			}
		}

		// Token: 0x17000416 RID: 1046
		public Foxtable.WinForm.ListViewGroup this[int Index]
		{
			get
			{
				return new Foxtable.WinForm.ListViewGroup(this.OOO0o0o0__O.o.[Index]);
			}
		}

		// Token: 0x17000417 RID: 1047
		public Foxtable.WinForm.ListViewGroup this[string Key]
		{
			get
			{
				return new Foxtable.WinForm.ListViewGroup(this.OOO0o0o0__O.o.[Key]);
			}
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0009869A File Offset: 0x0009689A
		public void Clear()
		{
			this.OOO0o0o0__O.o..Clear();
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x000986A8 File Offset: 0x000968A8
		public Foxtable.WinForm.ListViewGroup Add()
		{
			System.Windows.Forms.ListViewGroup listViewGroup = new System.Windows.Forms.ListViewGroup();
			this.OOO0o0o0__O.o..Add(listViewGroup);
			return new Foxtable.WinForm.ListViewGroup(listViewGroup);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000986D0 File Offset: 0x000968D0
		public Foxtable.WinForm.ListViewGroup Add(string Name)
		{
			System.Windows.Forms.ListViewGroup listViewGroup = new System.Windows.Forms.ListViewGroup();
			this.OOO0o0o0__O.o..Add(listViewGroup);
			listViewGroup.Name = Name;
			listViewGroup.Header = Name;
			return new Foxtable.WinForm.ListViewGroup(listViewGroup);
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x00098704 File Offset: 0x00096904
		public void Delete(int Index)
		{
			this.OOO0o0o0__O.o..RemoveAt(Index);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x00098712 File Offset: 0x00096912
		public void Delete(string Key)
		{
			if (this.get_Contains(Key))
			{
				this.OOO0o0o0__O.o..Remove(this.OOO0o0o0__O.o.[Key]);
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00098734 File Offset: 0x00096934
		public void Delete(Foxtable.WinForm.ListViewGroup item)
		{
			this.OOO0o0o0__O.o..Remove(item.BaseGroup);
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x00098747 File Offset: 0x00096947
		public IEnumerator<Foxtable.WinForm.ListViewGroup> GetEnumerator()
		{
			return new o0ooo_O_Oo(this.OOO0o0o0__O.o.);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x00098754 File Offset: 0x00096954
		public IEnumerator GetEnumerator1()
		{
			return new o0ooo_O_Oo(this.OOO0o0o0__O.o.);
		}

		// Token: 0x04000858 RID: 2136
		private ListViewGroupCollection <<EMPTY_NAME>>;
	}
}
