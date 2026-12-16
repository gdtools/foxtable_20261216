using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.Map;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200015D RID: 349
	public class CustomMarkShape : CustomShape
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x000696CA File Offset: 0x000678CA
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x000696D2 File Offset: 0x000678D2
		internal GeoMap Map { get; set; }

		// Token: 0x06000FDE RID: 4062 RVA: 0x000696DB File Offset: 0x000678DB
		internal CustomMarkShape(GeoMap A_0, object A_1)
		{
			this.Map = A_0;
			this.ShapeTag = RuntimeHelpers.GetObjectValue(A_1);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x000696F8 File Offset: 0x000678F8
		public override void Draw(Graphics g, RectangleF bounds, Style style)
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
			OwerDrawMarkEventArgs owerDrawMarkEventArgs = new OwerDrawMarkEventArgs(a_, form, g, bounds, style, RuntimeHelpers.GetObjectValue(this.ShapeTag));
			string a_2 = "OwerDrawMark_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				owerDrawMarkEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x000697A8 File Offset: 0x000679A8
		public override RectangleF GetDrawingBounds(Graphics g, RectangleF bounds, Style style)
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
			OwerDrawMarkEventArgs owerDrawMarkEventArgs = new OwerDrawMarkEventArgs(a_, form, g, bounds, style, RuntimeHelpers.GetObjectValue(this.ShapeTag));
			string a_2 = "GetDrawingBounds_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				owerDrawMarkEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
			return owerDrawMarkEventArgs.Bounds;
		}

		// Token: 0x04000613 RID: 1555
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x04000614 RID: 1556
		internal object ShapeTag;
	}
}
