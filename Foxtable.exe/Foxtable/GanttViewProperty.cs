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
	// Token: 0x02000173 RID: 371
	internal class GanttViewProperty : ControlPropertyBase
	{
		// Token: 0x060010FC RID: 4348 RVA: 0x0007EF6A File Offset: 0x0007D16A
		internal GanttViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oooo._O0o. = (GanttView)A_0.ChildControl;
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0007EF84 File Offset: 0x0007D184
		// (set) Token: 0x060010FE RID: 4350 RVA: 0x0007EFC4 File Offset: 0x0007D1C4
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

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0007F016 File Offset: 0x0007D216
		[DisplayName("表格列")]
		[ooOO_0o__oO(true)]
		[Editor("C1.Win.C1GanttView.Design.ColumnCollectionEditor, C1.Win.C1GanttView.4.Design", typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("基本")]
		public ColumnCollection Columns
		{
			get
			{
				return this.Oooo._O0o..Columns;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0007F023 File Offset: 0x0007D223
		[ooOO_0o__oO(true)]
		[Editor("C1.Win.C1GanttView.Design.BarStyleCollectionEditor, C1.Win.C1GanttView.4.Design", typeof(UITypeEditor))]
		[o_oo_oOo__(6.0)]
		[DisplayName("默认样式")]
		[Category("基本")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public BarStyleCollection BarStyles
		{
			get
			{
				return this.Oooo._O0o..BarStyles;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0007F030 File Offset: 0x0007D230
		// (set) Token: 0x06001102 RID: 4354 RVA: 0x0007F03D File Offset: 0x0007D23D
		[DisplayName("表格宽度")]
		[Category("基本")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(6.9)]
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0007F04B File Offset: 0x0007D24B
		// (set) Token: 0x06001104 RID: 4356 RVA: 0x0007F058 File Offset: 0x0007D258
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

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0007F066 File Offset: 0x0007D266
		// (set) Token: 0x06001106 RID: 4358 RVA: 0x0007F073 File Offset: 0x0007D273
		[Category("外观")]
		[DisplayName("边框")]
		[ooOO_0o__oO(true)]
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

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0007F081 File Offset: 0x0007D281
		// (set) Token: 0x06001108 RID: 4360 RVA: 0x0007F08E File Offset: 0x0007D28E
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(1.0)]
		[Category("配色")]
		[Description("显示前驱任务和后续任务之间的连接线")]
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0007F09C File Offset: 0x0007D29C
		// (set) Token: 0x0600110A RID: 4362 RVA: 0x0007F0A9 File Offset: 0x0007D2A9
		[Description("是否用不同的背景颜色绘制非工作日")]
		[o_oo_oOo__(2.0)]
		[ooOO_0o__oO(true)]
		[Category("配色")]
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0007F0B7 File Offset: 0x0007D2B7
		// (set) Token: 0x0600110C RID: 4364 RVA: 0x0007F0C4 File Offset: 0x0007D2C4
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(3.0)]
		[Description("是否高亮显示项目的起始日期和结束日期")]
		[Category("配色")]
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

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0007F0D2 File Offset: 0x0007D2D2
		// (set) Token: 0x0600110E RID: 4366 RVA: 0x0007F0DF File Offset: 0x0007D2DF
		[Description("是否高亮显示今天的日期")]
		[ooOO_0o__oO(true)]
		[Category("配色")]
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

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0007F0ED File Offset: 0x0007D2ED
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x0007F0FA File Offset: 0x0007D2FA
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

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0007F108 File Offset: 0x0007D308
		// (set) Token: 0x06001112 RID: 4370 RVA: 0x0007F115 File Offset: 0x0007D315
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

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0007F123 File Offset: 0x0007D323
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x0007F130 File Offset: 0x0007D330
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

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x0007F13E File Offset: 0x0007D33E
		// (set) Token: 0x06001116 RID: 4374 RVA: 0x0007F14B File Offset: 0x0007D34B
		[Category("配色")]
		[Description("列标题和行号背景颜色")]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0007F159 File Offset: 0x0007D359
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0007F166 File Offset: 0x0007D366
		[Category("配色")]
		[Description("表格线颜色")]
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x0007F174 File Offset: 0x0007D374
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0007F181 File Offset: 0x0007D381
		[Description("标题行和行号的表格线颜色")]
		[o_oo_oOo__(9.1)]
		[Category("配色")]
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

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0007F18F File Offset: 0x0007D38F
		// (set) Token: 0x0600111C RID: 4380 RVA: 0x0007F19C File Offset: 0x0007D39C
		[Description("任务条文字颜色")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(11.0)]
		[Category("配色")]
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

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0007F1AA File Offset: 0x0007D3AA
		// (set) Token: 0x0600111E RID: 4382 RVA: 0x0007F1B7 File Offset: 0x0007D3B7
		[ooOO_0o__oO(true)]
		[Category("配色")]
		[Description("分组行的背景颜色")]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0007F1C5 File Offset: 0x0007D3C5
		// (set) Token: 0x06001120 RID: 4384 RVA: 0x0007F1D2 File Offset: 0x0007D3D2
		[Category("配色")]
		[Description("空白区背景颜色")]
		[o_oo_oOo__(14.0)]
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

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x0007F1E0 File Offset: 0x0007D3E0
		// (set) Token: 0x06001122 RID: 4386 RVA: 0x0007F1ED File Offset: 0x0007D3ED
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

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0007F1FB File Offset: 0x0007D3FB
		// (set) Token: 0x06001124 RID: 4388 RVA: 0x0007F208 File Offset: 0x0007D408
		[Description("高亮区文字颜色")]
		[o_oo_oOo__(17.0)]
		[Category("配色")]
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

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0007F216 File Offset: 0x0007D416
		// (set) Token: 0x06001126 RID: 4390 RVA: 0x0007F223 File Offset: 0x0007D423
		[o_oo_oOo__(18.0)]
		[ooOO_0o__oO(true)]
		[Category("配色")]
		[Description("拖动任务条时拖动框的颜色")]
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

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0007F231 File Offset: 0x0007D431
		// (set) Token: 0x06001128 RID: 4392 RVA: 0x0007F23E File Offset: 0x0007D43E
		[Category("配色")]
		[Description("非工作日的背景颜色")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(19.0)]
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

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0007F24C File Offset: 0x0007D44C
		// (set) Token: 0x0600112A RID: 4394 RVA: 0x0007F259 File Offset: 0x0007D459
		[ooOO_0o__oO(true)]
		[Description("项目开始日线和结束日线的颜色")]
		[o_oo_oOo__(20.0)]
		[Category("配色")]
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

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0007F267 File Offset: 0x0007D467
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x0007F274 File Offset: 0x0007D474
		[Category("配色")]
		[Description("今日时间线的颜色")]
		[o_oo_oOo__(21.0)]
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

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0007F282 File Offset: 0x0007D482
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0007F28F File Offset: 0x0007D48F
		[Description("工具栏背景颜色")]
		[o_oo_oOo__(22.0)]
		[Category("配色")]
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

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0007F29D File Offset: 0x0007D49D
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0007F2AA File Offset: 0x0007D4AA
		[Category("配色")]
		[o_oo_oOo__(23.0)]
		[Description("表格和甘特图之间的分隔条的颜色")]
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

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0007F2B8 File Offset: 0x0007D4B8
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x0007F2C0 File Offset: 0x0007D4C0
		[o_00__("4043")]
		[o_oo_oOo__(1.0)]
		[Category("GanttView事件")]
		[Description("编辑任务后触发")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0007F2C9 File Offset: 0x0007D4C9
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0007F2D1 File Offset: 0x0007D4D1
		[Category("GanttView事件")]
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		[Description("编辑任务前触发")]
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

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x0007F2DA File Offset: 0x0007D4DA
		// (set) Token: 0x06001136 RID: 4406 RVA: 0x0007F2E2 File Offset: 0x0007D4E2
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("4043")]
		[Description("增加任务前触发")]
		[o_oo_oOo__(3.0)]
		[Category("GanttView事件")]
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

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0007F2EB File Offset: 0x0007D4EB
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x0007F2F3 File Offset: 0x0007D4F3
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("删除任务前触发")]
		[o_oo_oOo__(4.0)]
		[Category("GanttView事件")]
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x0007F2FC File Offset: 0x0007D4FC
		// (set) Token: 0x0600113A RID: 4410 RVA: 0x0007F304 File Offset: 0x0007D504
		[o_00__("4043")]
		[Description("移动任务前触发")]
		[Category("GanttView事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600113B RID: 4411 RVA: 0x0007F30D File Offset: 0x0007D50D
		// (set) Token: 0x0600113C RID: 4412 RVA: 0x0007F315 File Offset: 0x0007D515
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击任务条后触发")]
		[Category("GanttView事件")]
		[o_oo_oOo__(6.0)]
		[o_00__("4043")]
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

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0007F31E File Offset: 0x0007D51E
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x0007F326 File Offset: 0x0007D526
		[Category("GanttView事件")]
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(7.0)]
		[Description("单击任务条后触发")]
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

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0007F32F File Offset: 0x0007D52F
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x0007F337 File Offset: 0x0007D537
		[o_00__("4043")]
		[Description("显示任务提示信息时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("GanttView事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0007F340 File Offset: 0x0007D540
		// (set) Token: 0x06001142 RID: 4418 RVA: 0x0007F348 File Offset: 0x0007D548
		[o_oo_oOo__(8.0)]
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("绘制单元格时触发")]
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

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0007F351 File Offset: 0x0007D551
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x0007F359 File Offset: 0x0007D559
		[DisplayName("StripItemClik")]
		[o_00__("4043")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击工具栏按钮后触发")]
		[Category("GanttView事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x04000695 RID: 1685
		internal GanttView <<EMPTY_NAME>>;

		// Token: 0x04000696 RID: 1686
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000697 RID: 1687
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000698 RID: 1688
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000699 RID: 1689
		public EventString <<EMPTY_NAME>>;

		// Token: 0x0400069A RID: 1690
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400069B RID: 1691
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400069C RID: 1692
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400069D RID: 1693
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400069E RID: 1694
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400069F RID: 1695
		private EventString <<EMPTY_NAME>>;
	}
}
