using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000203 RID: 515
	[o_00__("A0084")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wActionMenu : wElement, O__O__OoO_
	{
		// Token: 0x0600187D RID: 6269 RVA: 0x000A0074 File Offset: 0x0009E274
		internal wActionMenu(string A_0, string A_1, string A_2, string A_3, bool A_4) : base(A_0, A_1)
		{
			this.Ooo_o._O0. = true;
			this.O.o__0. = A_2;
			this.o___o_._oo_O0. = A_3;
			this.O.o__0. = A_4;
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600187E RID: 6270 RVA: 0x000A009C File Offset: 0x0009E29C
		// (set) Token: 0x0600187F RID: 6271 RVA: 0x000A00A4 File Offset: 0x0009E2A4
		public bool Visible
		{
			get
			{
				return this.Ooo_o._O0.;
			}
			set
			{
				this.Ooo_o._O0. = value;
			}
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x000A00B0 File Offset: 0x0009E2B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (this.O.o__0.)
			{
				A_0.AppendLine("</div>");
				A_0.AppendLine("<div class='weui_actionsheet_action'>");
			}
			A_0.Append(string.Concat(new string[]
			{
				"<div id='",
				base.ID,
				"' name='",
				base.ID,
				"' class='weui_actionsheet_cell"
			}));
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (!this.Visible)
			{
				A_0.Append(" style='display:none;'");
			}
			A_0.Append(">");
			if (Operators.CompareString(this.o___o_._oo_O0., "", true) > 0)
			{
				A_0.Append("<a href='" + this.o___o_._oo_O0. + "'>");
			}
			A_0.Append(this.O.o__0.);
			if (Operators.CompareString(this.o___o_._oo_O0., "", true) > 0)
			{
				A_0.Append("</a>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A45 RID: 2629
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A46 RID: 2630
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A47 RID: 2631
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A48 RID: 2632
		private bool <<EMPTY_NAME>>;
	}
}
