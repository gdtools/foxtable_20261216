using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022F RID: 559
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0081")]
	public class wTabButton : wElement, O__O__OoO_
	{
		// Token: 0x06001AAC RID: 6828 RVA: 0x000BCED4 File Offset: 0x000BB0D4
		internal wTabButton(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O_O0oOo0.0O0O. = A_2;
			this.ooOO.o0. = A_3;
			this.O0_._o0_o_O_0O. = A_4;
			this.O.O_0_O___oO. = A_5;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000BCF00 File Offset: 0x000BB100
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

		// Token: 0x04000B40 RID: 2880
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B41 RID: 2881
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B42 RID: 2882
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B43 RID: 2883
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B44 RID: 2884
		internal bool <<EMPTY_NAME>>;
	}
}
