using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000222 RID: 546
	[o_00__("A0081")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTabButton : wElement, O__O__OoO_
	{
		// Token: 0x0600195D RID: 6493 RVA: 0x000A4AAC File Offset: 0x000A2CAC
		internal wTabButton(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O_O0oOo0.0O0O. = A_2;
			this.ooOO.o0. = A_3;
			this.O0_._o0_o_O_0O. = A_4;
			this.O.O_0_O___oO. = A_5;
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x000A4AD8 File Offset: 0x000A2CD8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.O0_._o0_o_O_0O., "", true) == 0)
			{
				A_0.Append(string.Concat(new string[]
				{
					"<div id='",
					base.ID,
					"' name='",
					base.ID,
					"' class='weui_navbar_item"
				}));
				if (this.ooOO.o0.)
				{
					A_0.Append(" weui_bar_item_on");
				}
				if (Operators.CompareString(base.Class, "", true) > 0)
				{
					A_0.Append(" " + base.Class);
				}
				A_0.Append("'");
				if (Operators.CompareString(base.Attribute, "", true) > 0)
				{
					A_0.Append(" " + base.Attribute);
				}
				if (Operators.CompareString(this.ooOO.o0., "", true) > 0)
				{
					A_0.Append(" data-tab-page='" + this.ooOO.o0. + "'");
					A_0.Append(" data-tab='" + base.PID + "'>");
				}
				else
				{
					A_0.AppendLine(">");
				}
				A_0.AppendLine("<p class='weui_tabbar_label'>" + this.O_O0oOo0.0O0O. + "</p>");
				A_0.AppendLine("</div>");
				return;
			}
			if (Operators.CompareString(this.O.O_0_O___oO., "", true) == 0)
			{
				this.O.O_0_O___oO. = "javascript:;";
			}
			A_0.Append(string.Concat(new string[]
			{
				"<a  id='",
				base.ID,
				"' name='",
				base.ID,
				"' href='",
				this.O.O_0_O___oO.,
				"' class='weui_tabbar_item"
			}));
			if (this.ooOO.o0.)
			{
				A_0.Append(" weui_bar_item_on");
			}
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (Operators.CompareString(this.ooOO.o0., "", true) > 0)
			{
				A_0.Append(" data-tab-page='" + this.ooOO.o0. + "'");
				A_0.Append(" data-tab='" + base.PID + "'>");
			}
			else
			{
				A_0.AppendLine(">");
			}
			A_0.AppendLine("<div class='weui_tabbar_icon'>");
			A_0.AppendLine("<img src='" + this.O0_._o0_o_O_0O. + "'>");
			A_0.AppendLine(" </div>");
			A_0.AppendLine("<p class='weui_tabbar_label'>" + this.O_O0oOo0.0O0O. + "</p>");
			A_0.AppendLine("</a>");
		}

		// Token: 0x04000AB3 RID: 2739
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AB4 RID: 2740
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AB5 RID: 2741
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AB6 RID: 2742
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AB7 RID: 2743
		internal bool <<EMPTY_NAME>>;
	}
}
