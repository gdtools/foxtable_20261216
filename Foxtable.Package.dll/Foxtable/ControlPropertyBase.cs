using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000167 RID: 359
	[O000o00("Control")]
	internal class ControlPropertyBase : PropertyBase
	{
		// Token: 0x0600103F RID: 4159 RVA: 0x00069F30 File Offset: 0x00068130
		public ControlPropertyBase(ControlHolder A_0) : base(A_0)
		{
			this.o.__OO_OOo0_. = true;
			this.O_.00000. = true;
			this.o0O0_O0O0.Oo. = true;
			this.o.__OO_OOo0_. = Cursors.Default;
			this.O0o_00.OO0O. = true;
			this.O.o00o00. = false;
			this.o_0o_.oOOoo0o. = A_0.ChildControl;
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00069F80 File Offset: 0x00068180
		[o_oo_oOo__(1.00001)]
		[Category("基本")]
		[DisplayName("类型")]
		[MergableProperty(false)]
		public string ControlType
		{
			get
			{
				return base.Type.ToString();
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00069FA1 File Offset: 0x000681A1
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x00069FAE File Offset: 0x000681AE
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("左")]
		[Category("位置")]
		public int Left
		{
			get
			{
				return this.o0_oOo_._0O..Left;
			}
			set
			{
				this.o0_oOo_._0O..Left = value;
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00069FBC File Offset: 0x000681BC
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x00069FC9 File Offset: 0x000681C9
		[o_oo_oOo__(2.0)]
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("上")]
		public int Top
		{
			get
			{
				return this.o0_oOo_._0O..Top;
			}
			set
			{
				this.o0_oOo_._0O..Top = value;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00069FD7 File Offset: 0x000681D7
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x00069FE9 File Offset: 0x000681E9
		[o_oo_oOo__(3.0)]
		[DefaultValue("宋体,9")]
		[MergableProperty(true)]
		[Category("外观")]
		[DisplayName("字体")]
		public virtual Font Font
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.Font;
			}
			set
			{
				this.o0_oOo_._0O..ChildControl.Font = (Font)value.Clone();
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0006A006 File Offset: 0x00068206
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0006A013 File Offset: 0x00068213
		[o_oo_oOo__(3.0)]
		[Category("位置")]
		[DisplayName("宽")]
		[MergableProperty(true)]
		public int Width
		{
			get
			{
				return this.o0_oOo_._0O..Width;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedWidth)
				{
					this.o0_oOo_._0O..Width = value;
				}
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0006A02E File Offset: 0x0006822E
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0006A03B File Offset: 0x0006823B
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[DisplayName("高")]
		[Category("位置")]
		public int Height
		{
			get
			{
				return this.o0_oOo_._0O..Height;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedHeight || !(this.o0_oOo_._0O..ChildControl is C1Label))
				{
					this.o0_oOo_._0O..Height = value;
				}
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0006A068 File Offset: 0x00068268
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x0006A075 File Offset: 0x00068275
		[o_oo_oOo__(5.0)]
		[DefaultValue(5)]
		[Category("位置")]
		[DisplayName("锚定")]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[MergableProperty(true)]
		public AnchorStyles Anchor
		{
			get
			{
				return this.o0_oOo_._0O..Anchor;
			}
			set
			{
				this.o0_oOo_._0O..Anchor = value;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0006A083 File Offset: 0x00068283
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x0006A090 File Offset: 0x00068290
		[o_oo_oOo__(5.1)]
		[Category("位置")]
		[DisplayName("停靠")]
		[Description("停靠到容器的指定边框。")]
		[DefaultValue(0)]
		[MergableProperty(false)]
		public DockStyle Dock
		{
			get
			{
				return this.o0_oOo_._0O..Dock;
			}
			set
			{
				this.o0_oOo_._0O..Dock = value;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0006A09E File Offset: 0x0006829E
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0006A0A6 File Offset: 0x000682A6
		[o_oo_oOo__(9.0)]
		[DisplayName("鼠标形状")]
		[ooOO_0o__oO(true)]
		[Category("外观")]
		[MergableProperty(true)]
		public Cursor Cursor
		{
			get
			{
				return this.o.__OO_OOo0_.;
			}
			set
			{
				this.o.__OO_OOo0_. = value;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0006A0AF File Offset: 0x000682AF
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x0006A0BC File Offset: 0x000682BC
		[Browsable(false)]
		[DefaultValue(1)]
		public CursorEnum CursorType
		{
			get
			{
				return O0_0_O__.oo0O.OooOO0.(this.Cursor);
			}
			set
			{
				this.Cursor = O0_0_O__.oo0O.OooOO0.(value);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x0006A0CA File Offset: 0x000682CA
		// (set) Token: 0x06001054 RID: 4180 RVA: 0x0006A0DC File Offset: 0x000682DC
		[Category("外观")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("背景颜色")]
		public virtual Color BackColor
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.BackColor;
			}
			set
			{
				if (this.o0_oOo_._0O..ChildControl is C1TextBox)
				{
					((C1TextBox)this.o0_oOo_._0O..ChildControl).BackColor = Color.White;
					((C1TextBox)this.o0_oOo_._0O..ChildControl).BackColor = value;
				}
				else
				{
					this.o0_oOo_._0O..ChildControl.BackColor = value;
				}
				if (this.o0_oOo_._0O..ControlType == ControlTypeEnum.Button)
				{
					((Button)this.o0_oOo_._0O..ChildControl).UseVisualStyleBackColor = true;
				}
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0006A162 File Offset: 0x00068362
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x0006A174 File Offset: 0x00068374
		[o_oo_oOo__(1.01)]
		[Category("外观")]
		[DisplayName("字体颜色")]
		[MergableProperty(true)]
		[DefaultValue(-16777216)]
		public virtual Color ForeColor
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.ForeColor;
			}
			set
			{
				if (this.o0_oOo_._0O..ChildControl is C1TextBox)
				{
					((C1TextBox)this.o0_oOo_._0O..ChildControl).ForeColor = value;
					return;
				}
				this.o0_oOo_._0O..ChildControl.ForeColor = value;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0006A1B0 File Offset: 0x000683B0
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x0006A1B8 File Offset: 0x000683B8
		[Category("杂项")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.9)]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.o_0o_.oOOoo0o.;
			}
			set
			{
				this.o_0o_.oOOoo0o. = value;
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0006A1C1 File Offset: 0x000683C1
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x0006A1C9 File Offset: 0x000683C9
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DisplayName("可见")]
		[DefaultValue(true)]
		[Category("杂项")]
		public bool Visible
		{
			get
			{
				return this.O_.00000.;
			}
			set
			{
				this.O_.00000. = value;
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x0006A1D2 File Offset: 0x000683D2
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x0006A1DA File Offset: 0x000683DA
		[Category("杂项")]
		[o_oo_oOo__(2.01)]
		[MergableProperty(true)]
		[DisplayName("可用")]
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return this.o.__OO_OOo0_.;
			}
			set
			{
				this.o.__OO_OOo0_. = value;
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0006A1E3 File Offset: 0x000683E3
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x0006A1EB File Offset: 0x000683EB
		[o_oo_oOo__(2.1)]
		[DisplayName("执行验证")]
		[DefaultValue(true)]
		[Category("杂项")]
		[MergableProperty(true)]
		[Description("是否触发和执行Validating事件。")]
		public bool CausesValidation
		{
			get
			{
				return this.o0O0_O0O0.Oo.;
			}
			set
			{
				this.o0O0_O0O0.Oo. = value;
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0006A1F4 File Offset: 0x000683F4
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x0006A201 File Offset: 0x00068401
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[MergableProperty(false)]
		[Category("杂项")]
		[DisplayName("Tab键顺序")]
		[o_oo_oOo__(3.0)]
		public int TabIndex
		{
			get
			{
				return this.o0_oOo_._0O..TabIndex;
			}
			set
			{
				this.o0_oOo_._0O..TabIndex = value;
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0006A20F File Offset: 0x0006840F
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x0006A217 File Offset: 0x00068417
		[DisplayName("跳过Tab键")]
		[o_oo_oOo__(4.0)]
		[Description("确定用户能否使用TAB键将焦点移到该控件上。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Category("杂项")]
		public bool TabStop
		{
			get
			{
				return this.O0_.00Oo00_o.;
			}
			set
			{
				this.O0_.00Oo00_o. = value;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0006A220 File Offset: 0x00068420
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x0006A228 File Offset: 0x00068428
		[o_oo_oOo__(4.001)]
		[DefaultValue(false)]
		[DisplayName("最顶层")]
		[Description("设置控件是否位于其它控件之上。")]
		[MergableProperty(true)]
		[Category("杂项")]
		public bool TopMost
		{
			get
			{
				return this.o0o._.;
			}
			set
			{
				this.o0o._. = value;
				if (value)
				{
					this.BackMost = false;
					base.Holder.BringToFront();
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0006A246 File Offset: 0x00068446
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0006A24E File Offset: 0x0006844E
		[DefaultValue(false)]
		[o_oo_oOo__(4.002)]
		[MergableProperty(true)]
		[DisplayName("最底层")]
		[Category("杂项")]
		[Description("设置控件是否位于其它控件之下。")]
		public bool BackMost
		{
			get
			{
				return this.oO._0o.;
			}
			set
			{
				this.oO._0o. = value;
				if (value)
				{
					this.TopMost = false;
					base.Holder.SendToBack();
				}
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0006A26C File Offset: 0x0006846C
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0006A274 File Offset: 0x00068474
		[Category("输出")]
		[MergableProperty(true)]
		[o_oo_oOo__(10.0)]
		[DisplayName("允许打印")]
		[Description("打印窗口时是否打印此控件。")]
		[DefaultValue(true)]
		public bool Printable
		{
			get
			{
				return this.O0o_00.OO0O.;
			}
			set
			{
				this.O0o_00.OO0O. = value;
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0006A27D File Offset: 0x0006847D
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0006A285 File Offset: 0x00068485
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Description("打印时是否从此控件开始另起一页。")]
		[o_oo_oOo__(10.1)]
		[DisplayName("另起一页")]
		[Category("输出")]
		public bool NewPage
		{
			get
			{
				return this.O_o0o.OO0.;
			}
			set
			{
				this.O_o0o.OO0. = value;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0006A28E File Offset: 0x0006848E
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0006A296 File Offset: 0x00068496
		[o_oo_oOo__(12.0)]
		[Category("输出")]
		[MergableProperty(true)]
		[Description("打印此控件时是否打印边框。")]
		[DisplayName("边框打印")]
		[DefaultValue(false)]
		public bool PrintBorder
		{
			get
			{
				return this.O.o00o00.;
			}
			set
			{
				this.O.o00o00. = value;
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0006A29F File Offset: 0x0006849F
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0006A2A7 File Offset: 0x000684A7
		[o_oo_oOo__(1.0)]
		[o_00__("0732")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("单击控件后执行")]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.O._0.;
			}
			set
			{
				this.O._0. = value;
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0006A2B0 File Offset: 0x000684B0
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x0006A2B8 File Offset: 0x000684B8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.9)]
		[Category("事件")]
		[O0_O0O(true)]
		[o_00__("0732")]
		[Description("用鼠标单击控件后执行")]
		public EventString MouseClick
		{
			get
			{
				return this.O0_.0o.;
			}
			set
			{
				this.O0_.0o. = value;
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0006A2C1 File Offset: 0x000684C1
		// (set) Token: 0x06001072 RID: 4210 RVA: 0x0006A2C9 File Offset: 0x000684C9
		[Category("事件")]
		[o_oo_oOo__(1.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0733")]
		[Description("双击控件后执行")]
		[O0_O0O(true)]
		public EventString DoubleClick
		{
			get
			{
				return this.o.__Oo0o.;
			}
			set
			{
				this.o.__Oo0o. = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0006A2D2 File Offset: 0x000684D2
		// (set) Token: 0x06001074 RID: 4212 RVA: 0x0006A2DA File Offset: 0x000684DA
		[o_00__("0734")]
		[Category("事件")]
		[o_oo_oOo__(2.0)]
		[Description("选择控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString Enter
		{
			get
			{
				return this.o.__OO_OOo0_.;
			}
			set
			{
				this.o.__OO_OOo0_. = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0006A2E3 File Offset: 0x000684E3
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x0006A2EB File Offset: 0x000684EB
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0735")]
		[Description("离开控件后执行")]
		[o_oo_oOo__(3.0)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString Leave
		{
			get
			{
				return this.o0.O_o0_OO0O0.;
			}
			set
			{
				this.o0.O_o0_OO0O0. = value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0006A2F4 File Offset: 0x000684F4
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0006A2FC File Offset: 0x000684FC
		[o_00__("0736")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.0)]
		[Description("离开控件前执行，通常用来对输入内容进行校对。")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString Validating
		{
			get
			{
				return this.O0_Oo.0OO__o.;
			}
			set
			{
				this.O0_Oo.0OO__o. = value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0006A305 File Offset: 0x00068505
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x0006A30D File Offset: 0x0006850D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("从绑定字段读取数据的时候发生。")]
		[o_00__("0737")]
		[O0_O0O(true)]
		[o_oo_oOo__(4.1)]
		public EventString DataFormat
		{
			get
			{
				return this.ooo_oO_.Oo.;
			}
			set
			{
				this.ooo_oO_.Oo. = value;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0006A316 File Offset: 0x00068516
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x0006A31E File Offset: 0x0006851E
		[o_00__("0738")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("向绑定字段写入数据的时候发生。")]
		[O0_O0O(true)]
		[o_oo_oOo__(4.2)]
		public EventString DataParse
		{
			get
			{
				return this.o0.0_.;
			}
			set
			{
				this.o0.0_. = value;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0006A327 File Offset: 0x00068527
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x0006A32F File Offset: 0x0006852F
		[Description("输入字符时执行")]
		[o_oo_oOo__(6.0)]
		[o_00__("0739")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString KeyPress
		{
			get
			{
				return this.O_O_o00o.0.;
			}
			set
			{
				this.O_O_o00o.0. = value;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0006A338 File Offset: 0x00068538
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x0006A340 File Offset: 0x00068540
		[Description("压下按键时执行")]
		[Category("事件")]
		[o_oo_oOo__(7.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0741")]
		[O0_O0O(true)]
		public EventString KeyDown
		{
			get
			{
				return this.O0.oO0ooOoo.;
			}
			set
			{
				this.O0.oO0ooOoo. = value;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0006A349 File Offset: 0x00068549
		// (set) Token: 0x06001082 RID: 4226 RVA: 0x0006A351 File Offset: 0x00068551
		[Description("松开按键执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.0)]
		[o_00__("0741")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString KeyUp
		{
			get
			{
				return this.O_.oO_0o.;
			}
			set
			{
				this.O_.oO_0o. = value;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0006A35A File Offset: 0x0006855A
		// (set) Token: 0x06001084 RID: 4228 RVA: 0x0006A362 File Offset: 0x00068562
		[Category("事件")]
		[o_oo_oOo__(9.0)]
		[Description("鼠标进入控件后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0743")]
		[O0_O0O(true)]
		public EventString MouseEnter
		{
			get
			{
				return this.O_o0o.OO0.;
			}
			set
			{
				this.O_o0o.OO0. = value;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0006A36B File Offset: 0x0006856B
		// (set) Token: 0x06001086 RID: 4230 RVA: 0x0006A373 File Offset: 0x00068573
		[Description("鼠标离开控件后执行")]
		[o_00__("0744")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(10.0)]
		public EventString MouseLeave
		{
			get
			{
				return this.ooo.o_ooO0o.;
			}
			set
			{
				this.ooo.o_ooO0o. = value;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0006A37C File Offset: 0x0006857C
		// (set) Token: 0x06001088 RID: 4232 RVA: 0x0006A384 File Offset: 0x00068584
		[o_oo_oOo__(11.0)]
		[Description("在控件上移动鼠标的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("事件")]
		[o_00__("1320")]
		public EventString MouseMove
		{
			get
			{
				return this.O_0O0_O0oO.0_o.;
			}
			set
			{
				this.O_0O0_O0oO.0_o. = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0006A38D File Offset: 0x0006858D
		// (set) Token: 0x0600108A RID: 4234 RVA: 0x0006A395 File Offset: 0x00068595
		[Category("事件")]
		[o_00__("0745")]
		[Description("鼠标停留在控件上的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(12.0)]
		public EventString MouseHover
		{
			get
			{
				return this.o0O.O.;
			}
			set
			{
				this.o0O.O. = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0006A39E File Offset: 0x0006859E
		// (set) Token: 0x0600108C RID: 4236 RVA: 0x0006A3A6 File Offset: 0x000685A6
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0746")]
		[Description("按下鼠标后执行")]
		[o_oo_oOo__(13.0)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString MouseDown
		{
			get
			{
				return this.OOO_O_.OOoo.;
			}
			set
			{
				this.OOO_O_.OOoo. = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0006A3AF File Offset: 0x000685AF
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0006A3B7 File Offset: 0x000685B7
		[Category("事件")]
		[o_oo_oOo__(14.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("0747")]
		[Description("松开鼠标后执行")]
		public EventString MouseUp
		{
			get
			{
				return this.o0_0o.o.;
			}
			set
			{
				this.o0_0o.o. = value;
			}
		}

		// Token: 0x0400062C RID: 1580
		internal Control <<EMPTY_NAME>>;

		// Token: 0x0400062D RID: 1581
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400062E RID: 1582
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400062F RID: 1583
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000630 RID: 1584
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000631 RID: 1585
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000632 RID: 1586
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000633 RID: 1587
		private string <<EMPTY_NAME>>;

		// Token: 0x04000634 RID: 1588
		private Cursor <<EMPTY_NAME>>;

		// Token: 0x04000635 RID: 1589
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000636 RID: 1590
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000637 RID: 1591
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000638 RID: 1592
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000639 RID: 1593
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063A RID: 1594
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063B RID: 1595
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063C RID: 1596
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063D RID: 1597
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063E RID: 1598
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400063F RID: 1599
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000640 RID: 1600
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000641 RID: 1601
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000642 RID: 1602
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000643 RID: 1603
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000644 RID: 1604
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000645 RID: 1605
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000646 RID: 1606
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000647 RID: 1607
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000648 RID: 1608
		private EventString <<EMPTY_NAME>>;
	}
}
