using System;
using System.Drawing.Printing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004E3 RID: 1251
	public class PrintSetting
	{
		// Token: 0x0600503B RID: 20539 RVA: 0x00219044 File Offset: 0x00217244
		public PrintSetting(XLPrintSettings A_0)
		{
			this.OoO._0_O. = A_0;
		}

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x0600503C RID: 20540 RVA: 0x00219053 File Offset: 0x00217253
		// (set) Token: 0x0600503D RID: 20541 RVA: 0x00219060 File Offset: 0x00217260
		public bool BlackAndWhite
		{
			get
			{
				return this.OoO._0_O..BlackAndWhite;
			}
			set
			{
				this.OoO._0_O..BlackAndWhite = value;
			}
		}

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x0021906E File Offset: 0x0021726E
		// (set) Token: 0x0600503F RID: 20543 RVA: 0x0021907B File Offset: 0x0021727B
		public bool CenterHorizontal
		{
			get
			{
				return this.OoO._0_O..CenterHorizontal;
			}
			set
			{
				this.OoO._0_O..CenterHorizontal = value;
			}
		}

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06005040 RID: 20544 RVA: 0x00219089 File Offset: 0x00217289
		// (set) Token: 0x06005041 RID: 20545 RVA: 0x00219096 File Offset: 0x00217296
		public bool CenterVertical
		{
			get
			{
				return this.OoO._0_O..CenterVertical;
			}
			set
			{
				this.OoO._0_O..CenterVertical = value;
			}
		}

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06005042 RID: 20546 RVA: 0x002190A4 File Offset: 0x002172A4
		// (set) Token: 0x06005043 RID: 20547 RVA: 0x002190B1 File Offset: 0x002172B1
		public bool PrintGridlines
		{
			get
			{
				return this.OoO._0_O..PrintGridlines;
			}
			set
			{
				this.OoO._0_O..PrintGridlines = value;
			}
		}

		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06005044 RID: 20548 RVA: 0x002190BF File Offset: 0x002172BF
		// (set) Token: 0x06005045 RID: 20549 RVA: 0x002190CC File Offset: 0x002172CC
		public bool PrintHeaders
		{
			get
			{
				return this.OoO._0_O..PrintHeaders;
			}
			set
			{
				this.OoO._0_O..PrintHeaders = value;
			}
		}

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x06005046 RID: 20550 RVA: 0x002190DA File Offset: 0x002172DA
		// (set) Token: 0x06005047 RID: 20551 RVA: 0x002190E7 File Offset: 0x002172E7
		public int StartPage
		{
			get
			{
				return this.OoO._0_O..StartPage;
			}
			set
			{
				this.OoO._0_O..StartPage = value;
			}
		}

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x06005048 RID: 20552 RVA: 0x002190F5 File Offset: 0x002172F5
		// (set) Token: 0x06005049 RID: 20553 RVA: 0x00219102 File Offset: 0x00217302
		public bool PrintPagesInRows
		{
			get
			{
				return this.OoO._0_O..PrintPagesInRows;
			}
			set
			{
				this.OoO._0_O..PrintPagesInRows = value;
			}
		}

		// Token: 0x1700121A RID: 4634
		// (get) Token: 0x0600504A RID: 20554 RVA: 0x00219110 File Offset: 0x00217310
		// (set) Token: 0x0600504B RID: 20555 RVA: 0x0021911D File Offset: 0x0021731D
		[o_00__("1315")]
		public string Header
		{
			get
			{
				return this.OoO._0_O..Header;
			}
			set
			{
				this.OoO._0_O..Header = value;
			}
		}

		// Token: 0x1700121B RID: 4635
		// (get) Token: 0x0600504C RID: 20556 RVA: 0x0021912B File Offset: 0x0021732B
		// (set) Token: 0x0600504D RID: 20557 RVA: 0x00219138 File Offset: 0x00217338
		[o_00__("1315")]
		public string Footer
		{
			get
			{
				return this.OoO._0_O..Footer;
			}
			set
			{
				this.OoO._0_O..Footer = value;
			}
		}

		// Token: 0x1700121C RID: 4636
		// (get) Token: 0x0600504E RID: 20558 RVA: 0x00219146 File Offset: 0x00217346
		// (set) Token: 0x0600504F RID: 20559 RVA: 0x0021915D File Offset: 0x0021735D
		public double MarginFooter
		{
			get
			{
				return this.OoO._0_O..MarginFooter * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginFooter = value / 25.4;
			}
		}

		// Token: 0x1700121D RID: 4637
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x00219175 File Offset: 0x00217375
		// (set) Token: 0x06005051 RID: 20561 RVA: 0x0021918C File Offset: 0x0021738C
		public double MarginHeader
		{
			get
			{
				return this.OoO._0_O..MarginHeader * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginHeader = value / 25.4;
			}
		}

		// Token: 0x1700121E RID: 4638
		// (get) Token: 0x06005052 RID: 20562 RVA: 0x002191A4 File Offset: 0x002173A4
		// (set) Token: 0x06005053 RID: 20563 RVA: 0x002191B1 File Offset: 0x002173B1
		[o_00__("1312")]
		public bool Landscape
		{
			get
			{
				return this.OoO._0_O..Landscape;
			}
			set
			{
				this.OoO._0_O..Landscape = value;
			}
		}

		// Token: 0x1700121F RID: 4639
		// (get) Token: 0x06005054 RID: 20564 RVA: 0x002191BF File Offset: 0x002173BF
		// (set) Token: 0x06005055 RID: 20565 RVA: 0x002191CC File Offset: 0x002173CC
		[o_00__("1312")]
		public int PaperKind
		{
			get
			{
				return (int)this.OoO._0_O..PaperKind;
			}
			set
			{
				if (Enum.IsDefined(typeof(PaperKind), value))
				{
					this.OoO._0_O..PaperKind = (PaperKind)value;
				}
			}
		}

		// Token: 0x17001220 RID: 4640
		// (get) Token: 0x06005056 RID: 20566 RVA: 0x002191F1 File Offset: 0x002173F1
		// (set) Token: 0x06005057 RID: 20567 RVA: 0x00219208 File Offset: 0x00217408
		[o_00__("1312")]
		public double MarginBottom
		{
			get
			{
				return this.OoO._0_O..MarginBottom * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginBottom = value / 25.4;
			}
		}

		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x00219220 File Offset: 0x00217420
		// (set) Token: 0x06005059 RID: 20569 RVA: 0x00219237 File Offset: 0x00217437
		[o_00__("1312")]
		public double MarginLeft
		{
			get
			{
				return this.OoO._0_O..MarginLeft * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginLeft = value / 25.4;
			}
		}

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600505A RID: 20570 RVA: 0x0021924F File Offset: 0x0021744F
		// (set) Token: 0x0600505B RID: 20571 RVA: 0x00219266 File Offset: 0x00217466
		[o_00__("1312")]
		public double MarginRight
		{
			get
			{
				return this.OoO._0_O..MarginRight * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginRight = value / 25.4;
			}
		}

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x0600505C RID: 20572 RVA: 0x0021927E File Offset: 0x0021747E
		// (set) Token: 0x0600505D RID: 20573 RVA: 0x00219295 File Offset: 0x00217495
		[o_00__("1312")]
		public double MarginTop
		{
			get
			{
				return this.OoO._0_O..MarginTop * 25.4;
			}
			set
			{
				this.OoO._0_O..MarginTop = value / 25.4;
			}
		}

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x0600505E RID: 20574 RVA: 0x002192AD File Offset: 0x002174AD
		// (set) Token: 0x0600505F RID: 20575 RVA: 0x002192BA File Offset: 0x002174BA
		[o_00__("1313")]
		public bool AutoScale
		{
			get
			{
				return this.OoO._0_O..AutoScale;
			}
			set
			{
				this.OoO._0_O..AutoScale = value;
			}
		}

		// Token: 0x17001225 RID: 4645
		// (get) Token: 0x06005060 RID: 20576 RVA: 0x002192C8 File Offset: 0x002174C8
		// (set) Token: 0x06005061 RID: 20577 RVA: 0x002192D5 File Offset: 0x002174D5
		[o_00__("1313")]
		public int ScalingFactor
		{
			get
			{
				return this.OoO._0_O..ScalingFactor;
			}
			set
			{
				this.OoO._0_O..ScalingFactor = value;
			}
		}

		// Token: 0x17001226 RID: 4646
		// (get) Token: 0x06005062 RID: 20578 RVA: 0x002192E3 File Offset: 0x002174E3
		// (set) Token: 0x06005063 RID: 20579 RVA: 0x002192F0 File Offset: 0x002174F0
		[o_00__("1313")]
		public int FitPagesAcross
		{
			get
			{
				return this.OoO._0_O..FitPagesAcross;
			}
			set
			{
				this.OoO._0_O..FitPagesAcross = value;
			}
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x06005064 RID: 20580 RVA: 0x002192FE File Offset: 0x002174FE
		// (set) Token: 0x06005065 RID: 20581 RVA: 0x0021930B File Offset: 0x0021750B
		[o_00__("1313")]
		public int FitPagesDown
		{
			get
			{
				return this.OoO._0_O..FitPagesDown;
			}
			set
			{
				this.OoO._0_O..FitPagesDown = value;
			}
		}

		// Token: 0x040021A4 RID: 8612
		private XLPrintSettings <<EMPTY_NAME>>;
	}
}
