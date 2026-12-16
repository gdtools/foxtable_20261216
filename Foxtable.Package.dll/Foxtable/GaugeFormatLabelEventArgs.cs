using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Gauge;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000150 RID: 336
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GaugeFormatLabelEventArgs : ControlEventArgs
	{
		// Token: 0x06000F9E RID: 3998 RVA: 0x00068F20 File Offset: 0x00067120
		public GaugeFormatLabelEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, FormatLabelEventArgs A_2) : base(A_0, A_1)
		{
			this.O0._0. = A_2;
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x00068F31 File Offset: 0x00067131
		public C1GaugeDecorator Decorator
		{
			get
			{
				return this.O0._0..Decorator;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x00068F3E File Offset: 0x0006713E
		public double Value
		{
			get
			{
				return this.O0._0..Value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x00068F4B File Offset: 0x0006714B
		public double ScaledValue
		{
			get
			{
				return this.O0._0..ScaledValue;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00068F58 File Offset: 0x00067158
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00068F65 File Offset: 0x00067165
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

		// Token: 0x040005FC RID: 1532
		private FormatLabelEventArgs <<EMPTY_NAME>>;
	}
}
