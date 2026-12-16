using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200041A RID: 1050
	internal class NavBarProperty : ControlPropertyBase
	{
		// Token: 0x06004683 RID: 18051 RVA: 0x001F2F58 File Offset: 0x001F1158
		public NavBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_0_O0._o. = (oo_0oo00_)A_0.ChildControl;
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06004684 RID: 18052 RVA: 0x001F2F74 File Offset: 0x001F1174
		// (set) Token: 0x06004685 RID: 18053 RVA: 0x001F2F82 File Offset: 0x001F1182
		[ooOO_0o__oO(false)]
		[Browsable(false)]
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

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06004686 RID: 18054 RVA: 0x001F2F84 File Offset: 0x001F1184
		// (set) Token: 0x06004687 RID: 18055 RVA: 0x001F2F96 File Offset: 0x001F1196
		[DisplayName("样式")]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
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

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06004688 RID: 18056 RVA: 0x001F2FB2 File Offset: 0x001F11B2
		// (set) Token: 0x06004689 RID: 18057 RVA: 0x001F2FBF File Offset: 0x001F11BF
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[DefaultValue("宋体,9")]
		[DisplayName("按钮字体")]
		[Category("外观")]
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

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x0600468A RID: 18058 RVA: 0x001F2FCD File Offset: 0x001F11CD
		// (set) Token: 0x0600468B RID: 18059 RVA: 0x001F2FDA File Offset: 0x001F11DA
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(32)]
		[DisplayName("按钮高度")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x0600468C RID: 18060 RVA: 0x001F2FE8 File Offset: 0x001F11E8
		// (set) Token: 0x0600468D RID: 18061 RVA: 0x001F2FF5 File Offset: 0x001F11F5
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x0600468E RID: 18062 RVA: 0x001F3003 File Offset: 0x001F1203
		// (set) Token: 0x0600468F RID: 18063 RVA: 0x001F3010 File Offset: 0x001F1210
		[MergableProperty(true)]
		[o_oo_oOo__(7.0)]
		[DisplayName("标题字体")]
		[Category("外观")]
		[DefaultValue("宋体,9")]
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

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06004690 RID: 18064 RVA: 0x001F301E File Offset: 0x001F121E
		// (set) Token: 0x06004691 RID: 18065 RVA: 0x001F302B File Offset: 0x001F122B
		[o_oo_oOo__(8.0)]
		[DefaultValue(24)]
		[DisplayName("标题高度")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06004692 RID: 18066 RVA: 0x001F3039 File Offset: 0x001F1239
		// (set) Token: 0x06004693 RID: 18067 RVA: 0x001F3046 File Offset: 0x001F1246
		[o_oo_oOo__(9.0)]
		[DefaultValue(5)]
		[Description("多余的按钮显示在水平栏，设为-1会显示所有按钮。")]
		[Category("外观")]
		[DisplayName("显示按钮数")]
		[MergableProperty(true)]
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

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06004694 RID: 18068 RVA: 0x001F3054 File Offset: 0x001F1254
		// (set) Token: 0x06004695 RID: 18069 RVA: 0x001F3061 File Offset: 0x001F1261
		[DisplayName("水平栏高度")]
		[DefaultValue(30)]
		[o_oo_oOo__(10.0)]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06004696 RID: 18070 RVA: 0x001F306F File Offset: 0x001F126F
		// (set) Token: 0x06004697 RID: 18071 RVA: 0x001F3081 File Offset: 0x001F1281
		[DisplayName("页面名称")]
		[ooOO_0o__oO(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(0.0)]
		[Category("选定页面")]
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

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06004698 RID: 18072 RVA: 0x001F3094 File Offset: 0x001F1294
		// (set) Token: 0x06004699 RID: 18073 RVA: 0x001F30A6 File Offset: 0x001F12A6
		[Category("选定页面")]
		[ooOO_0o__oO(true)]
		[DisplayName("页面标题")]
		[MergableProperty(true)]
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

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600469A RID: 18074 RVA: 0x001F30B9 File Offset: 0x001F12B9
		// (set) Token: 0x0600469B RID: 18075 RVA: 0x001F30CB File Offset: 0x001F12CB
		[ooOO_0o__oO(true)]
		[Category("选定页面")]
		[DisplayName("按钮标题")]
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

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x0600469C RID: 18076 RVA: 0x001F30DE File Offset: 0x001F12DE
		// (set) Token: 0x0600469D RID: 18077 RVA: 0x001F30F5 File Offset: 0x001F12F5
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("按钮图标")]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600469E RID: 18078 RVA: 0x001F310D File Offset: 0x001F130D
		// (set) Token: 0x0600469F RID: 18079 RVA: 0x001F3124 File Offset: 0x001F1324
		[Category("选定页面")]
		[ooOO_0o__oO(true)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("按钮小图标")]
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x060046A0 RID: 18080 RVA: 0x001F313C File Offset: 0x001F133C
		// (set) Token: 0x060046A1 RID: 18081 RVA: 0x001F3144 File Offset: 0x001F1344
		[o_00__("0876")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("选定不同页面后执行。")]
		[O0_O0O(true)]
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

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x060046A2 RID: 18082 RVA: 0x001F3150 File Offset: 0x001F1350
		// (set) Token: 0x060046A3 RID: 18083 RVA: 0x001F31CC File Offset: 0x001F13CC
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

		// Token: 0x04001C8E RID: 7310
		private oo_0oo00_ <<EMPTY_NAME>>;

		// Token: 0x04001C8F RID: 7311
		private EventString <<EMPTY_NAME>>;
	}
}
