using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.Interop;
using C1.Win.Map;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000169 RID: 361
	internal class MapProperty : ControlPropertyBase
	{
		// Token: 0x060010B5 RID: 4277 RVA: 0x0006A592 File Offset: 0x00068792
		internal MapProperty(ControlHolder A_0) : base(A_0)
		{
			this.oo.Oo____. = TileSoureEnum.None;
			this.oo.Oo____. = (GeoMap)A_0.ChildControl;
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x0006A5B3 File Offset: 0x000687B3
		// (set) Token: 0x060010B7 RID: 4279 RVA: 0x0006A5BC File Offset: 0x000687BC
		[DisplayName("地图来源")]
		[Category("地图")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.0)]
		public TileSoureEnum TileSource
		{
			get
			{
				return this.oo.Oo____.;
			}
			set
			{
				this.oo.Oo____. = value;
				switch (value)
				{
				case TileSoureEnum.None:
				case TileSoureEnum.Custom:
					this.oo.Oo____..TileLayer.TileSource = null;
					return;
				case TileSoureEnum.Road:
					this.oo.Oo____..TileLayer.TileSource = new VirtualEarthRoadSource();
					return;
				case TileSoureEnum.Aerial:
					this.oo.Oo____..TileLayer.TileSource = new VirtualEarthAerialSource();
					return;
				case TileSoureEnum.Hybrid:
					this.oo.Oo____..TileLayer.TileSource = new VirtualEarthHybridSource();
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0006A640 File Offset: 0x00068840
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x0006A648 File Offset: 0x00068848
		[Description("获取地图瓦片的时候执行")]
		[o_00__("")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("地图")]
		[o_oo_oOo__(1.0)]
		public EventString GetMapTile
		{
			get
			{
				return this.o.OOo_0_Oo00.;
			}
			set
			{
				this.o.OOo_0_Oo00. = value;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x0006A651 File Offset: 0x00068851
		// (set) Token: 0x060010BB RID: 4283 RVA: 0x0006A659 File Offset: 0x00068859
		[Description("绘制自定义标记的时候执行")]
		[o_00__("")]
		[Category("地图")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString OwerDrawMark
		{
			get
			{
				return this.OO_0__0o00_.O.;
			}
			set
			{
				this.OO_0__0o00_.O. = value;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x0006A662 File Offset: 0x00068862
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x0006A66A File Offset: 0x0006886A
		[o_00__("")]
		[Description("获取自定义形状的绘制区域时执行")]
		[Category("地图")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString GetDrawingBounds
		{
			get
			{
				return this.OOoo0o0.O__.;
			}
			set
			{
				this.OOoo0o0.O__. = value;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0006A673 File Offset: 0x00068873
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x0006A67B File Offset: 0x0006887B
		[o_00__("")]
		[O0_O0O(true)]
		[Description("绘制虚拟矢量层的时候执行")]
		[o_oo_oOo__(3.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("地图")]
		public EventString GetVirtualItems
		{
			get
			{
				return this.O_o_O.0O_o_oo.;
			}
			set
			{
				this.O_o_O.0O_o_oo. = value;
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0006A684 File Offset: 0x00068884
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0006A68C File Offset: 0x0006888C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("地图中心位置发生改变的时候执行")]
		[Category("地图")]
		[o_oo_oOo__(5.0)]
		[o_00__("")]
		[O0_O0O(true)]
		public EventString CenterChanged
		{
			get
			{
				return this.o0_0o0OOO.o0.;
			}
			set
			{
				this.o0_0o0OOO.o0. = value;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0006A695 File Offset: 0x00068895
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0006A69D File Offset: 0x0006889D
		[o_00__("")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("地图")]
		[Description("地图中心位置发生改变的时候执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		public EventString ZoomChanged
		{
			get
			{
				return this.oOoOOoOO._o.;
			}
			set
			{
				this.oOoOOoOO._o. = value;
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0006A6A6 File Offset: 0x000688A6
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x0006A6BE File Offset: 0x000688BE
		[o_oo_oOo__(2.0)]
		[DisplayName("缩放级别")]
		[Category("地图")]
		public double Zoom
		{
			get
			{
				return Math.Round(this.oo.Oo____..Viewport.Zoom, 6);
			}
			set
			{
				this.oo.Oo____..Viewport.Zoom = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0006A6D1 File Offset: 0x000688D1
		// (set) Token: 0x060010C7 RID: 4295 RVA: 0x0006A6E3 File Offset: 0x000688E3
		[DisplayName("最大缩放")]
		[o_oo_oOo__(3.0)]
		[Category("地图")]
		public double MaxZoom
		{
			get
			{
				return this.oo.Oo____..Viewport.MaxZoom;
			}
			set
			{
				this.oo.Oo____..Viewport.MaxZoom = Math.Min(value, 20.0);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0006A704 File Offset: 0x00068904
		// (set) Token: 0x060010C9 RID: 4297 RVA: 0x0006A716 File Offset: 0x00068916
		[Category("地图")]
		[o_oo_oOo__(4.0)]
		[DisplayName("最小缩放")]
		[DefaultValue(0)]
		public double MinZoom
		{
			get
			{
				return this.oo.Oo____..Viewport.MinZoom;
			}
			set
			{
				this.oo.Oo____..Viewport.MinZoom = Math.Max(0.0, value);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0006A738 File Offset: 0x00068938
		// (set) Token: 0x060010CB RID: 4299 RVA: 0x0006A764 File Offset: 0x00068964
		[DisplayName("中心经度")]
		[DefaultValue(103.72)]
		[o_oo_oOo__(5.0)]
		[Category("地图")]
		public double CenterX
		{
			get
			{
				return Math.Round(this.oo.Oo____..Viewport.Center.X, 6);
			}
			set
			{
				this.oo.Oo____..Viewport.Center = new Point(value, this.oo.Oo____..Viewport.Center.Y);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0006A7A0 File Offset: 0x000689A0
		// (set) Token: 0x060010CD RID: 4301 RVA: 0x0006A7CC File Offset: 0x000689CC
		[Category("地图")]
		[DefaultValue(34.5)]
		[DisplayName("中心维度")]
		[o_oo_oOo__(6.0)]
		public double CenterY
		{
			get
			{
				return Math.Round(this.oo.Oo____..Viewport.Center.Y, 6);
			}
			set
			{
				this.oo.Oo____..Viewport.Center = new Point(this.oo.Oo____..Viewport.Center.X, value);
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0006A808 File Offset: 0x00068A08
		// (set) Token: 0x060010CF RID: 4303 RVA: 0x0006A858 File Offset: 0x00068A58
		[o_oo_oOo__(7.0)]
		[Category("地图")]
		[DisplayName("最小经度")]
		[DefaultValue("")]
		public string MinX
		{
			get
			{
				string result;
				if (double.IsNaN(this.oo.Oo____..Viewport.Limits.MinLong))
				{
					result = "";
				}
				else
				{
					result = this.oo.Oo____..Viewport.Limits.MinLong.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.oo.Oo____..Viewport.Limits.MinLong = double.NaN;
					return;
				}
				this.oo.Oo____..Viewport.Limits.MinLong = Conversion.Val(value);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x0006A8BC File Offset: 0x00068ABC
		// (set) Token: 0x060010D1 RID: 4305 RVA: 0x0006A90C File Offset: 0x00068B0C
		[DisplayName("最大经度")]
		[Category("地图")]
		[o_oo_oOo__(8.0)]
		[DefaultValue("")]
		public string MaxX
		{
			get
			{
				string result;
				if (double.IsNaN(this.oo.Oo____..Viewport.Limits.MaxLong))
				{
					result = "";
				}
				else
				{
					result = this.oo.Oo____..Viewport.Limits.MaxLong.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.oo.Oo____..Viewport.Limits.MaxLong = double.NaN;
					return;
				}
				this.oo.Oo____..Viewport.Limits.MaxLong = Conversion.Val(value);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x0006A970 File Offset: 0x00068B70
		// (set) Token: 0x060010D3 RID: 4307 RVA: 0x0006A9C0 File Offset: 0x00068BC0
		[o_oo_oOo__(9.0)]
		[DefaultValue("")]
		[Category("地图")]
		[DisplayName("最小纬度")]
		public string MinY
		{
			get
			{
				string result;
				if (double.IsNaN(this.oo.Oo____..Viewport.Limits.MinLat))
				{
					result = "";
				}
				else
				{
					result = this.oo.Oo____..Viewport.Limits.MinLat.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.oo.Oo____..Viewport.Limits.MinLat = double.NaN;
					return;
				}
				this.oo.Oo____..Viewport.Limits.MinLat = Conversion.Val(value);
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x0006AA24 File Offset: 0x00068C24
		// (set) Token: 0x060010D5 RID: 4309 RVA: 0x0006AA74 File Offset: 0x00068C74
		[DisplayName("最大纬度")]
		[Category("地图")]
		[o_oo_oOo__(10.0)]
		[DefaultValue("")]
		public string MaxY
		{
			get
			{
				string result;
				if (double.IsNaN(this.oo.Oo____..Viewport.Limits.MaxLat))
				{
					result = "";
				}
				else
				{
					result = this.oo.Oo____..Viewport.Limits.MaxLat.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.oo.Oo____..Viewport.Limits.MaxLat = double.NaN;
					return;
				}
				this.oo.Oo____..Viewport.Limits.MaxLat = Conversion.Val(value);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x0006AAD7 File Offset: 0x00068CD7
		// (set) Token: 0x060010D7 RID: 4311 RVA: 0x0006AAE4 File Offset: 0x00068CE4
		[Category("地图")]
		[DefaultValue(true)]
		[o_oo_oOo__(11.0)]
		[DisplayName("允许平移")]
		public bool AllowTranslating
		{
			get
			{
				return this.oo.Oo____..AllowTranslating;
			}
			set
			{
				this.oo.Oo____..AllowTranslating = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x0006AAF2 File Offset: 0x00068CF2
		// (set) Token: 0x060010D9 RID: 4313 RVA: 0x0006AAFF File Offset: 0x00068CFF
		[o_oo_oOo__(12.0)]
		[DisplayName("允许缩放")]
		[Category("地图")]
		[DefaultValue(true)]
		public bool AllowZooming
		{
			get
			{
				return this.oo.Oo____..AllowZooming;
			}
			set
			{
				this.oo.Oo____..AllowZooming = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x0006AB0D File Offset: 0x00068D0D
		// (set) Token: 0x060010DB RID: 4315 RVA: 0x0006AB1F File Offset: 0x00068D1F
		[DefaultValue(true)]
		[Category("地图")]
		[o_oo_oOo__(13.0)]
		[DisplayName("显示缩放工具")]
		public bool ZoomToolVisible
		{
			get
			{
				return this.oo.Oo____..ZoomTool.Visible;
			}
			set
			{
				this.oo.Oo____..ZoomTool.Visible = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x0006AB32 File Offset: 0x00068D32
		// (set) Token: 0x060010DD RID: 4317 RVA: 0x0006AB44 File Offset: 0x00068D44
		[o_oo_oOo__(14.0)]
		[Category("地图")]
		[DefaultValue(true)]
		[DisplayName("显示平移工具")]
		public bool PanToolVisible
		{
			get
			{
				return this.oo.Oo____..PanTool.Visible;
			}
			set
			{
				this.oo.Oo____..PanTool.Visible = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060010DE RID: 4318 RVA: 0x0006AB57 File Offset: 0x00068D57
		// (set) Token: 0x060010DF RID: 4319 RVA: 0x0006AB69 File Offset: 0x00068D69
		[DisplayName("显示比例尺")]
		[o_oo_oOo__(15.0)]
		[Category("地图")]
		[DefaultValue(true)]
		public bool DistanceScaleVisible
		{
			get
			{
				return this.oo.Oo____..DistanceScale.Visible;
			}
			set
			{
				this.oo.Oo____..DistanceScale.Visible = value;
			}
		}

		// Token: 0x04000659 RID: 1625
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x0400065A RID: 1626
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400065B RID: 1627
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400065C RID: 1628
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400065D RID: 1629
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400065E RID: 1630
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400065F RID: 1631
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000660 RID: 1632
		private TileSoureEnum <<EMPTY_NAME>>;
	}
}
