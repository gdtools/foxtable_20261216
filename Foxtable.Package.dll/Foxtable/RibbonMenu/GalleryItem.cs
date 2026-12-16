using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200001C RID: 28
	[ComVisible(true)]
	public class GalleryItem
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x000033A2 File Offset: 0x000015A2
		public GalleryItem(RibbonGalleryItem A_0)
		{
			this.O0OOOOOO.o_. = A_0;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000033B1 File Offset: 0x000015B1
		public GalleryItem(string A_0)
		{
			this.O0OOOOOO.o_. = new RibbonGalleryItem();
			this.O0OOOOOO.o_..ID = A_0;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000033D0 File Offset: 0x000015D0
		public string Name
		{
			get
			{
				return this.O0OOOOOO.o_..ID;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000DA RID: 218 RVA: 0x000033DD File Offset: 0x000015DD
		// (set) Token: 0x060000DB RID: 219 RVA: 0x000033EA File Offset: 0x000015EA
		public string Text
		{
			get
			{
				return this.O0OOOOOO.o_..Text;
			}
			set
			{
				this.O0OOOOOO.o_..Text = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000033F8 File Offset: 0x000015F8
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00003405 File Offset: 0x00001605
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Color ForeColor
		{
			get
			{
				return this.O0OOOOOO.o_..ForeColorInner;
			}
			set
			{
				this.O0OOOOOO.o_..ForeColorInner = value;
				this.O0OOOOOO.o_..ForeColorOuter = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000DE RID: 222 RVA: 0x0000341F File Offset: 0x0000161F
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000342C File Offset: 0x0000162C
		public string UserData
		{
			get
			{
				return this.O0OOOOOO.o_..Description;
			}
			set
			{
				this.O0OOOOOO.o_..Description = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x0000343A File Offset: 0x0000163A
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00003447 File Offset: 0x00001647
		public virtual bool Enabled
		{
			get
			{
				return this.O0OOOOOO.o_..Enabled;
			}
			set
			{
				this.O0OOOOOO.o_..Enabled = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00003455 File Offset: 0x00001655
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00003462 File Offset: 0x00001662
		public string ToolTip
		{
			get
			{
				return this.O0OOOOOO.o_..ToolTip;
			}
			set
			{
				this.O0OOOOOO.o_..ToolTip = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00003470 File Offset: 0x00001670
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x0000347D File Offset: 0x0000167D
		public Image Image
		{
			get
			{
				return this.O0OOOOOO.o_..LargeImage;
			}
			set
			{
				this.O0OOOOOO.o_..LargeImage = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000348B File Offset: 0x0000168B
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00003498 File Offset: 0x00001698
		public virtual bool Visible
		{
			get
			{
				return this.O0OOOOOO.o_..Visible;
			}
			set
			{
				this.O0OOOOOO.o_..Visible = value;
			}
		}

		// Token: 0x04000029 RID: 41
		internal RibbonGalleryItem <<EMPTY_NAME>>;
	}
}
