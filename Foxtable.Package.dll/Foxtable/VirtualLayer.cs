using System;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x0200015F RID: 351
	[ComVisible(true)]
	public class VirtualLayer : VirtualLayer
	{
		// Token: 0x06000FE8 RID: 4072 RVA: 0x000698CC File Offset: 0x00067ACC
		internal VirtualLayer(GeoMap A_0, double A_1)
		{
			base.MinZoom = A_1;
			base.Slices.Add(new MapSlice(0.0, 1, 1));
			base.Slices.Add(new MapSlice(base.MinZoom, 720, 720));
			base.ItemsSource = new VirtualTileSource(A_0, this);
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0006992E File Offset: 0x00067B2E
		internal VirtualLayer(GeoMap A_0, double A_1, double A_2) : this(A_0, A_1)
		{
			base.MaxZoom = A_2;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0006993F File Offset: 0x00067B3F
		public void SetSlices(int longSlices, int latSlices)
		{
			base.Slices.Clear();
			base.Slices.Add(new MapSlice(0.0, 1, 1));
			base.Slices.Add(new MapSlice(base.MinZoom, latSlices, longSlices));
		}
	}
}
