using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000208 RID: 520
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wGridCell : wElement, O__O__OoO_
	{
		// Token: 0x060018A3 RID: 6307 RVA: 0x000A0E04 File Offset: 0x0009F004
		internal wGridCell(string A_0, string A_1, string A_2, string A_3, string A_4) : base(A_0, A_1)
		{
			this.o.oo_O00oOo0. = A_2;
			this.oo_0oo0OO._o. = A_3;
			this.oO_0O_0.0O. = A_4;
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x000A0E28 File Offset: 0x0009F028
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.oO_0O_0.0O., "", true) > 0)
			{
				A_0.Append(" <a href='" + this.oO_0O_0.0O. + "'");
			}
			else
			{
				A_0.Append(" <a");
			}
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				A_0.Append(" class='weui_grid'");
			}
			else
			{
				A_0.Append(" class='weui_grid " + base.Class + "'");
			}
			A_0.Append(string.Concat(new string[]
			{
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(">");
			A_0.AppendLine("<div class='weui_grid_icon'>");
			A_0.AppendLine(" <i class='fox_grid_icon' style='background-image:url(" + this.oo_0oo0OO._o. + ")'></i>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<p class='weui_grid_label'>" + this.o.oo_O00oOo0. + "</p>");
			A_0.AppendLine("</a>");
		}

		// Token: 0x04000A5A RID: 2650
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A5B RID: 2651
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A5C RID: 2652
		private string <<EMPTY_NAME>>;
	}
}
