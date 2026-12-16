using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015C RID: 348
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugePointerValueChangedEventArgs : ControlEventArgs
	{
		// Token: 0x0600109F RID: 4255 RVA: 0x0007E30E File Offset: 0x0007C50E
		public GaugePointerValueChangedEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, C1GaugeBase A_2, C1Gauge A_3, C1GaugePointer A_4) : base(A_0, A_1)
		{
			this.oO0Oo0oOo.0ooO. = A_2;
			this.oO0Oo0oOo.0ooO. = A_3;
			this.oO0Oo0oOo.0ooO. = A_4;
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0007E32F File Offset: 0x0007C52F
		public C1GaugeBase Gauge
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0007E337 File Offset: 0x0007C537
		public C1Gauge Container
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0007E33F File Offset: 0x0007C53F
		public C1GaugePointer Pointer
		{
			get
			{
				return this.oO0Oo0oOo.0ooO.;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0007E347 File Offset: 0x0007C547
		public bool IsMainPointer
		{
			get
			{
				return this.oO0Oo0oOo.0ooO..IsMainPointer;
			}
		}

		// Token: 0x0400066D RID: 1645
		private C1GaugeBase <<EMPTY_NAME>>;

		// Token: 0x0400066E RID: 1646
		private C1Gauge <<EMPTY_NAME>>;

		// Token: 0x0400066F RID: 1647
		private C1GaugePointer <<EMPTY_NAME>>;
	}
}
