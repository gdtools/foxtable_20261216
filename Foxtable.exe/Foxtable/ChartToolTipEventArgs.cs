using System;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000156 RID: 342
	public class ChartToolTipEventArgs : ControlEventArgs
	{
		// Token: 0x06001081 RID: 4225 RVA: 0x0007E0CF File Offset: 0x0007C2CF
		public ChartToolTipEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ShowTooltipEventArgs A_2) : base(A_0, A_1)
		{
			this.ooo._0_0_Ooo. = A_2;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0007E0E0 File Offset: 0x0007C2E0
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0007E0ED File Offset: 0x0007C2ED
		public string ToolTipText
		{
			get
			{
				return this.ooo._0_0_Ooo..TooltipText;
			}
			set
			{
				this.ooo._0_0_Ooo..TooltipText = value;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0007E0FB File Offset: 0x0007C2FB
		public int GroupIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..GroupIndex;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0007E108 File Offset: 0x0007C308
		public int SeriesIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..SeriesIndex;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0007E115 File Offset: 0x0007C315
		public int PointIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..PointIndex;
			}
		}

		// Token: 0x04000666 RID: 1638
		private ShowTooltipEventArgs <<EMPTY_NAME>>;
	}
}
