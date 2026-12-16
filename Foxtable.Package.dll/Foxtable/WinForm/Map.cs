using System;
using System.Runtime.InteropServices;
using C1.Win.Interop;
using C1.Win.Map;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F8 RID: 1272
	[ComVisible(true)]
	public class Map : Control
	{
		// Token: 0x06005160 RID: 20832 RVA: 0x0021AC55 File Offset: 0x00218E55
		public Map(GeoMap A_0) : base(A_0, ControlTypeEnum.Map)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06005161 RID: 20833 RVA: 0x0021AC67 File Offset: 0x00218E67
		public GeoMap GeoMap
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
		}

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06005162 RID: 20834 RVA: 0x0021AC70 File Offset: 0x00218E70
		// (set) Token: 0x06005163 RID: 20835 RVA: 0x0021AD04 File Offset: 0x00218F04
		public TileSoureEnum TileSource
		{
			get
			{
				TileSoureEnum result;
				if (this.O0__o00_0_.0_..TileLayer.TileSource == null)
				{
					result = TileSoureEnum.None;
				}
				else if (this.O0__o00_0_.0_..TileLayer.TileSource is VirtualEarthRoadSource)
				{
					result = TileSoureEnum.Road;
				}
				else if (this.O0__o00_0_.0_..TileLayer.TileSource is VirtualEarthAerialSource)
				{
					result = TileSoureEnum.Aerial;
				}
				else if (this.O0__o00_0_.0_..TileLayer.TileSource is VirtualEarthHybridSource)
				{
					result = TileSoureEnum.Hybrid;
				}
				else if (this.O0__o00_0_.0_..TileLayer.TileSource is CustomTileSource)
				{
					result = TileSoureEnum.Custom;
				}
				else
				{
					result = TileSoureEnum.None;
				}
				return result;
			}
			set
			{
				switch (value)
				{
				case TileSoureEnum.None:
					this.O0__o00_0_.0_..TileLayer.TileSource = null;
					return;
				case TileSoureEnum.Road:
					this.O0__o00_0_.0_..TileLayer.TileSource = new VirtualEarthRoadSource();
					return;
				case TileSoureEnum.Aerial:
					this.O0__o00_0_.0_..TileLayer.TileSource = new VirtualEarthAerialSource();
					return;
				case TileSoureEnum.Hybrid:
					this.O0__o00_0_.0_..TileLayer.TileSource = new VirtualEarthHybridSource();
					return;
				case TileSoureEnum.Custom:
					this.O0__o00_0_.0_..TileLayer.TileSource = new CustomTileSource(this.O0__o00_0_.0_.);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06005164 RID: 20836 RVA: 0x0021AD9D File Offset: 0x00218F9D
		// (set) Token: 0x06005165 RID: 20837 RVA: 0x0021ADB5 File Offset: 0x00218FB5
		public double Zoom
		{
			get
			{
				return Math.Round(this.O0__o00_0_.0_..Viewport.Zoom, 6);
			}
			set
			{
				this.O0__o00_0_.0_..Viewport.Zoom = value;
			}
		}

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06005166 RID: 20838 RVA: 0x0021ADC8 File Offset: 0x00218FC8
		// (set) Token: 0x06005167 RID: 20839 RVA: 0x0021ADDA File Offset: 0x00218FDA
		public double MaxZoom
		{
			get
			{
				return this.O0__o00_0_.0_..Viewport.MaxZoom;
			}
			set
			{
				this.O0__o00_0_.0_..Viewport.MaxZoom = value;
			}
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06005168 RID: 20840 RVA: 0x0021ADED File Offset: 0x00218FED
		// (set) Token: 0x06005169 RID: 20841 RVA: 0x0021ADFF File Offset: 0x00218FFF
		public double MinZoom
		{
			get
			{
				return this.O0__o00_0_.0_..Viewport.MinZoom;
			}
			set
			{
				this.O0__o00_0_.0_..Viewport.MinZoom = value;
			}
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x0600516A RID: 20842 RVA: 0x0021AE14 File Offset: 0x00219014
		// (set) Token: 0x0600516B RID: 20843 RVA: 0x0021AE40 File Offset: 0x00219040
		public double CenterX
		{
			get
			{
				return Math.Round(this.O0__o00_0_.0_..Viewport.Center.X, 6);
			}
			set
			{
				this.O0__o00_0_.0_..Viewport.Center = new Point(value, this.O0__o00_0_.0_..Viewport.Center.Y);
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x0600516C RID: 20844 RVA: 0x0021AE7C File Offset: 0x0021907C
		// (set) Token: 0x0600516D RID: 20845 RVA: 0x0021AEA8 File Offset: 0x002190A8
		public double CenterY
		{
			get
			{
				return Math.Round(this.O0__o00_0_.0_..Viewport.Center.Y, 6);
			}
			set
			{
				this.O0__o00_0_.0_..Viewport.Center = new Point(this.O0__o00_0_.0_..Viewport.Center.X, value);
			}
		}

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x0600516E RID: 20846 RVA: 0x0021AEE4 File Offset: 0x002190E4
		// (set) Token: 0x0600516F RID: 20847 RVA: 0x0021AF34 File Offset: 0x00219134
		public string MinX
		{
			get
			{
				string result;
				if (double.IsNaN(this.O0__o00_0_.0_..Viewport.Limits.MinLong))
				{
					result = "";
				}
				else
				{
					result = this.O0__o00_0_.0_..Viewport.Limits.MinLong.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.O0__o00_0_.0_..Viewport.Limits.MinLong = double.NaN;
					return;
				}
				this.O0__o00_0_.0_..Viewport.Limits.MinLong = Conversion.Val(value);
			}
		}

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06005170 RID: 20848 RVA: 0x0021AF98 File Offset: 0x00219198
		// (set) Token: 0x06005171 RID: 20849 RVA: 0x0021AFE8 File Offset: 0x002191E8
		public string MaxX
		{
			get
			{
				string result;
				if (double.IsNaN(this.O0__o00_0_.0_..Viewport.Limits.MaxLong))
				{
					result = "";
				}
				else
				{
					result = this.O0__o00_0_.0_..Viewport.Limits.MaxLong.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.O0__o00_0_.0_..Viewport.Limits.MaxLong = double.NaN;
					return;
				}
				this.O0__o00_0_.0_..Viewport.Limits.MaxLong = Conversion.Val(value);
			}
		}

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06005172 RID: 20850 RVA: 0x0021B04C File Offset: 0x0021924C
		// (set) Token: 0x06005173 RID: 20851 RVA: 0x0021B09C File Offset: 0x0021929C
		public string MinY
		{
			get
			{
				string result;
				if (double.IsNaN(this.O0__o00_0_.0_..Viewport.Limits.MinLat))
				{
					result = "";
				}
				else
				{
					result = this.O0__o00_0_.0_..Viewport.Limits.MinLat.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.O0__o00_0_.0_..Viewport.Limits.MinLat = double.NaN;
					return;
				}
				this.O0__o00_0_.0_..Viewport.Limits.MinLat = Conversion.Val(value);
			}
		}

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06005174 RID: 20852 RVA: 0x0021B100 File Offset: 0x00219300
		// (set) Token: 0x06005175 RID: 20853 RVA: 0x0021B150 File Offset: 0x00219350
		public string MaxY
		{
			get
			{
				string result;
				if (double.IsNaN(this.O0__o00_0_.0_..Viewport.Limits.MaxLat))
				{
					result = "";
				}
				else
				{
					result = this.O0__o00_0_.0_..Viewport.Limits.MaxLat.ToString();
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) == 0 || Operators.CompareString(value, "NaN", true) == 0)
				{
					this.O0__o00_0_.0_..Viewport.Limits.MaxLat = double.NaN;
					return;
				}
				this.O0__o00_0_.0_..Viewport.Limits.MaxLat = Conversion.Val(value);
			}
		}

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06005176 RID: 20854 RVA: 0x0021B1B3 File Offset: 0x002193B3
		// (set) Token: 0x06005177 RID: 20855 RVA: 0x0021B1C0 File Offset: 0x002193C0
		public bool AllowTranslating
		{
			get
			{
				return this.O0__o00_0_.0_..AllowTranslating;
			}
			set
			{
				this.O0__o00_0_.0_..AllowTranslating = value;
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06005178 RID: 20856 RVA: 0x0021B1CE File Offset: 0x002193CE
		// (set) Token: 0x06005179 RID: 20857 RVA: 0x0021B1DB File Offset: 0x002193DB
		public bool AllowZooming
		{
			get
			{
				return this.O0__o00_0_.0_..AllowZooming;
			}
			set
			{
				this.O0__o00_0_.0_..AllowZooming = value;
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x0600517A RID: 20858 RVA: 0x0021B1E9 File Offset: 0x002193E9
		// (set) Token: 0x0600517B RID: 20859 RVA: 0x0021B1FB File Offset: 0x002193FB
		public bool ZoomToolVisible
		{
			get
			{
				return this.O0__o00_0_.0_..ZoomTool.Visible;
			}
			set
			{
				this.O0__o00_0_.0_..ZoomTool.Visible = value;
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x0600517C RID: 20860 RVA: 0x0021B20E File Offset: 0x0021940E
		// (set) Token: 0x0600517D RID: 20861 RVA: 0x0021B220 File Offset: 0x00219420
		public bool PanToolVisible
		{
			get
			{
				return this.O0__o00_0_.0_..PanTool.Visible;
			}
			set
			{
				this.O0__o00_0_.0_..PanTool.Visible = value;
			}
		}

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x0600517E RID: 20862 RVA: 0x0021B233 File Offset: 0x00219433
		// (set) Token: 0x0600517F RID: 20863 RVA: 0x0021B245 File Offset: 0x00219445
		public bool DistanceScaleVisible
		{
			get
			{
				return this.O0__o00_0_.0_..DistanceScale.Visible;
			}
			set
			{
				this.O0__o00_0_.0_..DistanceScale.Visible = value;
			}
		}

		// Token: 0x040021C5 RID: 8645
		private GeoMap <<EMPTY_NAME>>;
	}
}
