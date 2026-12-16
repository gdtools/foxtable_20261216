using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000415 RID: 1045
	[O000o00("Form")]
	internal class FormProperty
	{
		// Token: 0x060045B4 RID: 17844 RVA: 0x001F22F0 File Offset: 0x001F04F0
		public FormProperty(o\u3002\u3002\u3002\u3002\u3000\u3002 A_0)
		{
			this.ooO_0OO.o0_. = ToolTipIcon.Info;
			this.O0Oo_.o_o_O. = "提示";
			this.Oo__00._O0__. = false;
			this.OOO0._o__O_0. = true;
			this.o_O.0Oo0OoOoo_. = true;
			this.OoO_._oo0OOo. = true;
			this.O0O0_.o. = 1000;
			this.ooO_0OO.o0_. = new PrintPageProperty();
			this.ooO_0OO.o0_. = TabAlignment.Bottom;
			this.oOOOo_00oo0.o. = "(default)";
			this.O_o.o_o_o. = true;
			this.oOo.o__o0oO0_. = A_0;
			this.FormStyle = FormStyleEnum.停靠;
			this.DockArea = DockAreaEnum.右;
			this.StartPosition = FormStartPosition.CenterScreen;
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x060045B5 RID: 17845 RVA: 0x001F237C File Offset: 0x001F057C
		[Browsable(false)]
		public o\u3002\u3002\u3002\u3002\u3000\u3002 Form
		{
			get
			{
				return this.oOo.o__o0oO0_.;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x060045B6 RID: 17846 RVA: 0x001F2384 File Offset: 0x001F0584
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public PrintPageProperty Page
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x060045B7 RID: 17847 RVA: 0x001F238C File Offset: 0x001F058C
		// (set) Token: 0x060045B8 RID: 17848 RVA: 0x001F239D File Offset: 0x001F059D
		[DefaultValue("")]
		[Browsable(false)]
		public string PageSetting
		{
			get
			{
				return O__OO0__O.O.__.(this.Page, false, '\t', false);
			}
			set
			{
				O__OO0__O.oO_OO0.OOoOO.(this.Page, value, '\t');
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x060045B9 RID: 17849 RVA: 0x001F23AD File Offset: 0x001F05AD
		// (set) Token: 0x060045BA RID: 17850 RVA: 0x001F23B5 File Offset: 0x001F05B5
		[DisplayName("所有者表")]
		[ooOO_0o__oO(true)]
		[Category("基本")]
		[TypeConverter(typeof(o0_oO__O0__))]
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		public string TablName
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
			set
			{
				this.ooO_0OO.o0_. = value;
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x060045BB RID: 17851 RVA: 0x001F23BE File Offset: 0x001F05BE
		// (set) Token: 0x060045BC RID: 17852 RVA: 0x001F23CB File Offset: 0x001F05CB
		[o_oo_oOo__(2.0)]
		[DefaultValue("＊\u3000\u3000\u3000＊")]
		[DisplayName("窗口标题")]
		[Category("基本")]
		[MergableProperty(false)]
		public string Text
		{
			get
			{
				return this.oOo.o__o0oO0_..Text;
			}
			set
			{
				this.oOo.o__o0oO0_..Text = value;
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x060045BD RID: 17853 RVA: 0x001F23D9 File Offset: 0x001F05D9
		// (set) Token: 0x060045BE RID: 17854 RVA: 0x001F23E1 File Offset: 0x001F05E1
		[Category("基本")]
		[Description("打开并列窗口后窗口标签显示的位置")]
		[o_oo_oOo__(3.1)]
		[DisplayName("标题位置")]
		public TabAlignment TabAlignment
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
			set
			{
				this.ooO_0OO.o0_. = value;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x060045BF RID: 17855 RVA: 0x001F23EA File Offset: 0x001F05EA
		// (set) Token: 0x060045C0 RID: 17856 RVA: 0x001F23F4 File Offset: 0x001F05F4
		[o_oo_oOo__(3.0)]
		[DisplayName("窗口类型")]
		[Category("基本")]
		[MergableProperty(false)]
		public FormStyleEnum FormStyle
		{
			get
			{
				return this.oOo.o__o0oO0_.;
			}
			set
			{
				this.oOo.o__o0oO0_. = value;
				if (value == FormStyleEnum.模式)
				{
					this.AutoOpen = false;
				}
				if (this.Form.O._0oO_O0__o. != null)
				{
					if (value == FormStyleEnum.DropDownForm)
					{
						if (Conversions.ToInteger(this.Form.O._0oO_O0__o.["Type"]) != 233)
						{
							this.Form.O._0oO_O0__o.["Type"] = ControlTypeEnum.DropDownForm;
							return;
						}
					}
					else if (Conversions.ToInteger(this.Form.O._0oO_O0__o.["Type"]) != 229)
					{
						this.Form.O._0oO_O0__o.["Type"] = ControlTypeEnum.Form;
					}
				}
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x060045C1 RID: 17857 RVA: 0x001F24A8 File Offset: 0x001F06A8
		// (set) Token: 0x060045C2 RID: 17858 RVA: 0x001F24B0 File Offset: 0x001F06B0
		[DisplayName("自动打开")]
		[ooOO_0o__oO(true)]
		[Category("基本")]
		[DefaultValue(false)]
		[MergableProperty(false)]
		[Description("是否在启动的时候，自动打开此窗口。")]
		[o_oo_oOo__(4.0)]
		public bool AutoOpen
		{
			get
			{
				return this.o0Oo0Oo.O.;
			}
			set
			{
				this.o0Oo0Oo.O. = value;
				if (this.FormStyle == FormStyleEnum.模式)
				{
					this.o0Oo0Oo.O. = false;
				}
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x060045C3 RID: 17859 RVA: 0x001F24C9 File Offset: 0x001F06C9
		// (set) Token: 0x060045C4 RID: 17860 RVA: 0x001F24D6 File Offset: 0x001F06D6
		[MergableProperty(true)]
		[Category("基本")]
		[DefaultValue(false)]
		[o_oo_oOo__(5.2)]
		[DisplayName("自动滚动")]
		public bool AutoScroll
		{
			get
			{
				return this.Form.AutoScroll;
			}
			set
			{
				this.Form.AutoScroll = value;
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x060045C5 RID: 17861 RVA: 0x001F24E4 File Offset: 0x001F06E4
		// (set) Token: 0x060045C6 RID: 17862 RVA: 0x001F24F1 File Offset: 0x001F06F1
		[DisplayName("扩展尺寸")]
		[Category("基本")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.3)]
		public Size ExtendSize
		{
			get
			{
				return this.Form.AutoScrollMinSize;
			}
			set
			{
				this.Form.AutoScrollMinSize = value;
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x060045C7 RID: 17863 RVA: 0x001F24FF File Offset: 0x001F06FF
		// (set) Token: 0x060045C8 RID: 17864 RVA: 0x001F2507 File Offset: 0x001F0707
		[TypeConverter(typeof(Oo0O0O0O))]
		[Description("指定负责此窗口设计的用户")]
		[o_oo_oOo__(6.0)]
		[Category("基本")]
		[DisplayName("责任设计者")]
		public string Developer
		{
			get
			{
				return this.O00_o_0O.0_0_.;
			}
			set
			{
				this.O00_o_0O.0_0_. = value;
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x060045C9 RID: 17865 RVA: 0x001F2510 File Offset: 0x001F0710
		// (set) Token: 0x060045CA RID: 17866 RVA: 0x001F2518 File Offset: 0x001F0718
		[DisplayName("窗口图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[MergableProperty(false)]
		public string ImageFile
		{
			get
			{
				return this.O_.____.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && !value.EndsWith(".ico", StringComparison.CurrentCultureIgnoreCase))
				{
					MessageBox.Show("只有Icon文件才能作为窗口图标！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				this.O_.____. = value;
				try
				{
					if (Operators.CompareString(value, "", true) > 0)
					{
						this.oOo.o__o0oO0_..Icon = new Icon(value);
					}
				}
				catch (Exception ex)
				{
					this.oOo.o__o0oO0_..Icon = null;
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.oOo.o__o0oO0_..ShowIcon = true;
					return;
				}
				this.oOo.o__o0oO0_..ShowIcon = false;
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x060045CB RID: 17867 RVA: 0x001F25D4 File Offset: 0x001F07D4
		// (set) Token: 0x060045CC RID: 17868 RVA: 0x001F25DC File Offset: 0x001F07DC
		[Category("外观")]
		[DisplayName("菜单样式")]
		[TypeConverter(typeof(OOO0))]
		[DefaultValue("(default)")]
		[o_oo_oOo__(1.0)]
		public string MenuTheme
		{
			get
			{
				return this.oOOOo_00oo0.o.;
			}
			set
			{
				this.oOOOo_00oo0.o. = value;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x060045CD RID: 17869 RVA: 0x001F25E5 File Offset: 0x001F07E5
		// (set) Token: 0x060045CE RID: 17870 RVA: 0x001F25F2 File Offset: 0x001F07F2
		[MergableProperty(false)]
		[DisplayName("背景颜色")]
		[o_oo_oOo__(2.0)]
		[Category("外观")]
		public Color BackColor
		{
			get
			{
				return this.oOo.o__o0oO0_..BackColor;
			}
			set
			{
				this.oOo.o__o0oO0_..BackColor = value;
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x060045CF RID: 17871 RVA: 0x001F2600 File Offset: 0x001F0800
		// (set) Token: 0x060045D0 RID: 17872 RVA: 0x001F2608 File Offset: 0x001F0808
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("背景图片")]
		[MergableProperty(false)]
		public string BackGroundImageFile
		{
			get
			{
				return this.OOO0._o__O_0.;
			}
			set
			{
				this.OOO0._o__O_0. = value;
				this.oOo.o__o0oO0_..BackgroundImage = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x060045D1 RID: 17873 RVA: 0x001F2622 File Offset: 0x001F0822
		// (set) Token: 0x060045D2 RID: 17874 RVA: 0x001F262F File Offset: 0x001F082F
		[DefaultValue(1)]
		[Category("外观")]
		[MergableProperty(false)]
		[DisplayName("背景布局")]
		[o_oo_oOo__(4.0)]
		public ImageLayout BackgroundImageLayout
		{
			get
			{
				return this.oOo.o__o0oO0_..BackgroundImageLayout;
			}
			set
			{
				this.oOo.o__o0oO0_..BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x060045D3 RID: 17875 RVA: 0x001F263D File Offset: 0x001F083D
		// (set) Token: 0x060045D4 RID: 17876 RVA: 0x001F2645 File Offset: 0x001F0845
		[o_oo_oOo__(1.0)]
		[DefaultValue(1)]
		[DisplayName("初始位置")]
		[Category("位置")]
		[MergableProperty(false)]
		public FormStartPosition StartPosition
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
			set
			{
				this.ooO_0OO.o0_. = value;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x001F264E File Offset: 0x001F084E
		// (set) Token: 0x060045D6 RID: 17878 RVA: 0x001F2656 File Offset: 0x001F0856
		[Category("位置")]
		[DefaultValue(false)]
		[o_oo_oOo__(1.1)]
		[DisplayName("最顶层")]
		[MergableProperty(false)]
		public bool TopMost
		{
			get
			{
				return this.oO.__0_o_0.;
			}
			set
			{
				this.oO.__0_o_0. = value;
			}
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x060045D7 RID: 17879 RVA: 0x001F265F File Offset: 0x001F085F
		// (set) Token: 0x060045D8 RID: 17880 RVA: 0x001F2667 File Offset: 0x001F0867
		[o_oo_oOo__(2.0)]
		[Category("位置")]
		[MergableProperty(false)]
		[DisplayName("左")]
		public int Left
		{
			get
			{
				return this.ooOO00_.0OOOoo.;
			}
			set
			{
				this.ooOO00_.0OOOoo. = value;
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x060045D9 RID: 17881 RVA: 0x001F2670 File Offset: 0x001F0870
		// (set) Token: 0x060045DA RID: 17882 RVA: 0x001F2678 File Offset: 0x001F0878
		[Category("位置")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("上")]
		public int Top
		{
			get
			{
				return this.O0Oo_.o_o_O.;
			}
			set
			{
				this.O0Oo_.o_o_O. = value;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x060045DB RID: 17883 RVA: 0x001F2684 File Offset: 0x001F0884
		// (set) Token: 0x060045DC RID: 17884 RVA: 0x001F26A4 File Offset: 0x001F08A4
		[DisplayName("宽")]
		[Category("位置")]
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		public int Width
		{
			get
			{
				return this.oOo.o__o0oO0_..ClientSize.Width;
			}
			set
			{
				this.oOo.o__o0oO0_..ClientSize = new Size(value, this.oOo.o__o0oO0_..ClientSize.Height);
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x060045DD RID: 17885 RVA: 0x001F26D8 File Offset: 0x001F08D8
		// (set) Token: 0x060045DE RID: 17886 RVA: 0x001F26F8 File Offset: 0x001F08F8
		[DisplayName("高")]
		[o_oo_oOo__(5.0)]
		[Category("位置")]
		[MergableProperty(false)]
		public int Height
		{
			get
			{
				return this.oOo.o__o0oO0_..ClientSize.Height;
			}
			set
			{
				this.oOo.o__o0oO0_..ClientSize = new Size(this.oOo.o__o0oO0_..ClientSize.Width, value);
			}
		}

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x060045DF RID: 17887 RVA: 0x001F2729 File Offset: 0x001F0929
		// (set) Token: 0x060045E0 RID: 17888 RVA: 0x001F2731 File Offset: 0x001F0931
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[Category("停靠")]
		[DisplayName("停靠区域")]
		[DefaultValue(0)]
		public DockAreaEnum DockArea
		{
			get
			{
				return this.oo._O__oooo.;
			}
			set
			{
				this.oo._O__oooo. = value;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x060045E1 RID: 17889 RVA: 0x001F273A File Offset: 0x001F093A
		// (set) Token: 0x060045E2 RID: 17890 RVA: 0x001F2742 File Offset: 0x001F0942
		[MergableProperty(false)]
		[Category("停靠")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(false)]
		[DisplayName("独立停靠")]
		public bool DockTitle
		{
			get
			{
				return this.o.oO__0oO_O.;
			}
			set
			{
				this.o.oO__0oO_O. = value;
			}
		}

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x060045E3 RID: 17891 RVA: 0x001F274B File Offset: 0x001F094B
		// (set) Token: 0x060045E4 RID: 17892 RVA: 0x001F2753 File Offset: 0x001F0953
		[o_oo_oOo__(5.0)]
		[Category("停靠")]
		[DisplayName("显示标题")]
		public bool ShowDockCaption
		{
			get
			{
				return this.o_O.0Oo0OoOoo_.;
			}
			set
			{
				this.o_O.0Oo0OoOoo_. = value;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x060045E5 RID: 17893 RVA: 0x001F275C File Offset: 0x001F095C
		// (set) Token: 0x060045E6 RID: 17894 RVA: 0x001F2764 File Offset: 0x001F0964
		[Category("停靠")]
		[o_oo_oOo__(6.0)]
		[DisplayName("允许关闭")]
		public bool ShowCloseButton
		{
			get
			{
				return this.OoO_._oo0OOo.;
			}
			set
			{
				this.OoO_._oo0OOo. = value;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x060045E7 RID: 17895 RVA: 0x001F276D File Offset: 0x001F096D
		// (set) Token: 0x060045E8 RID: 17896 RVA: 0x001F2775 File Offset: 0x001F0975
		[o_oo_oOo__(6.0)]
		[Category("停靠")]
		[DisplayName("自动隐藏")]
		public bool AutoHide
		{
			get
			{
				return this.oOo.ooo.;
			}
			set
			{
				this.oOo.ooo. = value;
			}
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x001F277E File Offset: 0x001F097E
		// (set) Token: 0x060045EA RID: 17898 RVA: 0x001F2786 File Offset: 0x001F0986
		[Description("窗口大小发生变化后，是否自动调整控件大小和布局")]
		[o_oo_oOo__(1.9)]
		[DefaultValue(false)]
		[DisplayName("自动调整布局")]
		[Category("杂项")]
		public bool AutoLayout
		{
			get
			{
				return this.o00O_.Ooo_o.;
			}
			set
			{
				this.o00O_.Ooo_o. = value;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x060045EB RID: 17899 RVA: 0x001F278F File Offset: 0x001F098F
		// (set) Token: 0x060045EC RID: 17900 RVA: 0x001F2797 File Offset: 0x001F0997
		[DefaultValue(true)]
		[Description("窗口大小发生变化后，在调整控件大小的时候，是否同步调整字体大小")]
		[o_oo_oOo__(1.91)]
		[Category("杂项")]
		[DisplayName("自动调整字体")]
		public bool AutoResizeFonts
		{
			get
			{
				return this.O_o.o_o_o.;
			}
			set
			{
				this.O_o.o_o_o. = value;
			}
		}

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x060045ED RID: 17901 RVA: 0x001F27A0 File Offset: 0x001F09A0
		// (set) Token: 0x060045EE RID: 17902 RVA: 0x001F27A8 File Offset: 0x001F09A8
		[Description("作为独立窗口时，其大小是否可调。")]
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[DisplayName("大小可调")]
		[Category("杂项")]
		public bool AllowResize
		{
			get
			{
				return this.OOO0._o__O_0.;
			}
			set
			{
				this.OOO0._o__O_0. = value;
			}
		}

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x060045EF RID: 17903 RVA: 0x001F27B1 File Offset: 0x001F09B1
		// (set) Token: 0x060045F0 RID: 17904 RVA: 0x001F27BE File Offset: 0x001F09BE
		[o_oo_oOo__(5.0)]
		[DisplayName("显示图标")]
		[Category("杂项")]
		[MergableProperty(false)]
		[DefaultValue(false)]
		public bool ShowIcon
		{
			get
			{
				return this.oOo.o__o0oO0_..ShowIcon;
			}
			set
			{
				this.oOo.o__o0oO0_..ShowIcon = value;
			}
		}

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x060045F1 RID: 17905 RVA: 0x001F27CC File Offset: 0x001F09CC
		// (set) Token: 0x060045F2 RID: 17906 RVA: 0x001F27D9 File Offset: 0x001F09D9
		[o_oo_oOo__(6.0)]
		[Category("杂项")]
		[MergableProperty(false)]
		[DefaultValue(false)]
		[DisplayName("最大化按钮")]
		public bool MaximizeBox
		{
			get
			{
				return this.oOo.o__o0oO0_..MaximizeBox;
			}
			set
			{
				this.oOo.o__o0oO0_..MaximizeBox = value;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x060045F3 RID: 17907 RVA: 0x001F27E7 File Offset: 0x001F09E7
		// (set) Token: 0x060045F4 RID: 17908 RVA: 0x001F27F4 File Offset: 0x001F09F4
		[DisplayName("最小化按钮")]
		[DefaultValue(false)]
		[o_oo_oOo__(7.0)]
		[Category("杂项")]
		[MergableProperty(false)]
		public bool MinimizeBox
		{
			get
			{
				return this.oOo.o__o0oO0_..MinimizeBox;
			}
			set
			{
				this.oOo.o__o0oO0_..MinimizeBox = value;
			}
		}

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x060045F5 RID: 17909 RVA: 0x001F2802 File Offset: 0x001F0A02
		// (set) Token: 0x060045F6 RID: 17910 RVA: 0x001F280F File Offset: 0x001F0A0F
		[MergableProperty(false)]
		[o_oo_oOo__(8.0)]
		[DisplayName("显示控制框")]
		[Category("杂项")]
		[DefaultValue(true)]
		public bool ControlBox
		{
			get
			{
				return this.oOo.o__o0oO0_..ControlBox;
			}
			set
			{
				this.oOo.o__o0oO0_..ControlBox = value;
			}
		}

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x060045F7 RID: 17911 RVA: 0x001F281D File Offset: 0x001F0A1D
		// (set) Token: 0x060045F8 RID: 17912 RVA: 0x001F2825 File Offset: 0x001F0A25
		[o_oo_oOo__(1.0)]
		[Category("计时器")]
		[MergableProperty(false)]
		[Description("是否启用计时器。")]
		[DefaultValue(false)]
		[DisplayName("启用")]
		public bool TimerEnabled
		{
			get
			{
				return this.o_.O_.;
			}
			set
			{
				this.o_.O_. = value;
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x060045F9 RID: 17913 RVA: 0x001F282E File Offset: 0x001F0A2E
		// (set) Token: 0x060045FA RID: 17914 RVA: 0x001F2836 File Offset: 0x001F0A36
		[DefaultValue(1000)]
		[o_oo_oOo__(1.0)]
		[Description("计时器代码执行间隔，单位为毫秒")]
		[MergableProperty(false)]
		[DisplayName("间隔")]
		[Category("计时器")]
		public int TimerInterval
		{
			get
			{
				return this.O0O0_.o.;
			}
			set
			{
				this.O0O0_.o. = value;
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060045FB RID: 17915 RVA: 0x001F283F File Offset: 0x001F0A3F
		// (set) Token: 0x060045FC RID: 17916 RVA: 0x001F2847 File Offset: 0x001F0A47
		[o_oo_oOo__(1.0)]
		[DisplayName("显示图标")]
		[Category("信息提示")]
		[MergableProperty(false)]
		[Description("提示信息的图标")]
		public ToolTipIcon ShowToolTipIcon
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
			set
			{
				this.ooO_0OO.o0_. = value;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060045FD RID: 17917 RVA: 0x001F2850 File Offset: 0x001F0A50
		// (set) Token: 0x060045FE RID: 17918 RVA: 0x001F2858 File Offset: 0x001F0A58
		[DisplayName("提示标题")]
		[DefaultValue("提示")]
		[o_oo_oOo__(2.0)]
		[Category("信息提示")]
		[MergableProperty(false)]
		[Description("提示信息的标题")]
		public string TootlTipTitle
		{
			get
			{
				return this.O0Oo_.o_o_O.;
			}
			set
			{
				this.O0Oo_.o_o_O. = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060045FF RID: 17919 RVA: 0x001F2861 File Offset: 0x001F0A61
		// (set) Token: 0x06004600 RID: 17920 RVA: 0x001F2869 File Offset: 0x001F0A69
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("气球样式")]
		[Category("信息提示")]
		[Description("是否以气球样式显示提示信息")]
		[DefaultValue(false)]
		public bool ToolTipBalloon
		{
			get
			{
				return this.Oo__00._O0__.;
			}
			set
			{
				this.Oo__00._O0__. = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06004601 RID: 17921 RVA: 0x001F2872 File Offset: 0x001F0A72
		// (set) Token: 0x06004602 RID: 17922 RVA: 0x001F287A File Offset: 0x001F0A7A
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0711")]
		[Description("加载窗口后执行。")]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString AfterLoad
		{
			get
			{
				return this.ooO__.__.;
			}
			set
			{
				this.ooO__.__. = value;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06004603 RID: 17923 RVA: 0x001F2883 File Offset: 0x001F0A83
		// (set) Token: 0x06004604 RID: 17924 RVA: 0x001F288B File Offset: 0x001F0A8B
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("窗口显示后执行。")]
		[Category("窗口事件")]
		[o_00__("3314")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.01)]
		public EventString AfterShow
		{
			get
			{
				return this.o0Oo0Oo.O.;
			}
			set
			{
				this.o0Oo0Oo.O. = value;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06004605 RID: 17925 RVA: 0x001F2894 File Offset: 0x001F0A94
		// (set) Token: 0x06004606 RID: 17926 RVA: 0x001F289C File Offset: 0x001F0A9C
		[Category("窗口事件")]
		[o_00__("2114")]
		[Description("作为下拉窗口显示前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(1.05)]
		public EventString DropDownOpening
		{
			get
			{
				return this.oOO00__0o.oo.;
			}
			set
			{
				this.oOO00__0o.oo. = value;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06004607 RID: 17927 RVA: 0x001F28A5 File Offset: 0x001F0AA5
		// (set) Token: 0x06004608 RID: 17928 RVA: 0x001F28AD File Offset: 0x001F0AAD
		[Category("窗口事件")]
		[o_00__("2113")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("作为下拉窗口显示后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.1)]
		public EventString DropDownOpened
		{
			get
			{
				return this.oOO0OOo0_00.O0.;
			}
			set
			{
				this.oOO0OOo0_00.O0. = value;
			}
		}

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06004609 RID: 17929 RVA: 0x001F28B6 File Offset: 0x001F0AB6
		// (set) Token: 0x0600460A RID: 17930 RVA: 0x001F28BE File Offset: 0x001F0ABE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2461")]
		[o_oo_oOo__(1.11)]
		[Description("作为下拉窗口关闭后执行。")]
		[Category("窗口事件")]
		[O0_O0O(true)]
		public EventString DropDownClosed
		{
			get
			{
				return this.oo_o.o.;
			}
			set
			{
				this.oo_o.o. = value;
			}
		}

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x0600460B RID: 17931 RVA: 0x001F28C7 File Offset: 0x001F0AC7
		// (set) Token: 0x0600460C RID: 17932 RVA: 0x001F28CF File Offset: 0x001F0ACF
		[o_00__("1546")]
		[Description("关闭窗口后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString AfterClose
		{
			get
			{
				return this.OOO0._o__O_0.;
			}
			set
			{
				this.OOO0._o__O_0. = value;
			}
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600460D RID: 17933 RVA: 0x001F28D8 File Offset: 0x001F0AD8
		// (set) Token: 0x0600460E RID: 17934 RVA: 0x001F28E0 File Offset: 0x001F0AE0
		[Category("窗口事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0712")]
		[Description("关闭窗口前执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString BeforeClose
		{
			get
			{
				return this.o0oO.0.;
			}
			set
			{
				this.o0oO.0. = value;
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x0600460F RID: 17935 RVA: 0x001F28E9 File Offset: 0x001F0AE9
		// (set) Token: 0x06004610 RID: 17936 RVA: 0x001F28F1 File Offset: 0x001F0AF1
		[o_00__("2740")]
		[Category("窗口事件")]
		[Description("窗口大小发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString SizeChanged
		{
			get
			{
				return this.OoO_._oo0OOo.;
			}
			set
			{
				this.OoO_._oo0OOo. = value;
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06004611 RID: 17937 RVA: 0x001F28FA File Offset: 0x001F0AFA
		// (set) Token: 0x06004612 RID: 17938 RVA: 0x001F2902 File Offset: 0x001F0B02
		[Description("计时器代码")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("1322")]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString TimerTick
		{
			get
			{
				return this.o_.O0o00o_0O.;
			}
			set
			{
				this.o_.O0o00o_0O. = value;
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06004613 RID: 17939 RVA: 0x001F290B File Offset: 0x001F0B0B
		// (set) Token: 0x06004614 RID: 17940 RVA: 0x001F2913 File Offset: 0x001F0B13
		[o_00__("6020")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("自动调整控件大小事执行")]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString ResizingControl
		{
			get
			{
				return this.oOo0Oo0_.OO.;
			}
			set
			{
				this.oOo0Oo0_.OO. = value;
			}
		}

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06004615 RID: 17941 RVA: 0x001F291C File Offset: 0x001F0B1C
		// (set) Token: 0x06004616 RID: 17942 RVA: 0x001F2924 File Offset: 0x001F0B24
		[Description("自动调整控件字体时执行")]
		[o_00__("6020")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString ResizingFont
		{
			get
			{
				return this.OOO_oOO.0o0.;
			}
			set
			{
				this.OOO_oOO.0o0. = value;
			}
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06004617 RID: 17943 RVA: 0x001F292D File Offset: 0x001F0B2D
		// (set) Token: 0x06004618 RID: 17944 RVA: 0x001F2935 File Offset: 0x001F0B35
		[Description("单击控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0732")]
		[Category("全局事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString Click
		{
			get
			{
				return this.o000Oo0.O.;
			}
			set
			{
				this.o000Oo0.O. = value;
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x001F293E File Offset: 0x001F0B3E
		// (set) Token: 0x0600461A RID: 17946 RVA: 0x001F2946 File Offset: 0x001F0B46
		[Description("用鼠标单击控件后执行")]
		[o_00__("0732")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString MouseClick
		{
			get
			{
				return this.ooO_0.00oOO_o.;
			}
			set
			{
				this.ooO_0.00oOO_o. = value;
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x001F294F File Offset: 0x001F0B4F
		// (set) Token: 0x0600461C RID: 17948 RVA: 0x001F2957 File Offset: 0x001F0B57
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0733")]
		[Category("全局事件")]
		[Description("双击控件后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.1)]
		public EventString DoubleClick
		{
			get
			{
				return this.O_0__oo.O.;
			}
			set
			{
				this.O_0__oo.O. = value;
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x0600461D RID: 17949 RVA: 0x001F2960 File Offset: 0x001F0B60
		// (set) Token: 0x0600461E RID: 17950 RVA: 0x001F2968 File Offset: 0x001F0B68
		[o_00__("0734")]
		[Category("全局事件")]
		[Description("选择控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString Enter
		{
			get
			{
				return this.oo___o0_._00OO.;
			}
			set
			{
				this.oo___o0_._00OO. = value;
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x0600461F RID: 17951 RVA: 0x001F2971 File Offset: 0x001F0B71
		// (set) Token: 0x06004620 RID: 17952 RVA: 0x001F2979 File Offset: 0x001F0B79
		[o_00__("0735")]
		[Category("全局事件")]
		[Description("离开控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
		public EventString Leave
		{
			get
			{
				return this.Oooo.0.;
			}
			set
			{
				this.Oooo.0. = value;
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06004621 RID: 17953 RVA: 0x001F2982 File Offset: 0x001F0B82
		// (set) Token: 0x06004622 RID: 17954 RVA: 0x001F298A File Offset: 0x001F0B8A
		[o_00__("0736")]
		[Category("全局事件")]
		[Description("离开控件前执行，通常用来对输入内容进行校对。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString Validating
		{
			get
			{
				return this.OO.O000__.;
			}
			set
			{
				this.OO.O000__. = value;
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06004623 RID: 17955 RVA: 0x001F2993 File Offset: 0x001F0B93
		// (set) Token: 0x06004624 RID: 17956 RVA: 0x001F299B File Offset: 0x001F0B9B
		[o_00__("0769")]
		[Category("全局事件")]
		[Description("值改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.1)]
		public EventString ValueChanged
		{
			get
			{
				return this.ooOoO0._.;
			}
			set
			{
				this.ooOoO0._. = value;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06004625 RID: 17957 RVA: 0x001F29A4 File Offset: 0x001F0BA4
		// (set) Token: 0x06004626 RID: 17958 RVA: 0x001F29AC File Offset: 0x001F0BAC
		[o_00__("0768")]
		[Category("全局事件")]
		[Description("文本改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.2)]
		public EventString TextChanged
		{
			get
			{
				return this.oO.Ooo_0_O.;
			}
			set
			{
				this.oO.Ooo_0_O. = value;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06004627 RID: 17959 RVA: 0x001F29B5 File Offset: 0x001F0BB5
		// (set) Token: 0x06004628 RID: 17960 RVA: 0x001F29BD File Offset: 0x001F0BBD
		[o_00__("0781")]
		[Category("全局事件")]
		[Description("Checked(选中)属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.3)]
		public EventString CheckedChanged
		{
			get
			{
				return this.o.oOO_o0o0_00O.;
			}
			set
			{
				this.o.oOO_o0o0_00O. = value;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06004629 RID: 17961 RVA: 0x001F29C6 File Offset: 0x001F0BC6
		// (set) Token: 0x0600462A RID: 17962 RVA: 0x001F29CE File Offset: 0x001F0BCE
		[o_00__("0739")]
		[Category("全局事件")]
		[Description("输入字符时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
		public EventString KeyPress
		{
			get
			{
				return this.o.O0__0O.;
			}
			set
			{
				this.o.O0__0O. = value;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x0600462B RID: 17963 RVA: 0x001F29D7 File Offset: 0x001F0BD7
		// (set) Token: 0x0600462C RID: 17964 RVA: 0x001F29DF File Offset: 0x001F0BDF
		[o_00__("0741")]
		[Category("全局事件")]
		[Description("压下按键时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
		public EventString KeyDown
		{
			get
			{
				return this.OOO_.OO.;
			}
			set
			{
				this.OOO_.OO. = value;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x0600462D RID: 17965 RVA: 0x001F29E8 File Offset: 0x001F0BE8
		// (set) Token: 0x0600462E RID: 17966 RVA: 0x001F29F0 File Offset: 0x001F0BF0
		[o_00__("0741")]
		[Category("全局事件")]
		[Description("松开按键执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(8.0)]
		public EventString KeyUp
		{
			get
			{
				return this.ooOOo.000o0oOo.;
			}
			set
			{
				this.ooOOo.000o0oOo. = value;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x0600462F RID: 17967 RVA: 0x001F29F9 File Offset: 0x001F0BF9
		// (set) Token: 0x06004630 RID: 17968 RVA: 0x001F2A01 File Offset: 0x001F0C01
		[o_00__("0743")]
		[Category("全局事件")]
		[Description("鼠标进入控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(9.0)]
		public EventString MouseEnter
		{
			get
			{
				return this.OOO.____o_0.;
			}
			set
			{
				this.OOO.____o_0. = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06004631 RID: 17969 RVA: 0x001F2A0A File Offset: 0x001F0C0A
		// (set) Token: 0x06004632 RID: 17970 RVA: 0x001F2A12 File Offset: 0x001F0C12
		[o_00__("0744")]
		[Category("全局事件")]
		[Description("鼠标离开控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(10.0)]
		public EventString MouseLeave
		{
			get
			{
				return this.ooO.O0o_o_oo.;
			}
			set
			{
				this.ooO.O0o_o_oo. = value;
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06004633 RID: 17971 RVA: 0x001F2A1B File Offset: 0x001F0C1B
		// (set) Token: 0x06004634 RID: 17972 RVA: 0x001F2A23 File Offset: 0x001F0C23
		[o_00__("1320")]
		[Category("全局事件")]
		[Description("在控件上移动鼠标的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(11.0)]
		public EventString MouseMove
		{
			get
			{
				return this.O000._o.;
			}
			set
			{
				this.O000._o. = value;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06004635 RID: 17973 RVA: 0x001F2A2C File Offset: 0x001F0C2C
		// (set) Token: 0x06004636 RID: 17974 RVA: 0x001F2A34 File Offset: 0x001F0C34
		[o_00__("0745")]
		[Category("全局事件")]
		[Description("鼠标停留在控件上的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(12.0)]
		public EventString MouseHover
		{
			get
			{
				return this.o0_o_O_o_OOo._.;
			}
			set
			{
				this.o0_o_O_o_OOo._. = value;
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06004637 RID: 17975 RVA: 0x001F2A3D File Offset: 0x001F0C3D
		// (set) Token: 0x06004638 RID: 17976 RVA: 0x001F2A45 File Offset: 0x001F0C45
		[o_00__("0746")]
		[Category("全局事件")]
		[Description("按下鼠标后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(13.0)]
		public EventString MouseDown
		{
			get
			{
				return this.oO0.0_O0o0O0O.;
			}
			set
			{
				this.oO0.0_O0o0O0O. = value;
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06004639 RID: 17977 RVA: 0x001F2A4E File Offset: 0x001F0C4E
		// (set) Token: 0x0600463A RID: 17978 RVA: 0x001F2A56 File Offset: 0x001F0C56
		[o_00__("0747")]
		[Category("全局事件")]
		[Description("松开鼠标后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(14.0)]
		public EventString MouseUp
		{
			get
			{
				return this.oOo0oO.o.;
			}
			set
			{
				this.oOo0oO.o. = value;
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x0600463B RID: 17979 RVA: 0x001F2A5F File Offset: 0x001F0C5F
		// (set) Token: 0x0600463C RID: 17980 RVA: 0x001F2A6C File Offset: 0x001F0C6C
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public Size Size
		{
			get
			{
				return this.oOo.o__o0oO0_..Size;
			}
			set
			{
				this.oOo.o__o0oO0_..Size = value;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x0600463D RID: 17981 RVA: 0x001F2A7A File Offset: 0x001F0C7A
		// (set) Token: 0x0600463E RID: 17982 RVA: 0x001F2A82 File Offset: 0x001F0C82
		[o_00__("3222")]
		[Description("单击菜单项目后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("菜单事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString ItemClick
		{
			get
			{
				return this.O.O0o__.;
			}
			set
			{
				this.O.O0o__. = value;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600463F RID: 17983 RVA: 0x001F2A8B File Offset: 0x001F0C8B
		// (set) Token: 0x06004640 RID: 17984 RVA: 0x001F2A93 File Offset: 0x001F0C93
		[o_00__("3222")]
		[Description("鼠标进入菜单项目后执行")]
		[Category("菜单事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString ItemMouseEnter
		{
			get
			{
				return this.O_00Oo_OO._Oo.;
			}
			set
			{
				this.O_00Oo_OO._Oo. = value;
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06004641 RID: 17985 RVA: 0x001F2A9C File Offset: 0x001F0C9C
		// (set) Token: 0x06004642 RID: 17986 RVA: 0x001F2AA4 File Offset: 0x001F0CA4
		[o_00__("3222")]
		[Description("鼠标离开菜单项目后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("菜单事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
		public EventString ItemMouseLeave
		{
			get
			{
				return this.o.OOO_.;
			}
			set
			{
				this.o.OOO_. = value;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06004643 RID: 17987 RVA: 0x001F2AAD File Offset: 0x001F0CAD
		// (set) Token: 0x06004644 RID: 17988 RVA: 0x001F2AB5 File Offset: 0x001F0CB5
		[o_00__("3222")]
		[Description("鼠标停留在菜单项目上时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("菜单事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
		public EventString ItemMouseHover
		{
			get
			{
				return this.O.0OOoO.;
			}
			set
			{
				this.O.0OOoO. = value;
			}
		}

		// Token: 0x04001C40 RID: 7232
		private o\u3002\u3002\u3002\u3002\u3000\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001C41 RID: 7233
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C42 RID: 7234
		private ToolTipIcon <<EMPTY_NAME>>;

		// Token: 0x04001C43 RID: 7235
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C44 RID: 7236
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C45 RID: 7237
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C46 RID: 7238
		private FormStyleEnum <<EMPTY_NAME>>;

		// Token: 0x04001C47 RID: 7239
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C48 RID: 7240
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C49 RID: 7241
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C4A RID: 7242
		private FormStartPosition <<EMPTY_NAME>>;

		// Token: 0x04001C4B RID: 7243
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C4C RID: 7244
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C4D RID: 7245
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C4E RID: 7246
		private DockAreaEnum <<EMPTY_NAME>>;

		// Token: 0x04001C4F RID: 7247
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C50 RID: 7248
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C51 RID: 7249
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C52 RID: 7250
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C53 RID: 7251
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C54 RID: 7252
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C55 RID: 7253
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C56 RID: 7254
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C57 RID: 7255
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C58 RID: 7256
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C59 RID: 7257
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C5A RID: 7258
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C5B RID: 7259
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5C RID: 7260
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5D RID: 7261
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5E RID: 7262
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5F RID: 7263
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C60 RID: 7264
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C61 RID: 7265
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C62 RID: 7266
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C63 RID: 7267
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C64 RID: 7268
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C65 RID: 7269
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C66 RID: 7270
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C67 RID: 7271
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C68 RID: 7272
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C69 RID: 7273
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6A RID: 7274
		private PrintPageProperty <<EMPTY_NAME>>;

		// Token: 0x04001C6B RID: 7275
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6C RID: 7276
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6D RID: 7277
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6E RID: 7278
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C6F RID: 7279
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C70 RID: 7280
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C71 RID: 7281
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C72 RID: 7282
		private TabAlignment <<EMPTY_NAME>>;

		// Token: 0x04001C73 RID: 7283
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C74 RID: 7284
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C75 RID: 7285
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C76 RID: 7286
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C77 RID: 7287
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C78 RID: 7288
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C79 RID: 7289
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C7A RID: 7290
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C7B RID: 7291
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C7C RID: 7292
		private EventString <<EMPTY_NAME>>;
	}
}
