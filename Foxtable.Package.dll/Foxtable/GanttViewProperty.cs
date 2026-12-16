using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using C1.Win.C1GanttView;

namespace Foxtable
{
	// Token: 0x02000166 RID: 358
	internal class GanttViewProperty : ControlPropertyBase
	{
		// Token: 0x06000FF6 RID: 4086 RVA: 0x00069B36 File Offset: 0x00067D36
		internal GanttViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oooo._O0o. = (GanttView)A_0.ChildControl;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x00069B50 File Offset: 0x00067D50
		// (set) Token: 0x06000FF8 RID: 4088 RVA: 0x00069B90 File Offset: 0x00067D90
		[Browsable(false)]
		public string Settings
		{
			get
			{
				string tempFileName = Path.GetTempFileName();
				this.Oooo._O0o..SaveXml(tempFileName, Encoding.UTF8);
				string result = OO_00oOO.FileSys.ReadAllText(tempFileName, Encoding.UTF8);
				OO_00oOO.FileSys.DeleteFile(tempFileName);
				return result;
			}
			set
			{
				((ISupportInitialize)this.Oooo._O0o.).BeginInit();
				this.Oooo._O0o..BeginUpdate();
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(value);
				this.Oooo._O0o..LoadXml(xmlDocument);
				this.Oooo._O0o..EndUpdate();
				((ISupportInitialize)this.Oooo._O0o.).EndInit();
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x00069BE2 File Offset: 0x00067DE2
		[ooOO_0o__oO(true)]
		[Editor("C1.Win.C1GanttView.Design.ColumnCollectionEditor, C1.Win.C1GanttView.4.Design", typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("基本")]
		[DisplayName("表格列")]
		public ColumnCollection Columns
		{
			get
			{
				return this.Oooo._O0o..Columns;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00069BEF File Offset: 0x00067DEF
		[ooOO_0o__oO(true)]
		[DisplayName("默认样式")]
		[Editor("C1.Win.C1GanttView.Design.BarStyleCollectionEditor, C1.Win.C1GanttView.4.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("基本")]
		[o_oo_oOo__(6.0)]
		public BarStyleCollection BarStyles
		{
			get
			{
				return this.Oooo._O0o..BarStyles;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x00069BFC File Offset: 0x00067DFC
		// (set) Token: 0x06000FFC RID: 4092 RVA: 0x00069C09 File Offset: 0x00067E09
		[DisplayName("表格宽度")]
		[Category("基本")]
		[o_oo_oOo__(6.9)]
		[ooOO_0o__oO(true)]
		public int GridWidth
		{
			get
			{
				return this.Oooo._O0o..GridWidth;
			}
			set
			{
				this.Oooo._O0o..GridWidth = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000FFD RID: 4093 RVA: 0x00069C17 File Offset: 0x00067E17
		// (set) Token: 0x06000FFE RID: 4094 RVA: 0x00069C24 File Offset: 0x00067E24
		[o_oo_oOo__(7.0)]
		[Category("基本")]
		[DisplayName("显示工具栏")]
		public bool ShowToolBar
		{
			get
			{
				return this.Oooo._O0o..ShowToolbar;
			}
			set
			{
				this.Oooo._O0o..ShowToolbar = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x00069C32 File Offset: 0x00067E32
		// (set) Token: 0x06001000 RID: 4096 RVA: 0x00069C3F File Offset: 0x00067E3F
		[ooOO_0o__oO(true)]
		[Category("外观")]
		[DisplayName("边框")]
		[o_oo_oOo__(0.0)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.Oooo._O0o..BorderStyle;
			}
			set
			{
				this.Oooo._O0o..BorderStyle = value;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x00069C4D File Offset: 0x00067E4D
		// (set) Token: 0x06001002 RID: 4098 RVA: 0x00069C5A File Offset: 0x00067E5A
		[Description("显示前驱任务和后续任务之间的连接线")]
		[o_oo_oOo__(1.0)]
		[Category("配色")]
		[ooOO_0o__oO(true)]
		public bool ShowLinks
		{
			get
			{
				return this.Oooo._O0o..ShowLinks;
			}
			set
			{
				this.Oooo._O0o..ShowLinks = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00069C68 File Offset: 0x00067E68
		// (set) Token: 0x06001004 RID: 4100 RVA: 0x00069C75 File Offset: 0x00067E75
		[Description("是否用不同的背景颜色绘制非工作日")]
		[ooOO_0o__oO(true)]
		[Category("配色")]
		[o_oo_oOo__(2.0)]
		public bool ShowNonworkingTime
		{
			get
			{
				return this.Oooo._O0o..ShowNonworkingTime;
			}
			set
			{
				this.Oooo._O0o..ShowNonworkingTime = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x00069C83 File Offset: 0x00067E83
		// (set) Token: 0x06001006 RID: 4102 RVA: 0x00069C90 File Offset: 0x00067E90
		[Category("配色")]
		[ooOO_0o__oO(true)]
		[Description("是否高亮显示项目的起始日期和结束日期")]
		[o_oo_oOo__(3.0)]
		public bool ShowStartFinish
		{
			get
			{
				return this.Oooo._O0o..ShowStartFinish;
			}
			set
			{
				this.Oooo._O0o..ShowStartFinish = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x00069C9E File Offset: 0x00067E9E
		// (set) Token: 0x06001008 RID: 4104 RVA: 0x00069CAB File Offset: 0x00067EAB
		[Category("配色")]
		[ooOO_0o__oO(true)]
		[Description("是否高亮显示今天的日期")]
		[o_oo_oOo__(4.0)]
		public bool ShowToday
		{
			get
			{
				return this.Oooo._O0o..ShowToday;
			}
			set
			{
				this.Oooo._O0o..ShowToday = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x00069CB9 File Offset: 0x00067EB9
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x00069CC6 File Offset: 0x00067EC6
		[o_oo_oOo__(5.0)]
		[Category("配色")]
		[Description("任务条文本字体")]
		[ooOO_0o__oO(true)]
		public Font BarTextFont
		{
			get
			{
				return this.Oooo._O0o..BarTextFont;
			}
			set
			{
				this.Oooo._O0o..BarTextFont = value;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00069CD4 File Offset: 0x00067ED4
		// (set) Token: 0x0600100C RID: 4108 RVA: 0x00069CE1 File Offset: 0x00067EE1
		[Category("配色")]
		[Description("表格文字颜色")]
		[o_oo_oOo__(7.2)]
		public Color GridForeColor
		{
			get
			{
				return this.Oooo._O0o..GridForeColor;
			}
			set
			{
				this.Oooo._O0o..GridForeColor = value;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00069CEF File Offset: 0x00067EEF
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x00069CFC File Offset: 0x00067EFC
		[Description("列标题和行号颜色")]
		[o_oo_oOo__(8.0)]
		[Category("配色")]
		public Color FixedForeColor
		{
			get
			{
				return this.Oooo._O0o..FixedForeColor;
			}
			set
			{
				this.Oooo._O0o..FixedForeColor = value;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x00069D0A File Offset: 0x00067F0A
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00069D17 File Offset: 0x00067F17
		[Description("列标题和行号背景颜色")]
		[o_oo_oOo__(9.0)]
		[Category("配色")]
		public Color FixedBackColor
		{
			get
			{
				return this.Oooo._O0o..FixedBackColor;
			}
			set
			{
				this.Oooo._O0o..FixedBackColor = value;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x00069D25 File Offset: 0x00067F25
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x00069D32 File Offset: 0x00067F32
		[Description("表格线颜色")]
		[Category("配色")]
		[o_oo_oOo__(9.1)]
		public Color CellBorderColor
		{
			get
			{
				return this.Oooo._O0o..CellBorderColor;
			}
			set
			{
				this.Oooo._O0o..CellBorderColor = value;
			}
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x00069D40 File Offset: 0x00067F40
		// (set) Token: 0x06001014 RID: 4116 RVA: 0x00069D4D File Offset: 0x00067F4D
		[Category("配色")]
		[o_oo_oOo__(9.1)]
		[Description("标题行和行号的表格线颜色")]
		public Color FixedCellBorderColor
		{
			get
			{
				return this.Oooo._O0o..FixedCellBorderColor;
			}
			set
			{
				this.Oooo._O0o..FixedCellBorderColor = value;
			}
		}

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x00069D5B File Offset: 0x00067F5B
		// (set) Token: 0x06001016 RID: 4118 RVA: 0x00069D68 File Offset: 0x00067F68
		[Category("配色")]
		[o_oo_oOo__(11.0)]
		[ooOO_0o__oO(true)]
		[Description("任务条文字颜色")]
		public Color BarTextForeColor
		{
			get
			{
				return this.Oooo._O0o..BarTextForeColor;
			}
			set
			{
				this.Oooo._O0o..BarTextForeColor = value;
			}
		}

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00069D76 File Offset: 0x00067F76
		// (set) Token: 0x06001018 RID: 4120 RVA: 0x00069D83 File Offset: 0x00067F83
		[o_oo_oOo__(12.0)]
		[Description("分组行的背景颜色")]
		[ooOO_0o__oO(true)]
		[Category("配色")]
		public Color GroupBackColor
		{
			get
			{
				return this.Oooo._O0o..GroupBackColor;
			}
			set
			{
				this.Oooo._O0o..GroupBackColor = value;
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x00069D91 File Offset: 0x00067F91
		// (set) Token: 0x0600101A RID: 4122 RVA: 0x00069D9E File Offset: 0x00067F9E
		[Description("空白区背景颜色")]
		[o_oo_oOo__(14.0)]
		[Category("配色")]
		public Color EmptyAreaBackColor
		{
			get
			{
				return this.Oooo._O0o..EmptyAreaBackColor;
			}
			set
			{
				this.Oooo._O0o..EmptyAreaBackColor = value;
			}
		}

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x00069DAC File Offset: 0x00067FAC
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x00069DB9 File Offset: 0x00067FB9
		[o_oo_oOo__(16.0)]
		[Category("配色")]
		[Description("高亮区背景颜色")]
		public Color HighlightBackColor
		{
			get
			{
				return this.Oooo._O0o..HighlightBackColor;
			}
			set
			{
				this.Oooo._O0o..HighlightBackColor = value;
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00069DC7 File Offset: 0x00067FC7
		// (set) Token: 0x0600101E RID: 4126 RVA: 0x00069DD4 File Offset: 0x00067FD4
		[o_oo_oOo__(17.0)]
		[Category("配色")]
		[Description("高亮区文字颜色")]
		public Color HighlightForeColor
		{
			get
			{
				return this.Oooo._O0o..HighlightForeColor;
			}
			set
			{
				this.Oooo._O0o..HighlightForeColor = value;
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x00069DE2 File Offset: 0x00067FE2
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x00069DEF File Offset: 0x00067FEF
		[Category("配色")]
		[Description("拖动任务条时拖动框的颜色")]
		[o_oo_oOo__(18.0)]
		[ooOO_0o__oO(true)]
		public Color MarqueeColor
		{
			get
			{
				return this.Oooo._O0o..MarqueeColor;
			}
			set
			{
				this.Oooo._O0o..MarqueeColor = value;
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x00069DFD File Offset: 0x00067FFD
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x00069E0A File Offset: 0x0006800A
		[Category("配色")]
		[Description("非工作日的背景颜色")]
		[o_oo_oOo__(19.0)]
		[ooOO_0o__oO(true)]
		public Color NonworkingTimeColor
		{
			get
			{
				return this.Oooo._O0o..NonworkingTimeColor;
			}
			set
			{
				this.Oooo._O0o..NonworkingTimeColor = value;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00069E18 File Offset: 0x00068018
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00069E25 File Offset: 0x00068025
		[Description("项目开始日线和结束日线的颜色")]
		[o_oo_oOo__(20.0)]
		[Category("配色")]
		[ooOO_0o__oO(true)]
		public Color StartFinishLineColor
		{
			get
			{
				return this.Oooo._O0o..StartFinishLineColor;
			}
			set
			{
				this.Oooo._O0o..StartFinishLineColor = value;
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x00069E33 File Offset: 0x00068033
		// (set) Token: 0x06001026 RID: 4134 RVA: 0x00069E40 File Offset: 0x00068040
		[o_oo_oOo__(21.0)]
		[Category("配色")]
		[Description("今日时间线的颜色")]
		[ooOO_0o__oO(true)]
		public Color TodayLineColor
		{
			get
			{
				return this.Oooo._O0o..TodayLineColor;
			}
			set
			{
				this.Oooo._O0o..TodayLineColor = value;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x00069E4E File Offset: 0x0006804E
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x00069E5B File Offset: 0x0006805B
		[Category("配色")]
		[Description("工具栏背景颜色")]
		[o_oo_oOo__(22.0)]
		public Color ToolbarBackColor
		{
			get
			{
				return this.Oooo._O0o..ToolbarBackColor;
			}
			set
			{
				this.Oooo._O0o..ToolbarBackColor = value;
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x00069E69 File Offset: 0x00068069
		// (set) Token: 0x0600102A RID: 4138 RVA: 0x00069E76 File Offset: 0x00068076
		[Category("配色")]
		[Description("表格和甘特图之间的分隔条的颜色")]
		[o_oo_oOo__(23.0)]
		public Color SplitterColor
		{
			get
			{
				return this.Oooo._O0o..SplitterColor;
			}
			set
			{
				this.Oooo._O0o..SplitterColor = value;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x00069E84 File Offset: 0x00068084
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x00069E8C File Offset: 0x0006808C
		[o_00__("4043")]
		[Description("编辑任务后触发")]
		[Category("GanttView事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString AfterEditTask
		{
			get
			{
				return this.o_0o_.__OO0_oo.;
			}
			set
			{
				this.o_0o_.__OO0_oo. = value;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00069E95 File Offset: 0x00068095
		// (set) Token: 0x0600102E RID: 4142 RVA: 0x00069E9D File Offset: 0x0006809D
		[Description("编辑任务前触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("4043")]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		[Category("GanttView事件")]
		public EventString BeforeEditTask
		{
			get
			{
				return this.OO__0.oO_O_Oo0.;
			}
			set
			{
				this.OO__0.oO_O_Oo0. = value;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x00069EA6 File Offset: 0x000680A6
		// (set) Token: 0x06001030 RID: 4144 RVA: 0x00069EAE File Offset: 0x000680AE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("GanttView事件")]
		[o_oo_oOo__(3.0)]
		[o_00__("4043")]
		[Description("增加任务前触发")]
		[O0_O0O(true)]
		public EventString BeforeAddTask
		{
			get
			{
				return this.oOo.OOO_o0O_.;
			}
			set
			{
				this.oOo.OOO_o0O_. = value;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x00069EB7 File Offset: 0x000680B7
		// (set) Token: 0x06001032 RID: 4146 RVA: 0x00069EBF File Offset: 0x000680BF
		[Category("GanttView事件")]
		[Description("删除任务前触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.0)]
		[o_00__("4043")]
		[O0_O0O(true)]
		public EventString BeforeRemoveTask
		{
			get
			{
				return this.o_ooo0_Oooo._.;
			}
			set
			{
				this.o_ooo0_Oooo._. = value;
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00069EC8 File Offset: 0x000680C8
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x00069ED0 File Offset: 0x000680D0
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[Category("GanttView事件")]
		[Description("移动任务前触发")]
		[O0_O0O(true)]
		[o_00__("4043")]
		public EventString BeforeMoveTasks
		{
			get
			{
				return this.O.Oo__0o__.;
			}
			set
			{
				this.O.Oo__0o__. = value;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x00069ED9 File Offset: 0x000680D9
		// (set) Token: 0x06001036 RID: 4150 RVA: 0x00069EE1 File Offset: 0x000680E1
		[o_00__("4043")]
		[Category("GanttView事件")]
		[Description("单击任务条后触发")]
		[o_oo_oOo__(6.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString TaskBarClick
		{
			get
			{
				return this.oO_.OoOO.;
			}
			set
			{
				this.oO_.OoOO. = value;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00069EEA File Offset: 0x000680EA
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x00069EF2 File Offset: 0x000680F2
		[o_oo_oOo__(7.0)]
		[Category("GanttView事件")]
		[Description("单击任务条后触发")]
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.O_oo.00O_0o_0o.;
			}
			set
			{
				this.O_oo.00O_0o_0o. = value;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00069EFB File Offset: 0x000680FB
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x00069F03 File Offset: 0x00068103
		[o_00__("4043")]
		[Description("显示任务提示信息时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(7.0)]
		[O0_O0O(true)]
		[Category("GanttView事件")]
		public EventString TaskBarTooltip
		{
			get
			{
				return this.o0O._0O.;
			}
			set
			{
				this.o0O._0O. = value;
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00069F0C File Offset: 0x0006810C
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x00069F14 File Offset: 0x00068114
		[Description("绘制单元格时触发")]
		[o_00__("4043")]
		[o_oo_oOo__(8.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("GanttView事件")]
		[O0_O0O(true)]
		public EventString PaintDay
		{
			get
			{
				return this.O_o0O.0OOo000_.;
			}
			set
			{
				this.O_o0O.0OOo000_. = value;
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x00069F1D File Offset: 0x0006811D
		// (set) Token: 0x0600103E RID: 4158 RVA: 0x00069F25 File Offset: 0x00068125
		[Category("GanttView事件")]
		[o_oo_oOo__(9.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("4043")]
		[DisplayName("StripItemClik")]
		[Description("单击工具栏按钮后触发")]
		[O0_O0O(true)]
		public EventString GannttStripItemClik
		{
			get
			{
				return this.oO.oo_.;
			}
			set
			{
				this.oO.oo_. = value;
			}
		}

		// Token: 0x04000621 RID: 1569
		internal GanttView <<EMPTY_NAME>>;

		// Token: 0x04000622 RID: 1570
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000623 RID: 1571
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000624 RID: 1572
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000625 RID: 1573
		public EventString <<EMPTY_NAME>>;

		// Token: 0x04000626 RID: 1574
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000627 RID: 1575
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000628 RID: 1576
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000629 RID: 1577
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400062A RID: 1578
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400062B RID: 1579
		private EventString <<EMPTY_NAME>>;
	}
}
