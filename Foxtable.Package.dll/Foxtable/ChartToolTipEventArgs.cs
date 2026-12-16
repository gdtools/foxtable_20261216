using System;
using System.Windows.Forms;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000149 RID: 329
	public class ChartToolTipEventArgs : ControlEventArgs
	{
		// Token: 0x06000F7B RID: 3963 RVA: 0x00068C9B File Offset: 0x00066E9B
		public ChartToolTipEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ShowTooltipEventArgs A_2) : base(A_0, A_1)
		{
			this.ooo._0_0_Ooo. = A_2;
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x00068CAC File Offset: 0x00066EAC
		// (set) Token: 0x06000F7D RID: 3965 RVA: 0x00068CB9 File Offset: 0x00066EB9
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

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x00068CC7 File Offset: 0x00066EC7
		public int GroupIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..GroupIndex;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00068CD4 File Offset: 0x00066ED4
		public int SeriesIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..SeriesIndex;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x00068CE1 File Offset: 0x00066EE1
		public int PointIndex
		{
			get
			{
				return this.ooo._0_0_Ooo..PointIndex;
			}
		}

		// Token: 0x040005F2 RID: 1522
		private ShowTooltipEventArgs <<EMPTY_NAME>>;
	}
}
