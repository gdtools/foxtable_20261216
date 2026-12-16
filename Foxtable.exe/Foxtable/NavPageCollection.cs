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
	// Token: 0x020003C7 RID: 967
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0873")]
	[ComVisible(true)]
	public class NavPageCollection : IEnumerable<NavPage>
	{
		// Token: 0x06003F6B RID: 16235 RVA: 0x001D104C File Offset: 0x001CF24C
		public NavPageCollection(C1NavBarPanel.PanelCollection A_0)
		{
			this.OO.0_OOO_o. = A_0;
		}

		// Token: 0x17000D5E RID: 3422
		public NavPage this[int Index]
		{
			get
			{
				return (NavPage)this.OO.0_OOO_o.[Index];
			}
		}

		// Token: 0x17000D5F RID: 3423
		public NavPage this[string Name]
		{
			get
			{
				return (NavPage)this.OO.0_OOO_o.[Name];
			}
		}

		/// <summary>
		/// 是否包含指定名称的页面
		/// </summary>
		/// <param name="Name"></param>
		// Token: 0x06003F6E RID: 16238 RVA: 0x001D1084 File Offset: 0x001CF284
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

		/// <summary>
		/// 页面数量
		/// </summary>
		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06003F6F RID: 16239 RVA: 0x001D10F0 File Offset: 0x001CF2F0
		public int Count
		{
			get
			{
				return this.OO.0_OOO_o..Count;
			}
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x001D1100 File Offset: 0x001CF300
		[EditorBrowsable(EditorBrowsableState.Never)]
		public NavPage AddNavPage()
		{
			NavPage navPage = new NavPage();
			this.OO.0_OOO_o..Add(navPage);
			return navPage;
		}

		// Token: 0x06003F71 RID: 16241 RVA: 0x001D1121 File Offset: 0x001CF321
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<NavPage> GetEnumerator()
		{
			return new o_O_0o_o_o_O(this.OO.0_OOO_o.);
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x001D112E File Offset: 0x001CF32E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o_O_0o_o_o_O(this.OO.0_OOO_o.);
		}

		/// <summary>
		/// 增加页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="ButtonText">页面按钮的标题</param>
		/// <param name="ButtonImageFile">页面按钮的图标文件</param>
		// Token: 0x06003F73 RID: 16243 RVA: 0x001D113C File Offset: 0x001CF33C
		public NavPage Add(string Name, string ButtonText, string ButtonImageFile)
		{
			NavPage navPage = new NavPage();
			navPage.Name = Name;
			navPage.ButtonText = ButtonText;
			navPage.Button.Image = OO_00oOO.GetImage(ButtonImageFile);
			this.OO.0_OOO_o..Add(navPage);
			return navPage;
		}

		/// <summary>
		/// 插入页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="ButtonText">页面按钮的标题</param>
		/// <param name="ButtonImageFile">页面按钮的图标文件</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06003F74 RID: 16244 RVA: 0x001D117C File Offset: 0x001CF37C
		public NavPage Insert(string Name, string ButtonText, string ButtonImageFile, int Index)
		{
			NavPage navPage = new NavPage();
			navPage.Name = Name;
			navPage.ButtonText = ButtonText;
			navPage.Button.Image = OO_00oOO.GetImage(ButtonImageFile);
			this.OO.0_OOO_o..Insert(Index, navPage);
			return navPage;
		}

		/// <summary>
		/// 删除指定名称的页面
		/// </summary>
		/// <param name="Name">要删除的页面的名称</param>
		// Token: 0x06003F75 RID: 16245 RVA: 0x001D11C0 File Offset: 0x001CF3C0
		public void Delete(string Name)
		{
			NavPage navPage = (NavPage)this.OO.0_OOO_o.[Name];
			navPage.ClearControl();
			this.OO.0_OOO_o..Remove(navPage);
		}

		/// <summary>
		/// 删除指定位置的页面
		/// </summary>
		/// <param name="index"></param>
		// Token: 0x06003F76 RID: 16246 RVA: 0x001D11F4 File Offset: 0x001CF3F4
		public void Delete(int index)
		{
			NavPage navPage = (NavPage)this.OO.0_OOO_o.[index];
			navPage.ClearControl();
			this.OO.0_OOO_o..Remove(navPage);
		}

		/// <summary>
		/// 删除所有页面
		/// </summary>
		// Token: 0x06003F77 RID: 16247 RVA: 0x001D1228 File Offset: 0x001CF428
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

		// Token: 0x040019E0 RID: 6624
		private C1NavBarPanel.PanelCollection <<EMPTY_NAME>>;
	}
}
