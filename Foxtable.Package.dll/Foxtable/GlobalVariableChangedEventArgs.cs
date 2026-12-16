using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002F5 RID: 757
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GlobalVariableChangedEventArgs
	{
		// Token: 0x060027C9 RID: 10185 RVA: 0x0010C5B1 File Offset: 0x0010A7B1
		public GlobalVariableChangedEventArgs(string A_0)
		{
			this.oOo.0ooo0OO. = A_0;
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060027CA RID: 10186 RVA: 0x0010C5C0 File Offset: 0x0010A7C0
		public string Name
		{
			get
			{
				return this.oOo.0ooo0OO.;
			}
		}

		// Token: 0x04001086 RID: 4230
		private string <<EMPTY_NAME>>;
	}
}
