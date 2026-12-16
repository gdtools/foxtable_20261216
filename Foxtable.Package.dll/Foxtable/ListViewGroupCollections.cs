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
	// Token: 0x020001A5 RID: 421
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ListViewGroupCollections : IEnumerable<Foxtable.WinForm.ListViewGroup>
	{
		// Token: 0x060013E4 RID: 5092 RVA: 0x000801C2 File Offset: 0x0007E3C2
		public ListViewGroupCollections(ListViewGroupCollection A_0)
		{
			this.OOO0o0o0__O.o. = A_0;
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060013E5 RID: 5093 RVA: 0x000801D1 File Offset: 0x0007E3D1
		public int Count
		{
			get
			{
				return this.OOO0o0o0__O.o..Count;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x000801E0 File Offset: 0x0007E3E0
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

		// Token: 0x17000415 RID: 1045
		public Foxtable.WinForm.ListViewGroup this[int Index]
		{
			get
			{
				return new Foxtable.WinForm.ListViewGroup(this.OOO0o0o0__O.o.[Index]);
			}
		}

		// Token: 0x17000416 RID: 1046
		public Foxtable.WinForm.ListViewGroup this[string Key]
		{
			get
			{
				return new Foxtable.WinForm.ListViewGroup(this.OOO0o0o0__O.o.[Key]);
			}
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00080272 File Offset: 0x0007E472
		public void Clear()
		{
			this.OOO0o0o0__O.o..Clear();
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00080280 File Offset: 0x0007E480
		public Foxtable.WinForm.ListViewGroup Add()
		{
			System.Windows.Forms.ListViewGroup listViewGroup = new System.Windows.Forms.ListViewGroup();
			this.OOO0o0o0__O.o..Add(listViewGroup);
			return new Foxtable.WinForm.ListViewGroup(listViewGroup);
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x000802A8 File Offset: 0x0007E4A8
		public Foxtable.WinForm.ListViewGroup Add(string Name)
		{
			System.Windows.Forms.ListViewGroup listViewGroup = new System.Windows.Forms.ListViewGroup();
			this.OOO0o0o0__O.o..Add(listViewGroup);
			listViewGroup.Name = Name;
			listViewGroup.Header = Name;
			return new Foxtable.WinForm.ListViewGroup(listViewGroup);
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000802DC File Offset: 0x0007E4DC
		public void Delete(int Index)
		{
			this.OOO0o0o0__O.o..RemoveAt(Index);
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x000802EA File Offset: 0x0007E4EA
		public void Delete(string Key)
		{
			if (this.get_Contains(Key))
			{
				this.OOO0o0o0__O.o..Remove(this.OOO0o0o0__O.o.[Key]);
			}
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0008030C File Offset: 0x0007E50C
		public void Delete(Foxtable.WinForm.ListViewGroup item)
		{
			this.OOO0o0o0__O.o..Remove(item.BaseGroup);
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0008031F File Offset: 0x0007E51F
		public IEnumerator<Foxtable.WinForm.ListViewGroup> GetEnumerator()
		{
			return new o0ooo_O_Oo(this.OOO0o0o0__O.o.);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0008032C File Offset: 0x0007E52C
		public IEnumerator GetEnumerator1()
		{
			return new o0ooo_O_Oo(this.OOO0o0o0__O.o.);
		}

		// Token: 0x040007CB RID: 1995
		private ListViewGroupCollection <<EMPTY_NAME>>;
	}
}
