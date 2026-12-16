using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000182 RID: 386
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class AfterSendFileEventArgs
	{
		// Token: 0x06001210 RID: 4624 RVA: 0x0006E918 File Offset: 0x0006CB18
		public AfterSendFileEventArgs(string A_0, string A_1, bool A_2)
		{
			this.o0.ooo_. = A_0;
			this.oOO_.O_. = A_1;
			this.o0.ooo_. = A_2;
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001211 RID: 4625 RVA: 0x0006E935 File Offset: 0x0006CB35
		// (set) Token: 0x06001212 RID: 4626 RVA: 0x0006E93D File Offset: 0x0006CB3D
		public string ServerFileName
		{
			get
			{
				return this.o0_.oo00OO0.;
			}
			internal set
			{
				this.o0_.oo00OO0. = value;
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0006E946 File Offset: 0x0006CB46
		public bool Success
		{
			get
			{
				return this.o0.ooo_.;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x0006E94E File Offset: 0x0006CB4E
		public string UserName
		{
			get
			{
				return this.o0.ooo_.;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0006E956 File Offset: 0x0006CB56
		public string FileName
		{
			get
			{
				return this.oOO_.O_.;
			}
		}

		// Token: 0x040006EF RID: 1775
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F0 RID: 1776
		private string <<EMPTY_NAME>>;

		// Token: 0x040006F1 RID: 1777
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006F2 RID: 1778
		private string <<EMPTY_NAME>>;
	}
}
