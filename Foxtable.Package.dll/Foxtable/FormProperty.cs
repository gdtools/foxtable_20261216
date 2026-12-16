using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000405 RID: 1029
	[O000o00("Form")]
	internal class FormProperty
	{
		// Token: 0x06004305 RID: 17157 RVA: 0x001C2604 File Offset: 0x001C0804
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

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06004306 RID: 17158 RVA: 0x001C2690 File Offset: 0x001C0890
		[Browsable(false)]
		public o\u3002\u3002\u3002\u3002\u3000\u3002 Form
		{
			get
			{
				return this.oOo.o__o0oO0_.;
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06004307 RID: 17159 RVA: 0x001C2698 File Offset: 0x001C0898
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public PrintPageProperty Page
		{
			get
			{
				return this.ooO_0OO.o0_.;
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06004308 RID: 17160 RVA: 0x001C26A0 File Offset: 0x001C08A0
		// (set) Token: 0x06004309 RID: 17161 RVA: 0x001C26B1 File Offset: 0x001C08B1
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

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x0600430A RID: 17162 RVA: 0x001C26C1 File Offset: 0x001C08C1
		// (set) Token: 0x0600430B RID: 17163 RVA: 0x001C26C9 File Offset: 0x001C08C9
		[Category("基本")]
		[DisplayName("所有者表")]
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[TypeConverter(typeof(o0_oO__O0__))]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x0600430C RID: 17164 RVA: 0x001C26D2 File Offset: 0x001C08D2
		// (set) Token: 0x0600430D RID: 17165 RVA: 0x001C26DF File Offset: 0x001C08DF
		[Category("基本")]
		[DisplayName("窗口标题")]
		[MergableProperty(false)]
		[DefaultValue("＊\u3000\u3000\u3000＊")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x0600430E RID: 17166 RVA: 0x001C26ED File Offset: 0x001C08ED
		// (set) Token: 0x0600430F RID: 17167 RVA: 0x001C26F5 File Offset: 0x001C08F5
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

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06004310 RID: 17168 RVA: 0x001C26FE File Offset: 0x001C08FE
		// (set) Token: 0x06004311 RID: 17169 RVA: 0x001C2708 File Offset: 0x001C0908
		[DisplayName("窗口类型")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[Category("基本")]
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

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06004312 RID: 17170 RVA: 0x001C27BC File Offset: 0x001C09BC
		// (set) Token: 0x06004313 RID: 17171 RVA: 0x001C27C4 File Offset: 0x001C09C4
		[DisplayName("自动打开")]
		[Category("基本")]
		[MergableProperty(false)]
		[DefaultValue(false)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06004314 RID: 17172 RVA: 0x001C27DD File Offset: 0x001C09DD
		// (set) Token: 0x06004315 RID: 17173 RVA: 0x001C27EA File Offset: 0x001C09EA
		[DisplayName("自动滚动")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.2)]
		[Category("基本")]
		[DefaultValue(false)]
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

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06004316 RID: 17174 RVA: 0x001C27F8 File Offset: 0x001C09F8
		// (set) Token: 0x06004317 RID: 17175 RVA: 0x001C2805 File Offset: 0x001C0A05
		[Category("基本")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.3)]
		[DisplayName("扩展尺寸")]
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

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06004318 RID: 17176 RVA: 0x001C2813 File Offset: 0x001C0A13
		// (set) Token: 0x06004319 RID: 17177 RVA: 0x001C281B File Offset: 0x001C0A1B
		[Browsable(false)]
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

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x0600431A RID: 17178 RVA: 0x001C2824 File Offset: 0x001C0A24
		// (set) Token: 0x0600431B RID: 17179 RVA: 0x001C282C File Offset: 0x001C0A2C
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("窗口图标")]
		[MergableProperty(false)]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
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

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x0600431C RID: 17180 RVA: 0x001C28E8 File Offset: 0x001C0AE8
		// (set) Token: 0x0600431D RID: 17181 RVA: 0x001C28F0 File Offset: 0x001C0AF0
		[TypeConverter(typeof(OOO0))]
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[DisplayName("菜单样式")]
		[DefaultValue("(default)")]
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

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x0600431E RID: 17182 RVA: 0x001C28F9 File Offset: 0x001C0AF9
		// (set) Token: 0x0600431F RID: 17183 RVA: 0x001C2906 File Offset: 0x001C0B06
		[MergableProperty(false)]
		[o_oo_oOo__(2.0)]
		[DisplayName("背景颜色")]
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

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06004320 RID: 17184 RVA: 0x001C2914 File Offset: 0x001C0B14
		// (set) Token: 0x06004321 RID: 17185 RVA: 0x001C291C File Offset: 0x001C0B1C
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("背景图片")]
		[Category("外观")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06004322 RID: 17186 RVA: 0x001C2936 File Offset: 0x001C0B36
		// (set) Token: 0x06004323 RID: 17187 RVA: 0x001C2943 File Offset: 0x001C0B43
		[Category("外观")]
		[DisplayName("背景布局")]
		[DefaultValue(1)]
		[MergableProperty(false)]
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

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06004324 RID: 17188 RVA: 0x001C2951 File Offset: 0x001C0B51
		// (set) Token: 0x06004325 RID: 17189 RVA: 0x001C2959 File Offset: 0x001C0B59
		[Category("位置")]
		[DefaultValue(1)]
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[DisplayName("初始位置")]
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

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06004326 RID: 17190 RVA: 0x001C2962 File Offset: 0x001C0B62
		// (set) Token: 0x06004327 RID: 17191 RVA: 0x001C296A File Offset: 0x001C0B6A
		[o_oo_oOo__(1.1)]
		[MergableProperty(false)]
		[DisplayName("最顶层")]
		[DefaultValue(false)]
		[Category("位置")]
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

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06004328 RID: 17192 RVA: 0x001C2973 File Offset: 0x001C0B73
		// (set) Token: 0x06004329 RID: 17193 RVA: 0x001C297B File Offset: 0x001C0B7B
		[Category("位置")]
		[MergableProperty(false)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x0600432A RID: 17194 RVA: 0x001C2984 File Offset: 0x001C0B84
		// (set) Token: 0x0600432B RID: 17195 RVA: 0x001C298C File Offset: 0x001C0B8C
		[DisplayName("上")]
		[o_oo_oOo__(3.0)]
		[Category("位置")]
		[MergableProperty(false)]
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

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x0600432C RID: 17196 RVA: 0x001C2998 File Offset: 0x001C0B98
		// (set) Token: 0x0600432D RID: 17197 RVA: 0x001C29B8 File Offset: 0x001C0BB8
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("宽")]
		[Category("位置")]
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

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600432E RID: 17198 RVA: 0x001C29EC File Offset: 0x001C0BEC
		// (set) Token: 0x0600432F RID: 17199 RVA: 0x001C2A0C File Offset: 0x001C0C0C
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

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06004330 RID: 17200 RVA: 0x001C2A3D File Offset: 0x001C0C3D
		// (set) Token: 0x06004331 RID: 17201 RVA: 0x001C2A45 File Offset: 0x001C0C45
		[DisplayName("停靠区域")]
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[Category("停靠")]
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

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06004332 RID: 17202 RVA: 0x001C2A4E File Offset: 0x001C0C4E
		// (set) Token: 0x06004333 RID: 17203 RVA: 0x001C2A56 File Offset: 0x001C0C56
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DefaultValue(false)]
		[Category("停靠")]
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

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x001C2A5F File Offset: 0x001C0C5F
		// (set) Token: 0x06004335 RID: 17205 RVA: 0x001C2A67 File Offset: 0x001C0C67
		[Category("停靠")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06004336 RID: 17206 RVA: 0x001C2A70 File Offset: 0x001C0C70
		// (set) Token: 0x06004337 RID: 17207 RVA: 0x001C2A78 File Offset: 0x001C0C78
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

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06004338 RID: 17208 RVA: 0x001C2A81 File Offset: 0x001C0C81
		// (set) Token: 0x06004339 RID: 17209 RVA: 0x001C2A89 File Offset: 0x001C0C89
		[o_oo_oOo__(6.0)]
		[DisplayName("自动隐藏")]
		[Category("停靠")]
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

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x0600433A RID: 17210 RVA: 0x001C2A92 File Offset: 0x001C0C92
		// (set) Token: 0x0600433B RID: 17211 RVA: 0x001C2A9A File Offset: 0x001C0C9A
		[Category("杂项")]
		[o_oo_oOo__(1.9)]
		[Description("窗口大小发生变化后，是否自动调整控件大小和布局")]
		[DisplayName("自动调整布局")]
		[DefaultValue(false)]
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

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x0600433C RID: 17212 RVA: 0x001C2AA3 File Offset: 0x001C0CA3
		// (set) Token: 0x0600433D RID: 17213 RVA: 0x001C2AAB File Offset: 0x001C0CAB
		[DefaultValue(true)]
		[o_oo_oOo__(1.91)]
		[Category("杂项")]
		[DisplayName("自动调整字体")]
		[Description("窗口大小发生变化后，在调整控件大小的时候，是否同步调整字体大小")]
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

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x0600433E RID: 17214 RVA: 0x001C2AB4 File Offset: 0x001C0CB4
		// (set) Token: 0x0600433F RID: 17215 RVA: 0x001C2ABC File Offset: 0x001C0CBC
		[o_oo_oOo__(2.0)]
		[Category("杂项")]
		[DisplayName("大小可调")]
		[DefaultValue(true)]
		[Description("作为独立窗口时，其大小是否可调。")]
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

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06004340 RID: 17216 RVA: 0x001C2AC5 File Offset: 0x001C0CC5
		// (set) Token: 0x06004341 RID: 17217 RVA: 0x001C2AD2 File Offset: 0x001C0CD2
		[o_oo_oOo__(5.0)]
		[MergableProperty(false)]
		[DefaultValue(false)]
		[DisplayName("显示图标")]
		[Category("杂项")]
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

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x001C2AE0 File Offset: 0x001C0CE0
		// (set) Token: 0x06004343 RID: 17219 RVA: 0x001C2AED File Offset: 0x001C0CED
		[o_oo_oOo__(6.0)]
		[DefaultValue(false)]
		[DisplayName("最大化按钮")]
		[Category("杂项")]
		[MergableProperty(false)]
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

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x001C2AFB File Offset: 0x001C0CFB
		// (set) Token: 0x06004345 RID: 17221 RVA: 0x001C2B08 File Offset: 0x001C0D08
		[MergableProperty(false)]
		[o_oo_oOo__(7.0)]
		[DisplayName("最小化按钮")]
		[DefaultValue(false)]
		[Category("杂项")]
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

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06004346 RID: 17222 RVA: 0x001C2B16 File Offset: 0x001C0D16
		// (set) Token: 0x06004347 RID: 17223 RVA: 0x001C2B23 File Offset: 0x001C0D23
		[DefaultValue(true)]
		[o_oo_oOo__(8.0)]
		[Category("杂项")]
		[MergableProperty(false)]
		[DisplayName("显示控制框")]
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

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06004348 RID: 17224 RVA: 0x001C2B31 File Offset: 0x001C0D31
		// (set) Token: 0x06004349 RID: 17225 RVA: 0x001C2B39 File Offset: 0x001C0D39
		[DefaultValue(false)]
		[o_oo_oOo__(1.0)]
		[Category("计时器")]
		[Description("是否启用计时器。")]
		[DisplayName("启用")]
		[MergableProperty(false)]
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

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x0600434A RID: 17226 RVA: 0x001C2B42 File Offset: 0x001C0D42
		// (set) Token: 0x0600434B RID: 17227 RVA: 0x001C2B4A File Offset: 0x001C0D4A
		[Description("计时器代码执行间隔，单位为毫秒")]
		[o_oo_oOo__(1.0)]
		[Category("计时器")]
		[DefaultValue(1000)]
		[DisplayName("间隔")]
		[MergableProperty(false)]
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

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x0600434C RID: 17228 RVA: 0x001C2B53 File Offset: 0x001C0D53
		// (set) Token: 0x0600434D RID: 17229 RVA: 0x001C2B5B File Offset: 0x001C0D5B
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[DisplayName("显示图标")]
		[Category("信息提示")]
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

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x0600434E RID: 17230 RVA: 0x001C2B64 File Offset: 0x001C0D64
		// (set) Token: 0x0600434F RID: 17231 RVA: 0x001C2B6C File Offset: 0x001C0D6C
		[Category("信息提示")]
		[DefaultValue("提示")]
		[o_oo_oOo__(2.0)]
		[DisplayName("提示标题")]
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

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06004350 RID: 17232 RVA: 0x001C2B75 File Offset: 0x001C0D75
		// (set) Token: 0x06004351 RID: 17233 RVA: 0x001C2B7D File Offset: 0x001C0D7D
		[DisplayName("气球样式")]
		[Description("是否以气球样式显示提示信息")]
		[MergableProperty(false)]
		[DefaultValue(false)]
		[o_oo_oOo__(3.0)]
		[Category("信息提示")]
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

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06004352 RID: 17234 RVA: 0x001C2B86 File Offset: 0x001C0D86
		// (set) Token: 0x06004353 RID: 17235 RVA: 0x001C2B8E File Offset: 0x001C0D8E
		[Description("加载窗口后执行。")]
		[Category("窗口事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0711")]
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

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06004354 RID: 17236 RVA: 0x001C2B97 File Offset: 0x001C0D97
		// (set) Token: 0x06004355 RID: 17237 RVA: 0x001C2B9F File Offset: 0x001C0D9F
		[o_00__("3314")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("窗口事件")]
		[Description("窗口显示后执行。")]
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

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06004356 RID: 17238 RVA: 0x001C2BA8 File Offset: 0x001C0DA8
		// (set) Token: 0x06004357 RID: 17239 RVA: 0x001C2BB0 File Offset: 0x001C0DB0
		[Category("窗口事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("作为下拉窗口显示前执行。")]
		[O0_O0O(true)]
		[o_00__("2114")]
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

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06004358 RID: 17240 RVA: 0x001C2BB9 File Offset: 0x001C0DB9
		// (set) Token: 0x06004359 RID: 17241 RVA: 0x001C2BC1 File Offset: 0x001C0DC1
		[Description("作为下拉窗口显示后执行。")]
		[Category("窗口事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2113")]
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

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x0600435A RID: 17242 RVA: 0x001C2BCA File Offset: 0x001C0DCA
		// (set) Token: 0x0600435B RID: 17243 RVA: 0x001C2BD2 File Offset: 0x001C0DD2
		[o_00__("2461")]
		[Description("作为下拉窗口关闭后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("窗口事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.11)]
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

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x0600435C RID: 17244 RVA: 0x001C2BDB File Offset: 0x001C0DDB
		// (set) Token: 0x0600435D RID: 17245 RVA: 0x001C2BE3 File Offset: 0x001C0DE3
		[Category("窗口事件")]
		[o_00__("1546")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("关闭窗口后执行。")]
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

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x0600435E RID: 17246 RVA: 0x001C2BEC File Offset: 0x001C0DEC
		// (set) Token: 0x0600435F RID: 17247 RVA: 0x001C2BF4 File Offset: 0x001C0DF4
		[o_00__("0712")]
		[Category("窗口事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06004360 RID: 17248 RVA: 0x001C2BFD File Offset: 0x001C0DFD
		// (set) Token: 0x06004361 RID: 17249 RVA: 0x001C2C05 File Offset: 0x001C0E05
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("窗口大小发生变化后执行。")]
		[o_00__("2740")]
		[Category("窗口事件")]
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

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06004362 RID: 17250 RVA: 0x001C2C0E File Offset: 0x001C0E0E
		// (set) Token: 0x06004363 RID: 17251 RVA: 0x001C2C16 File Offset: 0x001C0E16
		[o_00__("1322")]
		[Description("计时器代码")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06004364 RID: 17252 RVA: 0x001C2C1F File Offset: 0x001C0E1F
		// (set) Token: 0x06004365 RID: 17253 RVA: 0x001C2C27 File Offset: 0x001C0E27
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

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x001C2C30 File Offset: 0x001C0E30
		// (set) Token: 0x06004367 RID: 17255 RVA: 0x001C2C38 File Offset: 0x001C0E38
		[o_00__("6020")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("窗口事件")]
		[Description("自动调整控件字体时执行")]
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

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06004368 RID: 17256 RVA: 0x001C2C41 File Offset: 0x001C0E41
		// (set) Token: 0x06004369 RID: 17257 RVA: 0x001C2C49 File Offset: 0x001C0E49
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0732")]
		[Category("全局事件")]
		[Description("单击控件后执行")]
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

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x0600436A RID: 17258 RVA: 0x001C2C52 File Offset: 0x001C0E52
		// (set) Token: 0x0600436B RID: 17259 RVA: 0x001C2C5A File Offset: 0x001C0E5A
		[o_00__("0732")]
		[Category("全局事件")]
		[Description("用鼠标单击控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x0600436C RID: 17260 RVA: 0x001C2C63 File Offset: 0x001C0E63
		// (set) Token: 0x0600436D RID: 17261 RVA: 0x001C2C6B File Offset: 0x001C0E6B
		[o_00__("0733")]
		[Category("全局事件")]
		[Description("双击控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x0600436E RID: 17262 RVA: 0x001C2C74 File Offset: 0x001C0E74
		// (set) Token: 0x0600436F RID: 17263 RVA: 0x001C2C7C File Offset: 0x001C0E7C
		[Description("选择控件后执行")]
		[Category("全局事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0734")]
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

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06004370 RID: 17264 RVA: 0x001C2C85 File Offset: 0x001C0E85
		// (set) Token: 0x06004371 RID: 17265 RVA: 0x001C2C8D File Offset: 0x001C0E8D
		[Description("离开控件后执行")]
		[Category("全局事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0735")]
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

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x001C2C96 File Offset: 0x001C0E96
		// (set) Token: 0x06004373 RID: 17267 RVA: 0x001C2C9E File Offset: 0x001C0E9E
		[o_00__("0736")]
		[Description("离开控件前执行，通常用来对输入内容进行校对。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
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

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06004374 RID: 17268 RVA: 0x001C2CA7 File Offset: 0x001C0EA7
		// (set) Token: 0x06004375 RID: 17269 RVA: 0x001C2CAF File Offset: 0x001C0EAF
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

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06004376 RID: 17270 RVA: 0x001C2CB8 File Offset: 0x001C0EB8
		// (set) Token: 0x06004377 RID: 17271 RVA: 0x001C2CC0 File Offset: 0x001C0EC0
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

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06004378 RID: 17272 RVA: 0x001C2CC9 File Offset: 0x001C0EC9
		// (set) Token: 0x06004379 RID: 17273 RVA: 0x001C2CD1 File Offset: 0x001C0ED1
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

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x0600437A RID: 17274 RVA: 0x001C2CDA File Offset: 0x001C0EDA
		// (set) Token: 0x0600437B RID: 17275 RVA: 0x001C2CE2 File Offset: 0x001C0EE2
		[Description("输入字符时执行")]
		[o_00__("0739")]
		[Category("全局事件")]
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

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x0600437C RID: 17276 RVA: 0x001C2CEB File Offset: 0x001C0EEB
		// (set) Token: 0x0600437D RID: 17277 RVA: 0x001C2CF3 File Offset: 0x001C0EF3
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

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x0600437E RID: 17278 RVA: 0x001C2CFC File Offset: 0x001C0EFC
		// (set) Token: 0x0600437F RID: 17279 RVA: 0x001C2D04 File Offset: 0x001C0F04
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

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06004380 RID: 17280 RVA: 0x001C2D0D File Offset: 0x001C0F0D
		// (set) Token: 0x06004381 RID: 17281 RVA: 0x001C2D15 File Offset: 0x001C0F15
		[Description("鼠标进入控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0743")]
		[Category("全局事件")]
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

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06004382 RID: 17282 RVA: 0x001C2D1E File Offset: 0x001C0F1E
		// (set) Token: 0x06004383 RID: 17283 RVA: 0x001C2D26 File Offset: 0x001C0F26
		[o_00__("0744")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标离开控件后执行")]
		[Category("全局事件")]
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

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06004384 RID: 17284 RVA: 0x001C2D2F File Offset: 0x001C0F2F
		// (set) Token: 0x06004385 RID: 17285 RVA: 0x001C2D37 File Offset: 0x001C0F37
		[o_00__("1320")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("全局事件")]
		[Description("在控件上移动鼠标的时候执行")]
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

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06004386 RID: 17286 RVA: 0x001C2D40 File Offset: 0x001C0F40
		// (set) Token: 0x06004387 RID: 17287 RVA: 0x001C2D48 File Offset: 0x001C0F48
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

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06004388 RID: 17288 RVA: 0x001C2D51 File Offset: 0x001C0F51
		// (set) Token: 0x06004389 RID: 17289 RVA: 0x001C2D59 File Offset: 0x001C0F59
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

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x0600438A RID: 17290 RVA: 0x001C2D62 File Offset: 0x001C0F62
		// (set) Token: 0x0600438B RID: 17291 RVA: 0x001C2D6A File Offset: 0x001C0F6A
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("松开鼠标后执行")]
		[o_00__("0747")]
		[Category("全局事件")]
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

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x0600438C RID: 17292 RVA: 0x001C2D73 File Offset: 0x001C0F73
		// (set) Token: 0x0600438D RID: 17293 RVA: 0x001C2D80 File Offset: 0x001C0F80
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

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x0600438E RID: 17294 RVA: 0x001C2D8E File Offset: 0x001C0F8E
		// (set) Token: 0x0600438F RID: 17295 RVA: 0x001C2D96 File Offset: 0x001C0F96
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3222")]
		[Category("菜单事件")]
		[Description("单击菜单项目后执行")]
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

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06004390 RID: 17296 RVA: 0x001C2D9F File Offset: 0x001C0F9F
		// (set) Token: 0x06004391 RID: 17297 RVA: 0x001C2DA7 File Offset: 0x001C0FA7
		[o_00__("3222")]
		[Category("菜单事件")]
		[Description("鼠标进入菜单项目后执行")]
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

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x001C2DB0 File Offset: 0x001C0FB0
		// (set) Token: 0x06004393 RID: 17299 RVA: 0x001C2DB8 File Offset: 0x001C0FB8
		[Category("菜单事件")]
		[o_00__("3222")]
		[Description("鼠标离开菜单项目后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x001C2DC1 File Offset: 0x001C0FC1
		// (set) Token: 0x06004395 RID: 17301 RVA: 0x001C2DC9 File Offset: 0x001C0FC9
		[o_00__("3222")]
		[Category("菜单事件")]
		[Description("鼠标停留在菜单项目上时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04001B6B RID: 7019
		private o\u3002\u3002\u3002\u3002\u3000\u3002 <<EMPTY_NAME>>;

		// Token: 0x04001B6C RID: 7020
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B6D RID: 7021
		private ToolTipIcon <<EMPTY_NAME>>;

		// Token: 0x04001B6E RID: 7022
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B6F RID: 7023
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B70 RID: 7024
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B71 RID: 7025
		private FormStyleEnum <<EMPTY_NAME>>;

		// Token: 0x04001B72 RID: 7026
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B73 RID: 7027
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B74 RID: 7028
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B75 RID: 7029
		private FormStartPosition <<EMPTY_NAME>>;

		// Token: 0x04001B76 RID: 7030
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B77 RID: 7031
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B78 RID: 7032
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B79 RID: 7033
		private DockAreaEnum <<EMPTY_NAME>>;

		// Token: 0x04001B7A RID: 7034
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B7B RID: 7035
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B7C RID: 7036
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B7D RID: 7037
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B7E RID: 7038
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B7F RID: 7039
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B80 RID: 7040
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B81 RID: 7041
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B82 RID: 7042
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B83 RID: 7043
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B84 RID: 7044
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B85 RID: 7045
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B86 RID: 7046
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B87 RID: 7047
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B88 RID: 7048
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B89 RID: 7049
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8A RID: 7050
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8B RID: 7051
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8C RID: 7052
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8D RID: 7053
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8E RID: 7054
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B8F RID: 7055
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B90 RID: 7056
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B91 RID: 7057
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B92 RID: 7058
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B93 RID: 7059
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B94 RID: 7060
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B95 RID: 7061
		private PrintPageProperty <<EMPTY_NAME>>;

		// Token: 0x04001B96 RID: 7062
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B97 RID: 7063
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B98 RID: 7064
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B99 RID: 7065
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B9A RID: 7066
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B9B RID: 7067
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B9C RID: 7068
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B9D RID: 7069
		private TabAlignment <<EMPTY_NAME>>;

		// Token: 0x04001B9E RID: 7070
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B9F RID: 7071
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BA0 RID: 7072
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BA1 RID: 7073
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA2 RID: 7074
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA3 RID: 7075
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA4 RID: 7076
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA5 RID: 7077
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA6 RID: 7078
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BA7 RID: 7079
		private EventString <<EMPTY_NAME>>;
	}
}
