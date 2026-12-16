using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.FlexMap;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200015C RID: 348
	public class CustomTileSource : ITileSource
	{
		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x000695DC File Offset: 0x000677DC
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x000695E4 File Offset: 0x000677E4
		internal GeoMap Map { get; set; }

		// Token: 0x06000FD8 RID: 4056 RVA: 0x000695ED File Offset: 0x000677ED
		internal CustomTileSource(GeoMap A_0)
		{
			this.Map = A_0;
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x000695FC File Offset: 0x000677FC
		public int TileWidth
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00069603 File Offset: 0x00067803
		public int TileHeight
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0006960C File Offset: 0x0006780C
		public void GetTile(int level, int x, int y, ref string uri, ref object image)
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
			GetMapTileEventArgs getMapTileEventArgs = new GetMapTileEventArgs(a_, form, x, y, level, ref uri, ref image);
			string a_2 = "GetMapTile_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				getMapTileEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
			uri = getMapTileEventArgs.URI;
			image = RuntimeHelpers.GetObjectValue(getMapTileEventArgs.Image);
		}

		// Token: 0x04000612 RID: 1554
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;
	}
}
