using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200002E RID: 46
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("3085")]
	[ComVisible(true)]
	public class GalleryItemCollection : IEnumerable
	{
		// Token: 0x06000164 RID: 356 RVA: 0x00003FE6 File Offset: 0x000021E6
		public GalleryItemCollection(RibbonGalleryItemCollection A_0, bool A_1)
		{
			this.O0OOOOOO.o_. = A_0;
			this.O0OOOOOO.o_. = A_1;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00003FFC File Offset: 0x000021FC
		public void Add(GalleryItem Item)
		{
			Item.O0OOOOOO.o_..VerticalLayout = this.O0OOOOOO.o_.;
			this.O0OOOOOO.o_..Add(Item.O0OOOOOO.o_.);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00004021 File Offset: 0x00002221
		public void Insert(int Index, GalleryItem Item)
		{
			this.O0OOOOOO.o_..Insert(Index, Item.O0OOOOOO.o_.);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004035 File Offset: 0x00002235
		public void Remove(string Name)
		{
			this.O0OOOOOO.o_..Remove(Name);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00004043 File Offset: 0x00002243
		public void Remove(GalleryItem Item)
		{
			this.O0OOOOOO.o_..Remove(Item.O0OOOOOO.o_.);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004056 File Offset: 0x00002256
		public void RemoveAt(int Index)
		{
			this.O0OOOOOO.o_..RemoveAt(Index);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00004064 File Offset: 0x00002264
		public bool Contains(string Name)
		{
			return this.O0OOOOOO.o_..Contains(Name);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00004072 File Offset: 0x00002272
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Contains(RibbonItem Item)
		{
			return this.O0OOOOOO.o_..Contains(Item.o_0O.O_ooo_O0.);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00004085 File Offset: 0x00002285
		public void Clear()
		{
			this.O0OOOOOO.o_..Clear();
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00004092 File Offset: 0x00002292
		public int Count
		{
			get
			{
				return this.O0OOOOOO.o_..Count;
			}
		}

		// Token: 0x170000A6 RID: 166
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GalleryItem this[object A_0]
		{
			get
			{
				GalleryItem result;
				if (A_0 is string)
				{
					result = this[Conversions.ToString(A_0)];
				}
				else
				{
					result = this[Conversions.ToInteger(A_0)];
				}
				return result;
			}
		}

		// Token: 0x170000A7 RID: 167
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GalleryItem this[string A_0]
		{
			get
			{
				GalleryItem result;
				if (this.O0OOOOOO.o_..Contains(A_0))
				{
					result = new GalleryItem(this.O0OOOOOO.o_.[A_0]);
				}
				else
				{
					MessageBox.Show("Gallery中不存在名为\"" + A_0 + "\"的项目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		// Token: 0x170000A8 RID: 168
		[EditorBrowsable(EditorBrowsableState.Never)]
		public GalleryItem this[int A_0]
		{
			get
			{
				GalleryItem result;
				if (A_0 < 0 | A_0 > this.O0OOOOOO.o_..Count - 1)
				{
					result = null;
				}
				else
				{
					result = new GalleryItem((RibbonGalleryItem)this.O0OOOOOO.o_.[A_0]);
				}
				return result;
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00004164 File Offset: 0x00002364
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator()
		{
			return new GalleryItemEnumerator(this);
		}

		// Token: 0x0400004C RID: 76
		private RibbonGalleryItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400004D RID: 77
		private bool <<EMPTY_NAME>>;
	}
}
