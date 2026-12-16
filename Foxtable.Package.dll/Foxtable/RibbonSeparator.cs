using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x0200048B RID: 1163
	[o_00__("1120")]
	[O000o00("RibbonSeparator")]
	internal class RibbonSeparator : RibbonItem
	{
		// Token: 0x06004D3A RID: 19770 RVA: 0x00202575 File Offset: 0x00200775
		public RibbonSeparator(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x06004D3B RID: 19771 RVA: 0x00202586 File Offset: 0x00200786
		// (set) Token: 0x06004D3C RID: 19772 RVA: 0x00202589 File Offset: 0x00200789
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

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06004D3D RID: 19773 RVA: 0x0020258B File Offset: 0x0020078B
		// (set) Token: 0x06004D3E RID: 19774 RVA: 0x0020258E File Offset: 0x0020078E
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

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x00202590 File Offset: 0x00200790
		// (set) Token: 0x06004D40 RID: 19776 RVA: 0x00202593 File Offset: 0x00200793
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
