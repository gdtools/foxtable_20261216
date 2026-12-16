using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200001A RID: 26
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ToggleGroup : RibbonItem
	{
		// Token: 0x060000C3 RID: 195 RVA: 0x000031FE File Offset: 0x000013FE
		internal ToggleGroup(RibbonToggleGroup A_0) : base(A_0)
		{
			this.O0.0O_0o_o_O_. = A_0;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000320E File Offset: 0x0000140E
		public ToggleGroup(string A_0)
		{
			this.O0.0O_0o_o_O_. = new RibbonToggleGroup();
			this.o_0O.O_ooo_O0. = this.O0.0O_0o_o_O_.;
			this.O0.0O_0o_o_O_..ID = A_0;
		}

		// Token: 0x17000054 RID: 84
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00003247 File Offset: 0x00001447
		public RibbonItemCollection Items
		{
			get
			{
				if (this.oOoo.oO__OO_O. == null)
				{
					this.oOoo.oO__OO_O. = new RibbonItemCollection(this.O0.0O_0o_o_O_..Items);
				}
				return this.oOoo.oO__OO_O.;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x0000326D File Offset: 0x0000146D
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000327A File Offset: 0x0000147A
		public bool AllowAllButtonsUp
		{
			get
			{
				return this.O0.0O_0o_o_O_..AllowAllButtonsUp;
			}
			set
			{
				this.O0.0O_0o_o_O_..AllowAllButtonsUp = value;
			}
		}

		// Token: 0x04000024 RID: 36
		internal RibbonToggleGroup <<EMPTY_NAME>>;

		// Token: 0x04000025 RID: 37
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
