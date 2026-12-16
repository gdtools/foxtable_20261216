using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002A8 RID: 680
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DropDownClosedEventArgs
	{
		// Token: 0x06002402 RID: 9218 RVA: 0x000FAAD6 File Offset: 0x000F8CD6
		public DropDownClosedEventArgs(Form A_0, bool A_1)
		{
			this.o0_0OOO.o. = A_0;
			this.o0_0OOO.o. = A_1;
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x000FAAEC File Offset: 0x000F8CEC
		public Form Form
		{
			get
			{
				return this.o0_0OOO.o.;
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002404 RID: 9220 RVA: 0x000FAAF4 File Offset: 0x000F8CF4
		public bool Selected
		{
			get
			{
				return this.o0_0OOO.o.;
			}
		}

		// Token: 0x04000EEB RID: 3819
		private Form <<EMPTY_NAME>>;

		// Token: 0x04000EEC RID: 3820
		private bool <<EMPTY_NAME>>;
	}
}
