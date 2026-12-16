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
	// Token: 0x020003D0 RID: 976
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0841")]
	[ComVisible(true)]
	public class TopicPageCollection : IEnumerable<TopicPage>
	{
		// Token: 0x06003FCF RID: 16335 RVA: 0x001D1D84 File Offset: 0x001CFF84
		public TopicPageCollection(C1TopicBar A_0)
		{
			this.o._0Oo00OOO. = A_0;
			this.o._0Oo00OOO. = A_0.Pages;
		}

		// Token: 0x17000D78 RID: 3448
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicPage this[int Index]
		{
			get
			{
				return new TopicPage(this.o._0Oo00OOO.[Index]);
			}
		}

		// Token: 0x17000D79 RID: 3449
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicPage this[string Name]
		{
			get
			{
				try
				{
					foreach (object obj in this.o._0Oo00OOO.)
					{
						C1TopicPage c1TopicPage = (C1TopicPage)obj;
						if (Operators.CompareString(c1TopicPage.Tag.ToString(), Name, true) == 0)
						{
							return new TopicPage(c1TopicPage);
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
				return null;
			}
		}

		/// <summary>
		/// 页面数量
		/// </summary>
		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003FD2 RID: 16338 RVA: 0x001D1E2C File Offset: 0x001D002C
		public int Count
		{
			get
			{
				return this.o._0Oo00OOO..Count;
			}
		}

		/// <summary>
		/// 删除所有页面
		/// </summary>
		// Token: 0x06003FD3 RID: 16339 RVA: 0x001D1E39 File Offset: 0x001D0039
		public void Clear()
		{
			this.o._0Oo00OOO..Clear();
		}

		/// <summary>
		/// 增加页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		// Token: 0x06003FD4 RID: 16340 RVA: 0x001D1E46 File Offset: 0x001D0046
		[o_00__("0842")]
		public TopicPage Add(string Name, string Text)
		{
			return this.Add(Name, Text, "");
		}

		/// <summary>
		/// 增加页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		/// <param name="ImageFile">页面显示的图标文件</param>
		// Token: 0x06003FD5 RID: 16341 RVA: 0x001D1E58 File Offset: 0x001D0058
		[o_00__("0842")]
		public TopicPage Add(string Name, string Text, string ImageFile)
		{
			C1TopicPage c1TopicPage = new C1TopicPage();
			TopicPage topicPage = new TopicPage(c1TopicPage);
			this.o._0Oo00OOO..Add(c1TopicPage);
			topicPage.Text = Text;
			topicPage.Name = Name;
			topicPage.Image = ImageFile;
			return topicPage;
		}

		/// <summary>
		/// 插入页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06003FD6 RID: 16342 RVA: 0x001D1E93 File Offset: 0x001D0093
		[o_00__("0843")]
		public TopicPage Insert(string Name, string Text, int Index)
		{
			return this.Insert(Name, Text, "", Index);
		}

		/// <summary>
		/// 插入页面
		/// </summary>
		/// <param name="Name">页面名称</param>
		/// <param name="Text">页面标题</param>
		/// <param name="Index">插入位置</param>
		/// <param name="ImageFile">页面显示的图标文件</param>
		// Token: 0x06003FD7 RID: 16343 RVA: 0x001D1EA4 File Offset: 0x001D00A4
		[o_00__("0843")]
		public TopicPage Insert(string Name, string Text, string ImageFile, int Index)
		{
			C1TopicPage c1TopicPage = new C1TopicPage();
			TopicPage topicPage = new TopicPage(c1TopicPage);
			this.o._0Oo00OOO..Insert(Index, c1TopicPage);
			topicPage.Text = Text;
			topicPage.Name = Name;
			topicPage.Image = ImageFile;
			return topicPage;
		}

		/// <summary>
		/// 删除指定位置的页面
		/// </summary>
		/// <param name="Index">页面显示的图标文件</param>
		// Token: 0x06003FD8 RID: 16344 RVA: 0x001D1EE0 File Offset: 0x001D00E0
		[o_00__("0845")]
		public void RemoveAt(int Index)
		{
			this.o._0Oo00OOO..RemoveAt(Index);
		}

		/// <summary>
		/// 删除页面
		/// </summary>
		/// <param name="Page">要删除的页面</param>
		// Token: 0x06003FD9 RID: 16345 RVA: 0x001D1EEE File Offset: 0x001D00EE
		[o_00__("0844")]
		public void Remove(TopicPage Page)
		{
			this.o._0Oo00OOO..Remove(Page.BasePage);
		}

		// Token: 0x06003FDA RID: 16346 RVA: 0x001D1F01 File Offset: 0x001D0101
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TopicPage> GetEnumerator()
		{
			return new oOOO0Oo00_(this.o._0Oo00OOO.);
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x001D1F0E File Offset: 0x001D010E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new oOOO0Oo00_(this.o._0Oo00OOO.);
		}

		// Token: 0x040019F0 RID: 6640
		private C1TopicPageCollection <<EMPTY_NAME>>;

		// Token: 0x040019F1 RID: 6641
		private C1TopicBar <<EMPTY_NAME>>;
	}
}
