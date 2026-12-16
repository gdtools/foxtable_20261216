using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200049D RID: 1181
	[o_00__("1120")]
	[O000o00("RibbonSeparator")]
	internal class RibbonSeparator : RibbonItem
	{
		// Token: 0x06004FF3 RID: 20467 RVA: 0x0023954D File Offset: 0x0023774D
		public RibbonSeparator(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06004FF4 RID: 20468 RVA: 0x0023955E File Offset: 0x0023775E
		// (set) Token: 0x06004FF5 RID: 20469 RVA: 0x00239561 File Offset: 0x00237761
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06004FF6 RID: 20470 RVA: 0x00239563 File Offset: 0x00237763
		// (set) Token: 0x06004FF7 RID: 20471 RVA: 0x00239566 File Offset: 0x00237766
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public new string SmallImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06004FF8 RID: 20472 RVA: 0x00239568 File Offset: 0x00237768
		// (set) Token: 0x06004FF9 RID: 20473 RVA: 0x0023956B File Offset: 0x0023776B
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public new TextImageRelationEnum TextImageRelation
		{
			get
			{
				return TextImageRelationEnum.Automatic;
			}
			set
			{
			}
		}
	}
}
