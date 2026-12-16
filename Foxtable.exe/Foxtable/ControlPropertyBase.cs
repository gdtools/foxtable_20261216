using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000174 RID: 372
	[O000o00("Control")]
	internal class ControlPropertyBase : PropertyBase
	{
		// Token: 0x06001145 RID: 4421 RVA: 0x0007F364 File Offset: 0x0007D564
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

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0007F3B4 File Offset: 0x0007D5B4
		[o_oo_oOo__(1.00001)]
		[DisplayName("类型")]
		[Category("基本")]
		[MergableProperty(false)]
		public string ControlType
		{
			get
			{
				return base.Type.ToString();
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0007F3D5 File Offset: 0x0007D5D5
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x0007F3E2 File Offset: 0x0007D5E2
		[DisplayName("左")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0007F3F0 File Offset: 0x0007D5F0
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0007F3FD File Offset: 0x0007D5FD
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DisplayName("上")]
		[Category("位置")]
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

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0007F40B File Offset: 0x0007D60B
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x0007F41D File Offset: 0x0007D61D
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("字体")]
		[DefaultValue("宋体,9")]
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

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0007F43A File Offset: 0x0007D63A
		// (set) Token: 0x0600114E RID: 4430 RVA: 0x0007F447 File Offset: 0x0007D647
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("宽")]
		[Category("位置")]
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

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0007F462 File Offset: 0x0007D662
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0007F46F File Offset: 0x0007D66F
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

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0007F49C File Offset: 0x0007D69C
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0007F4A9 File Offset: 0x0007D6A9
		[DefaultValue(5)]
		[o_oo_oOo__(5.0)]
		[Category("位置")]
		[MergableProperty(true)]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[DisplayName("锚定")]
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

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0007F4B7 File Offset: 0x0007D6B7
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0007F4C4 File Offset: 0x0007D6C4
		[Category("位置")]
		[o_oo_oOo__(5.1)]
		[DisplayName("停靠")]
		[Description("停靠到容器的指定边框。")]
		[MergableProperty(false)]
		[DefaultValue(0)]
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

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001155 RID: 4437 RVA: 0x0007F4D2 File Offset: 0x0007D6D2
		// (set) Token: 0x06001156 RID: 4438 RVA: 0x0007F4DA File Offset: 0x0007D6DA
		[MergableProperty(true)]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(9.0)]
		[DisplayName("鼠标形状")]
		[Category("外观")]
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

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001157 RID: 4439 RVA: 0x0007F4E3 File Offset: 0x0007D6E3
		// (set) Token: 0x06001158 RID: 4440 RVA: 0x0007F4F0 File Offset: 0x0007D6F0
		[DefaultValue(1)]
		[Browsable(false)]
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

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x0007F4FE File Offset: 0x0007D6FE
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x0007F510 File Offset: 0x0007D710
		[MergableProperty(true)]
		[Category("外观")]
		[DisplayName("背景颜色")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x0007F596 File Offset: 0x0007D796
		// (set) Token: 0x0600115C RID: 4444 RVA: 0x0007F5A8 File Offset: 0x0007D7A8
		[Category("外观")]
		[DefaultValue(-16777216)]
		[o_oo_oOo__(1.01)]
		[DisplayName("字体颜色")]
		[MergableProperty(true)]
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

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x0007F5E4 File Offset: 0x0007D7E4
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x0007F5EC File Offset: 0x0007D7EC
		[o_oo_oOo__(1.9)]
		[MergableProperty(true)]
		[DisplayName("提示")]
		[Category("杂项")]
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

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0007F5F5 File Offset: 0x0007D7F5
		// (set) Token: 0x06001160 RID: 4448 RVA: 0x0007F5FD File Offset: 0x0007D7FD
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x0007F606 File Offset: 0x0007D806
		// (set) Token: 0x06001162 RID: 4450 RVA: 0x0007F60E File Offset: 0x0007D80E
		[MergableProperty(true)]
		[DisplayName("可用")]
		[DefaultValue(true)]
		[o_oo_oOo__(2.01)]
		[Category("杂项")]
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

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0007F617 File Offset: 0x0007D817
		// (set) Token: 0x06001164 RID: 4452 RVA: 0x0007F61F File Offset: 0x0007D81F
		[DisplayName("执行验证")]
		[Category("杂项")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.1)]
		[Description("是否触发和执行Validating事件。")]
		[DefaultValue(true)]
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

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x0007F628 File Offset: 0x0007D828
		// (set) Token: 0x06001166 RID: 4454 RVA: 0x0007F635 File Offset: 0x0007D835
		[o_oo_oOo__(3.0)]
		[MergableProperty(false)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[DisplayName("Tab键顺序")]
		[Category("杂项")]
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

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0007F643 File Offset: 0x0007D843
		// (set) Token: 0x06001168 RID: 4456 RVA: 0x0007F64B File Offset: 0x0007D84B
		[Category("杂项")]
		[o_oo_oOo__(4.0)]
		[Description("确定用户能否使用TAB键将焦点移到该控件上。")]
		[MergableProperty(true)]
		[DisplayName("跳过Tab键")]
		[DefaultValue(false)]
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

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0007F654 File Offset: 0x0007D854
		// (set) Token: 0x0600116A RID: 4458 RVA: 0x0007F65C File Offset: 0x0007D85C
		[o_oo_oOo__(4.001)]
		[Description("设置控件是否位于其它控件之上。")]
		[DisplayName("最顶层")]
		[DefaultValue(false)]
		[Category("杂项")]
		[MergableProperty(true)]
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

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0007F67A File Offset: 0x0007D87A
		// (set) Token: 0x0600116C RID: 4460 RVA: 0x0007F682 File Offset: 0x0007D882
		[Category("杂项")]
		[o_oo_oOo__(4.002)]
		[DefaultValue(false)]
		[DisplayName("最底层")]
		[Description("设置控件是否位于其它控件之下。")]
		[MergableProperty(true)]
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

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0007F6A0 File Offset: 0x0007D8A0
		// (set) Token: 0x0600116E RID: 4462 RVA: 0x0007F6A8 File Offset: 0x0007D8A8
		[Category("输出")]
		[MergableProperty(true)]
		[DisplayName("允许打印")]
		[Description("打印窗口时是否打印此控件。")]
		[DefaultValue(true)]
		[o_oo_oOo__(10.0)]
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

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x0007F6B1 File Offset: 0x0007D8B1
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x0007F6B9 File Offset: 0x0007D8B9
		[Category("输出")]
		[DefaultValue(false)]
		[o_oo_oOo__(10.1)]
		[DisplayName("另起一页")]
		[MergableProperty(true)]
		[Description("打印时是否从此控件开始另起一页。")]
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

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x0007F6C2 File Offset: 0x0007D8C2
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x0007F6CA File Offset: 0x0007D8CA
		[Category("输出")]
		[o_oo_oOo__(12.0)]
		[DefaultValue(false)]
		[Description("打印此控件时是否打印边框。")]
		[MergableProperty(true)]
		[DisplayName("边框打印")]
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

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0007F6D3 File Offset: 0x0007D8D3
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x0007F6DB File Offset: 0x0007D8DB
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0732")]
		[Description("单击控件后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x0007F6E4 File Offset: 0x0007D8E4
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x0007F6EC File Offset: 0x0007D8EC
		[o_oo_oOo__(8.9)]
		[Description("用鼠标单击控件后执行")]
		[Category("事件")]
		[o_00__("0732")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x0007F6F5 File Offset: 0x0007D8F5
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x0007F6FD File Offset: 0x0007D8FD
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.1)]
		[Category("事件")]
		[Description("双击控件后执行")]
		[o_00__("0733")]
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

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x0007F706 File Offset: 0x0007D906
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0007F70E File Offset: 0x0007D90E
		[o_oo_oOo__(2.0)]
		[Description("选择控件后执行")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0734")]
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

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x0007F717 File Offset: 0x0007D917
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x0007F71F File Offset: 0x0007D91F
		[Category("事件")]
		[o_oo_oOo__(3.0)]
		[Description("离开控件后执行")]
		[o_00__("0735")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x0007F728 File Offset: 0x0007D928
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x0007F730 File Offset: 0x0007D930
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0736")]
		[Description("离开控件前执行，通常用来对输入内容进行校对。")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0007F739 File Offset: 0x0007D939
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x0007F741 File Offset: 0x0007D941
		[o_00__("0737")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.1)]
		[Description("从绑定字段读取数据的时候发生。")]
		[Category("事件")]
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

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0007F74A File Offset: 0x0007D94A
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x0007F752 File Offset: 0x0007D952
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0738")]
		[Category("事件")]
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

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0007F75B File Offset: 0x0007D95B
		// (set) Token: 0x06001184 RID: 4484 RVA: 0x0007F763 File Offset: 0x0007D963
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0739")]
		[o_oo_oOo__(6.0)]
		[Description("输入字符时执行")]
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

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0007F76C File Offset: 0x0007D96C
		// (set) Token: 0x06001186 RID: 4486 RVA: 0x0007F774 File Offset: 0x0007D974
		[o_00__("0741")]
		[Description("压下按键时执行")]
		[O0_O0O(true)]
		[Category("事件")]
		[o_oo_oOo__(7.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0007F77D File Offset: 0x0007D97D
		// (set) Token: 0x06001188 RID: 4488 RVA: 0x0007F785 File Offset: 0x0007D985
		[Description("松开按键执行")]
		[o_00__("0741")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.0)]
		[O0_O0O(true)]
		[Category("事件")]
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

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0007F78E File Offset: 0x0007D98E
		// (set) Token: 0x0600118A RID: 4490 RVA: 0x0007F796 File Offset: 0x0007D996
		[o_00__("0743")]
		[o_oo_oOo__(9.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("鼠标进入控件后执行")]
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

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0007F79F File Offset: 0x0007D99F
		// (set) Token: 0x0600118C RID: 4492 RVA: 0x0007F7A7 File Offset: 0x0007D9A7
		[o_00__("0744")]
		[o_oo_oOo__(10.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("鼠标离开控件后执行")]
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

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x0600118D RID: 4493 RVA: 0x0007F7B0 File Offset: 0x0007D9B0
		// (set) Token: 0x0600118E RID: 4494 RVA: 0x0007F7B8 File Offset: 0x0007D9B8
		[o_00__("1320")]
		[Category("事件")]
		[o_oo_oOo__(11.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在控件上移动鼠标的时候执行")]
		[O0_O0O(true)]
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

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x0007F7C1 File Offset: 0x0007D9C1
		// (set) Token: 0x06001190 RID: 4496 RVA: 0x0007F7C9 File Offset: 0x0007D9C9
		[Description("鼠标停留在控件上的时候执行")]
		[o_00__("0745")]
		[o_oo_oOo__(12.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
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

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x0007F7D2 File Offset: 0x0007D9D2
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x0007F7DA File Offset: 0x0007D9DA
		[o_00__("0746")]
		[Category("事件")]
		[Description("按下鼠标后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(13.0)]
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

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x0007F7E3 File Offset: 0x0007D9E3
		// (set) Token: 0x06001194 RID: 4500 RVA: 0x0007F7EB File Offset: 0x0007D9EB
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(14.0)]
		[Category("事件")]
		[o_00__("0747")]
		[Description("松开鼠标后执行")]
		[O0_O0O(true)]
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

		// Token: 0x040006A0 RID: 1696
		internal Control <<EMPTY_NAME>>;

		// Token: 0x040006A1 RID: 1697
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A2 RID: 1698
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A3 RID: 1699
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A4 RID: 1700
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A5 RID: 1701
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A6 RID: 1702
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006A7 RID: 1703
		private string <<EMPTY_NAME>>;

		// Token: 0x040006A8 RID: 1704
		private Cursor <<EMPTY_NAME>>;

		// Token: 0x040006A9 RID: 1705
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AA RID: 1706
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AB RID: 1707
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AC RID: 1708
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AD RID: 1709
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AE RID: 1710
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006AF RID: 1711
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B0 RID: 1712
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B1 RID: 1713
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B2 RID: 1714
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B3 RID: 1715
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B4 RID: 1716
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B5 RID: 1717
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B6 RID: 1718
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B7 RID: 1719
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B8 RID: 1720
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006B9 RID: 1721
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006BA RID: 1722
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006BB RID: 1723
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006BC RID: 1724
		private EventString <<EMPTY_NAME>>;
	}
}
