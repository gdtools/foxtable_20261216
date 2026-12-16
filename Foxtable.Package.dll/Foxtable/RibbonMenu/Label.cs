using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000011 RID: 17
	[ComVisible(true)]
	public class Label : RibbonItem
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00002C7B File Offset: 0x00000E7B
		internal Label(RibbonLabel A_0) : base(A_0)
		{
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002C8B File Offset: 0x00000E8B
		public Label(string A_0)
		{
			this.ooO0O0o.O. = new RibbonLabel();
			this.o_0O.O_ooo_O0. = this.ooO0O0o.O.;
			this.ooO0O0o.O..ID = A_0;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002CB6 File Offset: 0x00000EB6
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002CC3 File Offset: 0x00000EC3
		public string Text
		{
			get
			{
				return this.ooO0O0o.O..Text;
			}
			set
			{
				this.ooO0O0o.O..Text = value;
			}
		}

		// Token: 0x04000016 RID: 22
		internal RibbonLabel <<EMPTY_NAME>>;
	}
}
