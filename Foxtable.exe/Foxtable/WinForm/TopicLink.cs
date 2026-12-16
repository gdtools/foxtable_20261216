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
	/// 任务栏命令
	/// </summary>
	// Token: 0x020003CE RID: 974
	[ComVisible(true)]
	public class TopicLink
	{
		// Token: 0x06003FB8 RID: 16312 RVA: 0x001D1AB3 File Offset: 0x001CFCB3
		public TopicLink(C1TopicLink A_0)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x001D1AC2 File Offset: 0x001CFCC2
		internal C1TopicLink BaseLink
		{
			get
			{
				return this.Oo0.o000O_o.;
			}
		}

		/// <summary>
		/// 任务名称
		/// </summary>
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x001D1ACA File Offset: 0x001CFCCA
		// (set) Token: 0x06003FBB RID: 16315 RVA: 0x001D1ADC File Offset: 0x001CFCDC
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
		/// 任务标题
		/// </summary>
		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003FBC RID: 16316 RVA: 0x001D1AEA File Offset: 0x001CFCEA
		// (set) Token: 0x06003FBD RID: 16317 RVA: 0x001D1AF7 File Offset: 0x001CFCF7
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
		/// 任务提示
		/// </summary>
		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06003FBE RID: 16318 RVA: 0x001D1B05 File Offset: 0x001CFD05
		// (set) Token: 0x06003FBF RID: 16319 RVA: 0x001D1B12 File Offset: 0x001CFD12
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
		/// 逻辑型，默认设为True，设为False，将隐藏任务
		/// </summary>
		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x001D1B20 File Offset: 0x001CFD20
		// (set) Token: 0x06003FC1 RID: 16321 RVA: 0x001D1B2D File Offset: 0x001CFD2D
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

		/// <summary>
		/// 逻辑型，设置为False,将禁用任务
		/// </summary>
		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x001D1B3B File Offset: 0x001CFD3B
		// (set) Token: 0x06003FC3 RID: 16323 RVA: 0x001D1B48 File Offset: 0x001CFD48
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

		/// <summary>
		/// 返回或设置任务显示的图标文件，如果事先复制到项目文件的Images子目录下，则无需路径，否则必须包括路径
		/// </summary>
		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x001D1B56 File Offset: 0x001CFD56
		// (set) Token: 0x06003FC5 RID: 16325 RVA: 0x001D1B5E File Offset: 0x001CFD5E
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

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x001D1B68 File Offset: 0x001CFD68
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x001D1BB4 File Offset: 0x001CFDB4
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

		// Token: 0x040019EC RID: 6636
		private C1TopicLink <<EMPTY_NAME>>;
	}
}
