using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000430 RID: 1072
	internal class OOooOOO : O0O0_O__0Ooo
	{
		// Token: 0x060048CE RID: 18638 RVA: 0x001F5808 File Offset: 0x001F3A08
		internal OOooOOO(C1DockingTabPage A_0)
		{
			this.O_.O___0O_Oo. = (C1DockingTab)A_0.Parent;
			this.O_.O___0O_Oo. = A_0;
			this.O_.O___0O_Oo. = this.O_.O___0O_Oo..TabPages.IndexOf(this.O_.O___0O_Oo.);
		}

		// Token: 0x060048CF RID: 18639 RVA: 0x001F5844 File Offset: 0x001F3A44
		internal void <<EMPTY_NAME>>()
		{
			this.O_.O___0O_Oo..TabPages.Insert(this.O_.O___0O_Oo., this.O_.O___0O_Oo.);
			this.O_.O___0O_Oo..o0Oo0.OO__0O.();
			this.O_.O___0O_Oo..SelectedTab = this.O_.O___0O_Oo.;
		}

		// Token: 0x04001D60 RID: 7520
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001D61 RID: 7521
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001D62 RID: 7522
		private int <<EMPTY_NAME>>;

		// Token: 0x04001D63 RID: 7523
		internal OO0_0__O0O <<EMPTY_NAME>>;
	}
}
