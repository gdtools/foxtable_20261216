using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000193 RID: 403
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomMenuClickEventArgs : OpenQQMenuEventArgs
	{
		// Token: 0x06001326 RID: 4902 RVA: 0x00083E15 File Offset: 0x00082015
		public CustomMenuClickEventArgs(string A_0, string A_1, string A_2, int A_3, string A_4, DateTime A_5) : base(A_1, A_2, A_3, A_4, A_5)
		{
			this.O.__O. = A_0;
		}

		/// <summary>
		/// 所单击菜单项目的标题
		/// </summary>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x00083E2C File Offset: 0x0008202C
		public string MenuText
		{
			get
			{
				return this.O.__O.;
			}
		}

		// Token: 0x0400076E RID: 1902
		private string <<EMPTY_NAME>>;
	}
}
