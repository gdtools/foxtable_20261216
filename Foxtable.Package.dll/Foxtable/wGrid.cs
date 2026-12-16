using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000210 RID: 528
	[o_00__("A0077")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wGrid : wElement, O__O__OoO_
	{
		// Token: 0x060018D8 RID: 6360 RVA: 0x000A1DD8 File Offset: 0x0009FFD8
		public wGrid(string A_0, string A_1) : base(A_0, A_1)
		{
			this.o.oo_O00oOo0. = new List<wGridCell>();
		}

		// Token: 0x060018D9 RID: 6361 RVA: 0x000A1DF0 File Offset: 0x0009FFF0
		public wGridCell Add(string ID, string Title, string Image, string href)
		{
			wGridCell wGridCell = new wGridCell(base.ID, ID, Title, Image, href);
			this.o.oo_O00oOo0..Add(wGridCell);
			return wGridCell;
		}

		// Token: 0x060018DA RID: 6362 RVA: 0x000A1E1B File Offset: 0x000A001B
		public wGridCell Add(string ID, string Title, string Image)
		{
			return this.Add(ID, Title, Image, "");
		}

		// Token: 0x060018DB RID: 6363 RVA: 0x000A1E2C File Offset: 0x000A002C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append("<div class='weui_grids " + base.Class + "'");
			}
			else
			{
				A_0.Append("<div class='weui_grids'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(">");
			try
			{
				foreach (wGridCell wGridCell in this.o.oo_O00oOo0.)
				{
					wGridCell.o.oo_O00oOo0.(A_0, A_1);
				}
			}
			finally
			{
				List<wGridCell>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A72 RID: 2674
		private List<wGridCell> <<EMPTY_NAME>>;
	}
}
