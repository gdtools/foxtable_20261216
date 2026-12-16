using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003BE RID: 958
	[ComVisible(true)]
	public class TopicLink
	{
		// Token: 0x06003D4B RID: 15691 RVA: 0x001AC10F File Offset: 0x001AA30F
		public TopicLink(C1TopicLink A_0)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06003D4C RID: 15692 RVA: 0x001AC11E File Offset: 0x001AA31E
		internal C1TopicLink BaseLink
		{
			get
			{
				return this.Oo0.o000O_o.;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06003D4D RID: 15693 RVA: 0x001AC126 File Offset: 0x001AA326
		// (set) Token: 0x06003D4E RID: 15694 RVA: 0x001AC138 File Offset: 0x001AA338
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

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06003D4F RID: 15695 RVA: 0x001AC146 File Offset: 0x001AA346
		// (set) Token: 0x06003D50 RID: 15696 RVA: 0x001AC153 File Offset: 0x001AA353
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

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x06003D51 RID: 15697 RVA: 0x001AC161 File Offset: 0x001AA361
		// (set) Token: 0x06003D52 RID: 15698 RVA: 0x001AC16E File Offset: 0x001AA36E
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

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06003D53 RID: 15699 RVA: 0x001AC17C File Offset: 0x001AA37C
		// (set) Token: 0x06003D54 RID: 15700 RVA: 0x001AC189 File Offset: 0x001AA389
		public bool Visible
		{
			get
			{
				return this.Oo0.o000O_o..Visible;
			}
			set
			{
				this.Oo0.o000O_o..Visible = value;
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06003D55 RID: 15701 RVA: 0x001AC197 File Offset: 0x001AA397
		// (set) Token: 0x06003D56 RID: 15702 RVA: 0x001AC1A4 File Offset: 0x001AA3A4
		public bool Enabled
		{
			get
			{
				return this.Oo0.o000O_o..Enabled;
			}
			set
			{
				this.Oo0.o000O_o..Enabled = value;
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06003D57 RID: 15703 RVA: 0x001AC1B2 File Offset: 0x001AA3B2
		// (set) Token: 0x06003D58 RID: 15704 RVA: 0x001AC1BA File Offset: 0x001AA3BA
		[o_00__("0859")]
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

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003D59 RID: 15705 RVA: 0x001AC1C4 File Offset: 0x001AA3C4
		// (set) Token: 0x06003D5A RID: 15706 RVA: 0x001AC210 File Offset: 0x001AA410
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Image
		{
			get
			{
				string result;
				if (this.Oo0.o000O_o..ImageIndex >= 0)
				{
					result = this.Oo0.o000O_o..TopicPage.ImageList.Images.Keys[this.Oo0.o000O_o..ImageIndex];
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
				if (this.Oo0.o000O_o..TopicPage.ImageList == null)
				{
					if (this.Oo0.o000O_o..TopicPage.TopicBar.ImageList == null)
					{
						this.Oo0.o000O_o..TopicPage.TopicBar.ImageList = new ImageList();
					}
					this.Oo0.o000O_o..TopicPage.ImageList = this.Oo0.o000O_o..TopicPage.TopicBar.ImageList;
				}
				if (this.Oo0.o000O_o..TopicPage.ImageList.Images.ContainsKey(value))
				{
					this.Oo0.o000O_o..ImageIndex = this.Oo0.o000O_o..TopicPage.ImageList.Images.IndexOfKey(value);
					return;
				}
				Image image = OO_00oOO.GetImage(value);
				if (image != null)
				{
					this.Oo0.o000O_o..TopicPage.ImageList.Images.Add(value, image);
				}
				this.Oo0.o000O_o..ImageIndex = this.Oo0.o000O_o..TopicPage.ImageList.Images.IndexOfKey(value);
			}
		}

		// Token: 0x0400191C RID: 6428
		private C1TopicLink <<EMPTY_NAME>>;
	}
}
