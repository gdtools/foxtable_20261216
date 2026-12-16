using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003E0 RID: 992
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormEventArgs
	{
		// Token: 0x06003F14 RID: 16148 RVA: 0x001B3939 File Offset: 0x001B1B39
		public FormEventArgs(Form A_0)
		{
			this.o000o.0__0. = A_0;
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003F15 RID: 16149 RVA: 0x001B3948 File Offset: 0x001B1B48
		public Form Form
		{
			get
			{
				return this.o000o.0__0.;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003F16 RID: 16150 RVA: 0x001B3950 File Offset: 0x001B1B50
		// (set) Token: 0x06003F17 RID: 16151 RVA: 0x001B3958 File Offset: 0x001B1B58
		public bool Cancel
		{
			get
			{
				return this.o000o.0__0.;
			}
			set
			{
				this.o000o.0__0. = value;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003F18 RID: 16152 RVA: 0x001B3961 File Offset: 0x001B1B61
		public int CloseMode
		{
			get
			{
				return this.o000o.0__0..Pane.oO0_o_._.;
			}
		}

		// Token: 0x0400199A RID: 6554
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400199B RID: 6555
		private Form <<EMPTY_NAME>>;
	}
}
