using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200014E RID: 334
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugePointerDragEventArgs : GaugeItemMouseEventArgs
	{
		// Token: 0x06000F96 RID: 3990 RVA: 0x00068EAE File Offset: 0x000670AE
		public GaugePointerDragEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, PointerDragEventArgs A_2) : base(A_0, A_1, A_2)
		{
			this.OO0OOo.__. = A_2;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x00068EC0 File Offset: 0x000670C0
		public C1GaugePointer Pointer
		{
			get
			{
				return this.OO0OOo.__..Pointer;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x00068ECD File Offset: 0x000670CD
		public double NewValue
		{
			get
			{
				return this.OO0OOo.__..NewValue;
			}
		}

		// Token: 0x040005F8 RID: 1528
		private PointerDragEventArgs <<EMPTY_NAME>>;
	}
}
