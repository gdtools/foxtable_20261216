using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015B RID: 347
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugePointerDragEventArgs : GaugeItemMouseEventArgs
	{
		// Token: 0x0600109C RID: 4252 RVA: 0x0007E2E2 File Offset: 0x0007C4E2
		public GaugePointerDragEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, PointerDragEventArgs A_2) : base(A_0, A_1, A_2)
		{
			this.OO0OOo.__. = A_2;
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0007E2F4 File Offset: 0x0007C4F4
		public C1GaugePointer Pointer
		{
			get
			{
				return this.OO0OOo.__..Pointer;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0007E301 File Offset: 0x0007C501
		public double NewValue
		{
			get
			{
				return this.OO0OOo.__..NewValue;
			}
		}

		// Token: 0x0400066C RID: 1644
		private PointerDragEventArgs <<EMPTY_NAME>>;
	}
}
