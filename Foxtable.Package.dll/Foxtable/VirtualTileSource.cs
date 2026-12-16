using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.Interop;
using C1.Win.Map;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000160 RID: 352
	[ComVisible(true)]
	public class VirtualTileSource : IMapVirtualSource
	{
		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0006997F File Offset: 0x00067B7F
		// (set) Token: 0x06000FEC RID: 4076 RVA: 0x00069987 File Offset: 0x00067B87
		internal GeoMap Map { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x00069990 File Offset: 0x00067B90
		// (set) Token: 0x06000FEE RID: 4078 RVA: 0x00069998 File Offset: 0x00067B98
		internal VirtualLayer layer { get; set; }

		// Token: 0x06000FEF RID: 4079 RVA: 0x000699A1 File Offset: 0x00067BA1
		internal VirtualTileSource(GeoMap A_0, VirtualLayer A_1)
		{
			this.Map = A_0;
			this.layer = A_1;
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x000699B8 File Offset: 0x00067BB8
		public IEnumerable<VectorItem> Request(double minZoom, double maxZoom, Point lowerLeft, Point upperRight)
		{
			IEnumerable<VectorItem> result;
			if (this.Map.Viewport.Zoom < this.layer.MinZoom)
			{
				result = null;
			}
			else if (this.Map.Viewport.Zoom > this.layer.MaxZoom)
			{
				result = null;
			}
			else
			{
				Map a_ = new Map(this.Map);
				Foxtable.WinForm.Form form = null;
				System.Windows.Forms.Control parent = this.Map.Parent;
				while (parent != null)
				{
					if (parent is FormPanel)
					{
						form = OO_00oOO.Forms[parent.Name];
						break;
					}
				}
				GetVirtualItemsEventArgs getVirtualItemsEventArgs = new GetVirtualItemsEventArgs(a_, this.layer, form, lowerLeft, upperRight);
				string a_2 = "GetVirtualItems_" + Conversions.ToString(this.Map.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
				{
					getVirtualItemsEventArgs
				}, false, form.mmname + "," + this.Map.Name, false);
				result = getVirtualItemsEventArgs.Items;
			}
			return result;
		}

		// Token: 0x0400061A RID: 1562
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x0400061B RID: 1563
		[CompilerGenerated]
		private VirtualLayer <<EMPTY_NAME>>;
	}
}
