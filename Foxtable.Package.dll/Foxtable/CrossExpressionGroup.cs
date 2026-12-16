using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200027D RID: 637
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossExpressionGroup
	{
		// Token: 0x06001E7C RID: 7804 RVA: 0x000C3810 File Offset: 0x000C1A10
		public CrossExpressionGroup(string A_0, string A_1, string A_2)
		{
			this.O_0.Oo_00. = A_0;
			this.Oo0OOoo._. = A_1;
			this.o._0o0O_OOO. = A_2;
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x000C382D File Offset: 0x000C1A2D
		// (set) Token: 0x06001E7E RID: 7806 RVA: 0x000C3835 File Offset: 0x000C1A35
		public string Name
		{
			get
			{
				return this.O_0.Oo_00.;
			}
			set
			{
				this.O_0.Oo_00. = value;
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x000C383E File Offset: 0x000C1A3E
		// (set) Token: 0x06001E80 RID: 7808 RVA: 0x000C3846 File Offset: 0x000C1A46
		public string Pattern
		{
			get
			{
				return this.o._0o0O_OOO.;
			}
			set
			{
				this.o._0o0O_OOO. = value;
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x06001E81 RID: 7809 RVA: 0x000C384F File Offset: 0x000C1A4F
		// (set) Token: 0x06001E82 RID: 7810 RVA: 0x000C3857 File Offset: 0x000C1A57
		public string Expression
		{
			get
			{
				return this.Oo0OOoo._.;
			}
			set
			{
				this.Oo0OOoo._. = value;
			}
		}

		// Token: 0x04000CC9 RID: 3273
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CCA RID: 3274
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CCB RID: 3275
		private string <<EMPTY_NAME>>;
	}
}
