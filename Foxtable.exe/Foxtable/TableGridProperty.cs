using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000425 RID: 1061
	[EditorBrowsable(EditorBrowsableState.Never)]
	[O000o00("Table")]
	public class TableGridProperty : PropertyBase
	{
		// Token: 0x060047B1 RID: 18353 RVA: 0x001F42B4 File Offset: 0x001F24B4
		internal TableGridProperty(ControlHolder A_0) : base(A_0)
		{
			this.O0oO_.o___0_o. = true;
			this.o._0oooO_. = true;
			this.O0O0.__. = true;
			this.O0O0._OOoO. = true;
			this.o0.0_OOO. = GridLineDirectionEnum.Both;
			this.o0.0_OOO. = SystemColors.Control;
			this.OOO0_o.OOo0. = "(default)";
			this.oO0_.O_. = Color.FloralWhite;
			this.o0__0OoO0_._. = SystemColors.ControlText;
			this.O.0OOo_OoO_. = true;
			this.OOO0o.0o_. = true;
			this.o0__0OoO0_._. = 1;
			this.O0oO_.o___0_o. = (oO_0OOO)A_0.ChildControl;
		}

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x060047B2 RID: 18354 RVA: 0x001F433D File Offset: 0x001F253D
		// (set) Token: 0x060047B3 RID: 18355 RVA: 0x001F4345 File Offset: 0x001F2545
		[o_oo_oOo__(5.1)]
		[DisplayName("整行突出")]
		[Category("外观")]
		[Description("是否突出显示选定行")]
		public bool ListMode
		{
			get
			{
				return this.O__O.oOo_.;
			}
			set
			{
				this.O__O.oOo_. = value;
			}
		}

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x060047B4 RID: 18356 RVA: 0x001F434E File Offset: 0x001F254E
		// (set) Token: 0x060047B5 RID: 18357 RVA: 0x001F435B File Offset: 0x001F255B
		[MergableProperty(false)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[o_oo_oOo__(3.0)]
		[Category("杂项")]
		[DisplayName("Tab键顺序")]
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

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x060047B6 RID: 18358 RVA: 0x001F4369 File Offset: 0x001F2569
		// (set) Token: 0x060047B7 RID: 18359 RVA: 0x001F4371 File Offset: 0x001F2571
		[Category("基本")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.9)]
		[DisplayName("类型")]
		public TableTypeEnum TableType
		{
			get
			{
				return this.O_0O0o0.O_.;
			}
			set
			{
				this.O_0O0o0.O_. = value;
				if (value == TableTypeEnum.SQLQuery)
				{
					this.OOO0o.0o_. = false;
				}
			}
		}

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x060047B8 RID: 18360 RVA: 0x001F4385 File Offset: 0x001F2585
		// (set) Token: 0x060047B9 RID: 18361 RVA: 0x001F438D File Offset: 0x001F258D
		[TypeConverter(typeof(o_0_o0))]
		[o_oo_oOo__(2.0)]
		[DisplayName("绑定表")]
		[Category("基本")]
		public string RelationTable
		{
			get
			{
				return this.O_0O0o0.O_.;
			}
			set
			{
				this.O_0O0o0.O_. = value;
				this.O0oO_.o___0_o..o0__.o0OOO0.(value);
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x060047BA RID: 18362 RVA: 0x001F43A2 File Offset: 0x001F25A2
		// (set) Token: 0x060047BB RID: 18363 RVA: 0x001F43AA File Offset: 0x001F25AA
		[TypeConverter(typeof(oOoOOOo_0O0_o))]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[DisplayName("数据源")]
		public string Connection
		{
			get
			{
				return this.oO0_.O_.;
			}
			set
			{
				this.oO0_.O_. = value;
			}
		}

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x060047BC RID: 18364 RVA: 0x001F43B3 File Offset: 0x001F25B3
		// (set) Token: 0x060047BD RID: 18365 RVA: 0x001F43BB File Offset: 0x001F25BB
		[Category("基本")]
		[Editor(typeof(o0_), typeof(UITypeEditor))]
		[DisplayName("Select语句")]
		[o_oo_oOo__(2.2)]
		public string SelectString
		{
			get
			{
				return this.O_OOO__o._0.;
			}
			set
			{
				this.O_OOO__o._0. = value;
			}
		}

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x060047BE RID: 18366 RVA: 0x001F43C4 File Offset: 0x001F25C4
		// (set) Token: 0x060047BF RID: 18367 RVA: 0x001F441A File Offset: 0x001F261A
		[DefaultValue(false)]
		[o_oo_oOo__(2.3)]
		[DisplayName("作为副本")]
		[Category("基本")]
		public bool IsCopy
		{
			get
			{
				return (Operators.CompareString(this.RelationTable, "", true) <= 0 || !OO_00oOO.Tables.get_Contains(this.RelationTable) || !OO_00oOO.Tables[this.RelationTable].IsRelation) && this.OOO0__0oo_.o00.;
			}
			set
			{
				this.OOO0__0oo_.o00. = value;
			}
		}

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x060047C0 RID: 18368 RVA: 0x001F4423 File Offset: 0x001F2623
		// (set) Token: 0x060047C1 RID: 18369 RVA: 0x001F442B File Offset: 0x001F262B
		[o_oo_oOo__(2.4)]
		[DisplayName("允许编辑")]
		[Category("基本")]
		public bool AllowEdit
		{
			get
			{
				return this.OOO0o.0o_.;
			}
			set
			{
				this.OOO0o.0o_. = value;
			}
		}

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x060047C2 RID: 18370 RVA: 0x001F4434 File Offset: 0x001F2634
		// (set) Token: 0x060047C3 RID: 18371 RVA: 0x001F443C File Offset: 0x001F263C
		[Description("是否启动单击列标题自动排序的功能")]
		[DisplayName("允许单击排序")]
		[Category("杂项")]
		[o_oo_oOo__(2.5)]
		public bool AllowClickSort
		{
			get
			{
				return this.o0O.OoOooo.;
			}
			set
			{
				this.o0O.OoOooo. = value;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x060047C4 RID: 18372 RVA: 0x001F4445 File Offset: 0x001F2645
		// (set) Token: 0x060047C5 RID: 18373 RVA: 0x001F444D File Offset: 0x001F264D
		[Category("基本")]
		[o_oo_oOo__(5.0)]
		[DisplayName("显示列")]
		[MergableProperty(false)]
		[Editor(typeof(oo_), typeof(UITypeEditor))]
		[Description("批量设置要显示的列及其列宽，例如：日期|90|产品|120|客户|120|数量|60。")]
		public string ColumnList
		{
			get
			{
				return this.oO0.0o0_oOO.;
			}
			set
			{
				this.oO0.0o0_oOO. = value;
			}
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x060047C6 RID: 18374 RVA: 0x001F4456 File Offset: 0x001F2656
		// (set) Token: 0x060047C7 RID: 18375 RVA: 0x001F445E File Offset: 0x001F265E
		[Category("外观")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return this.OOO0_o.OOo0.;
			}
			set
			{
				this.OOO0_o.OOo0. = value;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x060047C8 RID: 18376 RVA: 0x001F4467 File Offset: 0x001F2667
		// (set) Token: 0x060047C9 RID: 18377 RVA: 0x001F4479 File Offset: 0x001F2679
		[DisplayName("字体")]
		[Category("外观")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x060047CA RID: 18378 RVA: 0x001F4496 File Offset: 0x001F2696
		// (set) Token: 0x060047CB RID: 18379 RVA: 0x001F449E File Offset: 0x001F269E
		[DisplayName("显示行号列")]
		[Category("外观")]
		[o_oo_oOo__(2.0)]
		public bool RowHeaderVisible
		{
			get
			{
				return this.O0O0._OOoO.;
			}
			set
			{
				this.O0O0._OOoO. = value;
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x060047CC RID: 18380 RVA: 0x001F44A7 File Offset: 0x001F26A7
		// (set) Token: 0x060047CD RID: 18381 RVA: 0x001F44AF File Offset: 0x001F26AF
		[DisplayName("显示复选框")]
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		public bool ShowCheckBox
		{
			get
			{
				return this.o0O_Oo.O.;
			}
			set
			{
				this.o0O_Oo.O. = value;
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x060047CE RID: 18382 RVA: 0x001F44B8 File Offset: 0x001F26B8
		// (set) Token: 0x060047CF RID: 18383 RVA: 0x001F44C0 File Offset: 0x001F26C0
		[Category("外观")]
		[DisplayName("网格线方向")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(0)]
		public GridLineDirectionEnum GridLineDirection
		{
			get
			{
				return this.o0.0_OOO.;
			}
			set
			{
				this.o0.0_OOO. = value;
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x060047D0 RID: 18384 RVA: 0x001F44C9 File Offset: 0x001F26C9
		// (set) Token: 0x060047D1 RID: 18385 RVA: 0x001F44D1 File Offset: 0x001F26D1
		[DisplayName("网格线颜色")]
		[o_oo_oOo__(5.0)]
		[Category("外观")]
		public Color GridColor
		{
			get
			{
				return this.o0.0_OOO.;
			}
			set
			{
				this.o0.0_OOO. = value;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x060047D2 RID: 18386 RVA: 0x001F44DA File Offset: 0x001F26DA
		// (set) Token: 0x060047D3 RID: 18387 RVA: 0x001F44E2 File Offset: 0x001F26E2
		[o_oo_oOo__(5.01)]
		[DisplayName("网格线宽度")]
		[DefaultValue(1)]
		[Category("外观")]
		public int BorderWidth
		{
			get
			{
				return this.o0__0OoO0_._.;
			}
			set
			{
				this.o0__0OoO0_._. = value;
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x060047D4 RID: 18388 RVA: 0x001F44EB File Offset: 0x001F26EB
		// (set) Token: 0x060047D5 RID: 18389 RVA: 0x001F44F3 File Offset: 0x001F26F3
		[Category("外观")]
		[o_oo_oOo__(5.11)]
		[Description("是否显示焦点框")]
		[DisplayName("显示焦点框")]
		public bool FocusRect
		{
			get
			{
				return this.O.0OOo_OoO_.;
			}
			set
			{
				this.O.0OOo_OoO_. = value;
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x060047D6 RID: 18390 RVA: 0x001F44FC File Offset: 0x001F26FC
		// (set) Token: 0x060047D7 RID: 18391 RVA: 0x001F4504 File Offset: 0x001F2704
		[o_oo_oOo__(6.0)]
		[Category("外观")]
		[DisplayName("选定行背景颜色")]
		[Description("列表模式下的选定行背景颜色。")]
		public Color CurrentRowBackColor
		{
			get
			{
				return this.oO0_.O_.;
			}
			set
			{
				this.oO0_.O_. = value;
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x060047D8 RID: 18392 RVA: 0x001F450D File Offset: 0x001F270D
		// (set) Token: 0x060047D9 RID: 18393 RVA: 0x001F4515 File Offset: 0x001F2715
		[Description("列表模式下的选定行字体颜色。")]
		[o_oo_oOo__(7.0)]
		[DisplayName("选定行字体颜色")]
		[Category("外观")]
		public Color CurrentRowForeColor
		{
			get
			{
				return this.o0__0OoO0_._.;
			}
			set
			{
				this.o0__0OoO0_._. = value;
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x060047DA RID: 18394 RVA: 0x001F451E File Offset: 0x001F271E
		// (set) Token: 0x060047DB RID: 18395 RVA: 0x001F4526 File Offset: 0x001F2726
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[Category("杂项")]
		[DisplayName("可见")]
		[DefaultValue(true)]
		public bool Visible
		{
			get
			{
				return this.O0oO_.o___0_o.;
			}
			set
			{
				this.O0oO_.o___0_o. = value;
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x060047DC RID: 18396 RVA: 0x001F452F File Offset: 0x001F272F
		// (set) Token: 0x060047DD RID: 18397 RVA: 0x001F453C File Offset: 0x001F273C
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("左")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x060047DE RID: 18398 RVA: 0x001F454A File Offset: 0x001F274A
		// (set) Token: 0x060047DF RID: 18399 RVA: 0x001F4557 File Offset: 0x001F2757
		[DisplayName("上")]
		[o_oo_oOo__(2.0)]
		[Category("位置")]
		[MergableProperty(true)]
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

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x060047E0 RID: 18400 RVA: 0x001F4565 File Offset: 0x001F2765
		// (set) Token: 0x060047E1 RID: 18401 RVA: 0x001F4572 File Offset: 0x001F2772
		[o_oo_oOo__(3.0)]
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("宽")]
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

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x060047E2 RID: 18402 RVA: 0x001F458D File Offset: 0x001F278D
		// (set) Token: 0x060047E3 RID: 18403 RVA: 0x001F459A File Offset: 0x001F279A
		[MergableProperty(true)]
		[DisplayName("高")]
		[Category("位置")]
		[o_oo_oOo__(4.0)]
		public int Height
		{
			get
			{
				return this.o0_oOo_._0O..Height;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedHeight)
				{
					this.o0_oOo_._0O..Height = value;
				}
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x060047E4 RID: 18404 RVA: 0x001F45B5 File Offset: 0x001F27B5
		// (set) Token: 0x060047E5 RID: 18405 RVA: 0x001F45C2 File Offset: 0x001F27C2
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("锚定")]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[Category("位置")]
		[DefaultValue(5)]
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

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x060047E6 RID: 18406 RVA: 0x001F45D0 File Offset: 0x001F27D0
		// (set) Token: 0x060047E7 RID: 18407 RVA: 0x001F45DD File Offset: 0x001F27DD
		[o_oo_oOo__(5.1)]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("停靠")]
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

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x060047E8 RID: 18408 RVA: 0x001F45EB File Offset: 0x001F27EB
		// (set) Token: 0x060047E9 RID: 18409 RVA: 0x001F45F3 File Offset: 0x001F27F3
		[Description("打印窗口时是否打印此控件。")]
		[o_oo_oOo__(10.0)]
		[MergableProperty(true)]
		[Category("输出")]
		[DisplayName("允许打印")]
		[DefaultValue(true)]
		public bool Printable
		{
			get
			{
				return this.o._0oooO_.;
			}
			set
			{
				this.o._0oooO_. = value;
			}
		}

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x060047EA RID: 18410 RVA: 0x001F45FC File Offset: 0x001F27FC
		// (set) Token: 0x060047EB RID: 18411 RVA: 0x001F4604 File Offset: 0x001F2804
		[o_oo_oOo__(10.1)]
		[Description("打印时是否从此控件开始另起一页。")]
		[DisplayName("另起一页")]
		[DefaultValue(false)]
		[Category("输出")]
		[MergableProperty(true)]
		public bool NewPage
		{
			get
			{
				return this.o.o_oO0O.;
			}
			set
			{
				this.o.o_oO0O. = value;
			}
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x060047EC RID: 18412 RVA: 0x001F460D File Offset: 0x001F280D
		// (set) Token: 0x060047ED RID: 18413 RVA: 0x001F4615 File Offset: 0x001F2815
		[DisplayName("最少行数")]
		[Description("设置最少行数，不够自动补空行。")]
		[o_oo_oOo__(12.0)]
		[DefaultValue(0)]
		[Category("输出")]
		[MergableProperty(true)]
		public int MinRows
		{
			get
			{
				return this.o_o.0__oO.;
			}
			set
			{
				this.o_o.0__oO. = value;
			}
		}

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x060047EE RID: 18414 RVA: 0x001F461E File Offset: 0x001F281E
		// (set) Token: 0x060047EF RID: 18415 RVA: 0x001F4626 File Offset: 0x001F2826
		[Description("设置每页最大打印行数，如果设为0，则不限制。")]
		[MergableProperty(true)]
		[o_oo_oOo__(12.1)]
		[DefaultValue(0)]
		[Category("输出")]
		[DisplayName("最大行数")]
		public int MaxRows
		{
			get
			{
				return this.o._0oooO_.;
			}
			set
			{
				this.o._0oooO_. = value;
			}
		}

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x060047F0 RID: 18416 RVA: 0x001F462F File Offset: 0x001F282F
		// (set) Token: 0x060047F1 RID: 18417 RVA: 0x001F4637 File Offset: 0x001F2837
		[o_oo_oOo__(13.0)]
		[Category("输出")]
		[MergableProperty(true)]
		[DisplayName("打印行号")]
		public bool PrintRowNumber
		{
			get
			{
				return this.O0O0.__.;
			}
			set
			{
				this.O0O0.__. = value;
			}
		}

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x060047F2 RID: 18418 RVA: 0x001F4640 File Offset: 0x001F2840
		// (set) Token: 0x060047F3 RID: 18419 RVA: 0x001F4648 File Offset: 0x001F2848
		[DefaultValue(false)]
		[o_oo_oOo__(4.001)]
		[Category("杂项")]
		[MergableProperty(true)]
		[DisplayName("最顶层")]
		[Description("设置控件是否位于其它控件之上。")]
		public bool TopMost
		{
			get
			{
				return this.o0_OOo._.;
			}
			set
			{
				this.o0_OOo._. = value;
				if (value)
				{
					this.BackMost = false;
					base.Holder.BringToFront();
				}
			}
		}

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x060047F4 RID: 18420 RVA: 0x001F4666 File Offset: 0x001F2866
		// (set) Token: 0x060047F5 RID: 18421 RVA: 0x001F466E File Offset: 0x001F286E
		[o_oo_oOo__(4.002)]
		[Category("杂项")]
		[MergableProperty(true)]
		[DisplayName("最底层")]
		[Description("设置控件是否位于其它控件之下。")]
		[DefaultValue(false)]
		public bool BackMost
		{
			get
			{
				return this.OOo0o_00O.0.;
			}
			set
			{
				this.OOo0o_00O.0. = value;
				if (value)
				{
					this.TopMost = false;
					base.Holder.SendToBack();
				}
			}
		}

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x060047F6 RID: 18422 RVA: 0x001F468C File Offset: 0x001F288C
		// (set) Token: 0x060047F7 RID: 18423 RVA: 0x001F4694 File Offset: 0x001F2894
		[Description("进入单元格，准备编辑的时候执行。")]
		[o_00__("0605")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[O0_O0O(true)]
		public EventString PrepareEdit
		{
			get
			{
				return this.o_o.0__oO.;
			}
			set
			{
				this.o_o.0__oO. = value;
			}
		}

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x060047F8 RID: 18424 RVA: 0x001F469D File Offset: 0x001F289D
		// (set) Token: 0x060047F9 RID: 18425 RVA: 0x001F46A5 File Offset: 0x001F28A5
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0615")]
		[Category("A.编辑")]
		[Description("真正有了编辑单元格动作的时候执行，例如用户通过键盘输入内容，或者用鼠标单击了下拉按钮。")]
		[o_oo_oOo__(2.0)]
		[O0_O0O(true)]
		public EventString StartEdit
		{
			get
			{
				return this.OoO._0o_OOO_.;
			}
			set
			{
				this.OoO._0o_OOO_. = value;
			}
		}

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x060047FA RID: 18426 RVA: 0x001F46AE File Offset: 0x001F28AE
		// (set) Token: 0x060047FB RID: 18427 RVA: 0x001F46B6 File Offset: 0x001F28B6
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Browsable(false)]
		[O0_O0O(true)]
		[Description("单元格真正进入编辑状态之前执行，此时编辑框(Editor)已经初始化，可以设置其属性。")]
		[Category("A.编辑")]
		[o_oo_oOo__(2.1)]
		public EventString SetupEditor
		{
			get
			{
				return this.O_OOO__o._0.;
			}
			set
			{
				this.O_OOO__o._0. = value;
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x060047FC RID: 18428 RVA: 0x001F46BF File Offset: 0x001F28BF
		// (set) Token: 0x060047FD RID: 18429 RVA: 0x001F46C7 File Offset: 0x001F28C7
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("A.编辑")]
		[Description("结束编辑单元格前执行，通常用于验证输入的内容。")]
		[o_oo_oOo__(3.0)]
		[o_00__("0617")]
		[O0_O0O(true)]
		public EventString ValidateEdit
		{
			get
			{
				return this.OOO0_o.OOo0.;
			}
			set
			{
				this.OOO0_o.OOo0. = value;
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x060047FE RID: 18430 RVA: 0x001F46D0 File Offset: 0x001F28D0
		// (set) Token: 0x060047FF RID: 18431 RVA: 0x001F46D8 File Offset: 0x001F28D8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("A.编辑")]
		[o_00__("0616")]
		[Description("结束编辑单元格后执行，通常用于执行一些特定的操作和计算。")]
		[o_oo_oOo__(4.0)]
		[O0_O0O(true)]
		public EventString AfterEdit
		{
			get
			{
				return this.o_0oo00oO.00_.;
			}
			set
			{
				this.o_0oo00oO.00_. = value;
			}
		}

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06004800 RID: 18432 RVA: 0x001F46E1 File Offset: 0x001F28E1
		// (set) Token: 0x06004801 RID: 18433 RVA: 0x001F46E9 File Offset: 0x001F28E9
		[Category("A.编辑")]
		[o_00__("0619")]
		[Description("编辑框中内容发生变化时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.1)]
		[O0_O0O(true)]
		public EventString ChangeEdit
		{
			get
			{
				return this.o.o0__oOO.;
			}
			set
			{
				this.o.o0__oOO. = value;
			}
		}

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06004802 RID: 18434 RVA: 0x001F46F2 File Offset: 0x001F28F2
		// (set) Token: 0x06004803 RID: 18435 RVA: 0x001F46FA File Offset: 0x001F28FA
		[o_00__("0620")]
		[Category("A.编辑")]
		[Description("在编辑框(Editor)输入一字符键时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.2)]
		[O0_O0O(true)]
		public EventString KeyPressEdit
		{
			get
			{
				return this.OOo0o0.o0_.;
			}
			set
			{
				this.OOo0o0.o0_. = value;
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06004804 RID: 18436 RVA: 0x001F4703 File Offset: 0x001F2903
		// (set) Token: 0x06004805 RID: 18437 RVA: 0x001F470B File Offset: 0x001F290B
		[o_00__("0622")]
		[Category("A.编辑")]
		[Description("在编辑状态时，按下一按键时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.3)]
		[O0_O0O(true)]
		public EventString KeyDownEdit
		{
			get
			{
				return this.O.0OOo_OoO_.;
			}
			set
			{
				this.O.0OOo_OoO_. = value;
			}
		}

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06004806 RID: 18438 RVA: 0x001F4714 File Offset: 0x001F2914
		// (set) Token: 0x06004807 RID: 18439 RVA: 0x001F471C File Offset: 0x001F291C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0623")]
		[Category("A.编辑")]
		[Description("在编辑状态时，松开一按键时执行。")]
		[o_oo_oOo__(4.4)]
		[O0_O0O(true)]
		public EventString KeyUpEdit
		{
			get
			{
				return this.o0O0o.0Oo_0.;
			}
			set
			{
				this.o0O0o.0Oo_0. = value;
			}
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06004808 RID: 18440 RVA: 0x001F4725 File Offset: 0x001F2925
		// (set) Token: 0x06004809 RID: 18441 RVA: 0x001F472D File Offset: 0x001F292D
		[o_00__("0642")]
		[Description("单击单元格按钮后执行。")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.5)]
		[O0_O0O(true)]
		public EventString CellButtonClick
		{
			get
			{
				return this.O0oooOOoOO_._.;
			}
			set
			{
				this.O0oooOOoOO_._. = value;
			}
		}

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x0600480A RID: 18442 RVA: 0x001F4736 File Offset: 0x001F2936
		// (set) Token: 0x0600480B RID: 18443 RVA: 0x001F473E File Offset: 0x001F293E
		[o_00__("0624")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[DisplayName("DataColChanging")]
		[Description("某一列的内容变化前执行，通常用户验证该列内容。")]
		[Category("B.数据")]
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
		public EventString DataColChanging
		{
			get
			{
				return this.o.o_O0_ooO.;
			}
			set
			{
				this.o.o_O0_ooO. = value;
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600480C RID: 18444 RVA: 0x001F4747 File Offset: 0x001F2947
		// (set) Token: 0x0600480D RID: 18445 RVA: 0x001F474F File Offset: 0x001F294F
		[o_00__("0625")]
		[Category("B.数据")]
		[Description("某一列的内容变化后执行，通常用于执行一些特定的操作和计算。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[DisplayName("DataColChanged")]
		[o_oo_oOo__(6.0)]
		[O0_O0O(true)]
		public EventString DataColChanged
		{
			get
			{
				return this.o0o0Oo.o.;
			}
			set
			{
				this.o0o0Oo.o. = value;
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600480E RID: 18446 RVA: 0x001F4758 File Offset: 0x001F2958
		// (set) Token: 0x0600480F RID: 18447 RVA: 0x001F4760 File Offset: 0x001F2960
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0628")]
		[Description("保存某一行之前执行，通常用于对数据进行保存前的验证！。")]
		[Category("B.数据")]
		[o_oo_oOo__(6.1)]
		[O0_O0O(true)]
		public EventString BeforeSaveDataRow
		{
			get
			{
				return this.O_Oo._.;
			}
			set
			{
				this.O_Oo._. = value;
			}
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06004810 RID: 18448 RVA: 0x001F4769 File Offset: 0x001F2969
		// (set) Token: 0x06004811 RID: 18449 RVA: 0x001F4771 File Offset: 0x001F2971
		[Category("B.数据")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("保存某一行之后执行，通常用于对数据进行保存前的验证！。")]
		[o_00__("3755")]
		[o_oo_oOo__(6.1)]
		[O0_O0O(true)]
		public EventString AfterSaveDataRow
		{
			get
			{
				return this.oO_O_O_oOo.0_.;
			}
			set
			{
				this.oO_O_O_oOo.0_. = value;
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06004812 RID: 18450 RVA: 0x001F477A File Offset: 0x001F297A
		// (set) Token: 0x06004813 RID: 18451 RVA: 0x001F4782 File Offset: 0x001F2982
		[Category("C.增加行")]
		[o_00__("0629")]
		[Description("增加行之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.1)]
		[O0_O0O(true)]
		public EventString BeforeAddDataRow
		{
			get
			{
				return this.ooo.Oo0.;
			}
			set
			{
				this.ooo.Oo0. = value;
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06004814 RID: 18452 RVA: 0x001F478B File Offset: 0x001F298B
		// (set) Token: 0x06004815 RID: 18453 RVA: 0x001F4793 File Offset: 0x001F2993
		[o_00__("0630")]
		[Category("C.增加行")]
		[Description("增加一行时执行，此时DataRow还处于孤立状态，并未真正增加到DataTable中。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(9.0)]
		[O0_O0O(true)]
		public EventString DataRowAdding
		{
			get
			{
				return this.OO.O0o.;
			}
			set
			{
				this.OO.O0o. = value;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06004816 RID: 18454 RVA: 0x001F479C File Offset: 0x001F299C
		// (set) Token: 0x06004817 RID: 18455 RVA: 0x001F47A4 File Offset: 0x001F29A4
		[o_00__("0631")]
		[Category("C.增加行")]
		[Description("增加一行后执行，此时DataRow已经真正增加到DataTable中。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(10.0)]
		[O0_O0O(true)]
		public EventString DataRowAdded
		{
			get
			{
				return this.o__oO00_00O.O.;
			}
			set
			{
				this.o__oO00_00O.O. = value;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06004818 RID: 18456 RVA: 0x001F47AD File Offset: 0x001F29AD
		// (set) Token: 0x06004819 RID: 18457 RVA: 0x001F47B5 File Offset: 0x001F29B5
		[o_00__("0632")]
		[Category("D.删除行")]
		[Description("删除行之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(10.1)]
		[O0_O0O(true)]
		public EventString BeforeDeleteDataRow
		{
			get
			{
				return this.o0_oOO_0o_.oOO.;
			}
			set
			{
				this.o0_oOO_0o_.oOO. = value;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x0600481A RID: 18458 RVA: 0x001F47BE File Offset: 0x001F29BE
		// (set) Token: 0x0600481B RID: 18459 RVA: 0x001F47C6 File Offset: 0x001F29C6
		[o_00__("0633")]
		[Category("D.删除行")]
		[Description("删除某一行时执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(11.0)]
		[O0_O0O(true)]
		public EventString DataRowDeleting
		{
			get
			{
				return this.O._oo_.;
			}
			set
			{
				this.O._oo_. = value;
			}
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x0600481C RID: 18460 RVA: 0x001F47CF File Offset: 0x001F29CF
		// (set) Token: 0x0600481D RID: 18461 RVA: 0x001F47D7 File Offset: 0x001F29D7
		[o_00__("0634")]
		[Category("D.删除行")]
		[Description("删除某一行之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(12.0)]
		[O0_O0O(true)]
		public EventString DataRowDeleted
		{
			get
			{
				return this.oO.O__00.;
			}
			set
			{
				this.oO.O__00. = value;
			}
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600481E RID: 18462 RVA: 0x001F47E0 File Offset: 0x001F29E0
		// (set) Token: 0x0600481F RID: 18463 RVA: 0x001F47E8 File Offset: 0x001F29E8
		[Description("行的锁定状态发生变化之前执行。")]
		[Category("E.锁定行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(13.0)]
		[o_00__("0635")]
		[O0_O0O(true)]
		public EventString DataRowLockedChanging
		{
			get
			{
				return this.O_o.o_.;
			}
			set
			{
				this.O_o.o_. = value;
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06004820 RID: 18464 RVA: 0x001F47F1 File Offset: 0x001F29F1
		// (set) Token: 0x06004821 RID: 18465 RVA: 0x001F47F9 File Offset: 0x001F29F9
		[Description("行的锁定状态发生变化之后执行。")]
		[o_00__("0636")]
		[Category("E.锁定行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(14.0)]
		[O0_O0O(true)]
		public EventString DataRowLockedChanged
		{
			get
			{
				return this.o.__oo_OO_.;
			}
			set
			{
				this.o.__oo_OO_. = value;
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06004822 RID: 18466 RVA: 0x001F4802 File Offset: 0x001F2A02
		// (set) Token: 0x06004823 RID: 18467 RVA: 0x001F480A File Offset: 0x001F2A0A
		[Description("选择不同记录后执行，也就是Current属性发生变化后执行。")]
		[o_00__("0641")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[o_oo_oOo__(14.0)]
		[O0_O0O(true)]
		public EventString CurrentChanged
		{
			get
			{
				return this.O0.oo_OoOoO.;
			}
			set
			{
				this.O0.oo_OoOoO. = value;
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x06004824 RID: 18468 RVA: 0x001F4813 File Offset: 0x001F2A13
		// (set) Token: 0x06004825 RID: 18469 RVA: 0x001F481B File Offset: 0x001F2A1B
		[o_00__("0640")]
		[Category("F.选择")]
		[Description("选择不同行后执行，也就是Position属性发生变化后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(15.0)]
		[O0_O0O(true)]
		public EventString PositionChanged
		{
			get
			{
				return this.oo00OO_._.;
			}
			set
			{
				this.oo00OO_._. = value;
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06004826 RID: 18470 RVA: 0x001F4824 File Offset: 0x001F2A24
		// (set) Token: 0x06004827 RID: 18471 RVA: 0x001F482C File Offset: 0x001F2A2C
		[Description("选择不同的单元格前执行，也就是表的RowSel、ColSel属性发生变化前执行。")]
		[o_00__("0644")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[o_oo_oOo__(16.0)]
		[O0_O0O(true)]
		public EventString BeforeSelChange
		{
			get
			{
				return this.O_0__o_.__.;
			}
			set
			{
				this.O_0__o_.__. = value;
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06004828 RID: 18472 RVA: 0x001F4835 File Offset: 0x001F2A35
		// (set) Token: 0x06004829 RID: 18473 RVA: 0x001F483D File Offset: 0x001F2A3D
		[o_00__("0645")]
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
		[o_oo_oOo__(16.1)]
		[O0_O0O(true)]
		public EventString AfterSelChange
		{
			get
			{
				return this.o_Oo.0_000.;
			}
			set
			{
				this.o_Oo.0_000. = value;
			}
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x0600482A RID: 18474 RVA: 0x001F4846 File Offset: 0x001F2A46
		// (set) Token: 0x0600482B RID: 18475 RVA: 0x001F484E File Offset: 0x001F2A4E
		[o_00__("0646")]
		[Category("F.选择")]
		[Description("选择不同的区域前执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(17.0)]
		[O0_O0O(true)]
		public EventString BeforeSelRangeChange
		{
			get
			{
				return this.OO.OO_.;
			}
			set
			{
				this.OO.OO_. = value;
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x0600482C RID: 18476 RVA: 0x001F4857 File Offset: 0x001F2A57
		// (set) Token: 0x0600482D RID: 18477 RVA: 0x001F485F File Offset: 0x001F2A5F
		[o_00__("0647")]
		[Category("F.选择")]
		[Description("选择不同的区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(17.1)]
		[O0_O0O(true)]
		public EventString AfterSelRangeChange
		{
			get
			{
				return this.o.O0_O0o0o.;
			}
			set
			{
				this.o.O0_O0o0o. = value;
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x0600482E RID: 18478 RVA: 0x001F4868 File Offset: 0x001F2A68
		// (set) Token: 0x0600482F RID: 18479 RVA: 0x001F4870 File Offset: 0x001F2A70
		[o_00__("1639")]
		[Category("G.复选")]
		[Description("修改行复选框状态前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(19.0)]
		[O0_O0O(true)]
		public EventString BeforeCheckRow
		{
			get
			{
				return this.Oo0.oOoO.;
			}
			set
			{
				this.Oo0.oOoO. = value;
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06004830 RID: 18480 RVA: 0x001F4879 File Offset: 0x001F2A79
		// (set) Token: 0x06004831 RID: 18481 RVA: 0x001F4881 File Offset: 0x001F2A81
		[o_00__("1640")]
		[Category("G.复选")]
		[Description("修改行复选框状态后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(19.1)]
		[O0_O0O(true)]
		public EventString AfterCheckRow
		{
			get
			{
				return this.O0._0oO0OO__.;
			}
			set
			{
				this.O0._0oO0OO__. = value;
			}
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06004832 RID: 18482 RVA: 0x001F488A File Offset: 0x001F2A8A
		// (set) Token: 0x06004833 RID: 18483 RVA: 0x001F4892 File Offset: 0x001F2A92
		[o_00__("1847")]
		[Category("H.调整")]
		[Description("移动行后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(18.0)]
		[O0_O0O(true)]
		public EventString AfterMoveRow
		{
			get
			{
				return this.o.OO00_o0oOo.;
			}
			set
			{
				this.o.OO00_o0oOo. = value;
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06004834 RID: 18484 RVA: 0x001F489B File Offset: 0x001F2A9B
		// (set) Token: 0x06004835 RID: 18485 RVA: 0x001F48A3 File Offset: 0x001F2AA3
		[o_00__("2271")]
		[Category("H.调整")]
		[Description("移动行前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(17.9)]
		[O0_O0O(true)]
		public EventString BeforeMoveRow
		{
			get
			{
				return this.o0OO0_.oOo__.;
			}
			set
			{
				this.o0OO0_.oOo__. = value;
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06004836 RID: 18486 RVA: 0x001F48AC File Offset: 0x001F2AAC
		// (set) Token: 0x06004837 RID: 18487 RVA: 0x001F48B4 File Offset: 0x001F2AB4
		[Description("拖动列之前发生。")]
		[Category("H.调整")]
		[o_00__("0648")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(19.0)]
		[O0_O0O(true)]
		public EventString BeforeDragColumn
		{
			get
			{
				return this.o.o_0oo.;
			}
			set
			{
				this.o.o_0oo. = value;
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06004838 RID: 18488 RVA: 0x001F48BD File Offset: 0x001F2ABD
		// (set) Token: 0x06004839 RID: 18489 RVA: 0x001F48C5 File Offset: 0x001F2AC5
		[o_00__("0649")]
		[Description("拖动列之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
		[o_oo_oOo__(20.0)]
		[O0_O0O(true)]
		public EventString AfterDragColumn
		{
			get
			{
				return this.O0_0__o.O.;
			}
			set
			{
				this.O0_0__o.O. = value;
			}
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x0600483A RID: 18490 RVA: 0x001F48CE File Offset: 0x001F2ACE
		// (set) Token: 0x0600483B RID: 18491 RVA: 0x001F48D6 File Offset: 0x001F2AD6
		[o_00__("0650")]
		[Description("调整冻结区之前发生。")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(21.0)]
		[O0_O0O(true)]
		public EventString BeforeFreezeColumn
		{
			get
			{
				return this.oOO0_0o.0.;
			}
			set
			{
				this.oOO0_0o.0. = value;
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x0600483C RID: 18492 RVA: 0x001F48DF File Offset: 0x001F2ADF
		// (set) Token: 0x0600483D RID: 18493 RVA: 0x001F48E7 File Offset: 0x001F2AE7
		[o_00__("0651")]
		[Category("H.调整")]
		[Description("调整冻结区之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(22.0)]
		[O0_O0O(true)]
		public EventString AfterFreezeColumn
		{
			get
			{
				return this.OooOo.__ooO.;
			}
			set
			{
				this.OooOo.__ooO. = value;
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x0600483E RID: 18494 RVA: 0x001F48F0 File Offset: 0x001F2AF0
		// (set) Token: 0x0600483F RID: 18495 RVA: 0x001F48F8 File Offset: 0x001F2AF8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0652")]
		[Category("H.调整")]
		[Description("调整列宽之前发生。")]
		[o_oo_oOo__(23.0)]
		[O0_O0O(true)]
		public EventString BeforeResizeColumn
		{
			get
			{
				return this.o0O000O.Oo0.;
			}
			set
			{
				this.o0O000O.Oo0. = value;
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x06004840 RID: 18496 RVA: 0x001F4901 File Offset: 0x001F2B01
		// (set) Token: 0x06004841 RID: 18497 RVA: 0x001F4909 File Offset: 0x001F2B09
		[o_00__("0653")]
		[Category("H.调整")]
		[Description("调整列宽之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(24.0)]
		[O0_O0O(true)]
		public EventString AfterResizeColumn
		{
			get
			{
				return this.O00.O___0O.;
			}
			set
			{
				this.O00.O___0O. = value;
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06004842 RID: 18498 RVA: 0x001F4912 File Offset: 0x001F2B12
		// (set) Token: 0x06004843 RID: 18499 RVA: 0x001F491A File Offset: 0x001F2B1A
		[o_00__("0654")]
		[Category("H.调整")]
		[Description("调整行高之前发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(25.0)]
		[O0_O0O(true)]
		public EventString BeforeResizeRow
		{
			get
			{
				return this.o_O_.0O.;
			}
			set
			{
				this.o_O_.0O. = value;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06004844 RID: 18500 RVA: 0x001F4923 File Offset: 0x001F2B23
		// (set) Token: 0x06004845 RID: 18501 RVA: 0x001F492B File Offset: 0x001F2B2B
		[Description("调整行高之后发生。")]
		[Category("H.调整")]
		[o_00__("0655")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(26.0)]
		[O0_O0O(true)]
		public EventString AfterResizeRow
		{
			get
			{
				return this.O00O.0_0__o.;
			}
			set
			{
				this.O00O.0_0__o. = value;
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06004846 RID: 18502 RVA: 0x001F4934 File Offset: 0x001F2B34
		// (set) Token: 0x06004847 RID: 18503 RVA: 0x001F493C File Offset: 0x001F2B3C
		[o_00__("0656")]
		[Description("绘制某一单元格的时候执行，该事件执行非常频繁，对性能影响极大，代码必需简洁高效,不能有耗时的计算和操作。")]
		[Category("I.绘制")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(28.0)]
		[O0_O0O(true)]
		public EventString DrawCell
		{
			get
			{
				return this.o0O_o_o0.o_0_o.;
			}
			set
			{
				this.o0O_o_o0.o_0_o. = value;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06004848 RID: 18504 RVA: 0x001F4945 File Offset: 0x001F2B45
		// (set) Token: 0x06004849 RID: 18505 RVA: 0x001F494D File Offset: 0x001F2B4D
		[o_00__("1952")]
		[Category("I.绘制")]
		[Description("绘制某一行之前执行，通常用于动态设置行高。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(28.1)]
		[O0_O0O(true)]
		public EventString BeforeDrawRow
		{
			get
			{
				return this.OOo0.0oO0OOO.;
			}
			set
			{
				this.OOo0.0oO0OOO. = value;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x0600484A RID: 18506 RVA: 0x001F4956 File Offset: 0x001F2B56
		// (set) Token: 0x0600484B RID: 18507 RVA: 0x001F495E File Offset: 0x001F2B5E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2057")]
		[Category("J.加载")]
		[Description("重新加载数据之前执行。")]
		[o_oo_oOo__(29.0)]
		[O0_O0O(true)]
		public EventString BeforeLoad
		{
			get
			{
				return this.oOO.oOoO.;
			}
			set
			{
				this.oOO.oOoO. = value;
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x0600484C RID: 18508 RVA: 0x001F4967 File Offset: 0x001F2B67
		// (set) Token: 0x0600484D RID: 18509 RVA: 0x001F496F File Offset: 0x001F2B6F
		[o_00__("2058")]
		[Category("J.加载")]
		[Description("重新加载数据之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(30.0)]
		[O0_O0O(true)]
		public EventString AfterLoad
		{
			get
			{
				return this.OO.00o0.;
			}
			set
			{
				this.OO.00o0. = value;
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x0600484E RID: 18510 RVA: 0x001F4978 File Offset: 0x001F2B78
		// (set) Token: 0x0600484F RID: 18511 RVA: 0x001F4980 File Offset: 0x001F2B80
		[o_00__("2059")]
		[Category("K.筛选")]
		[Description("筛选数据之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(31.0)]
		[O0_O0O(true)]
		public EventString BeforeFilter
		{
			get
			{
				return this.o_o_o_.oO000.;
			}
			set
			{
				this.o_o_o_.oO000. = value;
			}
		}

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06004850 RID: 18512 RVA: 0x001F4989 File Offset: 0x001F2B89
		// (set) Token: 0x06004851 RID: 18513 RVA: 0x001F4991 File Offset: 0x001F2B91
		[o_00__("2060")]
		[Category("K.筛选")]
		[Description("筛选数据之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(32.0)]
		[O0_O0O(true)]
		public EventString AfterFilter
		{
			get
			{
				return this.oO_00.oo.;
			}
			set
			{
				this.oO_00.oo. = value;
			}
		}

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06004852 RID: 18514 RVA: 0x001F499A File Offset: 0x001F2B9A
		// (set) Token: 0x06004853 RID: 18515 RVA: 0x001F49A2 File Offset: 0x001F2BA2
		[o_00__("2061")]
		[Category("L.排序")]
		[Description("数据排序之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(33.0)]
		[O0_O0O(true)]
		public EventString BeforeSort
		{
			get
			{
				return this.O0.o0_ooO0O0.;
			}
			set
			{
				this.O0.o0_ooO0O0. = value;
			}
		}

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06004854 RID: 18516 RVA: 0x001F49AB File Offset: 0x001F2BAB
		// (set) Token: 0x06004855 RID: 18517 RVA: 0x001F49B3 File Offset: 0x001F2BB3
		[o_00__("2062")]
		[Category("L.排序")]
		[Description("数据排序之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(34.0)]
		[O0_O0O(true)]
		public EventString AfterSort
		{
			get
			{
				return this.oo0_.0_0OOO.;
			}
			set
			{
				this.oo0_.0_0OOO. = value;
			}
		}

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06004856 RID: 18518 RVA: 0x001F49BC File Offset: 0x001F2BBC
		// (set) Token: 0x06004857 RID: 18519 RVA: 0x001F49C4 File Offset: 0x001F2BC4
		[o_00__("1499")]
		[Category("M.鼠标与键盘")]
		[Description("双击单元格后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(37.0)]
		[O0_O0O(true)]
		public EventString DoubleClick
		{
			get
			{
				return this.o.oO0OOO0o.;
			}
			set
			{
				this.o.oO0OOO0o. = value;
			}
		}

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06004858 RID: 18520 RVA: 0x001F49CD File Offset: 0x001F2BCD
		// (set) Token: 0x06004859 RID: 18521 RVA: 0x001F49D5 File Offset: 0x001F2BD5
		[o_00__("2386")]
		[Category("M.鼠标与键盘")]
		[Description("单击单元格后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(37.0)]
		[O0_O0O(true)]
		public EventString Click
		{
			get
			{
				return this.Oo0_0._.;
			}
			set
			{
				this.Oo0_0._. = value;
			}
		}

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x0600485A RID: 18522 RVA: 0x001F49DE File Offset: 0x001F2BDE
		// (set) Token: 0x0600485B RID: 18523 RVA: 0x001F49E6 File Offset: 0x001F2BE6
		[o_00__("2678")]
		[Category("M.鼠标与键盘")]
		[Description("鼠标进入某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(37.5)]
		[O0_O0O(true)]
		public EventString MouseEnterCell
		{
			get
			{
				return this.oO_._0oOoO.;
			}
			set
			{
				this.oO_._0oOoO. = value;
			}
		}

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x001F49EF File Offset: 0x001F2BEF
		// (set) Token: 0x0600485D RID: 18525 RVA: 0x001F49F7 File Offset: 0x001F2BF7
		[o_00__("2679")]
		[Category("M.鼠标与键盘")]
		[Description("鼠标离开某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(37.51)]
		[O0_O0O(true)]
		public EventString MouseLeaveCell
		{
			get
			{
				return this.oOO_.oo_.;
			}
			set
			{
				this.oOO_.oo_. = value;
			}
		}

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x0600485E RID: 18526 RVA: 0x001F4A00 File Offset: 0x001F2C00
		// (set) Token: 0x0600485F RID: 18527 RVA: 0x001F4A08 File Offset: 0x001F2C08
		[o_00__("3750")]
		[Category("M.鼠标与键盘")]
		[Description("鼠标停留在某个单元格的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(37.55)]
		[O0_O0O(true)]
		public EventString MouseHoverCell
		{
			get
			{
				return this.OoO0o.0_.;
			}
			set
			{
				this.OoO0o.0_. = value;
			}
		}

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06004860 RID: 18528 RVA: 0x001F4A11 File Offset: 0x001F2C11
		// (set) Token: 0x06004861 RID: 18529 RVA: 0x001F4A19 File Offset: 0x001F2C19
		[o_00__("1642")]
		[Category("M.鼠标与键盘")]
		[Description("压下按键时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(38.0)]
		public EventString KeyDown
		{
			get
			{
				return this.o_o0o0oOo.Oo.;
			}
			set
			{
				this.o_o0o0oOo.Oo. = value;
			}
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06004862 RID: 18530 RVA: 0x001F4A22 File Offset: 0x001F2C22
		// (set) Token: 0x06004863 RID: 18531 RVA: 0x001F4A2A File Offset: 0x001F2C2A
		[o_00__("1643")]
		[Category("M.鼠标与键盘")]
		[Description("松开按键执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(39.0)]
		public EventString KeyUp
		{
			get
			{
				return this.o0OOOOo00o.o_.;
			}
			set
			{
				this.o0OOOOo00o.o_. = value;
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06004864 RID: 18532 RVA: 0x001F4A33 File Offset: 0x001F2C33
		// (set) Token: 0x06004865 RID: 18533 RVA: 0x001F4A3B File Offset: 0x001F2C3B
		[o_00__("2929")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("双击行头时执行。")]
		[O0_O0O(true)]
		[Category("M.鼠标与键盘")]
		[o_oo_oOo__(37.6)]
		public EventString DoubleClickRowHeader
		{
			get
			{
				return this.oo0.Ooo_OO0_O.;
			}
			set
			{
				this.oo0.Ooo_OO0_O. = value;
			}
		}

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x001F4A44 File Offset: 0x001F2C44
		// (set) Token: 0x06004867 RID: 18535 RVA: 0x001F4A4C File Offset: 0x001F2C4C
		[o_00__("2210")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("向图片列或文件列添加文件的时候执行。")]
		[Category("N.附件")]
		[o_oo_oOo__(35.1)]
		public EventString BeforeAttachFile
		{
			get
			{
				return this.OO0_OO.oO_0.;
			}
			set
			{
				this.OO0_OO.oO_0. = value;
			}
		}

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06004868 RID: 18536 RVA: 0x001F4A55 File Offset: 0x001F2C55
		// (set) Token: 0x06004869 RID: 18537 RVA: 0x001F4A5D File Offset: 0x001F2C5D
		[o_00__("2637")]
		[Category("N.附件")]
		[Description("打开附件文件或者图片的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(35.2)]
		[O0_O0O(true)]
		public EventString BeforeOpenFile
		{
			get
			{
				return this.OoO_o._oO.;
			}
			set
			{
				this.OoO_o._oO. = value;
			}
		}

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x0600486A RID: 18538 RVA: 0x001F4A66 File Offset: 0x001F2C66
		// (set) Token: 0x0600486B RID: 18539 RVA: 0x001F4A6E File Offset: 0x001F2C6E
		[o_00__("2638")]
		[Category("N.附件")]
		[Description("添加附件文件或者图片的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(35.0)]
		[O0_O0O(true)]
		public EventString BeforeAddFile
		{
			get
			{
				return this.O_.O0_o_.;
			}
			set
			{
				this.O_.O0_o_. = value;
			}
		}

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x0600486C RID: 18540 RVA: 0x001F4A77 File Offset: 0x001F2C77
		// (set) Token: 0x0600486D RID: 18541 RVA: 0x001F4A7F File Offset: 0x001F2C7F
		[o_00__("2716")]
		[Category("N.附件")]
		[Description("删除附件文件或图片的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(35.3)]
		[O0_O0O(true)]
		public EventString BeforeDeleteFile
		{
			get
			{
				return this.oOoO0O.O_OO_oO.;
			}
			set
			{
				this.oOoO0O.O_OO_oO. = value;
			}
		}

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x0600486E RID: 18542 RVA: 0x001F4A88 File Offset: 0x001F2C88
		// (set) Token: 0x0600486F RID: 18543 RVA: 0x001F4A90 File Offset: 0x001F2C90
		[o_00__("0662")]
		[o_oo_oOo__(36.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("显示快捷菜单之前执行，可以在此禁止显示快捷菜单，或更改要显示的快捷菜单。")]
		[Category("O.杂项")]
		[O0_O0O(true)]
		public EventString BeforeShowContextMenu
		{
			get
			{
				return this.O_O.ooo_.;
			}
			set
			{
				this.O_O.ooo_. = value;
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x06004870 RID: 18544 RVA: 0x001F4A99 File Offset: 0x001F2C99
		// (set) Token: 0x06004871 RID: 18545 RVA: 0x001F4AA1 File Offset: 0x001F2CA1
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2357")]
		[Category("O.杂项")]
		[Description("滚动表格后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(40.0)]
		public EventString AfterScroll
		{
			get
			{
				return this.OO_.0O_.;
			}
			set
			{
				this.OO_.0O_. = value;
			}
		}

		// Token: 0x04001CDE RID: 7390
		private oO_0OOO <<EMPTY_NAME>>;

		// Token: 0x04001CDF RID: 7391
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CE0 RID: 7392
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CE1 RID: 7393
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CE2 RID: 7394
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CE3 RID: 7395
		private int <<EMPTY_NAME>>;

		// Token: 0x04001CE4 RID: 7396
		private int <<EMPTY_NAME>>;

		// Token: 0x04001CE5 RID: 7397
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CE6 RID: 7398
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CE7 RID: 7399
		private TableTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001CE8 RID: 7400
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CE9 RID: 7401
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CEA RID: 7402
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CEB RID: 7403
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CEC RID: 7404
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CED RID: 7405
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CEE RID: 7406
		private GridLineDirectionEnum <<EMPTY_NAME>>;

		// Token: 0x04001CEF RID: 7407
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001CF0 RID: 7408
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CF1 RID: 7409
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001CF2 RID: 7410
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001CF3 RID: 7411
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CF4 RID: 7412
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CF5 RID: 7413
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CF6 RID: 7414
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CF7 RID: 7415
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CF8 RID: 7416
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CF9 RID: 7417
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFA RID: 7418
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFB RID: 7419
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFC RID: 7420
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFD RID: 7421
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFE RID: 7422
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CFF RID: 7423
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D00 RID: 7424
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D01 RID: 7425
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D02 RID: 7426
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D03 RID: 7427
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D04 RID: 7428
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D05 RID: 7429
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D06 RID: 7430
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D07 RID: 7431
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D08 RID: 7432
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D09 RID: 7433
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0A RID: 7434
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0B RID: 7435
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0C RID: 7436
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0D RID: 7437
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0E RID: 7438
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D0F RID: 7439
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D10 RID: 7440
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D11 RID: 7441
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D12 RID: 7442
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D13 RID: 7443
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D14 RID: 7444
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D15 RID: 7445
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D16 RID: 7446
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D17 RID: 7447
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D18 RID: 7448
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D19 RID: 7449
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1A RID: 7450
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1B RID: 7451
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1C RID: 7452
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1D RID: 7453
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1E RID: 7454
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D1F RID: 7455
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D20 RID: 7456
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D21 RID: 7457
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D22 RID: 7458
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D23 RID: 7459
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D24 RID: 7460
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D25 RID: 7461
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D26 RID: 7462
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D27 RID: 7463
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D28 RID: 7464
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D29 RID: 7465
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2A RID: 7466
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2B RID: 7467
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2C RID: 7468
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2D RID: 7469
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2E RID: 7470
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D2F RID: 7471
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D30 RID: 7472
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D31 RID: 7473
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001D32 RID: 7474
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D33 RID: 7475
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001D34 RID: 7476
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D35 RID: 7477
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001D36 RID: 7478
		private bool <<EMPTY_NAME>>;
	}
}
