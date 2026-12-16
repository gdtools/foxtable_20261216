using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable.WinForm
{
	// Token: 0x02000505 RID: 1285
	[ComVisible(true)]
	public class ChartSeries
	{
		// Token: 0x0600536E RID: 21358 RVA: 0x0021E298 File Offset: 0x0021C498
		public ChartSeries(ChartDataSeries A_0)
		{
			this.O_0.OoOOo0_. = A_0;
			this.O0_.o. = new ChartDataArray(this.O_0.OoOOo0_..X);
			this.O00.Oo0o00ooO. = new ChartDataArray(this.O_0.OoOOo0_..Y);
			this.o_._oO. = new ChartDataArray(this.O_0.OoOOo0_..Y1);
			this.o0_0._0_ooOo. = new ChartDataArray(this.O_0.OoOOo0_..Y2);
			this.O000.O. = new ChartDataArray(this.O_0.OoOOo0_..Y3);
		}

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x0600536F RID: 21359 RVA: 0x0021E320 File Offset: 0x0021C520
		internal ChartDataSeries BaseSeries
		{
			get
			{
				return this.O_0.OoOOo0_.;
			}
		}

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06005370 RID: 21360 RVA: 0x0021E328 File Offset: 0x0021C528
		// (set) Token: 0x06005371 RID: 21361 RVA: 0x0021E335 File Offset: 0x0021C535
		[o_00__("1035")]
		public string Text
		{
			get
			{
				return this.O_0.OoOOo0_..Label;
			}
			set
			{
				this.O_0.OoOOo0_..Label = value;
			}
		}

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06005372 RID: 21362 RVA: 0x0021E343 File Offset: 0x0021C543
		// (set) Token: 0x06005373 RID: 21363 RVA: 0x0021E350 File Offset: 0x0021C550
		[o_00__("1036")]
		public string TooltipText
		{
			get
			{
				return this.O_0.OoOOo0_..TooltipText;
			}
			set
			{
				this.O_0.OoOOo0_..TooltipText = value;
			}
		}

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x06005374 RID: 21364 RVA: 0x0021E35E File Offset: 0x0021C55E
		// (set) Token: 0x06005375 RID: 21365 RVA: 0x0021E36B File Offset: 0x0021C56B
		public string TooltipTextLegend
		{
			get
			{
				return this.O_0.OoOOo0_..TooltipTextLegend;
			}
			set
			{
				this.O_0.OoOOo0_..TooltipTextLegend = value;
			}
		}

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x06005376 RID: 21366 RVA: 0x0021E379 File Offset: 0x0021C579
		// (set) Token: 0x06005377 RID: 21367 RVA: 0x0021E386 File Offset: 0x0021C586
		public bool LegendEntry
		{
			get
			{
				return this.O_0.OoOOo0_..LegendEntry;
			}
			set
			{
				this.O_0.OoOOo0_..LegendEntry = value;
			}
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06005378 RID: 21368 RVA: 0x0021E394 File Offset: 0x0021C594
		// (set) Token: 0x06005379 RID: 21369 RVA: 0x0021E3A1 File Offset: 0x0021C5A1
		public DisplayTypeEnum DisplayType
		{
			get
			{
				return (DisplayTypeEnum)this.O_0.OoOOo0_..Display;
			}
			set
			{
				this.O_0.OoOOo0_..Display = (SeriesDisplayEnum)value;
			}
		}

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x0600537A RID: 21370 RVA: 0x0021E3AF File Offset: 0x0021C5AF
		// (set) Token: 0x0600537B RID: 21371 RVA: 0x0021E3BC File Offset: 0x0021C5BC
		[o_00__("1038")]
		public FitTypeEnum FitType
		{
			get
			{
				return (FitTypeEnum)this.O_0.OoOOo0_..FitType;
			}
			set
			{
				this.O_0.OoOOo0_..FitType = (FitTypeEnum)value;
			}
		}

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x0600537C RID: 21372 RVA: 0x0021E3CA File Offset: 0x0021C5CA
		// (set) Token: 0x0600537D RID: 21373 RVA: 0x0021E3D8 File Offset: 0x0021C5D8
		[o_00__("")]
		public int Length
		{
			get
			{
				return this.O_0.OoOOo0_..Length;
			}
			set
			{
				this.O_0.OoOOo0_..PointData.Length = value;
				this.O_0.OoOOo0_..Y1.Length = value;
				this.O_0.OoOOo0_..Y2.Length = value;
				this.O_0.OoOOo0_..Y3.Length = value;
			}
		}

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x0600537E RID: 21374 RVA: 0x0021E429 File Offset: 0x0021C629
		// (set) Token: 0x0600537F RID: 21375 RVA: 0x0021E43B File Offset: 0x0021C63B
		public Color FillColor
		{
			get
			{
				return this.O_0.OoOOo0_..FillStyle.Color1;
			}
			set
			{
				this.O_0.OoOOo0_..FillStyle.Color1 = value;
			}
		}

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06005380 RID: 21376 RVA: 0x0021E44E File Offset: 0x0021C64E
		// (set) Token: 0x06005381 RID: 21377 RVA: 0x0021E460 File Offset: 0x0021C660
		[o_00__("1039")]
		public Color LineColor
		{
			get
			{
				return this.O_0.OoOOo0_..LineStyle.Color;
			}
			set
			{
				this.O_0.OoOOo0_..LineStyle.Color = value;
			}
		}

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x06005382 RID: 21378 RVA: 0x0021E473 File Offset: 0x0021C673
		// (set) Token: 0x06005383 RID: 21379 RVA: 0x0021E485 File Offset: 0x0021C685
		public int LineThickNess
		{
			get
			{
				return this.O_0.OoOOo0_..LineStyle.Thickness;
			}
			set
			{
				this.O_0.OoOOo0_..LineStyle.Thickness = value;
			}
		}

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x06005384 RID: 21380 RVA: 0x0021E498 File Offset: 0x0021C698
		// (set) Token: 0x06005385 RID: 21381 RVA: 0x0021E4AA File Offset: 0x0021C6AA
		[o_00__("1041")]
		public LinePatternEnum LinePattern
		{
			get
			{
				return (LinePatternEnum)this.O_0.OoOOo0_..LineStyle.Pattern;
			}
			set
			{
				this.O_0.OoOOo0_..LineStyle.Pattern = (LinePatternEnum)value;
			}
		}

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06005386 RID: 21382 RVA: 0x0021E4BD File Offset: 0x0021C6BD
		// (set) Token: 0x06005387 RID: 21383 RVA: 0x0021E4CF File Offset: 0x0021C6CF
		[o_00__("1043")]
		public Color MarkColor
		{
			get
			{
				return this.O_0.OoOOo0_..SymbolStyle.Color;
			}
			set
			{
				this.O_0.OoOOo0_..SymbolStyle.Color = value;
			}
		}

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06005388 RID: 21384 RVA: 0x0021E4E2 File Offset: 0x0021C6E2
		// (set) Token: 0x06005389 RID: 21385 RVA: 0x0021E4F4 File Offset: 0x0021C6F4
		[o_00__("1043")]
		public int MarkSize
		{
			get
			{
				return this.O_0.OoOOo0_..SymbolStyle.Size;
			}
			set
			{
				this.O_0.OoOOo0_..SymbolStyle.Size = value;
			}
		}

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x0600538A RID: 21386 RVA: 0x0021E507 File Offset: 0x0021C707
		// (set) Token: 0x0600538B RID: 21387 RVA: 0x0021E519 File Offset: 0x0021C719
		[o_00__("1043")]
		public MarkShapeEnum MarkShape
		{
			get
			{
				return (MarkShapeEnum)this.O_0.OoOOo0_..SymbolStyle.Shape;
			}
			set
			{
				this.O_0.OoOOo0_..SymbolStyle.Shape = (SymbolShapeEnum)value;
			}
		}

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x0600538C RID: 21388 RVA: 0x0021E52C File Offset: 0x0021C72C
		// (set) Token: 0x0600538D RID: 21389 RVA: 0x0021E53E File Offset: 0x0021C73E
		public Color MarkBorderColor
		{
			get
			{
				return this.O_0.OoOOo0_..SymbolStyle.OutlineColor;
			}
			set
			{
				this.O_0.OoOOo0_..SymbolStyle.OutlineColor = value;
			}
		}

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x0600538E RID: 21390 RVA: 0x0021E551 File Offset: 0x0021C751
		// (set) Token: 0x0600538F RID: 21391 RVA: 0x0021E563 File Offset: 0x0021C763
		public int MarkBorderWidth
		{
			get
			{
				return this.O_0.OoOOo0_..SymbolStyle.OutlineWidth;
			}
			set
			{
				this.O_0.OoOOo0_..SymbolStyle.OutlineWidth = value;
			}
		}

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06005390 RID: 21392 RVA: 0x0021E576 File Offset: 0x0021C776
		public ChartDataArray X
		{
			get
			{
				return this.O0_.o.;
			}
		}

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06005391 RID: 21393 RVA: 0x0021E57E File Offset: 0x0021C77E
		public ChartDataArray Y
		{
			get
			{
				return this.O00.Oo0o00ooO.;
			}
		}

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06005392 RID: 21394 RVA: 0x0021E586 File Offset: 0x0021C786
		public ChartDataArray Y1
		{
			get
			{
				return this.o_._oO.;
			}
		}

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06005393 RID: 21395 RVA: 0x0021E58E File Offset: 0x0021C78E
		public ChartDataArray Y2
		{
			get
			{
				return this.o0_0._0_ooOo.;
			}
		}

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06005394 RID: 21396 RVA: 0x0021E596 File Offset: 0x0021C796
		public ChartDataArray Y3
		{
			get
			{
				return this.O000.O.;
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06005395 RID: 21397 RVA: 0x0021E59E File Offset: 0x0021C79E
		// (set) Token: 0x06005396 RID: 21398 RVA: 0x0021E5AB File Offset: 0x0021C7AB
		public int Offset
		{
			get
			{
				return this.O_0.OoOOo0_..Offset;
			}
			set
			{
				this.O_0.OoOOo0_..Offset = value;
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06005397 RID: 21399 RVA: 0x0021E5B9 File Offset: 0x0021C7B9
		[o_00__("0981")]
		public ChartHistogram Histogram
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ChartHistogram(this.O_0.OoOOo0_.);
				}
				return this.a;
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06005398 RID: 21400 RVA: 0x0021E5DA File Offset: 0x0021C7DA
		// (set) Token: 0x06005399 RID: 21401 RVA: 0x0021E5EC File Offset: 0x0021C7EC
		[o_00__("0981")]
		public HistogramTypeEnum HistogramType
		{
			get
			{
				return (HistogramTypeEnum)this.O_0.OoOOo0_..Histogram.DisplayType;
			}
			set
			{
				this.O_0.OoOOo0_..Histogram.DisplayType = (DisplayTypeEnum)value;
			}
		}

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x0600539A RID: 21402 RVA: 0x0021E5FF File Offset: 0x0021C7FF
		// (set) Token: 0x0600539B RID: 21403 RVA: 0x0021E611 File Offset: 0x0021C811
		[o_00__("1049")]
		public string DataLabelText
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Text;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Text = value;
			}
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x0600539C RID: 21404 RVA: 0x0021E624 File Offset: 0x0021C824
		// (set) Token: 0x0600539D RID: 21405 RVA: 0x0021E636 File Offset: 0x0021C836
		public bool DataLabelVisible
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Visible;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Visible = value;
			}
		}

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x0600539E RID: 21406 RVA: 0x0021E649 File Offset: 0x0021C849
		// (set) Token: 0x0600539F RID: 21407 RVA: 0x0021E660 File Offset: 0x0021C860
		[o_00__("1051")]
		public Color DataLabelBackColor
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Style.BackColor;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Style.BackColor = value;
			}
		}

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x060053A0 RID: 21408 RVA: 0x0021E678 File Offset: 0x0021C878
		// (set) Token: 0x060053A1 RID: 21409 RVA: 0x0021E68F File Offset: 0x0021C88F
		[o_00__("1051")]
		public Color DataLabelForeColor
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Style.ForeColor;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Style.ForeColor = value;
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x060053A2 RID: 21410 RVA: 0x0021E6A7 File Offset: 0x0021C8A7
		// (set) Token: 0x060053A3 RID: 21411 RVA: 0x0021E6C9 File Offset: 0x0021C8C9
		public bool DataLabelBorder
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Style.Border.BorderStyle != BorderStyleEnum.None;
			}
			set
			{
				if (value)
				{
					this.O_0.OoOOo0_..DataLabel.Style.Border.BorderStyle = BorderStyleEnum.Solid;
					return;
				}
				this.O_0.OoOOo0_..DataLabel.Style.Border.BorderStyle = BorderStyleEnum.None;
			}
		}

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x060053A4 RID: 21412 RVA: 0x0021E705 File Offset: 0x0021C905
		// (set) Token: 0x060053A5 RID: 21413 RVA: 0x0021E721 File Offset: 0x0021C921
		public Color DataLabelBorderColor
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Style.Border.Color;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Style.Border.Color = value;
			}
		}

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x060053A6 RID: 21414 RVA: 0x0021E73E File Offset: 0x0021C93E
		// (set) Token: 0x060053A7 RID: 21415 RVA: 0x0021E750 File Offset: 0x0021C950
		public bool DataLabelConnected
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Connected;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Connected = value;
			}
		}

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x060053A8 RID: 21416 RVA: 0x0021E763 File Offset: 0x0021C963
		// (set) Token: 0x060053A9 RID: 21417 RVA: 0x0021E775 File Offset: 0x0021C975
		[o_00__("1056")]
		public LabelCompassEnum DataLabelCompass
		{
			get
			{
				return (LabelCompassEnum)this.O_0.OoOOo0_..DataLabel.Compass;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Compass = (LabelCompassEnum)value;
			}
		}

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x060053AA RID: 21418 RVA: 0x0021E78D File Offset: 0x0021C98D
		// (set) Token: 0x060053AB RID: 21419 RVA: 0x0021E79F File Offset: 0x0021C99F
		[o_00__("6010")]
		public int DataLabelOffset
		{
			get
			{
				return this.O_0.OoOOo0_..DataLabel.Offset;
			}
			set
			{
				this.O_0.OoOOo0_..DataLabel.Offset = value;
			}
		}

		// Token: 0x040021D6 RID: 8662
		private ChartDataSeries <<EMPTY_NAME>>;

		// Token: 0x040021D7 RID: 8663
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040021D8 RID: 8664
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040021D9 RID: 8665
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040021DA RID: 8666
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040021DB RID: 8667
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040021DC RID: 8668
		private ChartHistogram a;
	}
}
