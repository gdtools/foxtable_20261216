using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using C1.Win.Map;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200016B RID: 363
	public class OwerDrawMarkEventArgs : ControlEventArgs
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0007EC90 File Offset: 0x0007CE90
		public GeoMap GeoMap { get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0007EC98 File Offset: 0x0007CE98
		public Graphics Graphics { get; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0007ECA0 File Offset: 0x0007CEA0
		// (set) Token: 0x060010EA RID: 4330 RVA: 0x0007ECA8 File Offset: 0x0007CEA8
		public RectangleF Bounds { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0007ECB1 File Offset: 0x0007CEB1
		public Style Style { get; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0007ECB9 File Offset: 0x0007CEB9
		public object ShapeTag { get; }

		// Token: 0x060010ED RID: 4333 RVA: 0x0007ECC1 File Offset: 0x0007CEC1
		public OwerDrawMarkEventArgs(Map A_0, Form A_1, Graphics A_2, RectangleF A_3, Style A_4, object A_5) : base(A_0.BaseControl, A_1)
		{
			this.GeoMap = (GeoMap)A_0.BaseControl;
			this.Graphics = A_2;
			this.Bounds = A_3;
			this.Style = A_4;
			this.ShapeTag = A_5;
		}

		// Token: 0x04000689 RID: 1673
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x0400068A RID: 1674
		[CompilerGenerated]
		private Graphics <<EMPTY_NAME>>;

		// Token: 0x0400068B RID: 1675
		[CompilerGenerated]
		private RectangleF <<EMPTY_NAME>>;

		// Token: 0x0400068C RID: 1676
		[CompilerGenerated]
		private Style <<EMPTY_NAME>>;

		// Token: 0x0400068D RID: 1677
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
