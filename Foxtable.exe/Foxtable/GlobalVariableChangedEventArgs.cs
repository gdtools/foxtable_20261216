using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000304 RID: 772
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GlobalVariableChangedEventArgs
	{
		// Token: 0x060029E8 RID: 10728 RVA: 0x0012BA55 File Offset: 0x00129C55
		public GlobalVariableChangedEventArgs(string A_0)
		{
			this.oOo.0ooo0OO. = A_0;
		}

		/// <summary>
		/// var变量名
		/// </summary>
		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060029E9 RID: 10729 RVA: 0x0012BA64 File Offset: 0x00129C64
		public string Name
		{
			get
			{
				return this.oOo.0ooo0OO.;
			}
		}

		// Token: 0x04001156 RID: 4438
		private string <<EMPTY_NAME>>;
	}
}
