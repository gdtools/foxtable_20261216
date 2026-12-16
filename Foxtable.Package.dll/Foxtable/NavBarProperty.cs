using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200040A RID: 1034
	internal class NavBarProperty : ControlPropertyBase
	{
		// Token: 0x060043D4 RID: 17364 RVA: 0x001C326C File Offset: 0x001C146C
		public NavBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_0_O0._o. = (oo_0oo00_)A_0.ChildControl;
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x060043D5 RID: 17365 RVA: 0x001C3288 File Offset: 0x001C1488
		// (set) Token: 0x060043D6 RID: 17366 RVA: 0x001C3296 File Offset: 0x001C1496
		[Browsable(false)]
		[ooOO_0o__oO(false)]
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

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x060043D7 RID: 17367 RVA: 0x001C3298 File Offset: 0x001C1498
		// (set) Token: 0x060043D8 RID: 17368 RVA: 0x001C32AA File Offset: 0x001C14AA
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O_0_O0._o.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O_0_O0._o.
				});
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x060043D9 RID: 17369 RVA: 0x001C32C6 File Offset: 0x001C14C6
		// (set) Token: 0x060043DA RID: 17370 RVA: 0x001C32D3 File Offset: 0x001C14D3
		[o_oo_oOo__(4.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue("宋体,9")]
		[DisplayName("按钮字体")]
		public Font ButtonFont
		{
			get
			{
				return this.O_0_O0._o..ButtonFont;
			}
			set
			{
				this.O_0_O0._o..ButtonFont = value;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x060043DB RID: 17371 RVA: 0x001C32E1 File Offset: 0x001C14E1
		// (set) Token: 0x060043DC RID: 17372 RVA: 0x001C32EE File Offset: 0x001C14EE
		[DisplayName("按钮高度")]
		[o_oo_oOo__(5.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(32)]
		public int ButtonHeight
		{
			get
			{
				return this.O_0_O0._o..ButtonHeight;
			}
			set
			{
				this.O_0_O0._o..ButtonHeight = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x060043DD RID: 17373 RVA: 0x001C32FC File Offset: 0x001C14FC
		// (set) Token: 0x060043DE RID: 17374 RVA: 0x001C3309 File Offset: 0x001C1509
		[MergableProperty(true)]
		[o_oo_oOo__(6.0)]
		[Category("外观")]
		[DisplayName("图标大小")]
		public Size ButtonImageSize
		{
			get
			{
				return this.O_0_O0._o..ImageScalingSize;
			}
			set
			{
				this.O_0_O0._o..ImageScalingSize = value;
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x060043DF RID: 17375 RVA: 0x001C3317 File Offset: 0x001C1517
		// (set) Token: 0x060043E0 RID: 17376 RVA: 0x001C3324 File Offset: 0x001C1524
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue("宋体,9")]
		[DisplayName("标题字体")]
		[o_oo_oOo__(7.0)]
		public Font HeaderFont
		{
			get
			{
				return this.O_0_O0._o..PanelHeaderFont;
			}
			set
			{
				this.O_0_O0._o..PanelHeaderFont = value;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x060043E1 RID: 17377 RVA: 0x001C3332 File Offset: 0x001C1532
		// (set) Token: 0x060043E2 RID: 17378 RVA: 0x001C333F File Offset: 0x001C153F
		[DisplayName("标题高度")]
		[o_oo_oOo__(8.0)]
		[DefaultValue(24)]
		[MergableProperty(true)]
		[Category("外观")]
		public int HeaderHeight
		{
			get
			{
				return this.O_0_O0._o..PanelHeaderHeight;
			}
			set
			{
				this.O_0_O0._o..PanelHeaderHeight = value;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x060043E3 RID: 17379 RVA: 0x001C334D File Offset: 0x001C154D
		// (set) Token: 0x060043E4 RID: 17380 RVA: 0x001C335A File Offset: 0x001C155A
		[Description("多余的按钮显示在水平栏，设为-1会显示所有按钮。")]
		[MergableProperty(true)]
		[DefaultValue(5)]
		[DisplayName("显示按钮数")]
		[o_oo_oOo__(9.0)]
		[Category("外观")]
		public int StackButtonCount
		{
			get
			{
				return this.O_0_O0._o..StackButtonCount;
			}
			set
			{
				this.O_0_O0._o..StackButtonCount = value;
			}
		}

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x060043E5 RID: 17381 RVA: 0x001C3368 File Offset: 0x001C1568
		// (set) Token: 0x060043E6 RID: 17382 RVA: 0x001C3375 File Offset: 0x001C1575
		[DisplayName("水平栏高度")]
		[MergableProperty(true)]
		[Category("外观")]
		[DefaultValue(30)]
		[o_oo_oOo__(10.0)]
		[Description("如果不需要在水平栏显示内容，可设为0")]
		public int StripHeight
		{
			get
			{
				return this.O_0_O0._o..StripHeight;
			}
			set
			{
				this.O_0_O0._o..StripHeight = value;
			}
		}

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x060043E7 RID: 17383 RVA: 0x001C3383 File Offset: 0x001C1583
		// (set) Token: 0x060043E8 RID: 17384 RVA: 0x001C3395 File Offset: 0x001C1595
		[ooOO_0o__oO(true)]
		[Category("选定页面")]
		[MergableProperty(true)]
		[DisplayName("页面名称")]
		[o_oo_oOo__(0.0)]
		public string SelectedPageNamet
		{
			get
			{
				return this.O_0_O0._o..SelectedPanel.Name;
			}
			set
			{
				this.O_0_O0._o..SelectedPanel.Name = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x060043E9 RID: 17385 RVA: 0x001C33A8 File Offset: 0x001C15A8
		// (set) Token: 0x060043EA RID: 17386 RVA: 0x001C33BA File Offset: 0x001C15BA
		[DisplayName("页面标题")]
		[MergableProperty(true)]
		[Category("选定页面")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(1.0)]
		public string SelectedHeaderText
		{
			get
			{
				return this.O_0_O0._o..SelectedButton.PanelHeader;
			}
			set
			{
				this.O_0_O0._o..SelectedButton.PanelHeader = value;
			}
		}

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x060043EB RID: 17387 RVA: 0x001C33CD File Offset: 0x001C15CD
		// (set) Token: 0x060043EC RID: 17388 RVA: 0x001C33DF File Offset: 0x001C15DF
		[ooOO_0o__oO(true)]
		[DisplayName("按钮标题")]
		[Category("选定页面")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		public string SelectedButtonText
		{
			get
			{
				return this.O_0_O0._o..SelectedButton.Text;
			}
			set
			{
				this.O_0_O0._o..SelectedButton.Text = value;
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x060043ED RID: 17389 RVA: 0x001C33F2 File Offset: 0x001C15F2
		// (set) Token: 0x060043EE RID: 17390 RVA: 0x001C3409 File Offset: 0x001C1609
		[ooOO_0o__oO(true)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("按钮图标")]
		[Category("选定页面")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		public string SelectedButtonImage
		{
			get
			{
				return ((oo_0oooo0o)this.O_0_O0._o..SelectedPanel).ImageFile;
			}
			set
			{
				((oo_0oooo0o)this.O_0_O0._o..SelectedPanel).ImageFile = value;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x060043EF RID: 17391 RVA: 0x001C3421 File Offset: 0x001C1621
		// (set) Token: 0x060043F0 RID: 17392 RVA: 0x001C3438 File Offset: 0x001C1638
		[MergableProperty(true)]
		[ooOO_0o__oO(true)]
		[Category("选定页面")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("按钮小图标")]
		[o_oo_oOo__(4.0)]
		public string SelectedButtonSmallImage
		{
			get
			{
				return ((oo_0oooo0o)this.O_0_O0._o..SelectedPanel).O.__O.();
			}
			set
			{
				((oo_0oooo0o)this.O_0_O0._o..SelectedPanel).o.00__.(value);
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x060043F1 RID: 17393 RVA: 0x001C3450 File Offset: 0x001C1650
		// (set) Token: 0x060043F2 RID: 17394 RVA: 0x001C3458 File Offset: 0x001C1658
		[o_00__("0876")]
		[Description("选定不同页面后执行。")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.O_0_O0._o.;
			}
			set
			{
				this.O_0_O0._o. = value;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x060043F3 RID: 17395 RVA: 0x001C3464 File Offset: 0x001C1664
		// (set) Token: 0x060043F4 RID: 17396 RVA: 0x001C34E0 File Offset: 0x001C16E0
		[Browsable(false)]
		public string Panels
		{
			get
			{
				string text = null;
				int num = this.O_0_O0._o..Panels.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					CustomNavBarPanelProperty a_ = new CustomNavBarPanelProperty((oo_0oooo0o)this.O_0_O0._o..Panels[i]);
					if (i > 0)
					{
						text += "\f";
					}
					text += O__OO0__O.O.__.(a_, false, '\t', false).Replace("\f", "");
				}
				return text;
			}
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.O_0_O0._o..Panels.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					oo_0oooo0o oo_0oooo0o = base.Holder.o_O.0.();
					object a_ = new CustomNavBarPanelProperty(oo_0oooo0o);
					this.O_0_O0._o..Panels.Add(oo_0oooo0o);
					O__OO0__O.oO_OO0.OOoOO.(a_, array[i], '\t');
				}
			}
		}

		// Token: 0x04001BB9 RID: 7097
		private oo_0oo00_ <<EMPTY_NAME>>;

		// Token: 0x04001BBA RID: 7098
		private EventString <<EMPTY_NAME>>;
	}
}
