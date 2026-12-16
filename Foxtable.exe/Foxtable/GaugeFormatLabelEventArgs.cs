using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015D RID: 349
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeFormatLabelEventArgs : ControlEventArgs
	{
		// Token: 0x060010A4 RID: 4260 RVA: 0x0007E354 File Offset: 0x0007C554
		public GaugeFormatLabelEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, FormatLabelEventArgs A_2) : base(A_0, A_1)
		{
			this.O0._0. = A_2;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0007E365 File Offset: 0x0007C565
		public C1GaugeDecorator Decorator
		{
			get
			{
				return this.O0._0..Decorator;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0007E372 File Offset: 0x0007C572
		public double Value
		{
			get
			{
				return this.O0._0..Value;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0007E37F File Offset: 0x0007C57F
		public double ScaledValue
		{
			get
			{
				return this.O0._0..ScaledValue;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0007E38C File Offset: 0x0007C58C
		// (set) Token: 0x060010A9 RID: 4265 RVA: 0x0007E399 File Offset: 0x0007C599
		public string Text
		{
			get
			{
				return this.O0._0..Text;
			}
			set
			{
				this.O0._0..Text = value;
			}
		}

		// Token: 0x04000670 RID: 1648
		private FormatLabelEventArgs <<EMPTY_NAME>>;
	}
}
