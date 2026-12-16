using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003C1 RID: 961
	[ComVisible(true)]
	public class TopicPage
	{
		// Token: 0x06003D6F RID: 15727 RVA: 0x001AC577 File Offset: 0x001AA777
		public TopicPage(C1TopicPage A_0)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06003D70 RID: 15728 RVA: 0x001AC586 File Offset: 0x001AA786
		internal C1TopicPage BasePage
		{
			get
			{
				return this.Oo0.o000O_o.;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06003D71 RID: 15729 RVA: 0x001AC58E File Offset: 0x001AA78E
		// (set) Token: 0x06003D72 RID: 15730 RVA: 0x001AC5A0 File Offset: 0x001AA7A0
		public string Name
		{
			get
			{
				return this.Oo0.o000O_o..Tag.ToString();
			}
			set
			{
				this.Oo0.o000O_o..Tag = value;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06003D73 RID: 15731 RVA: 0x001AC5AE File Offset: 0x001AA7AE
		// (set) Token: 0x06003D74 RID: 15732 RVA: 0x001AC5BB File Offset: 0x001AA7BB
		public string Text
		{
			get
			{
				return this.Oo0.o000O_o..Text;
			}
			set
			{
				this.Oo0.o000O_o..Text = value;
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x001AC5C9 File Offset: 0x001AA7C9
		// (set) Token: 0x06003D76 RID: 15734 RVA: 0x001AC5D6 File Offset: 0x001AA7D6
		public string ToolTip
		{
			get
			{
				return this.Oo0.o000O_o..ToolTipText;
			}
			set
			{
				this.Oo0.o000O_o..ToolTipText = value;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003D77 RID: 15735 RVA: 0x001AC5E4 File Offset: 0x001AA7E4
		// (set) Token: 0x06003D78 RID: 15736 RVA: 0x001AC5F1 File Offset: 0x001AA7F1
		public bool Collapsed
		{
			get
			{
				return this.Oo0.o000O_o..Collapsed;
			}
			set
			{
				this.Oo0.o000O_o..Collapsed = value;
			}
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003D79 RID: 15737 RVA: 0x001AC5FF File Offset: 0x001AA7FF
		// (set) Token: 0x06003D7A RID: 15738 RVA: 0x001AC60C File Offset: 0x001AA80C
		public bool Visible
		{
			get
			{
				return this.Oo0.o000O_o..PageVisible;
			}
			set
			{
				this.Oo0.o000O_o..PageVisible = value;
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003D7B RID: 15739 RVA: 0x001AC61A File Offset: 0x001AA81A
		// (set) Token: 0x06003D7C RID: 15740 RVA: 0x001AC622 File Offset: 0x001AA822
		public string ImageFile
		{
			get
			{
				return this.Image;
			}
			set
			{
				this.Image = value;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003D7D RID: 15741 RVA: 0x001AC62C File Offset: 0x001AA82C
		// (set) Token: 0x06003D7E RID: 15742 RVA: 0x001AC674 File Offset: 0x001AA874
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Image
		{
			get
			{
				string result;
				if (this.Oo0.o000O_o..ImageIndex >= 0)
				{
					result = this.Oo0.o000O_o..ImageList.Images.Keys[this.Oo0.o000O_o..ImageIndex];
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.Oo0.o000O_o..ImageIndex = -1;
					return;
				}
				if (this.Oo0.o000O_o..TopicBar.ImageList == null)
				{
					this.Oo0.o000O_o..TopicBar.ImageList = new ImageList();
				}
				if (this.Oo0.o000O_o..TopicBar.ImageList.Images.ContainsKey(value))
				{
					this.Oo0.o000O_o..ImageIndex = this.Oo0.o000O_o..TopicBar.ImageList.Images.IndexOfKey(value);
					return;
				}
				Image image = OO_00oOO.GetImage(value);
				if (image != null)
				{
					this.Oo0.o000O_o..TopicBar.ImageList.Images.Add(value, image);
				}
				this.Oo0.o000O_o..ImageIndex = this.Oo0.o000O_o..TopicBar.ImageList.Images.IndexOfKey(value);
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003D7F RID: 15743 RVA: 0x001AC753 File Offset: 0x001AA953
		[o_00__("0853")]
		public TopicLinkCollection Links
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TopicLinkCollection(this.Oo0.o000O_o..Links);
				}
				return this.a;
			}
		}

		// Token: 0x04001922 RID: 6434
		private C1TopicPage <<EMPTY_NAME>>;

		// Token: 0x04001923 RID: 6435
		private TopicLinkCollection a;
	}
}
