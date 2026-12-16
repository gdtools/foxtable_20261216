using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using C1.Win.Interop;
using C1.Win.Map;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000139 RID: 313
	public class GetVirtualItemsEventArgs : ControlEventArgs
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000680AD File Offset: 0x000662AD
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x000680B5 File Offset: 0x000662B5
		private Point lowerLeft { get; set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000680BE File Offset: 0x000662BE
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000680C6 File Offset: 0x000662C6
		private Point upperRight { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000680CF File Offset: 0x000662CF
		public List<VectorItem> Items { get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x000680D7 File Offset: 0x000662D7
		public VirtualLayer Layer { get; }

		// Token: 0x06000F38 RID: 3896 RVA: 0x000680E0 File Offset: 0x000662E0
		internal GetVirtualItemsEventArgs(Map A_0, VirtualLayer A_1, Form A_2, Point A_3, Point A_4) : base(A_0.BaseControl, A_2)
		{
			this.Items = new List<VectorItem>();
			this.Layer = A_1;
			this.oOo.0ooo0OO. = (GeoMap)A_0.BaseControl;
			this.lowerLeft = A_3;
			this.upperRight = A_4;
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x0006812D File Offset: 0x0006632D
		public GeoMap GeoMap
		{
			get
			{
				return this.oOo.0ooo0OO.;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x00068138 File Offset: 0x00066338
		public double X1
		{
			get
			{
				return this.lowerLeft.X;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00068154 File Offset: 0x00066354
		public double X2
		{
			get
			{
				return this.upperRight.X;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00068170 File Offset: 0x00066370
		public double Y1
		{
			get
			{
				return this.lowerLeft.Y;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x0006818C File Offset: 0x0006638C
		public double Y2
		{
			get
			{
				return this.upperRight.Y;
			}
		}

		// Token: 0x040005D8 RID: 1496
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x040005D9 RID: 1497
		[CompilerGenerated]
		private Point <<EMPTY_NAME>>;

		// Token: 0x040005DA RID: 1498
		[CompilerGenerated]
		private Point <<EMPTY_NAME>>;

		// Token: 0x040005DB RID: 1499
		[CompilerGenerated]
		private List<VectorItem> <<EMPTY_NAME>>;

		// Token: 0x040005DC RID: 1500
		[CompilerGenerated]
		private VirtualLayer <<EMPTY_NAME>>;
	}
}
