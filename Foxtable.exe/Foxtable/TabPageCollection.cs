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
	// Token: 0x020003CA RID: 970
	[o_00__("0830")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class TabPageCollection : IEnumerable<TabPage>
	{
		// Token: 0x06003F8E RID: 16270 RVA: 0x001D14F0 File Offset: 0x001CF6F0
		public TabPageCollection(C1DockingTabPages A_0)
		{
			this.O.0Oo__. = A_0;
		}

		// Token: 0x17000D67 RID: 3431
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage this[int Index]
		{
			get
			{
				return (TabPage)this.O.0Oo__.[Index];
			}
		}

		// Token: 0x17000D68 RID: 3432
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage this[string Name]
		{
			get
			{
				return (TabPage)this.O.0Oo__.[Name];
			}
		}

		/// <summary>
		/// 页面数量
		/// </summary>
		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06003F91 RID: 16273 RVA: 0x001D1525 File Offset: 0x001CF725
		public int Count
		{
			get
			{
				return this.O.0Oo__..Count;
			}
		}

		/// <summary>
		/// 判断是否存在指定名称的页面
		/// </summary>
		/// <param name="name">页面名称</param>
		// Token: 0x06003F92 RID: 16274 RVA: 0x001D1534 File Offset: 0x001CF734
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

		// Token: 0x06003F93 RID: 16275 RVA: 0x001D15A0 File Offset: 0x001CF7A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TabPage> GetEnumerator()
		{
			return new OOoO0(this.O.0Oo__.);
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x001D15AD File Offset: 0x001CF7AD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OOoO0(this.O.0Oo__.);
		}

		/// <summary>
		/// 增加页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		// Token: 0x06003F95 RID: 16277 RVA: 0x001D15BC File Offset: 0x001CF7BC
		public TabPage Add(string Name, string Text)
		{
			TabPage tabPage = new TabPage();
			tabPage.Name = Name;
			tabPage.Text = Text;
			this.O.0Oo__..Add(tabPage);
			return tabPage;
		}

		/// <summary>
		/// 插入页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06003F96 RID: 16278 RVA: 0x001D15EC File Offset: 0x001CF7EC
		public TabPage Insert(string Name, string Text, int Index)
		{
			TabPage tabPage = new TabPage();
			tabPage.Name = Name;
			tabPage.Text = Text;
			this.O.0Oo__..Insert(Index, tabPage);
			return tabPage;
		}

		/// <summary>
		/// 删除指定名称的页面
		/// </summary>
		/// <param name="Name">要删除页面的名称</param>
		// Token: 0x06003F97 RID: 16279 RVA: 0x001D161C File Offset: 0x001CF81C
		public void Delete(string Name)
		{
			TabPage tabPage = (TabPage)this.O.0Oo__.[Name];
			tabPage.ClearControl();
			this.O.0Oo__..Remove(tabPage);
		}

		/// <summary>
		/// 删除指定位置的页面
		/// </summary>
		/// <param name="index">要删除页面的位置</param>
		// Token: 0x06003F98 RID: 16280 RVA: 0x001D1650 File Offset: 0x001CF850
		public void Delete(int index)
		{
			TabPage tabPage = (TabPage)this.O.0Oo__.[index];
			tabPage.ClearControl();
			this.O.0Oo__..Remove(tabPage);
		}

		/// <summary>
		/// 删除所有页面
		/// </summary>
		// Token: 0x06003F99 RID: 16281 RVA: 0x001D1684 File Offset: 0x001CF884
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

		// Token: 0x040019E6 RID: 6630
		private C1DockingTabPages <<EMPTY_NAME>>;
	}
}
