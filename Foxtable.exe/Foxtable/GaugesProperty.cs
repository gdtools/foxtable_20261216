using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using C1.Win.C1Gauge;

namespace Foxtable
{
	// Token: 0x02000175 RID: 373
	internal class GaugesProperty : ControlPropertyBase
	{
		// Token: 0x06001195 RID: 4501 RVA: 0x0007F7F4 File Offset: 0x0007D9F4
		internal GaugesProperty(ControlHolder A_0) : base(A_0)
		{
			this.O.0o_OO__0_. = (oO0O)A_0.ChildControl;
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x0007F80E File Offset: 0x0007DA0E
		[Editor(typeof(oOo0_o0), typeof(UITypeEditor))]
		[Category("基本")]
		[ooOO_0o__oO(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(12.0)]
		public GaugeCollection Gauges
		{
			get
			{
				return this.O.0o_OO__0_..Gauges;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0007F81B File Offset: 0x0007DA1B
		[Editor(typeof(O0o), typeof(UITypeEditor))]
		[Category("杂项")]
		[o_oo_oOo__(-19.0)]
		[ooOO_0o__oO(true)]
		[MergableProperty(true)]
		public ShapeCollection FaceShapes
		{
			get
			{
				return this.O.0o_OO__0_..FaceShapes;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0007F828 File Offset: 0x0007DA28
		[o_oo_oOo__(-20.0)]
		[ooOO_0o__oO(true)]
		[MergableProperty(true)]
		[Category("杂项")]
		[Editor(typeof(O0o), typeof(UITypeEditor))]
		public ShapeCollection CoverShapes
		{
			get
			{
				return this.O.0o_OO__0_..CoverShapes;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0007F835 File Offset: 0x0007DA35
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0007F83D File Offset: 0x0007DA3D
		[Category("Gauge事件")]
		[Description("单击某个组件时触发")]
		[o_00__("3920")]
		[DisplayName("ItemClick")]
		[o_oo_oOo__(0.5)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString GaugeItemClick
		{
			get
			{
				return this.o_Oo.00.;
			}
			set
			{
				this.o_Oo.00. = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x0007F846 File Offset: 0x0007DA46
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x0007F84E File Offset: 0x0007DA4E
		[Description("双击某个组件时触发")]
		[o_oo_oOo__(0.6)]
		[Category("Gauge事件")]
		[DisplayName("ItemDoubleClick")]
		[o_00__("3920")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString GaugeItemDoubleClick
		{
			get
			{
				return this.o0.____oO0.;
			}
			set
			{
				this.o0.____oO0. = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0007F857 File Offset: 0x0007DA57
		// (set) Token: 0x0600119E RID: 4510 RVA: 0x0007F85F File Offset: 0x0007DA5F
		[Category("Gauge事件")]
		[Description("当鼠标悬停在某个组件并按下鼠标时触发")]
		[o_oo_oOo__(0.7)]
		[DisplayName("ItemMouseDown")]
		[o_00__("3920")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString GaugeItemMouseDown
		{
			get
			{
				return this.o_00__o.0.;
			}
			set
			{
				this.o_00__o.0. = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0007F868 File Offset: 0x0007DA68
		// (set) Token: 0x060011A0 RID: 4512 RVA: 0x0007F870 File Offset: 0x0007DA70
		[DisplayName("ItemMouseUp")]
		[Category("Gauge事件")]
		[Description("当鼠标悬停在某个组件并松开鼠标时触发")]
		[o_00__("3920")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.8)]
		public EventString GaugeItemMouseUp
		{
			get
			{
				return this.oo.0O_O.;
			}
			set
			{
				this.oo.0O_O. = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0007F879 File Offset: 0x0007DA79
		// (set) Token: 0x060011A2 RID: 4514 RVA: 0x0007F881 File Offset: 0x0007DA81
		[Category("Gauge事件")]
		[Description("当鼠标进入某个组件时触发")]
		[o_00__("3920")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.9)]
		[DisplayName("ItemMouseEnter")]
		[O0_O0O(true)]
		public EventString GaugeItemMouseEnter
		{
			get
			{
				return this.oO.00000oO0.;
			}
			set
			{
				this.oO.00000oO0. = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0007F88A File Offset: 0x0007DA8A
		// (set) Token: 0x060011A4 RID: 4516 RVA: 0x0007F892 File Offset: 0x0007DA92
		[Description("当鼠标离开某个组件时触发")]
		[DisplayName("ItemMouseLeave")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3920")]
		[Category("Gauge事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString GaugeItemMouseLeave
		{
			get
			{
				return this.O0O.O0.;
			}
			set
			{
				this.O0O.O0. = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0007F89B File Offset: 0x0007DA9B
		// (set) Token: 0x060011A6 RID: 4518 RVA: 0x0007F8A3 File Offset: 0x0007DAA3
		[Description("当鼠标经过某个组件时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[DisplayName("ItemMouseMove")]
		[o_oo_oOo__(1.1)]
		[Category("Gauge事件")]
		[o_00__("3920")]
		public EventString GaugeItemMouseMove
		{
			get
			{
				return this.oO_O0.oo.;
			}
			set
			{
				this.oO_O0.oo. = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0007F8AC File Offset: 0x0007DAAC
		// (set) Token: 0x060011A8 RID: 4520 RVA: 0x0007F8B4 File Offset: 0x0007DAB4
		[Category("Gauge事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3920")]
		[Description("当某个组件的状态改变时触发")]
		[O0_O0O(true)]
		[DisplayName("ItemStateChanged")]
		[o_oo_oOo__(1.2)]
		public EventString GaugeItemStateChanged
		{
			get
			{
				return this.O0_O__._o_.;
			}
			set
			{
				this.O0_O__._o_. = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0007F8BD File Offset: 0x0007DABD
		// (set) Token: 0x060011AA RID: 4522 RVA: 0x0007F8C5 File Offset: 0x0007DAC5
		[o_00__("3929")]
		[o_oo_oOo__(1.3)]
		[DisplayName("FormatLabel")]
		[Description("格式化标签时触发")]
		[O0_O0O(true)]
		[Category("Gauge事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString GaugeFormatLabel
		{
			get
			{
				return this.O__o__O0.00o_.;
			}
			set
			{
				this.O__o__O0.00o_. = value;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0007F8CE File Offset: 0x0007DACE
		// (set) Token: 0x060011AC RID: 4524 RVA: 0x0007F8D6 File Offset: 0x0007DAD6
		[Description("指针值发生变化后触发")]
		[o_00__("3934")]
		[DisplayName("PointerValueChanged")]
		[o_oo_oOo__(1.4)]
		[Category("Gauge事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString GaugePointerValueChanged
		{
			get
			{
				return this.oOO__OO0O00._.;
			}
			set
			{
				this.oOO__OO0O00._. = value;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0007F8DF File Offset: 0x0007DADF
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0007F8E7 File Offset: 0x0007DAE7
		[Description("开始拖拽某个指针时触发")]
		[o_oo_oOo__(0.2)]
		[Category("Gauge事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_00__("3920")]
		public EventString PointerDragBegin
		{
			get
			{
				return this.OOOOo0o0.OOoOO.;
			}
			set
			{
				this.OOOOo0o0.OOoOO. = value;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0007F8F0 File Offset: 0x0007DAF0
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0007F8F8 File Offset: 0x0007DAF8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("Gauge事件")]
		[Description("结束拖拽某个指针时触发")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
		[o_00__("3920")]
		public EventString PointerDragEnd
		{
			get
			{
				return this.o_o_ooo0.0o.;
			}
			set
			{
				this.o_o_ooo0.0o. = value;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0007F901 File Offset: 0x0007DB01
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0007F909 File Offset: 0x0007DB09
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.4)]
		[Category("Gauge事件")]
		[O0_O0O(true)]
		[o_00__("3920")]
		[Description("按ESC键取消拖拽某个指针后触发")]
		public EventString PointerDragCancel
		{
			get
			{
				return this.o__o._O_.;
			}
			set
			{
				this.o__o._O_. = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0007F912 File Offset: 0x0007DB12
		// (set) Token: 0x060011B4 RID: 4532 RVA: 0x0007F91A File Offset: 0x0007DB1A
		[Category("Gauge事件")]
		[o_00__("3920")]
		[Description("在拖拽某个指针的过程中触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.1)]
		[O0_O0O(true)]
		public EventString PointerDragMove
		{
			get
			{
				return this.oOO_0__0_O._O0.;
			}
			set
			{
				this.oOO_0__0_O._O0. = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x0007F923 File Offset: 0x0007DB23
		// (set) Token: 0x060011B6 RID: 4534 RVA: 0x0007F92B File Offset: 0x0007DB2B
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		[DisplayName("背景图片")]
		[MergableProperty(false)]
		public string BackGroundImageFile
		{
			get
			{
				return this.o_Oo.00.;
			}
			set
			{
				this.o_Oo.00. = value;
				this.O.0o_OO__0_..BackgroundImage = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0007F945 File Offset: 0x0007DB45
		// (set) Token: 0x060011B8 RID: 4536 RVA: 0x0007F952 File Offset: 0x0007DB52
		[o_oo_oOo__(4.0)]
		[DisplayName("背景布局")]
		[MergableProperty(false)]
		[DefaultValue(1)]
		[Category("外观")]
		public ImageLayout BackgroundImageLayout
		{
			get
			{
				return this.O.0o_OO__0_..BackgroundImageLayout;
			}
			set
			{
				this.O.0o_OO__0_..BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0007F960 File Offset: 0x0007DB60
		// (set) Token: 0x060011BA RID: 4538 RVA: 0x0007F9A0 File Offset: 0x0007DBA0
		[Browsable(false)]
		public string Settings
		{
			get
			{
				string tempFileName = Path.GetTempFileName();
				this.O.0o_OO__0_..Save(tempFileName, Encoding.UTF8);
				string result = OO_00oOO.FileSys.ReadAllText(tempFileName, Encoding.UTF8);
				OO_00oOO.FileSys.DeleteFile(tempFileName);
				return result;
			}
			set
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(value);
				this.O.0o_OO__0_..Load(xmlDocument);
			}
		}

		// Token: 0x040006BD RID: 1725
		private oO0O <<EMPTY_NAME>>;

		// Token: 0x040006BE RID: 1726
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006BF RID: 1727
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C0 RID: 1728
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C1 RID: 1729
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C2 RID: 1730
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C3 RID: 1731
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C4 RID: 1732
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C5 RID: 1733
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C6 RID: 1734
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C7 RID: 1735
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C8 RID: 1736
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006C9 RID: 1737
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006CA RID: 1738
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006CB RID: 1739
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006CC RID: 1740
		private string <<EMPTY_NAME>>;
	}
}
