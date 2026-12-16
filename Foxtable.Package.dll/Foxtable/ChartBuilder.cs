using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003A9 RID: 937
	[ComVisible(true)]
	public class ChartBuilder : Chart
	{
		// Token: 0x06003B5E RID: 15198 RVA: 0x00199F6C File Offset: 0x0019816C
		public ChartBuilder() : base(new C1Chart())
		{
			this.C1Chart.BackColor = Color.White;
		}
	}
}
