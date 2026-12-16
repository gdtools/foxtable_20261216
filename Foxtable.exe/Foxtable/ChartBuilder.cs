using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Chart;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003B9 RID: 953
	[ComVisible(true)]
	public class ChartBuilder : Chart
	{
		// Token: 0x06003DCC RID: 15820 RVA: 0x001BF940 File Offset: 0x001BDB40
		public ChartBuilder() : base(new C1Chart())
		{
			this.C1Chart.BackColor = Color.White;
		}
	}
}
