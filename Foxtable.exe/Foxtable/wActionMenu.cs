using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000210 RID: 528
	[o_00__("A0084")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wActionMenu : wElement, O__O__OoO_
	{
		// Token: 0x060019CC RID: 6604 RVA: 0x000B849C File Offset: 0x000B669C
		internal wActionMenu(string A_0, string A_1, string A_2, string A_3, bool A_4) : base(A_0, A_1)
		{
			this.Ooo_o._O0. = true;
			this.O.o__0. = A_2;
			this.o___o_._oo_O0. = A_3;
			this.O.o__0. = A_4;
		}

		/// <summary>
		/// 是否可见
		/// </summary>
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060019CD RID: 6605 RVA: 0x000B84C4 File Offset: 0x000B66C4
		// (set) Token: 0x060019CE RID: 6606 RVA: 0x000B84CC File Offset: 0x000B66CC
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

		// Token: 0x060019CF RID: 6607 RVA: 0x000B84D8 File Offset: 0x000B66D8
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

		// Token: 0x04000AD2 RID: 2770
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD3 RID: 2771
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD4 RID: 2772
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AD5 RID: 2773
		private bool <<EMPTY_NAME>>;
	}
}
