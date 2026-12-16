using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000415 RID: 1045
	[EditorBrowsable(EditorBrowsableState.Never)]
	[O000o00("Table")]
	public class TableGridProperty : PropertyBase
	{
		// Token: 0x06004502 RID: 17666 RVA: 0x001C45C8 File Offset: 0x001C27C8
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

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x001C4651 File Offset: 0x001C2851
		// (set) Token: 0x06004504 RID: 17668 RVA: 0x001C4659 File Offset: 0x001C2859
		[Category("外观")]
		[Description("是否突出显示选定行")]
		[o_oo_oOo__(5.1)]
		[DisplayName("整行突出")]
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

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x001C4662 File Offset: 0x001C2862
		// (set) Token: 0x06004506 RID: 17670 RVA: 0x001C466F File Offset: 0x001C286F
		[DisplayName("Tab键顺序")]
		[Category("杂项")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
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

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x001C467D File Offset: 0x001C287D
		// (set) Token: 0x06004508 RID: 17672 RVA: 0x001C4685 File Offset: 0x001C2885
		[o_oo_oOo__(1.9)]
		[Category("基本")]
		[DefaultValue(0)]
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

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06004509 RID: 17673 RVA: 0x001C4699 File Offset: 0x001C2899
		// (set) Token: 0x0600450A RID: 17674 RVA: 0x001C46A1 File Offset: 0x001C28A1
		[o_oo_oOo__(2.0)]
		[DisplayName("绑定表")]
		[TypeConverter(typeof(o_0_o0))]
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

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x0600450B RID: 17675 RVA: 0x001C46B6 File Offset: 0x001C28B6
		// (set) Token: 0x0600450C RID: 17676 RVA: 0x001C46BE File Offset: 0x001C28BE
		[o_oo_oOo__(2.1)]
		[TypeConverter(typeof(oOoOOOo_0O0_o))]
		[DisplayName("数据源")]
		[Category("基本")]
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

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x001C46C7 File Offset: 0x001C28C7
		// (set) Token: 0x0600450E RID: 17678 RVA: 0x001C46CF File Offset: 0x001C28CF
		[o_oo_oOo__(2.2)]
		[DisplayName("Select语句")]
		[Editor(typeof(o0_), typeof(UITypeEditor))]
		[Category("基本")]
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

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x0600450F RID: 17679 RVA: 0x001C46D8 File Offset: 0x001C28D8
		// (set) Token: 0x06004510 RID: 17680 RVA: 0x001C472E File Offset: 0x001C292E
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

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06004511 RID: 17681 RVA: 0x001C4737 File Offset: 0x001C2937
		// (set) Token: 0x06004512 RID: 17682 RVA: 0x001C473F File Offset: 0x001C293F
		[DisplayName("允许编辑")]
		[Category("基本")]
		[o_oo_oOo__(2.4)]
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

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06004513 RID: 17683 RVA: 0x001C4748 File Offset: 0x001C2948
		// (set) Token: 0x06004514 RID: 17684 RVA: 0x001C4750 File Offset: 0x001C2950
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

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06004515 RID: 17685 RVA: 0x001C4759 File Offset: 0x001C2959
		// (set) Token: 0x06004516 RID: 17686 RVA: 0x001C4761 File Offset: 0x001C2961
		[Editor(typeof(oo_), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[Category("基本")]
		[DisplayName("显示列")]
		[Description("批量设置要显示的列及其列宽，例如：日期|90|产品|120|客户|120|数量|60。")]
		[MergableProperty(false)]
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

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06004517 RID: 17687 RVA: 0x001C476A File Offset: 0x001C296A
		// (set) Token: 0x06004518 RID: 17688 RVA: 0x001C4772 File Offset: 0x001C2972
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[DefaultValue("(default)")]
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

		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06004519 RID: 17689 RVA: 0x001C477B File Offset: 0x001C297B
		// (set) Token: 0x0600451A RID: 17690 RVA: 0x001C478D File Offset: 0x001C298D
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue("宋体,9")]
		[DisplayName("字体")]
		[Category("外观")]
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

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x0600451B RID: 17691 RVA: 0x001C47AA File Offset: 0x001C29AA
		// (set) Token: 0x0600451C RID: 17692 RVA: 0x001C47B2 File Offset: 0x001C29B2
		[o_oo_oOo__(2.0)]
		[Category("外观")]
		[DisplayName("显示行号列")]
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

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x0600451D RID: 17693 RVA: 0x001C47BB File Offset: 0x001C29BB
		// (set) Token: 0x0600451E RID: 17694 RVA: 0x001C47C3 File Offset: 0x001C29C3
		[o_oo_oOo__(3.0)]
		[DisplayName("显示复选框")]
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

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x001C47CC File Offset: 0x001C29CC
		// (set) Token: 0x06004520 RID: 17696 RVA: 0x001C47D4 File Offset: 0x001C29D4
		[o_oo_oOo__(4.0)]
		[DisplayName("网格线方向")]
		[DefaultValue(0)]
		[Category("外观")]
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

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x001C47DD File Offset: 0x001C29DD
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x001C47E5 File Offset: 0x001C29E5
		[o_oo_oOo__(5.0)]
		[Category("外观")]
		[DisplayName("网格线颜色")]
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

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x001C47EE File Offset: 0x001C29EE
		// (set) Token: 0x06004524 RID: 17700 RVA: 0x001C47F6 File Offset: 0x001C29F6
		[DefaultValue(1)]
		[Category("外观")]
		[o_oo_oOo__(5.01)]
		[DisplayName("网格线宽度")]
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

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x001C47FF File Offset: 0x001C29FF
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x001C4807 File Offset: 0x001C2A07
		[Category("外观")]
		[Description("是否显示焦点框")]
		[o_oo_oOo__(5.11)]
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

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x001C4810 File Offset: 0x001C2A10
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x001C4818 File Offset: 0x001C2A18
		[Description("列表模式下的选定行背景颜色。")]
		[DisplayName("选定行背景颜色")]
		[o_oo_oOo__(6.0)]
		[Category("外观")]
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

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06004529 RID: 17705 RVA: 0x001C4821 File Offset: 0x001C2A21
		// (set) Token: 0x0600452A RID: 17706 RVA: 0x001C4829 File Offset: 0x001C2A29
		[Category("外观")]
		[Description("列表模式下的选定行字体颜色。")]
		[DisplayName("选定行字体颜色")]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x0600452B RID: 17707 RVA: 0x001C4832 File Offset: 0x001C2A32
		// (set) Token: 0x0600452C RID: 17708 RVA: 0x001C483A File Offset: 0x001C2A3A
		[DisplayName("可见")]
		[Category("杂项")]
		[MergableProperty(true)]
		[DefaultValue(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x001C4843 File Offset: 0x001C2A43
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x001C4850 File Offset: 0x001C2A50
		[DisplayName("左")]
		[Category("位置")]
		[MergableProperty(true)]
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

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x001C485E File Offset: 0x001C2A5E
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x001C486B File Offset: 0x001C2A6B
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

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06004531 RID: 17713 RVA: 0x001C4879 File Offset: 0x001C2A79
		// (set) Token: 0x06004532 RID: 17714 RVA: 0x001C4886 File Offset: 0x001C2A86
		[Category("位置")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06004533 RID: 17715 RVA: 0x001C48A1 File Offset: 0x001C2AA1
		// (set) Token: 0x06004534 RID: 17716 RVA: 0x001C48AE File Offset: 0x001C2AAE
		[MergableProperty(true)]
		[Category("位置")]
		[o_oo_oOo__(4.0)]
		[DisplayName("高")]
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

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06004535 RID: 17717 RVA: 0x001C48C9 File Offset: 0x001C2AC9
		// (set) Token: 0x06004536 RID: 17718 RVA: 0x001C48D6 File Offset: 0x001C2AD6
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[MergableProperty(true)]
		[DefaultValue(5)]
		[Category("位置")]
		[DisplayName("锚定")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06004537 RID: 17719 RVA: 0x001C48E4 File Offset: 0x001C2AE4
		// (set) Token: 0x06004538 RID: 17720 RVA: 0x001C48F1 File Offset: 0x001C2AF1
		[MergableProperty(true)]
		[DisplayName("停靠")]
		[o_oo_oOo__(5.1)]
		[DefaultValue(0)]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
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

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06004539 RID: 17721 RVA: 0x001C48FF File Offset: 0x001C2AFF
		// (set) Token: 0x0600453A RID: 17722 RVA: 0x001C4907 File Offset: 0x001C2B07
		[o_oo_oOo__(10.0)]
		[Category("输出")]
		[MergableProperty(true)]
		[Description("打印窗口时是否打印此控件。")]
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

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600453B RID: 17723 RVA: 0x001C4910 File Offset: 0x001C2B10
		// (set) Token: 0x0600453C RID: 17724 RVA: 0x001C4918 File Offset: 0x001C2B18
		[MergableProperty(true)]
		[Category("输出")]
		[DefaultValue(false)]
		[o_oo_oOo__(10.1)]
		[Description("打印时是否从此控件开始另起一页。")]
		[DisplayName("另起一页")]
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

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600453D RID: 17725 RVA: 0x001C4921 File Offset: 0x001C2B21
		// (set) Token: 0x0600453E RID: 17726 RVA: 0x001C4929 File Offset: 0x001C2B29
		[o_oo_oOo__(12.0)]
		[MergableProperty(true)]
		[Description("设置最少行数，不够自动补空行。")]
		[DefaultValue(0)]
		[Category("输出")]
		[DisplayName("最少行数")]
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

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x0600453F RID: 17727 RVA: 0x001C4932 File Offset: 0x001C2B32
		// (set) Token: 0x06004540 RID: 17728 RVA: 0x001C493A File Offset: 0x001C2B3A
		[DefaultValue(0)]
		[DisplayName("最大行数")]
		[Description("设置每页最大打印行数，如果设为0，则不限制。")]
		[o_oo_oOo__(12.1)]
		[Category("输出")]
		[MergableProperty(true)]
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

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06004541 RID: 17729 RVA: 0x001C4943 File Offset: 0x001C2B43
		// (set) Token: 0x06004542 RID: 17730 RVA: 0x001C494B File Offset: 0x001C2B4B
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

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06004543 RID: 17731 RVA: 0x001C4954 File Offset: 0x001C2B54
		// (set) Token: 0x06004544 RID: 17732 RVA: 0x001C495C File Offset: 0x001C2B5C
		[MergableProperty(true)]
		[o_oo_oOo__(4.001)]
		[DisplayName("最顶层")]
		[DefaultValue(false)]
		[Category("杂项")]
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

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06004545 RID: 17733 RVA: 0x001C497A File Offset: 0x001C2B7A
		// (set) Token: 0x06004546 RID: 17734 RVA: 0x001C4982 File Offset: 0x001C2B82
		[MergableProperty(true)]
		[o_oo_oOo__(4.002)]
		[Category("杂项")]
		[DefaultValue(false)]
		[DisplayName("最底层")]
		[Description("设置控件是否位于其它控件之下。")]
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

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06004547 RID: 17735 RVA: 0x001C49A0 File Offset: 0x001C2BA0
		// (set) Token: 0x06004548 RID: 17736 RVA: 0x001C49A8 File Offset: 0x001C2BA8
		[o_00__("0605")]
		[Description("进入单元格，准备编辑的时候执行。")]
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

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06004549 RID: 17737 RVA: 0x001C49B1 File Offset: 0x001C2BB1
		// (set) Token: 0x0600454A RID: 17738 RVA: 0x001C49B9 File Offset: 0x001C2BB9
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0615")]
		[Description("真正有了编辑单元格动作的时候执行，例如用户通过键盘输入内容，或者用鼠标单击了下拉按钮。")]
		[O0_O0O(true)]
		[Category("A.编辑")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x0600454B RID: 17739 RVA: 0x001C49C2 File Offset: 0x001C2BC2
		// (set) Token: 0x0600454C RID: 17740 RVA: 0x001C49CA File Offset: 0x001C2BCA
		[O0_O0O(true)]
		[o_oo_oOo__(2.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单元格真正进入编辑状态之前执行，此时编辑框(Editor)已经初始化，可以设置其属性。")]
		[Browsable(false)]
		[Category("A.编辑")]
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

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x0600454D RID: 17741 RVA: 0x001C49D3 File Offset: 0x001C2BD3
		// (set) Token: 0x0600454E RID: 17742 RVA: 0x001C49DB File Offset: 0x001C2BDB
		[o_00__("0617")]
		[Description("结束编辑单元格前执行，通常用于验证输入的内容。")]
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x0600454F RID: 17743 RVA: 0x001C49E4 File Offset: 0x001C2BE4
		// (set) Token: 0x06004550 RID: 17744 RVA: 0x001C49EC File Offset: 0x001C2BEC
		[Category("A.编辑")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("结束编辑单元格后执行，通常用于执行一些特定的操作和计算。")]
		[O0_O0O(true)]
		[o_00__("0616")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000FEE RID: 4078
		// (get) Token: 0x06004551 RID: 17745 RVA: 0x001C49F5 File Offset: 0x001C2BF5
		// (set) Token: 0x06004552 RID: 17746 RVA: 0x001C49FD File Offset: 0x001C2BFD
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0619")]
		[Category("A.编辑")]
		[Description("编辑框中内容发生变化时执行。")]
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

		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06004553 RID: 17747 RVA: 0x001C4A06 File Offset: 0x001C2C06
		// (set) Token: 0x06004554 RID: 17748 RVA: 0x001C4A0E File Offset: 0x001C2C0E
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

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06004555 RID: 17749 RVA: 0x001C4A17 File Offset: 0x001C2C17
		// (set) Token: 0x06004556 RID: 17750 RVA: 0x001C4A1F File Offset: 0x001C2C1F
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

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06004557 RID: 17751 RVA: 0x001C4A28 File Offset: 0x001C2C28
		// (set) Token: 0x06004558 RID: 17752 RVA: 0x001C4A30 File Offset: 0x001C2C30
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在编辑状态时，松开一按键时执行。")]
		[O0_O0O(true)]
		[Category("A.编辑")]
		[o_00__("0623")]
		[o_oo_oOo__(4.4)]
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

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06004559 RID: 17753 RVA: 0x001C4A39 File Offset: 0x001C2C39
		// (set) Token: 0x0600455A RID: 17754 RVA: 0x001C4A41 File Offset: 0x001C2C41
		[Category("A.编辑")]
		[o_00__("0642")]
		[Description("单击单元格按钮后执行。")]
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

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x0600455B RID: 17755 RVA: 0x001C4A4A File Offset: 0x001C2C4A
		// (set) Token: 0x0600455C RID: 17756 RVA: 0x001C4A52 File Offset: 0x001C2C52
		[o_00__("0624")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("B.数据")]
		[DisplayName("DataColChanging")]
		[Description("某一列的内容变化前执行，通常用户验证该列内容。")]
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

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x0600455D RID: 17757 RVA: 0x001C4A5B File Offset: 0x001C2C5B
		// (set) Token: 0x0600455E RID: 17758 RVA: 0x001C4A63 File Offset: 0x001C2C63
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[DisplayName("DataColChanged")]
		[Description("某一列的内容变化后执行，通常用于执行一些特定的操作和计算。")]
		[o_00__("0625")]
		[Category("B.数据")]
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

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x0600455F RID: 17759 RVA: 0x001C4A6C File Offset: 0x001C2C6C
		// (set) Token: 0x06004560 RID: 17760 RVA: 0x001C4A74 File Offset: 0x001C2C74
		[Description("保存某一行之前执行，通常用于对数据进行保存前的验证！。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("B.数据")]
		[o_oo_oOo__(6.1)]
		[o_00__("0628")]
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

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06004561 RID: 17761 RVA: 0x001C4A7D File Offset: 0x001C2C7D
		// (set) Token: 0x06004562 RID: 17762 RVA: 0x001C4A85 File Offset: 0x001C2C85
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3755")]
		[Category("B.数据")]
		[Description("保存某一行之后执行，通常用于对数据进行保存前的验证！。")]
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

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06004563 RID: 17763 RVA: 0x001C4A8E File Offset: 0x001C2C8E
		// (set) Token: 0x06004564 RID: 17764 RVA: 0x001C4A96 File Offset: 0x001C2C96
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0629")]
		[Category("C.增加行")]
		[Description("增加行之前执行。")]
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

		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06004565 RID: 17765 RVA: 0x001C4A9F File Offset: 0x001C2C9F
		// (set) Token: 0x06004566 RID: 17766 RVA: 0x001C4AA7 File Offset: 0x001C2CA7
		[Description("增加一行时执行，此时DataRow还处于孤立状态，并未真正增加到DataTable中。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0630")]
		[Category("C.增加行")]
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

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06004567 RID: 17767 RVA: 0x001C4AB0 File Offset: 0x001C2CB0
		// (set) Token: 0x06004568 RID: 17768 RVA: 0x001C4AB8 File Offset: 0x001C2CB8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("增加一行后执行，此时DataRow已经真正增加到DataTable中。")]
		[Category("C.增加行")]
		[o_oo_oOo__(10.0)]
		[o_00__("0631")]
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

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06004569 RID: 17769 RVA: 0x001C4AC1 File Offset: 0x001C2CC1
		// (set) Token: 0x0600456A RID: 17770 RVA: 0x001C4AC9 File Offset: 0x001C2CC9
		[Description("删除行之前执行。")]
		[o_00__("0632")]
		[Category("D.删除行")]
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

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600456B RID: 17771 RVA: 0x001C4AD2 File Offset: 0x001C2CD2
		// (set) Token: 0x0600456C RID: 17772 RVA: 0x001C4ADA File Offset: 0x001C2CDA
		[Description("删除某一行时执行。")]
		[o_00__("0633")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("D.删除行")]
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

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x0600456D RID: 17773 RVA: 0x001C4AE3 File Offset: 0x001C2CE3
		// (set) Token: 0x0600456E RID: 17774 RVA: 0x001C4AEB File Offset: 0x001C2CEB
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

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x0600456F RID: 17775 RVA: 0x001C4AF4 File Offset: 0x001C2CF4
		// (set) Token: 0x06004570 RID: 17776 RVA: 0x001C4AFC File Offset: 0x001C2CFC
		[Description("行的锁定状态发生变化之前执行。")]
		[Category("E.锁定行")]
		[o_00__("0635")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(13.0)]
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

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06004571 RID: 17777 RVA: 0x001C4B05 File Offset: 0x001C2D05
		// (set) Token: 0x06004572 RID: 17778 RVA: 0x001C4B0D File Offset: 0x001C2D0D
		[o_00__("0636")]
		[Description("行的锁定状态发生变化之后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("E.锁定行")]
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

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06004573 RID: 17779 RVA: 0x001C4B16 File Offset: 0x001C2D16
		// (set) Token: 0x06004574 RID: 17780 RVA: 0x001C4B1E File Offset: 0x001C2D1E
		[o_00__("0641")]
		[Category("F.选择")]
		[Description("选择不同记录后执行，也就是Current属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06004575 RID: 17781 RVA: 0x001C4B27 File Offset: 0x001C2D27
		// (set) Token: 0x06004576 RID: 17782 RVA: 0x001C4B2F File Offset: 0x001C2D2F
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

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06004577 RID: 17783 RVA: 0x001C4B38 File Offset: 0x001C2D38
		// (set) Token: 0x06004578 RID: 17784 RVA: 0x001C4B40 File Offset: 0x001C2D40
		[Description("选择不同的单元格前执行，也就是表的RowSel、ColSel属性发生变化前执行。")]
		[Category("F.选择")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(16.0)]
		[o_00__("0644")]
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

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x06004579 RID: 17785 RVA: 0x001C4B49 File Offset: 0x001C2D49
		// (set) Token: 0x0600457A RID: 17786 RVA: 0x001C4B51 File Offset: 0x001C2D51
		[Description("选择不同的单元格后执行，也就是表的RowSel、ColSel属性发生变化后执行。")]
		[o_00__("0645")]
		[Category("F.选择")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600457B RID: 17787 RVA: 0x001C4B5A File Offset: 0x001C2D5A
		// (set) Token: 0x0600457C RID: 17788 RVA: 0x001C4B62 File Offset: 0x001C2D62
		[Description("选择不同的区域前执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0646")]
		[Category("F.选择")]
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

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x0600457D RID: 17789 RVA: 0x001C4B6B File Offset: 0x001C2D6B
		// (set) Token: 0x0600457E RID: 17790 RVA: 0x001C4B73 File Offset: 0x001C2D73
		[o_00__("0647")]
		[Description("选择不同的区域后执行，也就是表的TopRow、LeftCol、BottomRow、RightCol等属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("F.选择")]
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

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x0600457F RID: 17791 RVA: 0x001C4B7C File Offset: 0x001C2D7C
		// (set) Token: 0x06004580 RID: 17792 RVA: 0x001C4B84 File Offset: 0x001C2D84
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

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06004581 RID: 17793 RVA: 0x001C4B8D File Offset: 0x001C2D8D
		// (set) Token: 0x06004582 RID: 17794 RVA: 0x001C4B95 File Offset: 0x001C2D95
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

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x06004583 RID: 17795 RVA: 0x001C4B9E File Offset: 0x001C2D9E
		// (set) Token: 0x06004584 RID: 17796 RVA: 0x001C4BA6 File Offset: 0x001C2DA6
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

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06004585 RID: 17797 RVA: 0x001C4BAF File Offset: 0x001C2DAF
		// (set) Token: 0x06004586 RID: 17798 RVA: 0x001C4BB7 File Offset: 0x001C2DB7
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

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06004587 RID: 17799 RVA: 0x001C4BC0 File Offset: 0x001C2DC0
		// (set) Token: 0x06004588 RID: 17800 RVA: 0x001C4BC8 File Offset: 0x001C2DC8
		[Description("拖动列之前发生。")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(19.0)]
		[o_00__("0648")]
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

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06004589 RID: 17801 RVA: 0x001C4BD1 File Offset: 0x001C2DD1
		// (set) Token: 0x0600458A RID: 17802 RVA: 0x001C4BD9 File Offset: 0x001C2DD9
		[Description("拖动列之后发生。")]
		[o_00__("0649")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x0600458B RID: 17803 RVA: 0x001C4BE2 File Offset: 0x001C2DE2
		// (set) Token: 0x0600458C RID: 17804 RVA: 0x001C4BEA File Offset: 0x001C2DEA
		[Description("调整冻结区之前发生。")]
		[o_00__("0650")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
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

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x0600458D RID: 17805 RVA: 0x001C4BF3 File Offset: 0x001C2DF3
		// (set) Token: 0x0600458E RID: 17806 RVA: 0x001C4BFB File Offset: 0x001C2DFB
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

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x0600458F RID: 17807 RVA: 0x001C4C04 File Offset: 0x001C2E04
		// (set) Token: 0x06004590 RID: 17808 RVA: 0x001C4C0C File Offset: 0x001C2E0C
		[Description("调整列宽之前发生。")]
		[o_00__("0652")]
		[Category("H.调整")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x06004591 RID: 17809 RVA: 0x001C4C15 File Offset: 0x001C2E15
		// (set) Token: 0x06004592 RID: 17810 RVA: 0x001C4C1D File Offset: 0x001C2E1D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0653")]
		[Category("H.调整")]
		[Description("调整列宽之后发生。")]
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

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06004593 RID: 17811 RVA: 0x001C4C26 File Offset: 0x001C2E26
		// (set) Token: 0x06004594 RID: 17812 RVA: 0x001C4C2E File Offset: 0x001C2E2E
		[Category("H.调整")]
		[Description("调整行高之前发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0654")]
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

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06004595 RID: 17813 RVA: 0x001C4C37 File Offset: 0x001C2E37
		// (set) Token: 0x06004596 RID: 17814 RVA: 0x001C4C3F File Offset: 0x001C2E3F
		[o_00__("0655")]
		[Description("调整行高之后发生。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("H.调整")]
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

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x06004597 RID: 17815 RVA: 0x001C4C48 File Offset: 0x001C2E48
		// (set) Token: 0x06004598 RID: 17816 RVA: 0x001C4C50 File Offset: 0x001C2E50
		[o_00__("0656")]
		[Category("I.绘制")]
		[Description("绘制某一单元格的时候执行，该事件执行非常频繁，对性能影响极大，代码必需简洁高效,不能有耗时的计算和操作。")]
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

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x06004599 RID: 17817 RVA: 0x001C4C59 File Offset: 0x001C2E59
		// (set) Token: 0x0600459A RID: 17818 RVA: 0x001C4C61 File Offset: 0x001C2E61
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

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x0600459B RID: 17819 RVA: 0x001C4C6A File Offset: 0x001C2E6A
		// (set) Token: 0x0600459C RID: 17820 RVA: 0x001C4C72 File Offset: 0x001C2E72
		[o_00__("2057")]
		[Category("J.加载")]
		[Description("重新加载数据之前执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x0600459D RID: 17821 RVA: 0x001C4C7B File Offset: 0x001C2E7B
		// (set) Token: 0x0600459E RID: 17822 RVA: 0x001C4C83 File Offset: 0x001C2E83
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

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x001C4C8C File Offset: 0x001C2E8C
		// (set) Token: 0x060045A0 RID: 17824 RVA: 0x001C4C94 File Offset: 0x001C2E94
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

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x001C4C9D File Offset: 0x001C2E9D
		// (set) Token: 0x060045A2 RID: 17826 RVA: 0x001C4CA5 File Offset: 0x001C2EA5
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

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x060045A3 RID: 17827 RVA: 0x001C4CAE File Offset: 0x001C2EAE
		// (set) Token: 0x060045A4 RID: 17828 RVA: 0x001C4CB6 File Offset: 0x001C2EB6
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

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060045A5 RID: 17829 RVA: 0x001C4CBF File Offset: 0x001C2EBF
		// (set) Token: 0x060045A6 RID: 17830 RVA: 0x001C4CC7 File Offset: 0x001C2EC7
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

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060045A7 RID: 17831 RVA: 0x001C4CD0 File Offset: 0x001C2ED0
		// (set) Token: 0x060045A8 RID: 17832 RVA: 0x001C4CD8 File Offset: 0x001C2ED8
		[Description("双击单元格后执行。")]
		[Category("M.鼠标与键盘")]
		[o_00__("1499")]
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

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x060045A9 RID: 17833 RVA: 0x001C4CE1 File Offset: 0x001C2EE1
		// (set) Token: 0x060045AA RID: 17834 RVA: 0x001C4CE9 File Offset: 0x001C2EE9
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2386")]
		[Category("M.鼠标与键盘")]
		[Description("单击单元格后执行。")]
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

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x060045AB RID: 17835 RVA: 0x001C4CF2 File Offset: 0x001C2EF2
		// (set) Token: 0x060045AC RID: 17836 RVA: 0x001C4CFA File Offset: 0x001C2EFA
		[o_00__("2678")]
		[Description("鼠标进入某个单元格的时候执行。")]
		[Category("M.鼠标与键盘")]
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

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x060045AD RID: 17837 RVA: 0x001C4D03 File Offset: 0x001C2F03
		// (set) Token: 0x060045AE RID: 17838 RVA: 0x001C4D0B File Offset: 0x001C2F0B
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2679")]
		[Category("M.鼠标与键盘")]
		[Description("鼠标离开某个单元格的时候执行。")]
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

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x060045AF RID: 17839 RVA: 0x001C4D14 File Offset: 0x001C2F14
		// (set) Token: 0x060045B0 RID: 17840 RVA: 0x001C4D1C File Offset: 0x001C2F1C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3750")]
		[Category("M.鼠标与键盘")]
		[Description("鼠标停留在某个单元格的时候执行。")]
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

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x060045B1 RID: 17841 RVA: 0x001C4D25 File Offset: 0x001C2F25
		// (set) Token: 0x060045B2 RID: 17842 RVA: 0x001C4D2D File Offset: 0x001C2F2D
		[Description("压下按键时执行")]
		[o_00__("1642")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(38.0)]
		[Category("M.鼠标与键盘")]
		[O0_O0O(true)]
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

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x060045B3 RID: 17843 RVA: 0x001C4D36 File Offset: 0x001C2F36
		// (set) Token: 0x060045B4 RID: 17844 RVA: 0x001C4D3E File Offset: 0x001C2F3E
		[Description("松开按键执行")]
		[o_00__("1643")]
		[Category("M.鼠标与键盘")]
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

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x060045B5 RID: 17845 RVA: 0x001C4D47 File Offset: 0x001C2F47
		// (set) Token: 0x060045B6 RID: 17846 RVA: 0x001C4D4F File Offset: 0x001C2F4F
		[O0_O0O(true)]
		[Category("M.鼠标与键盘")]
		[Description("双击行头时执行。")]
		[o_00__("2929")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x060045B7 RID: 17847 RVA: 0x001C4D58 File Offset: 0x001C2F58
		// (set) Token: 0x060045B8 RID: 17848 RVA: 0x001C4D60 File Offset: 0x001C2F60
		[o_00__("2210")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("向图片列或文件列添加文件的时候执行。")]
		[O0_O0O(true)]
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

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x060045B9 RID: 17849 RVA: 0x001C4D69 File Offset: 0x001C2F69
		// (set) Token: 0x060045BA RID: 17850 RVA: 0x001C4D71 File Offset: 0x001C2F71
		[Description("打开附件文件或者图片的时候执行")]
		[o_00__("2637")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("N.附件")]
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

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060045BB RID: 17851 RVA: 0x001C4D7A File Offset: 0x001C2F7A
		// (set) Token: 0x060045BC RID: 17852 RVA: 0x001C4D82 File Offset: 0x001C2F82
		[o_00__("2638")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("N.附件")]
		[Description("添加附件文件或者图片的时候执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(35.0)]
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

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060045BD RID: 17853 RVA: 0x001C4D8B File Offset: 0x001C2F8B
		// (set) Token: 0x060045BE RID: 17854 RVA: 0x001C4D93 File Offset: 0x001C2F93
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2716")]
		[Description("删除附件文件或图片的时候执行")]
		[Category("N.附件")]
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

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060045BF RID: 17855 RVA: 0x001C4D9C File Offset: 0x001C2F9C
		// (set) Token: 0x060045C0 RID: 17856 RVA: 0x001C4DA4 File Offset: 0x001C2FA4
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0662")]
		[Description("显示快捷菜单之前执行，可以在此禁止显示快捷菜单，或更改要显示的快捷菜单。")]
		[Category("O.杂项")]
		[O0_O0O(true)]
		[o_oo_oOo__(36.0)]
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

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060045C1 RID: 17857 RVA: 0x001C4DAD File Offset: 0x001C2FAD
		// (set) Token: 0x060045C2 RID: 17858 RVA: 0x001C4DB5 File Offset: 0x001C2FB5
		[o_00__("2357")]
		[Description("滚动表格后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("O.杂项")]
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

		// Token: 0x04001C09 RID: 7177
		private oO_0OOO <<EMPTY_NAME>>;

		// Token: 0x04001C0A RID: 7178
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C0B RID: 7179
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C0C RID: 7180
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C0D RID: 7181
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C0E RID: 7182
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C0F RID: 7183
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C10 RID: 7184
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C11 RID: 7185
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C12 RID: 7186
		private TableTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04001C13 RID: 7187
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C14 RID: 7188
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C15 RID: 7189
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C16 RID: 7190
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C17 RID: 7191
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C18 RID: 7192
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C19 RID: 7193
		private GridLineDirectionEnum <<EMPTY_NAME>>;

		// Token: 0x04001C1A RID: 7194
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001C1B RID: 7195
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C1C RID: 7196
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001C1D RID: 7197
		private Color <<EMPTY_NAME>>;

		// Token: 0x04001C1E RID: 7198
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C1F RID: 7199
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C20 RID: 7200
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C21 RID: 7201
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C22 RID: 7202
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C23 RID: 7203
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C24 RID: 7204
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C25 RID: 7205
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C26 RID: 7206
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C27 RID: 7207
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C28 RID: 7208
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C29 RID: 7209
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2A RID: 7210
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2B RID: 7211
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2C RID: 7212
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2D RID: 7213
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2E RID: 7214
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C2F RID: 7215
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C30 RID: 7216
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C31 RID: 7217
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C32 RID: 7218
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C33 RID: 7219
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C34 RID: 7220
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C35 RID: 7221
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C36 RID: 7222
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C37 RID: 7223
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C38 RID: 7224
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C39 RID: 7225
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3A RID: 7226
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3B RID: 7227
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3C RID: 7228
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3D RID: 7229
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3E RID: 7230
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C3F RID: 7231
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C40 RID: 7232
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C41 RID: 7233
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C42 RID: 7234
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C43 RID: 7235
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C44 RID: 7236
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C45 RID: 7237
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C46 RID: 7238
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C47 RID: 7239
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C48 RID: 7240
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C49 RID: 7241
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4A RID: 7242
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4B RID: 7243
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4C RID: 7244
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4D RID: 7245
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4E RID: 7246
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C4F RID: 7247
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C50 RID: 7248
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C51 RID: 7249
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C52 RID: 7250
		private EventString <<EMPTY_NAME>>;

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
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5A RID: 7258
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5B RID: 7259
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5C RID: 7260
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C5D RID: 7261
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C5E RID: 7262
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C5F RID: 7263
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C60 RID: 7264
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C61 RID: 7265
		private bool <<EMPTY_NAME>>;
	}
}
