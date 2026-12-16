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
	// Token: 0x020003CD RID: 973
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicLinkCollection : IEnumerable<TopicLink>
	{
		// Token: 0x06003FAB RID: 16299 RVA: 0x001D1928 File Offset: 0x001CFB28
		public TopicLinkCollection(C1TopicLinkCollection A_0)
		{
			this.o._0Oo00OOO. = A_0;
		}

		// Token: 0x17000D6D RID: 3437
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicLink this[int Index]
		{
			get
			{
				return new TopicLink(this.o._0Oo00OOO.[Index]);
			}
		}

		// Token: 0x17000D6E RID: 3438
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicLink this[string Name]
		{
			get
			{
				try
				{
					foreach (object obj in this.o._0Oo00OOO.)
					{
						C1TopicLink c1TopicLink = (C1TopicLink)obj;
						if (Operators.CompareString(c1TopicLink.Tag.ToString(), Name, true) == 0)
						{
							return new TopicLink(c1TopicLink);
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
		/// 命令数量
		/// </summary>
		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06003FAE RID: 16302 RVA: 0x001D19C4 File Offset: 0x001CFBC4
		public int Count
		{
			get
			{
				return this.o._0Oo00OOO..Count;
			}
		}

		/// <summary>
		/// 删除所有命令
		/// </summary>
		// Token: 0x06003FAF RID: 16303 RVA: 0x001D19D1 File Offset: 0x001CFBD1
		public void Clear()
		{
			this.o._0Oo00OOO..Clear();
		}

		/// <summary>
		/// 增加命令
		/// </summary>
		/// <param name="Name">命令名称</param>
		/// <param name="Text">命令标题</param>
		// Token: 0x06003FB0 RID: 16304 RVA: 0x001D19DE File Offset: 0x001CFBDE
		[o_00__("0860")]
		public TopicLink Add(string Name, string Text)
		{
			return this.Add(Name, Text, "");
		}

		/// <summary>
		/// 增加命令
		/// </summary>
		/// <param name="Name">命令名称</param>
		/// <param name="Text">命令标题</param>
		/// <param name="ImageFile">任务显示的图标文件，如果事先复制到项目文件的Images子目录下，则无需路径，否则必须包括路径</param>
		// Token: 0x06003FB1 RID: 16305 RVA: 0x001D19F0 File Offset: 0x001CFBF0
		[o_00__("0860")]
		public TopicLink Add(string Name, string Text, string ImageFile)
		{
			C1TopicLink c1TopicLink = new C1TopicLink();
			TopicLink topicLink = new TopicLink(c1TopicLink);
			this.o._0Oo00OOO..Add(c1TopicLink);
			topicLink.Text = Text;
			topicLink.Name = Name;
			topicLink.Image = ImageFile;
			return topicLink;
		}

		/// <summary>
		/// 插入命令
		/// </summary>
		/// <param name="Name">命令名称</param>
		/// <param name="Text">命令标题</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06003FB2 RID: 16306 RVA: 0x001D1A2B File Offset: 0x001CFC2B
		[o_00__("0861")]
		public TopicLink Insert(string Name, string Text, int Index)
		{
			return this.Insert(Name, Text, "", Index);
		}

		/// <summary>
		/// 插入命令
		/// </summary>
		/// <param name="Name">命令名称</param>
		/// <param name="Text">命令标题</param>
		/// <param name="ImageFile">任务显示的图标文件，如果事先复制到项目文件的Images子目录下，则无需路径，否则必须包括路径</param>
		/// <param name="Index">插入位置</param>
		// Token: 0x06003FB3 RID: 16307 RVA: 0x001D1A3C File Offset: 0x001CFC3C
		[o_00__("0861")]
		public TopicLink Insert(string Name, string Text, string ImageFile, int Index)
		{
			C1TopicLink c1TopicLink = new C1TopicLink();
			TopicLink topicLink = new TopicLink(c1TopicLink);
			this.o._0Oo00OOO..Insert(Index, c1TopicLink);
			topicLink.Text = Text;
			topicLink.Name = Name;
			topicLink.Image = ImageFile;
			return topicLink;
		}

		/// <summary>
		/// 删除指定位置的命令
		/// </summary>
		/// <param name="Index">要删除命令的位置</param>
		// Token: 0x06003FB4 RID: 16308 RVA: 0x001D1A78 File Offset: 0x001CFC78
		[o_00__("0868")]
		public void RemoveAt(int Index)
		{
			this.o._0Oo00OOO..RemoveAt(Index);
		}

		/// <summary>
		/// 删除命令
		/// </summary>
		/// <param name="Link">要删除的命令</param>
		// Token: 0x06003FB5 RID: 16309 RVA: 0x001D1A86 File Offset: 0x001CFC86
		[o_00__("0866")]
		public void Remove(TopicLink Link)
		{
			this.o._0Oo00OOO..Remove(Link.BaseLink);
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x001D1A99 File Offset: 0x001CFC99
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TopicLink> GetEnumerator()
		{
			return new o0O0___oO_0O_(this.o._0Oo00OOO.);
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x001D1AA6 File Offset: 0x001CFCA6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o0O0___oO_0O_(this.o._0Oo00OOO.);
		}

		// Token: 0x040019EB RID: 6635
		private C1TopicLinkCollection <<EMPTY_NAME>>;
	}
}
