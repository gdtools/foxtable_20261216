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
	// Token: 0x020003B7 RID: 951
	[o_00__("0873")]
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class NavPageCollection : IEnumerable<NavPage>
	{
		// Token: 0x06003CFE RID: 15614 RVA: 0x001AB6AA File Offset: 0x001A98AA
		public NavPageCollection(C1NavBarPanel.PanelCollection A_0)
		{
			this.OO.0_OOO_o. = A_0;
		}

		// Token: 0x17000D59 RID: 3417
		public NavPage this[int Index]
		{
			get
			{
				return (NavPage)this.OO.0_OOO_o.[Index];
			}
		}

		// Token: 0x17000D5A RID: 3418
		public NavPage this[string Name]
		{
			get
			{
				return (NavPage)this.OO.0_OOO_o.[Name];
			}
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x001AB6E0 File Offset: 0x001A98E0
		public bool Contains(string Name)
		{
			try
			{
				IEnumerator enumerator = this.OO.0_OOO_o..GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(((C1NavBarPanel)enumerator.Current).Name, Name, true) == 0)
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

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06003D02 RID: 15618 RVA: 0x001AB74C File Offset: 0x001A994C
		public int Count
		{
			get
			{
				return this.OO.0_OOO_o..Count;
			}
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x001AB75C File Offset: 0x001A995C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public NavPage AddNavPage()
		{
			NavPage navPage = new NavPage();
			this.OO.0_OOO_o..Add(navPage);
			return navPage;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x001AB77D File Offset: 0x001A997D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<NavPage> GetEnumerator()
		{
			return new o_O_0o_o_o_O(this.OO.0_OOO_o.);
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x001AB78A File Offset: 0x001A998A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o_O_0o_o_o_O(this.OO.0_OOO_o.);
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x001AB798 File Offset: 0x001A9998
		public NavPage Add(string Name, string ButtonText, string ButtonImageFile)
		{
			NavPage navPage = new NavPage();
			navPage.Name = Name;
			navPage.ButtonText = ButtonText;
			navPage.Button.Image = OO_00oOO.GetImage(ButtonImageFile);
			this.OO.0_OOO_o..Add(navPage);
			return navPage;
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x001AB7D8 File Offset: 0x001A99D8
		public NavPage Insert(string Name, string ButtonText, string ButtonImageFile, int Index)
		{
			NavPage navPage = new NavPage();
			navPage.Name = Name;
			navPage.ButtonText = ButtonText;
			navPage.Button.Image = OO_00oOO.GetImage(ButtonImageFile);
			this.OO.0_OOO_o..Insert(Index, navPage);
			return navPage;
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x001AB81C File Offset: 0x001A9A1C
		public void Delete(string Name)
		{
			NavPage navPage = (NavPage)this.OO.0_OOO_o.[Name];
			navPage.ClearControl();
			this.OO.0_OOO_o..Remove(navPage);
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x001AB850 File Offset: 0x001A9A50
		public void Delete(int index)
		{
			NavPage navPage = (NavPage)this.OO.0_OOO_o.[index];
			navPage.ClearControl();
			this.OO.0_OOO_o..Remove(navPage);
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x001AB884 File Offset: 0x001A9A84
		public void Clear()
		{
			try
			{
				foreach (object obj in this.OO.0_OOO_o.)
				{
					((NavPage)obj).ClearControl();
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
			this.OO.0_OOO_o..Clear();
		}

		// Token: 0x04001910 RID: 6416
		private C1NavBarPanel.PanelCollection <<EMPTY_NAME>>;
	}
}
