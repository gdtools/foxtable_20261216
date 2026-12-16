using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000245 RID: 581
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class LoadEventArgs
	{
		// Token: 0x06001B14 RID: 6932 RVA: 0x000ACC8F File Offset: 0x000AAE8F
		public LoadEventArgs(DataTable A_0)
		{
			this.O.O0OOO_. = A_0;
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x000ACC9E File Offset: 0x000AAE9E
		// (set) Token: 0x06001B16 RID: 6934 RVA: 0x000ACCA6 File Offset: 0x000AAEA6
		public DataTable DataTable
		{
			get
			{
				return this.O.O0OOO_.;
			}
			set
			{
				this.O.O0OOO_. = value;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x000ACCAF File Offset: 0x000AAEAF
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x000ACCB7 File Offset: 0x000AAEB7
		public bool Cancel
		{
			get
			{
				return this.O.O0OOO_.;
			}
			set
			{
				this.O.O0OOO_. = value;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x000ACCC0 File Offset: 0x000AAEC0
		public Form Form
		{
			get
			{
				Form result;
				if (OO_00oOO.Tables.get_Contains(this.DataTable.Name))
				{
					result = OO_00oOO.Tables[this.DataTable.Name].Form;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x04000B77 RID: 2935
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000B78 RID: 2936
		private bool <<EMPTY_NAME>>;
	}
}
