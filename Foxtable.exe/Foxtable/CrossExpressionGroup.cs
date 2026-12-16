using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200028D RID: 653
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossExpressionGroup
	{
		// Token: 0x060020A1 RID: 8353 RVA: 0x000E33AC File Offset: 0x000E15AC
		public CrossExpressionGroup(string A_0, string A_1, string A_2)
		{
			this.O_0.Oo_00. = A_0;
			this.Oo0OOoo._. = A_1;
			this.o._0o0O_OOO. = A_2;
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x000E33C9 File Offset: 0x000E15C9
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x000E33D1 File Offset: 0x000E15D1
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

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x000E33DA File Offset: 0x000E15DA
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x000E33E2 File Offset: 0x000E15E2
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

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000E33EB File Offset: 0x000E15EB
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x000E33F3 File Offset: 0x000E15F3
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

		// Token: 0x04000DAF RID: 3503
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB0 RID: 3504
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB1 RID: 3505
		private string <<EMPTY_NAME>>;
	}
}
