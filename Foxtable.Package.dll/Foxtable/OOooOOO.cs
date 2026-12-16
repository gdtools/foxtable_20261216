using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000420 RID: 1056
	internal class OOooOOO : O0O0_O__0Ooo
	{
		// Token: 0x0600461F RID: 17951 RVA: 0x001C5B1C File Offset: 0x001C3D1C
		internal OOooOOO(C1DockingTabPage A_0)
		{
			this.O_.O___0O_Oo. = (C1DockingTab)A_0.Parent;
			this.O_.O___0O_Oo. = A_0;
			this.O_.O___0O_Oo. = this.O_.O___0O_Oo..TabPages.IndexOf(this.O_.O___0O_Oo.);
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x001C5B58 File Offset: 0x001C3D58
		internal void <<EMPTY_NAME>>()
		{
			this.O_.O___0O_Oo..TabPages.Insert(this.O_.O___0O_Oo., this.O_.O___0O_Oo.);
			this.O_.O___0O_Oo..o0Oo0.OO__0O.();
			this.O_.O___0O_Oo..SelectedTab = this.O_.O___0O_Oo.;
		}

		// Token: 0x04001C8B RID: 7307
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x04001C8C RID: 7308
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001C8D RID: 7309
		private int <<EMPTY_NAME>>;

		// Token: 0x04001C8E RID: 7310
		internal OO0_0__O0O <<EMPTY_NAME>>;
	}
}
