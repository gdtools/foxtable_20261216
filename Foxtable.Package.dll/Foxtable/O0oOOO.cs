using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x0200042A RID: 1066
	internal class O0oOOO : O0O0_O__0Ooo
	{
		// Token: 0x06004636 RID: 17974 RVA: 0x001C6048 File Offset: 0x001C4248
		internal O0oOOO(string A_0, C1DockingTabPage A_1, PropertyBase A_2)
		{
			this.O.0Oo__. = A_1;
			this.O.0Oo__. = A_2;
			this.O.0Oo__. = A_0;
			PropertyInfo property = A_2.GetType().GetProperty(A_0);
			this.O.0Oo__. = RuntimeHelpers.GetObjectValue(property.GetValue(A_2, null));
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x001C6090 File Offset: 0x001C4290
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

		// Token: 0x04001CA7 RID: 7335
		private PropertyBase <<EMPTY_NAME>>;

		// Token: 0x04001CA8 RID: 7336
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x04001CA9 RID: 7337
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CAA RID: 7338
		private object <<EMPTY_NAME>>;
	}
}
