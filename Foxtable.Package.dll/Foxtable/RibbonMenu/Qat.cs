using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000020 RID: 32
	[ComVisible(true)]
	[o_00__("1094")]
	public class Qat : RibbonItem
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00003737 File Offset: 0x00001937
		internal Qat(RibbonQat A_0) : base(A_0)
		{
			this.o_0O.O_ooo_O0. = A_0;
		}

		// Token: 0x1700007B RID: 123
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00003755 File Offset: 0x00001955
		public RibbonItemCollection Items
		{
			get
			{
				if (this.ooO0O0o.O. == null)
				{
					this.ooO0O0o.O. = new RibbonItemCollection(this.o_0O.O_ooo_O0..Items);
				}
				return this.ooO0O0o.O.;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000111 RID: 273 RVA: 0x0000377B File Offset: 0x0000197B
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00003788 File Offset: 0x00001988
		public bool BelowRibbon
		{
			get
			{
				return this.o_0O.O_ooo_O0..BelowRibbon;
			}
			set
			{
				this.o_0O.O_ooo_O0..BelowRibbon = value;
			}
		}

		// Token: 0x04000030 RID: 48
		private new RibbonQat <<EMPTY_NAME>>;

		// Token: 0x04000031 RID: 49
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
