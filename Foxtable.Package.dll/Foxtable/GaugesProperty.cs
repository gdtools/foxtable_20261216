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
	// Token: 0x02000168 RID: 360
	internal class GaugesProperty : ControlPropertyBase
	{
		// Token: 0x0600108F RID: 4239 RVA: 0x0006A3C0 File Offset: 0x000685C0
		internal GaugesProperty(ControlHolder A_0) : base(A_0)
		{
			this.O.0o_OO__0_. = (oO0O)A_0.ChildControl;
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0006A3DA File Offset: 0x000685DA
		[ooOO_0o__oO(true)]
		[Category("基本")]
		[o_oo_oOo__(12.0)]
		[Editor(typeof(oOo0_o0), typeof(UITypeEditor))]
		[MergableProperty(true)]
		public GaugeCollection Gauges
		{
			get
			{
				return this.O.0o_OO__0_..Gauges;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0006A3E7 File Offset: 0x000685E7
		[o_oo_oOo__(-19.0)]
		[MergableProperty(true)]
		[Category("杂项")]
		[Editor(typeof(O0o), typeof(UITypeEditor))]
		[ooOO_0o__oO(true)]
		public ShapeCollection FaceShapes
		{
			get
			{
				return this.O.0o_OO__0_..FaceShapes;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0006A3F4 File Offset: 0x000685F4
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(-20.0)]
		[Editor(typeof(O0o), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[Category("杂项")]
		public ShapeCollection CoverShapes
		{
			get
			{
				return this.O.0o_OO__0_..CoverShapes;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0006A401 File Offset: 0x00068601
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x0006A409 File Offset: 0x00068609
		[o_00__("3920")]
		[Description("单击某个组件时触发")]
		[o_oo_oOo__(0.5)]
		[DisplayName("ItemClick")]
		[Category("Gauge事件")]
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

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0006A412 File Offset: 0x00068612
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x0006A41A File Offset: 0x0006861A
		[DisplayName("ItemDoubleClick")]
		[o_oo_oOo__(0.6)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("双击某个组件时触发")]
		[o_00__("3920")]
		[Category("Gauge事件")]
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

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0006A423 File Offset: 0x00068623
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x0006A42B File Offset: 0x0006862B
		[Description("当鼠标悬停在某个组件并按下鼠标时触发")]
		[o_oo_oOo__(0.7)]
		[Category("Gauge事件")]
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

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0006A434 File Offset: 0x00068634
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x0006A43C File Offset: 0x0006863C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3920")]
		[o_oo_oOo__(0.8)]
		[DisplayName("ItemMouseUp")]
		[Description("当鼠标悬停在某个组件并松开鼠标时触发")]
		[O0_O0O(true)]
		[Category("Gauge事件")]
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

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0006A445 File Offset: 0x00068645
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x0006A44D File Offset: 0x0006864D
		[o_00__("3920")]
		[DisplayName("ItemMouseEnter")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("当鼠标进入某个组件时触发")]
		[Category("Gauge事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.9)]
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

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0006A456 File Offset: 0x00068656
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0006A45E File Offset: 0x0006865E
		[o_00__("3920")]
		[Category("Gauge事件")]
		[o_oo_oOo__(1.0)]
		[DisplayName("ItemMouseLeave")]
		[Description("当鼠标离开某个组件时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0006A467 File Offset: 0x00068667
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0006A46F File Offset: 0x0006866F
		[o_00__("3920")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("Gauge事件")]
		[DisplayName("ItemMouseMove")]
		[Description("当鼠标经过某个组件时触发")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0006A478 File Offset: 0x00068678
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0006A480 File Offset: 0x00068680
		[o_00__("3920")]
		[DisplayName("ItemStateChanged")]
		[o_oo_oOo__(1.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("Gauge事件")]
		[Description("当某个组件的状态改变时触发")]
		[O0_O0O(true)]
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

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0006A489 File Offset: 0x00068689
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0006A491 File Offset: 0x00068691
		[Category("Gauge事件")]
		[DisplayName("FormatLabel")]
		[o_oo_oOo__(1.3)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3929")]
		[Description("格式化标签时触发")]
		[O0_O0O(true)]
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

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0006A49A File Offset: 0x0006869A
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0006A4A2 File Offset: 0x000686A2
		[o_oo_oOo__(1.4)]
		[DisplayName("PointerValueChanged")]
		[Description("指针值发生变化后触发")]
		[Category("Gauge事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3934")]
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

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0006A4AB File Offset: 0x000686AB
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0006A4B3 File Offset: 0x000686B3
		[o_oo_oOo__(0.2)]
		[Description("开始拖拽某个指针时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3920")]
		[O0_O0O(true)]
		[Category("Gauge事件")]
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

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0006A4BC File Offset: 0x000686BC
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0006A4C4 File Offset: 0x000686C4
		[o_oo_oOo__(0.3)]
		[Category("Gauge事件")]
		[o_00__("3920")]
		[Description("结束拖拽某个指针时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0006A4CD File Offset: 0x000686CD
		// (set) Token: 0x060010AC RID: 4268 RVA: 0x0006A4D5 File Offset: 0x000686D5
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("3920")]
		[Category("Gauge事件")]
		[Description("按ESC键取消拖拽某个指针后触发")]
		[O0_O0O(true)]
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

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0006A4DE File Offset: 0x000686DE
		// (set) Token: 0x060010AE RID: 4270 RVA: 0x0006A4E6 File Offset: 0x000686E6
		[o_00__("3920")]
		[Category("Gauge事件")]
		[Description("在拖拽某个指针的过程中触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0006A4EF File Offset: 0x000686EF
		// (set) Token: 0x060010B0 RID: 4272 RVA: 0x0006A4F7 File Offset: 0x000686F7
		[DisplayName("背景图片")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(false)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("外观")]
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

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0006A511 File Offset: 0x00068711
		// (set) Token: 0x060010B2 RID: 4274 RVA: 0x0006A51E File Offset: 0x0006871E
		[DefaultValue(1)]
		[MergableProperty(false)]
		[Category("外观")]
		[o_oo_oOo__(4.0)]
		[DisplayName("背景布局")]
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

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0006A52C File Offset: 0x0006872C
		// (set) Token: 0x060010B4 RID: 4276 RVA: 0x0006A56C File Offset: 0x0006876C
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

		// Token: 0x04000649 RID: 1609
		private oO0O <<EMPTY_NAME>>;

		// Token: 0x0400064A RID: 1610
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400064B RID: 1611
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400064C RID: 1612
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400064D RID: 1613
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400064E RID: 1614
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400064F RID: 1615
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000650 RID: 1616
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000651 RID: 1617
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000652 RID: 1618
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000653 RID: 1619
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000654 RID: 1620
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000655 RID: 1621
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000656 RID: 1622
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000657 RID: 1623
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000658 RID: 1624
		private string <<EMPTY_NAME>>;
	}
}
