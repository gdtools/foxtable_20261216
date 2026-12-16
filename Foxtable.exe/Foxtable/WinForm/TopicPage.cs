using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 任务栏页面
	/// </summary>
	// Token: 0x020003D1 RID: 977
	[ComVisible(true)]
	public class TopicPage
	{
		// Token: 0x06003FDC RID: 16348 RVA: 0x001D1F1B File Offset: 0x001D011B
		public TopicPage(C1TopicPage A_0)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003FDD RID: 16349 RVA: 0x001D1F2A File Offset: 0x001D012A
		internal C1TopicPage BasePage
		{
			get
			{
				return this.Oo0.o000O_o.;
			}
		}

		/// <summary>
		/// 页面名称
		/// </summary>
		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003FDE RID: 16350 RVA: 0x001D1F32 File Offset: 0x001D0132
		// (set) Token: 0x06003FDF RID: 16351 RVA: 0x001D1F44 File Offset: 0x001D0144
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

		/// <summary>
		/// 页面标题
		/// </summary>
		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003FE0 RID: 16352 RVA: 0x001D1F52 File Offset: 0x001D0152
		// (set) Token: 0x06003FE1 RID: 16353 RVA: 0x001D1F5F File Offset: 0x001D015F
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

		/// <summary>
		/// 页面提示
		/// </summary>
		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003FE2 RID: 16354 RVA: 0x001D1F6D File Offset: 0x001D016D
		// (set) Token: 0x06003FE3 RID: 16355 RVA: 0x001D1F7A File Offset: 0x001D017A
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

		/// <summary>
		/// 逻辑型，设为True，折叠页面，设为False，展开页面
		/// </summary>
		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x001D1F88 File Offset: 0x001D0188
		// (set) Token: 0x06003FE5 RID: 16357 RVA: 0x001D1F95 File Offset: 0x001D0195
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

		/// <summary>
		/// 逻辑型，默认设为True，设为False，将隐藏页面
		/// </summary>
		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003FE6 RID: 16358 RVA: 0x001D1FA3 File Offset: 0x001D01A3
		// (set) Token: 0x06003FE7 RID: 16359 RVA: 0x001D1FB0 File Offset: 0x001D01B0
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

		/// <summary>
		/// 返回或设置页面显示的图标文件，如果实现复制到项目文件的Images子目录下，则无需路径，否则必须包括路径
		/// </summary>
		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003FE8 RID: 16360 RVA: 0x001D1FBE File Offset: 0x001D01BE
		// (set) Token: 0x06003FE9 RID: 16361 RVA: 0x001D1FC6 File Offset: 0x001D01C6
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

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003FEA RID: 16362 RVA: 0x001D1FD0 File Offset: 0x001D01D0
		// (set) Token: 0x06003FEB RID: 16363 RVA: 0x001D2018 File Offset: 0x001D0218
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

		/// <summary>
		/// 此页面包含的命令集合
		/// </summary>
		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003FEC RID: 16364 RVA: 0x001D20F7 File Offset: 0x001D02F7
		[o_00__("0853")]
		public TopicLinkCollection Links
		{
			get
			{
				if (this.Oo0.o000O_o. == null)
				{
					this.Oo0.o000O_o. = new TopicLinkCollection(this.Oo0.o000O_o..Links);
				}
				return this.Oo0.o000O_o.;
			}
		}

		// Token: 0x040019F2 RID: 6642
		private C1TopicPage <<EMPTY_NAME>>;

		// Token: 0x040019F3 RID: 6643
		private TopicLinkCollection <<EMPTY_NAME>>;
	}
}
