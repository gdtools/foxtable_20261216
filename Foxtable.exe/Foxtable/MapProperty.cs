using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.Interop;
using C1.Win.Map;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000176 RID: 374
	internal class MapProperty : ControlPropertyBase
	{
		// Token: 0x060011BB RID: 4539 RVA: 0x0007F9C6 File Offset: 0x0007DBC6
		internal MapProperty(ControlHolder A_0) : base(A_0)
		{
			this.oo.Oo____. = TileSoureEnum.None;
			this.oo.Oo____. = (GeoMap)A_0.ChildControl;
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x0007F9E7 File Offset: 0x0007DBE7
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x0007F9F0 File Offset: 0x0007DBF0
		[Category("地图")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.0)]
		[DisplayName("地图来源")]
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

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x0007FA74 File Offset: 0x0007DC74
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x0007FA7C File Offset: 0x0007DC7C
		[Description("获取地图瓦片的时候执行")]
		[o_00__("")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		[Category("地图")]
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

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0007FA85 File Offset: 0x0007DC85
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x0007FA8D File Offset: 0x0007DC8D
		[Category("地图")]
		[Description("绘制自定义标记的时候执行")]
		[o_oo_oOo__(2.0)]
		[o_00__("")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0007FA96 File Offset: 0x0007DC96
		// (set) Token: 0x060011C3 RID: 4547 RVA: 0x0007FA9E File Offset: 0x0007DC9E
		[Category("地图")]
		[o_00__("")]
		[Description("获取自定义形状的绘制区域时执行")]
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

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0007FAA7 File Offset: 0x0007DCA7
		// (set) Token: 0x060011C5 RID: 4549 RVA: 0x0007FAAF File Offset: 0x0007DCAF
		[o_00__("")]
		[Category("地图")]
		[Description("绘制虚拟矢量层的时候执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0007FAB8 File Offset: 0x0007DCB8
		// (set) Token: 0x060011C7 RID: 4551 RVA: 0x0007FAC0 File Offset: 0x0007DCC0
		[Category("地图")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("地图中心位置发生改变的时候执行")]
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

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0007FAC9 File Offset: 0x0007DCC9
		// (set) Token: 0x060011C9 RID: 4553 RVA: 0x0007FAD1 File Offset: 0x0007DCD1
		[Description("地图中心位置发生改变的时候执行")]
		[o_00__("")]
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("地图")]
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

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0007FADA File Offset: 0x0007DCDA
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x0007FAF2 File Offset: 0x0007DCF2
		[o_oo_oOo__(2.0)]
		[Category("地图")]
		[DisplayName("缩放级别")]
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

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0007FB05 File Offset: 0x0007DD05
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0007FB17 File Offset: 0x0007DD17
		[o_oo_oOo__(3.0)]
		[Category("地图")]
		[DisplayName("最大缩放")]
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

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x0007FB38 File Offset: 0x0007DD38
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x0007FB4A File Offset: 0x0007DD4A
		[o_oo_oOo__(4.0)]
		[DisplayName("最小缩放")]
		[Category("地图")]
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

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x0007FB6C File Offset: 0x0007DD6C
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x0007FB98 File Offset: 0x0007DD98
		[DefaultValue(103.72)]
		[o_oo_oOo__(5.0)]
		[DisplayName("中心经度")]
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

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060011D2 RID: 4562 RVA: 0x0007FBD4 File Offset: 0x0007DDD4
		// (set) Token: 0x060011D3 RID: 4563 RVA: 0x0007FC00 File Offset: 0x0007DE00
		[o_oo_oOo__(6.0)]
		[Category("地图")]
		[DefaultValue(34.5)]
		[DisplayName("中心维度")]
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

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x0007FC3C File Offset: 0x0007DE3C
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x0007FC8C File Offset: 0x0007DE8C
		[Category("地图")]
		[DefaultValue("")]
		[o_oo_oOo__(7.0)]
		[DisplayName("最小经度")]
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

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x0007FCF0 File Offset: 0x0007DEF0
		// (set) Token: 0x060011D7 RID: 4567 RVA: 0x0007FD40 File Offset: 0x0007DF40
		[o_oo_oOo__(8.0)]
		[DefaultValue("")]
		[Category("地图")]
		[DisplayName("最大经度")]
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

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060011D8 RID: 4568 RVA: 0x0007FDA4 File Offset: 0x0007DFA4
		// (set) Token: 0x060011D9 RID: 4569 RVA: 0x0007FDF4 File Offset: 0x0007DFF4
		[DefaultValue("")]
		[DisplayName("最小纬度")]
		[o_oo_oOo__(9.0)]
		[Category("地图")]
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

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x0007FE58 File Offset: 0x0007E058
		// (set) Token: 0x060011DB RID: 4571 RVA: 0x0007FEA8 File Offset: 0x0007E0A8
		[o_oo_oOo__(10.0)]
		[Category("地图")]
		[DefaultValue("")]
		[DisplayName("最大纬度")]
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

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x0007FF0B File Offset: 0x0007E10B
		// (set) Token: 0x060011DD RID: 4573 RVA: 0x0007FF18 File Offset: 0x0007E118
		[DisplayName("允许平移")]
		[DefaultValue(true)]
		[Category("地图")]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x0007FF26 File Offset: 0x0007E126
		// (set) Token: 0x060011DF RID: 4575 RVA: 0x0007FF33 File Offset: 0x0007E133
		[DefaultValue(true)]
		[DisplayName("允许缩放")]
		[Category("地图")]
		[o_oo_oOo__(12.0)]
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

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0007FF41 File Offset: 0x0007E141
		// (set) Token: 0x060011E1 RID: 4577 RVA: 0x0007FF53 File Offset: 0x0007E153
		[DefaultValue(true)]
		[DisplayName("显示缩放工具")]
		[o_oo_oOo__(13.0)]
		[Category("地图")]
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

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x0007FF66 File Offset: 0x0007E166
		// (set) Token: 0x060011E3 RID: 4579 RVA: 0x0007FF78 File Offset: 0x0007E178
		[Category("地图")]
		[DisplayName("显示平移工具")]
		[DefaultValue(true)]
		[o_oo_oOo__(14.0)]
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

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0007FF8B File Offset: 0x0007E18B
		// (set) Token: 0x060011E5 RID: 4581 RVA: 0x0007FF9D File Offset: 0x0007E19D
		[DefaultValue(true)]
		[o_oo_oOo__(15.0)]
		[DisplayName("显示比例尺")]
		[Category("地图")]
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

		// Token: 0x040006CD RID: 1741
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x040006CE RID: 1742
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006CF RID: 1743
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006D0 RID: 1744
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006D1 RID: 1745
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006D2 RID: 1746
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006D3 RID: 1747
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006D4 RID: 1748
		private TileSoureEnum <<EMPTY_NAME>>;
	}
}
