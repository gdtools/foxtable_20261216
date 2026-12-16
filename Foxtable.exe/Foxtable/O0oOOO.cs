using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200043A RID: 1082
	internal class O0oOOO : O0O0_O__0Ooo
	{
		// Token: 0x060048E5 RID: 18661 RVA: 0x001F5D34 File Offset: 0x001F3F34
		internal O0oOOO(string A_0, C1DockingTabPage A_1, PropertyBase A_2)
		{
			this.O.0Oo__. = A_1;
			this.O.0Oo__. = A_2;
			this.O.0Oo__. = A_0;
			PropertyInfo property = A_2.GetType().GetProperty(A_0);
			this.O.0Oo__. = RuntimeHelpers.GetObjectValue(property.GetValue(A_2, null));
		}

		// Token: 0x060048E6 RID: 18662 RVA: 0x001F5D7C File Offset: 0x001F3F7C
		internal void <<EMPTY_NAME>>()
		{
			C1DockingTab c1DockingTab = (C1DockingTab)this.O.0Oo__..Holder.ChildControl;
			if (c1DockingTab.SelectedTab != this.O.0Oo__.)
			{
				c1DockingTab.SelectedTab = this.O.0Oo__.;
				Application.DoEvents();
			}
			this.O.0Oo__..GetType().GetProperty(this.O.0Oo__.).SetValue(this.O.0Oo__., RuntimeHelpers.GetObjectValue(this.O.0Oo__.), null);
			if (!this.O.0Oo__..Holder.Selected)
			{
				this.O.0Oo__..Holder.Selected = true;
			}
		}

		// Token: 0x04001D7C RID: 7548
		private PropertyBase <<EMPTY_NAME>>;

		// Token: 0x04001D7D RID: 7549
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001D7E RID: 7550
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D7F RID: 7551
		private object <<EMPTY_NAME>>;
	}
}
