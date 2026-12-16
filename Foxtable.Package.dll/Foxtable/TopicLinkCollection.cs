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
	// Token: 0x020003BD RID: 957
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class TopicLinkCollection : IEnumerable<TopicLink>
	{
		// Token: 0x06003D3E RID: 15678 RVA: 0x001ABF84 File Offset: 0x001AA184
		public TopicLinkCollection(C1TopicLinkCollection A_0)
		{
			this.o._0Oo00OOO. = A_0;
		}

		// Token: 0x17000D68 RID: 3432
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TopicLink this[int Index]
		{
			get
			{
				return new TopicLink(this.o._0Oo00OOO.[Index]);
			}
		}

		// Token: 0x17000D69 RID: 3433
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

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06003D41 RID: 15681 RVA: 0x001AC020 File Offset: 0x001AA220
		public int Count
		{
			get
			{
				return this.o._0Oo00OOO..Count;
			}
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x001AC02D File Offset: 0x001AA22D
		public void Clear()
		{
			this.o._0Oo00OOO..Clear();
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x001AC03A File Offset: 0x001AA23A
		[o_00__("0860")]
		public TopicLink Add(string Name, string Text)
		{
			return this.Add(Name, Text, "");
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x001AC04C File Offset: 0x001AA24C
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

		// Token: 0x06003D45 RID: 15685 RVA: 0x001AC087 File Offset: 0x001AA287
		[o_00__("0861")]
		public TopicLink Insert(string Name, string Text, int Index)
		{
			return this.Insert(Name, Text, "", Index);
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x001AC098 File Offset: 0x001AA298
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

		// Token: 0x06003D47 RID: 15687 RVA: 0x001AC0D4 File Offset: 0x001AA2D4
		[o_00__("0868")]
		public void RemoveAt(int Index)
		{
			this.o._0Oo00OOO..RemoveAt(Index);
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x001AC0E2 File Offset: 0x001AA2E2
		[o_00__("0866")]
		public void Remove(TopicLink Link)
		{
			this.o._0Oo00OOO..Remove(Link.BaseLink);
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x001AC0F5 File Offset: 0x001AA2F5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<TopicLink> GetEnumerator()
		{
			return new o0O0___oO_0O_(this.o._0Oo00OOO.);
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x001AC102 File Offset: 0x001AA302
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o0O0___oO_0O_(this.o._0Oo00OOO.);
		}

		// Token: 0x0400191B RID: 6427
		private C1TopicLinkCollection <<EMPTY_NAME>>;
	}
}
