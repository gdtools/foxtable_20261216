using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200014F RID: 335
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugePointerValueChangedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F99 RID: 3993 RVA: 0x00068EDA File Offset: 0x000670DA
		public GaugePointerValueChangedEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1GaugeBase A_2, C1Gauge A_3, C1GaugePointer A_4) : base(A_0, A_1)
		{
			this.oO0Oo0oOo.0ooO. = A_2;
			this.oO0Oo0oOo.0ooO. = A_3;
			this.oO0Oo0oOo.0ooO. = A_4;
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00068EFB File Offset: 0x000670FB
		public C1GaugeBase Gauge
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x00068F03 File Offset: 0x00067103
		public C1Gauge Container
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00068F0B File Offset: 0x0006710B
		public C1GaugePointer Pointer
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x00068F13 File Offset: 0x00067113
		public bool IsMainPointer
		{
			get
			{
				return this.oO0Oo0oOo.0ooO..IsMainPointer;
			}
		}

		// Token: 0x040005F9 RID: 1529
		private C1GaugeBase <<EMPTY_NAME>>;

		// Token: 0x040005FA RID: 1530
		private C1Gauge <<EMPTY_NAME>>;

		// Token: 0x040005FB RID: 1531
		private C1GaugePointer <<EMPTY_NAME>>;
	}
}
