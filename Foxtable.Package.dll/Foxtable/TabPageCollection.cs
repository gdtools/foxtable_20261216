using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Command;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003BA RID: 954
	[o_00__("0830")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class TabPageCollection : IEnumerable<TabPage>
	{
		// Token: 0x06003D21 RID: 15649 RVA: 0x001ABB4C File Offset: 0x001A9D4C
		public TabPageCollection(C1DockingTabPages A_0)
		{
			this.O.0Oo__. = A_0;
		}

		// Token: 0x17000D62 RID: 3426
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage this[int Index]
		{
			get
			{
				return (TabPage)this.O.0Oo__.[Index];
			}
		}

		// Token: 0x17000D63 RID: 3427
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage this[string Name]
		{
			get
			{
				return (TabPage)this.O.0Oo__.[Name];
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06003D24 RID: 15652 RVA: 0x001ABB81 File Offset: 0x001A9D81
		public int Count
		{
			get
			{
				return this.O.0Oo__..Count;
			}
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x001ABB90 File Offset: 0x001A9D90
		public bool Contains(string name)
		{
			try
			{
				IEnumerator enumerator = this.O.0Oo__..GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(((C1DockingTabPage)enumerator.Current).Name, name, true) == 0)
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

		// Token: 0x06003D26 RID: 15654 RVA: 0x001ABBFC File Offset: 0x001A9DFC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TabPage> GetEnumerator()
		{
			return new OOoO0(this.O.0Oo__.);
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x001ABC09 File Offset: 0x001A9E09
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OOoO0(this.O.0Oo__.);
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x001ABC18 File Offset: 0x001A9E18
		public TabPage Add(string Name, string Text)
		{
			TabPage tabPage = new TabPage();
			tabPage.Name = Name;
			tabPage.Text = Text;
			this.O.0Oo__..Add(tabPage);
			return tabPage;
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x001ABC48 File Offset: 0x001A9E48
		public TabPage Insert(string Name, string Text, int Index)
		{
			TabPage tabPage = new TabPage();
			tabPage.Name = Name;
			tabPage.Text = Text;
			this.O.0Oo__..Insert(Index, tabPage);
			return tabPage;
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x001ABC78 File Offset: 0x001A9E78
		public void Delete(string Name)
		{
			TabPage tabPage = (TabPage)this.O.0Oo__.[Name];
			tabPage.ClearControl();
			this.O.0Oo__..Remove(tabPage);
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x001ABCAC File Offset: 0x001A9EAC
		public void Delete(int index)
		{
			TabPage tabPage = (TabPage)this.O.0Oo__.[index];
			tabPage.ClearControl();
			this.O.0Oo__..Remove(tabPage);
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x001ABCE0 File Offset: 0x001A9EE0
		public void Clear()
		{
			try
			{
				foreach (object obj in this.O.0Oo__.)
				{
					((TabPage)obj).ClearControl();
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
			this.O.0Oo__..Clear();
		}

		// Token: 0x04001916 RID: 6422
		private C1DockingTabPages <<EMPTY_NAME>>;
	}
}
