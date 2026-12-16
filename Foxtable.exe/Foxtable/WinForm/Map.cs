using System;
using System.Runtime.InteropServices;
using C1.Win.Interop;
using C1.Win.Map;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200050B RID: 1291
	[ComVisible(true)]
	public class Map : Control
	{
		// Token: 0x0600544A RID: 21578 RVA: 0x00257B0D File Offset: 0x00255D0D
		public Map(GeoMap A_0) : base(A_0, ControlTypeEnum.Map)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x0600544B RID: 21579 RVA: 0x00257B1F File Offset: 0x00255D1F
		public GeoMap GeoMap
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
		}

		// Token: 0x17001295 RID: 4757
		// (get) Token: 0x0600544C RID: 21580 RVA: 0x00257B28 File Offset: 0x00255D28
		// (set) Token: 0x0600544D RID: 21581 RVA: 0x00257BBC File Offset: 0x00255DBC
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

		// Token: 0x17001296 RID: 4758
		// (get) Token: 0x0600544E RID: 21582 RVA: 0x00257C55 File Offset: 0x00255E55
		// (set) Token: 0x0600544F RID: 21583 RVA: 0x00257C6D File Offset: 0x00255E6D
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

		// Token: 0x17001297 RID: 4759
		// (get) Token: 0x06005450 RID: 21584 RVA: 0x00257C80 File Offset: 0x00255E80
		// (set) Token: 0x06005451 RID: 21585 RVA: 0x00257C92 File Offset: 0x00255E92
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

		// Token: 0x17001298 RID: 4760
		// (get) Token: 0x06005452 RID: 21586 RVA: 0x00257CA5 File Offset: 0x00255EA5
		// (set) Token: 0x06005453 RID: 21587 RVA: 0x00257CB7 File Offset: 0x00255EB7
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

		// Token: 0x17001299 RID: 4761
		// (get) Token: 0x06005454 RID: 21588 RVA: 0x00257CCC File Offset: 0x00255ECC
		// (set) Token: 0x06005455 RID: 21589 RVA: 0x00257CF8 File Offset: 0x00255EF8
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

		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06005456 RID: 21590 RVA: 0x00257D34 File Offset: 0x00255F34
		// (set) Token: 0x06005457 RID: 21591 RVA: 0x00257D60 File Offset: 0x00255F60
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

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06005458 RID: 21592 RVA: 0x00257D9C File Offset: 0x00255F9C
		// (set) Token: 0x06005459 RID: 21593 RVA: 0x00257DEC File Offset: 0x00255FEC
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

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x0600545A RID: 21594 RVA: 0x00257E50 File Offset: 0x00256050
		// (set) Token: 0x0600545B RID: 21595 RVA: 0x00257EA0 File Offset: 0x002560A0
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

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x0600545C RID: 21596 RVA: 0x00257F04 File Offset: 0x00256104
		// (set) Token: 0x0600545D RID: 21597 RVA: 0x00257F54 File Offset: 0x00256154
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

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x0600545E RID: 21598 RVA: 0x00257FB8 File Offset: 0x002561B8
		// (set) Token: 0x0600545F RID: 21599 RVA: 0x00258008 File Offset: 0x00256208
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

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06005460 RID: 21600 RVA: 0x0025806B File Offset: 0x0025626B
		// (set) Token: 0x06005461 RID: 21601 RVA: 0x00258078 File Offset: 0x00256278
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

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06005462 RID: 21602 RVA: 0x00258086 File Offset: 0x00256286
		// (set) Token: 0x06005463 RID: 21603 RVA: 0x00258093 File Offset: 0x00256293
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

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06005464 RID: 21604 RVA: 0x002580A1 File Offset: 0x002562A1
		// (set) Token: 0x06005465 RID: 21605 RVA: 0x002580B3 File Offset: 0x002562B3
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

		// Token: 0x170012A2 RID: 4770
		// (get) Token: 0x06005466 RID: 21606 RVA: 0x002580C6 File Offset: 0x002562C6
		// (set) Token: 0x06005467 RID: 21607 RVA: 0x002580D8 File Offset: 0x002562D8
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

		// Token: 0x170012A3 RID: 4771
		// (get) Token: 0x06005468 RID: 21608 RVA: 0x002580EB File Offset: 0x002562EB
		// (set) Token: 0x06005469 RID: 21609 RVA: 0x002580FD File Offset: 0x002562FD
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

		// Token: 0x040022B7 RID: 8887
		private GeoMap <<EMPTY_NAME>>;
	}
}
