using System;
using System.Runtime.CompilerServices;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000151 RID: 337
	public class GetMapTileEventArgs : ControlEventArgs
	{
		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00068F73 File Offset: 0x00067173
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00068F7B File Offset: 0x0006717B
		public int Z { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00068F84 File Offset: 0x00067184
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00068F8C File Offset: 0x0006718C
		public int X { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x00068F95 File Offset: 0x00067195
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x00068F9D File Offset: 0x0006719D
		public int Y { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x00068FA6 File Offset: 0x000671A6
		// (set) Token: 0x06000FAB RID: 4011 RVA: 0x00068FAE File Offset: 0x000671AE
		public string URI { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x00068FB7 File Offset: 0x000671B7
		// (set) Token: 0x06000FAD RID: 4013 RVA: 0x00068FBF File Offset: 0x000671BF
		public object Image
		{
			[CompilerGenerated]
			get
			{
				return this.O_o.oOO.;
			}
			[CompilerGenerated]
			set
			{
				this.O_o.oOO. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00068FD0 File Offset: 0x000671D0
		public GetMapTileEventArgs(Map A_0, Form A_1, int A_2, int A_3, int A_4, ref string A_5, ref object A_6) : base(A_0.BaseControl, A_1)
		{
			this.O_o.oOO. = (GeoMap)A_0.BaseControl;
			this.X = A_2;
			this.Y = A_3;
			this.Z = A_4;
			this.URI = A_5;
			this.Image = RuntimeHelpers.GetObjectValue(A_6);
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x00069029 File Offset: 0x00067229
		public GeoMap GeoMap
		{
			get
			{
				return this.O_o.oOO.;
			}
		}

		// Token: 0x040005FD RID: 1533
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x040005FE RID: 1534
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x040005FF RID: 1535
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000600 RID: 1536
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000601 RID: 1537
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000602 RID: 1538
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
