using System;
using System.ComponentModel;
using System.Text;

namespace Foxtable
{
	// Token: 0x0200021E RID: 542
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wRawHtml : wElement, O__O__OoO_
	{
		// Token: 0x0600193A RID: 6458 RVA: 0x000A410C File Offset: 0x000A230C
		internal wRawHtml(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oO._o_O_. = A_2;
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000A411D File Offset: 0x000A231D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.AppendLine(this.oO._o_O_.);
		}

		// Token: 0x04000AA4 RID: 2724
		private string <<EMPTY_NAME>>;
	}
}
