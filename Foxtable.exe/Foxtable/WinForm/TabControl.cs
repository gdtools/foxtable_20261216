using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	// Token: 0x02000538 RID: 1336
	[ComVisible(true)]
	public class TabControl : Control
	{
		// Token: 0x06005969 RID: 22889 RVA: 0x002606B1 File Offset: 0x0025E8B1
		public TabControl(C1DockingTab A_0) : base(A_0, ControlTypeEnum.TabControl)
		{
			this.ooO_O0oo.oO. = A_0;
			A_0.TabsCanFocus = false;
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x0600596A RID: 22890 RVA: 0x002606CC File Offset: 0x0025E8CC
		// (set) Token: 0x0600596B RID: 22891 RVA: 0x002606DA File Offset: 0x0025E8DA
		public override Color BackColor
		{
			get
			{
				Color result;
				return result;
			}
			set
			{
			}
		}

		/// <summary>
		/// 页签位置
		/// </summary>
		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x0600596C RID: 22892 RVA: 0x002606DC File Offset: 0x0025E8DC
		// (set) Token: 0x0600596D RID: 22893 RVA: 0x002606E9 File Offset: 0x0025E8E9
		public TabAlignment TabPosition
		{
			get
			{
				return this.ooO_O0oo.oO..Alignment;
			}
			set
			{
				this.ooO_O0oo.oO..Alignment = value;
			}
		}

		/// <summary>
		/// 是否显示页签
		/// </summary>
		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x0600596E RID: 22894 RVA: 0x002606F7 File Offset: 0x0025E8F7
		// (set) Token: 0x0600596F RID: 22895 RVA: 0x00260704 File Offset: 0x0025E904
		public bool ShowTabs
		{
			get
			{
				return this.ooO_O0oo.oO..ShowTabs;
			}
			set
			{
				this.ooO_O0oo.oO..ShowTabs = value;
			}
		}

		/// <summary>
		/// 页签对齐方式
		/// </summary>
		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06005970 RID: 22896 RVA: 0x00260712 File Offset: 0x0025E912
		// (set) Token: 0x06005971 RID: 22897 RVA: 0x0026071F File Offset: 0x0025E91F
		public StringAlignment TabAlign
		{
			get
			{
				return this.ooO_O0oo.oO..AlignTabs;
			}
			set
			{
				this.ooO_O0oo.oO..AlignTabs = value;
			}
		}

		/// <summary>
		/// 是否显示多行页签
		/// </summary>
		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06005972 RID: 22898 RVA: 0x0026072D File Offset: 0x0025E92D
		// (set) Token: 0x06005973 RID: 22899 RVA: 0x0026073A File Offset: 0x0025E93A
		public bool MultiLine
		{
			get
			{
				return this.ooO_O0oo.oO..MultiLine;
			}
			set
			{
				this.ooO_O0oo.oO..MultiLine = value;
			}
		}

		/// <summary>
		/// 页签文本方向
		/// </summary>
		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06005974 RID: 22900 RVA: 0x00260748 File Offset: 0x0025E948
		// (set) Token: 0x06005975 RID: 22901 RVA: 0x00260755 File Offset: 0x0025E955
		public TabTextDirectionEnum TextDirection
		{
			get
			{
				return this.ooO_O0oo.oO..TextDirection;
			}
			set
			{
				this.ooO_O0oo.oO..TextDirection = value;
			}
		}

		/// <summary>
		/// 页签文本位置
		/// </summary>
		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06005976 RID: 22902 RVA: 0x00260763 File Offset: 0x0025E963
		// (set) Token: 0x06005977 RID: 22903 RVA: 0x00260770 File Offset: 0x0025E970
		public ButtonLayoutEnum TabLayout
		{
			get
			{
				return this.ooO_O0oo.oO..TabLayout;
			}
			set
			{
				this.ooO_O0oo.oO..TabLayout = value;
			}
		}

		/// <summary>
		/// 活动页签的字体是否加粗
		/// </summary>
		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06005978 RID: 22904 RVA: 0x0026077E File Offset: 0x0025E97E
		// (set) Token: 0x06005979 RID: 22905 RVA: 0x0026078B File Offset: 0x0025E98B
		public bool SelectedTabBold
		{
			get
			{
				return this.ooO_O0oo.oO..SelectedTabBold;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedTabBold = value;
			}
		}

		/// <summary>
		/// 页签间距
		/// </summary>
		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x0600597A RID: 22906 RVA: 0x00260799 File Offset: 0x0025E999
		// (set) Token: 0x0600597B RID: 22907 RVA: 0x002607A6 File Offset: 0x0025E9A6
		public int TabsSpacing
		{
			get
			{
				return this.ooO_O0oo.oO..TabsSpacing;
			}
			set
			{
				this.ooO_O0oo.oO..TabsSpacing = value;
			}
		}

		/// <summary>
		/// 第一个页签的缩进距离
		/// </summary>
		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x0600597C RID: 22908 RVA: 0x002607B4 File Offset: 0x0025E9B4
		// (set) Token: 0x0600597D RID: 22909 RVA: 0x002607C1 File Offset: 0x0025E9C1
		public int Indent
		{
			get
			{
				return this.ooO_O0oo.oO..Indent;
			}
			set
			{
				this.ooO_O0oo.oO..Indent = value;
			}
		}

		// Token: 0x17001503 RID: 5379
		// (set) Token: 0x0600597E RID: 22910 RVA: 0x002607D0 File Offset: 0x0025E9D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Pages
		{
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.ooO_O0oo.oO..TabPages.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					TabPage tabPage = new TabPage();
					this.ooO_O0oo.oO..TabPages.Add(tabPage);
					O__OO0__O.oO_OO0.OOoOO.(tabPage, array[i], '\t');
				}
			}
		}

		/// <summary>
		/// 返回或设置选定页面编号
		/// </summary>
		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x0600597F RID: 22911 RVA: 0x00260834 File Offset: 0x0025EA34
		// (set) Token: 0x06005980 RID: 22912 RVA: 0x00260841 File Offset: 0x0025EA41
		[o_00__("0831")]
		public int SelectedIndex
		{
			get
			{
				return this.ooO_O0oo.oO..SelectedIndex;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedIndex = value;
			}
		}

		/// <summary>
		/// 返回或设置选定的页面
		/// </summary>
		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06005981 RID: 22913 RVA: 0x0026084F File Offset: 0x0025EA4F
		// (set) Token: 0x06005982 RID: 22914 RVA: 0x00260861 File Offset: 0x0025EA61
		public TabPage SelectedPage
		{
			get
			{
				return (TabPage)this.ooO_O0oo.oO..SelectedTab;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedTab = value;
			}
		}

		/// <summary>
		/// 页面集合
		/// </summary>
		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06005983 RID: 22915 RVA: 0x0026086F File Offset: 0x0025EA6F
		[o_00__("0830")]
		public TabPageCollection TabPages
		{
			get
			{
				return new TabPageCollection(this.ooO_O0oo.oO..TabPages);
			}
		}

		// Token: 0x06005984 RID: 22916 RVA: 0x00260884 File Offset: 0x0025EA84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage AddPage()
		{
			TabPage tabPage = new TabPage();
			this.ooO_O0oo.oO..TabPages.Add(tabPage);
			return tabPage;
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06005985 RID: 22917 RVA: 0x002608AC File Offset: 0x0025EAAC
		// (set) Token: 0x06005986 RID: 22918 RVA: 0x002608BA File Offset: 0x0025EABA
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x0400232F RID: 9007
		private C1DockingTab <<EMPTY_NAME>>;
	}
}
