using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 导航栏
	/// </summary>
	// Token: 0x0200052E RID: 1326
	[ComVisible(true)]
	[o_00__("0872")]
	public class NavBar : Control
	{
		// Token: 0x06005868 RID: 22632 RVA: 0x0025EEC9 File Offset: 0x0025D0C9
		internal NavBar(oo_0oo00_ A_0) : base(A_0, ControlTypeEnum.NavBar)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		/// <summary>
		/// 按钮字体
		/// </summary>
		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06005869 RID: 22633 RVA: 0x0025EEDB File Offset: 0x0025D0DB
		// (set) Token: 0x0600586A RID: 22634 RVA: 0x0025EEE8 File Offset: 0x0025D0E8
		public Font ButtonFont
		{
			get
			{
				return this.O0__o00_0_.0_..ButtonFont;
			}
			set
			{
				this.O0__o00_0_.0_..ButtonFont = value;
			}
		}

		/// <summary>
		/// 按钮高度
		/// </summary>
		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x0600586B RID: 22635 RVA: 0x0025EEF6 File Offset: 0x0025D0F6
		// (set) Token: 0x0600586C RID: 22636 RVA: 0x0025EF03 File Offset: 0x0025D103
		public int ButtonHeight
		{
			get
			{
				return this.O0__o00_0_.0_..ButtonHeight;
			}
			set
			{
				this.O0__o00_0_.0_..ButtonHeight = value;
			}
		}

		/// <summary>
		/// 按钮图标大小
		/// </summary>
		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x0600586D RID: 22637 RVA: 0x0025EF11 File Offset: 0x0025D111
		// (set) Token: 0x0600586E RID: 22638 RVA: 0x0025EF1E File Offset: 0x0025D11E
		public Size ButtonImageSize
		{
			get
			{
				return this.O0__o00_0_.0_..ImageScalingSize;
			}
			set
			{
				this.O0__o00_0_.0_..ImageScalingSize = value;
			}
		}

		/// <summary>
		/// 标题字体
		/// </summary>
		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600586F RID: 22639 RVA: 0x0025EF2C File Offset: 0x0025D12C
		// (set) Token: 0x06005870 RID: 22640 RVA: 0x0025EF39 File Offset: 0x0025D139
		public Font HeaderFont
		{
			get
			{
				return this.O0__o00_0_.0_..PanelHeaderFont;
			}
			set
			{
				this.O0__o00_0_.0_..PanelHeaderFont = value;
			}
		}

		/// <summary>
		/// 标题高度
		/// </summary>
		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06005871 RID: 22641 RVA: 0x0025EF47 File Offset: 0x0025D147
		// (set) Token: 0x06005872 RID: 22642 RVA: 0x0025EF54 File Offset: 0x0025D154
		public int HeaderHeight
		{
			get
			{
				return this.O0__o00_0_.0_..PanelHeaderHeight;
			}
			set
			{
				this.O0__o00_0_.0_..PanelHeaderHeight = value;
			}
		}

		/// <summary>
		/// 显示按钮数
		/// </summary>
		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06005873 RID: 22643 RVA: 0x0025EF62 File Offset: 0x0025D162
		// (set) Token: 0x06005874 RID: 22644 RVA: 0x0025EF6F File Offset: 0x0025D16F
		public int StackButtonCount
		{
			get
			{
				return this.O0__o00_0_.0_..StackButtonCount;
			}
			set
			{
				this.O0__o00_0_.0_..StackButtonCount = value;
			}
		}

		/// <summary>
		/// 水平栏高度
		/// </summary>
		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06005875 RID: 22645 RVA: 0x0025EF7D File Offset: 0x0025D17D
		// (set) Token: 0x06005876 RID: 22646 RVA: 0x0025EF8A File Offset: 0x0025D18A
		public int StripHeight
		{
			get
			{
				return this.O0__o00_0_.0_..StripHeight;
			}
			set
			{
				this.O0__o00_0_.0_..StripHeight = value;
			}
		}

		// Token: 0x17001484 RID: 5252
		// (set) Token: 0x06005877 RID: 22647 RVA: 0x0025EF98 File Offset: 0x0025D198
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public string Panels
		{
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.O0__o00_0_.0_..Panels.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					NavPage navPage = new NavPage();
					this.O0__o00_0_.0_..Panels.Add(navPage);
					O__OO0__O.oO_OO0.OOoOO.(navPage, array[i], '\t');
				}
			}
		}

		/// <summary>
		/// 返回或者设置导航栏选定页面的位置
		/// </summary>
		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06005878 RID: 22648 RVA: 0x0025EFFC File Offset: 0x0025D1FC
		// (set) Token: 0x06005879 RID: 22649 RVA: 0x0025F009 File Offset: 0x0025D209
		[o_00__("0874")]
		public int SelectedIndex
		{
			get
			{
				return this.O0__o00_0_.0_..SelectedButtonIndex;
			}
			set
			{
				this.O0__o00_0_.0_..SelectedButtonIndex = value;
			}
		}

		/// <summary>
		/// 返回或者设置导航栏选定的页面
		/// </summary>
		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x0600587A RID: 22650 RVA: 0x0025F017 File Offset: 0x0025D217
		// (set) Token: 0x0600587B RID: 22651 RVA: 0x0025F029 File Offset: 0x0025D229
		[o_00__("0875")]
		public NavPage SelectedPage
		{
			get
			{
				return (NavPage)this.O0__o00_0_.0_..SelectedPanel;
			}
			set
			{
				this.O0__o00_0_.0_..SelectedButton = value.Button;
			}
		}

		/// <summary>
		/// 页面集合
		/// </summary>
		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600587C RID: 22652 RVA: 0x0025F03C File Offset: 0x0025D23C
		[o_00__("0873")]
		public NavPageCollection NavPages
		{
			get
			{
				return new NavPageCollection(this.O0__o00_0_.0_..Panels);
			}
		}

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x0600587D RID: 22653 RVA: 0x0025F050 File Offset: 0x0025D250
		// (set) Token: 0x0600587E RID: 22654 RVA: 0x0025F05E File Offset: 0x0025D25E
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x0400230D RID: 8973
		private oo_0oo00_ <<EMPTY_NAME>>;
	}
}
