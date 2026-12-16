using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002F9 RID: 761
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MaintableChangingEventArgs
	{
		// Token: 0x060027F2 RID: 10226 RVA: 0x0010C909 File Offset: 0x0010AB09
		public MaintableChangingEventArgs(string A_0, string A_1)
		{
			this.ooO.O00oo. = A_0;
			this.oo0O_.0OO_O_. = A_1;
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x0010C91F File Offset: 0x0010AB1F
		public string OldTableName
		{
			get
			{
				return this.ooO.O00oo.;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060027F4 RID: 10228 RVA: 0x0010C927 File Offset: 0x0010AB27
		public string NewTableName
		{
			get
			{
				return this.oo0O_.0OO_O_.;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060027F5 RID: 10229 RVA: 0x0010C92F File Offset: 0x0010AB2F
		// (set) Token: 0x060027F6 RID: 10230 RVA: 0x0010C937 File Offset: 0x0010AB37
		public bool Cancel
		{
			get
			{
				return this.ooO.O00oo.;
			}
			set
			{
				this.ooO.O00oo. = value;
			}
		}

		// Token: 0x04001094 RID: 4244
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001095 RID: 4245
		private string <<EMPTY_NAME>>;

		// Token: 0x04001096 RID: 4246
		private string <<EMPTY_NAME>>;
	}
}
