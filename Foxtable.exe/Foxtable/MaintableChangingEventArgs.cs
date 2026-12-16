using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000308 RID: 776
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class MaintableChangingEventArgs
	{
		// Token: 0x06002A11 RID: 10769 RVA: 0x0012BDAD File Offset: 0x00129FAD
		public MaintableChangingEventArgs(string A_0, string A_1)
		{
			this.ooO.O00oo. = A_0;
			this.oo0O_.0OO_O_. = A_1;
		}

		/// <summary>
		/// 原来的主表名称
		/// </summary>
		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x0012BDC3 File Offset: 0x00129FC3
		public string OldTableName
		{
			get
			{
				return this.ooO.O00oo.;
			}
		}

		/// <summary>
		/// 新的主表名称
		/// </summary>
		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06002A13 RID: 10771 RVA: 0x0012BDCB File Offset: 0x00129FCB
		public string NewTableName
		{
			get
			{
				return this.oo0O_.0OO_O_.;
			}
		}

		/// <summary>
		/// 设为True，将禁止切换到新的主表
		/// </summary>
		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x0012BDD3 File Offset: 0x00129FD3
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x0012BDDB File Offset: 0x00129FDB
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

		// Token: 0x04001164 RID: 4452
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001165 RID: 4453
		private string <<EMPTY_NAME>>;

		// Token: 0x04001166 RID: 4454
		private string <<EMPTY_NAME>>;
	}
}
