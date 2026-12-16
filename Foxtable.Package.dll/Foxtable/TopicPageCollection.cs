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
	// Token: 0x020003C0 RID: 960
	[o_00__("0841")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class TopicPageCollection : IEnumerable<TopicPage>
	{
		// Token: 0x06003D62 RID: 15714 RVA: 0x001AC3E0 File Offset: 0x001AA5E0
		public TopicPageCollection(C1TopicBar A_0)
		{
			this.o._0Oo00OOO. = A_0;
			this.o._0Oo00OOO. = A_0.Pages;
		}

		// Token: 0x17000D73 RID: 3443
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicPage this[int Index]
		{
			get
			{
				return new TopicPage(this.o._0Oo00OOO.[Index]);
			}
		}

		// Token: 0x17000D74 RID: 3444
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

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003D65 RID: 15717 RVA: 0x001AC488 File Offset: 0x001AA688
		public int Count
		{
			get
			{
				return this.o._0Oo00OOO..Count;
			}
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x001AC495 File Offset: 0x001AA695
		public void Clear()
		{
			this.o._0Oo00OOO..Clear();
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x001AC4A2 File Offset: 0x001AA6A2
		[o_00__("0842")]
		public TopicPage Add(string Name, string Text)
		{
			return this.Add(Name, Text, "");
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x001AC4B4 File Offset: 0x001AA6B4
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

		// Token: 0x06003D69 RID: 15721 RVA: 0x001AC4EF File Offset: 0x001AA6EF
		[o_00__("0843")]
		public TopicPage Insert(string Name, string Text, int Index)
		{
			return this.Insert(Name, Text, "", Index);
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x001AC500 File Offset: 0x001AA700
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

		// Token: 0x06003D6B RID: 15723 RVA: 0x001AC53C File Offset: 0x001AA73C
		[o_00__("0845")]
		public void RemoveAt(int Index)
		{
			this.o._0Oo00OOO..RemoveAt(Index);
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x001AC54A File Offset: 0x001AA74A
		[o_00__("0844")]
		public void Remove(TopicPage Page)
		{
			this.o._0Oo00OOO..Remove(Page.BasePage);
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x001AC55D File Offset: 0x001AA75D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TopicPage> GetEnumerator()
		{
			return new oOOO0Oo00_(this.o._0Oo00OOO.);
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x001AC56A File Offset: 0x001AA76A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new oOOO0Oo00_(this.o._0Oo00OOO.);
		}

		// Token: 0x04001920 RID: 6432
		private C1TopicPageCollection <<EMPTY_NAME>>;

		// Token: 0x04001921 RID: 6433
		private C1TopicBar <<EMPTY_NAME>>;
	}
}
