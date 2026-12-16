using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;

namespace Foxtable.WinForm
{
	// Token: 0x02000518 RID: 1304
	[ComVisible(true)]
	public class ChartSeries
	{
		// Token: 0x06005658 RID: 22104 RVA: 0x0025B150 File Offset: 0x00259350
		public ChartSeries(ChartDataSeries A_0)
		{
			this.O_0.OoOOo0_. = A_0;
			this.O0_.o. = new ChartDataArray(this.O_0.OoOOo0_..X);
			this.O00.Oo0o00ooO. = new ChartDataArray(this.O_0.OoOOo0_..Y);
			this.o_._oO. = new ChartDataArray(this.O_0.OoOOo0_..Y1);
			this.o0_0._0_ooOo. = new ChartDataArray(this.O_0.OoOOo0_..Y2);
			this.O000.O. = new ChartDataArray(this.O_0.OoOOo0_..Y3);
		}

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06005659 RID: 22105 RVA: 0x0025B1D8 File Offset: 0x002593D8
		internal ChartDataSeries BaseSeries
		{
			get
			{
				return this.O_0.OoOOo0_.;
			}
		}

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x0600565A RID: 22106 RVA: 0x0025B1E0 File Offset: 0x002593E0
		// (set) Token: 0x0600565B RID: 22107 RVA: 0x0025B1ED File Offset: 0x002593ED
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

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x0600565C RID: 22108 RVA: 0x0025B1FB File Offset: 0x002593FB
		// (set) Token: 0x0600565D RID: 22109 RVA: 0x0025B208 File Offset: 0x00259408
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

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x0600565E RID: 22110 RVA: 0x0025B216 File Offset: 0x00259416
		// (set) Token: 0x0600565F RID: 22111 RVA: 0x0025B223 File Offset: 0x00259423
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

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x06005660 RID: 22112 RVA: 0x0025B231 File Offset: 0x00259431
		// (set) Token: 0x06005661 RID: 22113 RVA: 0x0025B23E File Offset: 0x0025943E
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

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x06005662 RID: 22114 RVA: 0x0025B24C File Offset: 0x0025944C
		// (set) Token: 0x06005663 RID: 22115 RVA: 0x0025B259 File Offset: 0x00259459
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

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x06005664 RID: 22116 RVA: 0x0025B267 File Offset: 0x00259467
		// (set) Token: 0x06005665 RID: 22117 RVA: 0x0025B274 File Offset: 0x00259474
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

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x06005666 RID: 22118 RVA: 0x0025B282 File Offset: 0x00259482
		// (set) Token: 0x06005667 RID: 22119 RVA: 0x0025B290 File Offset: 0x00259490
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

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06005668 RID: 22120 RVA: 0x0025B2E1 File Offset: 0x002594E1
		// (set) Token: 0x06005669 RID: 22121 RVA: 0x0025B2F3 File Offset: 0x002594F3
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

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x0600566A RID: 22122 RVA: 0x0025B306 File Offset: 0x00259506
		// (set) Token: 0x0600566B RID: 22123 RVA: 0x0025B318 File Offset: 0x00259518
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

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x0600566C RID: 22124 RVA: 0x0025B32B File Offset: 0x0025952B
		// (set) Token: 0x0600566D RID: 22125 RVA: 0x0025B33D File Offset: 0x0025953D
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

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x0600566E RID: 22126 RVA: 0x0025B350 File Offset: 0x00259550
		// (set) Token: 0x0600566F RID: 22127 RVA: 0x0025B362 File Offset: 0x00259562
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

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06005670 RID: 22128 RVA: 0x0025B375 File Offset: 0x00259575
		// (set) Token: 0x06005671 RID: 22129 RVA: 0x0025B387 File Offset: 0x00259587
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

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x0025B39A File Offset: 0x0025959A
		// (set) Token: 0x06005673 RID: 22131 RVA: 0x0025B3AC File Offset: 0x002595AC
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

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x06005674 RID: 22132 RVA: 0x0025B3BF File Offset: 0x002595BF
		// (set) Token: 0x06005675 RID: 22133 RVA: 0x0025B3D1 File Offset: 0x002595D1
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

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x0025B3E4 File Offset: 0x002595E4
		// (set) Token: 0x06005677 RID: 22135 RVA: 0x0025B3F6 File Offset: 0x002595F6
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

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06005678 RID: 22136 RVA: 0x0025B409 File Offset: 0x00259609
		// (set) Token: 0x06005679 RID: 22137 RVA: 0x0025B41B File Offset: 0x0025961B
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

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x0600567A RID: 22138 RVA: 0x0025B42E File Offset: 0x0025962E
		public ChartDataArray X
		{
			get
			{
				return this.O0_.o.;
			}
		}

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x0600567B RID: 22139 RVA: 0x0025B436 File Offset: 0x00259636
		public ChartDataArray Y
		{
			get
			{
				return this.O00.Oo0o00ooO.;
			}
		}

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x0600567C RID: 22140 RVA: 0x0025B43E File Offset: 0x0025963E
		public ChartDataArray Y1
		{
			get
			{
				return this.o_._oO.;
			}
		}

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x0600567D RID: 22141 RVA: 0x0025B446 File Offset: 0x00259646
		public ChartDataArray Y2
		{
			get
			{
				return this.o0_0._0_ooOo.;
			}
		}

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x0600567E RID: 22142 RVA: 0x0025B44E File Offset: 0x0025964E
		public ChartDataArray Y3
		{
			get
			{
				return this.O000.O.;
			}
		}

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x0600567F RID: 22143 RVA: 0x0025B456 File Offset: 0x00259656
		// (set) Token: 0x06005680 RID: 22144 RVA: 0x0025B463 File Offset: 0x00259663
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

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x06005681 RID: 22145 RVA: 0x0025B471 File Offset: 0x00259671
		[o_00__("0981")]
		public ChartHistogram Histogram
		{
			get
			{
				if (this.O0_.o. == null)
				{
					this.O0_.o. = new ChartHistogram(this.O_0.OoOOo0_.);
				}
				return this.O0_.o.;
			}
		}

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x06005682 RID: 22146 RVA: 0x0025B492 File Offset: 0x00259692
		// (set) Token: 0x06005683 RID: 22147 RVA: 0x0025B4A4 File Offset: 0x002596A4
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

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x06005684 RID: 22148 RVA: 0x0025B4B7 File Offset: 0x002596B7
		// (set) Token: 0x06005685 RID: 22149 RVA: 0x0025B4C9 File Offset: 0x002596C9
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

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x06005686 RID: 22150 RVA: 0x0025B4DC File Offset: 0x002596DC
		// (set) Token: 0x06005687 RID: 22151 RVA: 0x0025B4EE File Offset: 0x002596EE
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

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x06005688 RID: 22152 RVA: 0x0025B501 File Offset: 0x00259701
		// (set) Token: 0x06005689 RID: 22153 RVA: 0x0025B518 File Offset: 0x00259718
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

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x0600568A RID: 22154 RVA: 0x0025B530 File Offset: 0x00259730
		// (set) Token: 0x0600568B RID: 22155 RVA: 0x0025B547 File Offset: 0x00259747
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

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x0600568C RID: 22156 RVA: 0x0025B55F File Offset: 0x0025975F
		// (set) Token: 0x0600568D RID: 22157 RVA: 0x0025B581 File Offset: 0x00259781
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

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x0600568E RID: 22158 RVA: 0x0025B5BD File Offset: 0x002597BD
		// (set) Token: 0x0600568F RID: 22159 RVA: 0x0025B5D9 File Offset: 0x002597D9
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

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06005690 RID: 22160 RVA: 0x0025B5F6 File Offset: 0x002597F6
		// (set) Token: 0x06005691 RID: 22161 RVA: 0x0025B608 File Offset: 0x00259808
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

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x06005692 RID: 22162 RVA: 0x0025B61B File Offset: 0x0025981B
		// (set) Token: 0x06005693 RID: 22163 RVA: 0x0025B62D File Offset: 0x0025982D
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

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x06005694 RID: 22164 RVA: 0x0025B645 File Offset: 0x00259845
		// (set) Token: 0x06005695 RID: 22165 RVA: 0x0025B657 File Offset: 0x00259857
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

		// Token: 0x040022C8 RID: 8904
		private ChartDataSeries <<EMPTY_NAME>>;

		// Token: 0x040022C9 RID: 8905
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040022CA RID: 8906
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040022CB RID: 8907
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040022CC RID: 8908
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040022CD RID: 8909
		private ChartDataArray <<EMPTY_NAME>>;

		// Token: 0x040022CE RID: 8910
		private ChartHistogram <<EMPTY_NAME>>;
	}
}
