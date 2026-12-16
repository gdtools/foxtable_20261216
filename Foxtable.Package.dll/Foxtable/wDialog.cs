using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;

namespace Foxtable
{
	// Token: 0x0200020E RID: 526
	[o_00__("A0080")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wDialog : wElement, O__O__OoO_
	{
		// Token: 0x060018D0 RID: 6352 RVA: 0x000A1A98 File Offset: 0x0009FC98
		internal wDialog(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wButton>();
			this.o0OO0o._0. = A_2;
			this.o_0oOO_0_._o. = A_3;
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x000A1ABC File Offset: 0x0009FCBC
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x000A1AC4 File Offset: 0x0009FCC4
		public bool Visible
		{
			get
			{
				return this.o0OO0o._0.;
			}
			set
			{
				this.o0OO0o._0. = value;
			}
		}

		// Token: 0x060018D3 RID: 6355 RVA: 0x000A1AD0 File Offset: 0x0009FCD0
		public wButton AddButton(string ID, string Text, string href = "")
		{
			wButton wButton = new wButton(base.ID, ID, Text, "button", href);
			wButton.O_0oO_._oO0_0. = true;
			this.o_0.o_..Add(wButton);
			return wButton;
		}

		// Token: 0x060018D4 RID: 6356 RVA: 0x000A1B08 File Offset: 0x0009FD08
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.AppendLine(string.Concat(new string[]
			{
				"<div class='weui_dialog_confirm'",
				Interaction.IIf(this.Visible, "", " style='display: none;'").ToString(),
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'>"
			}));
			A_0.AppendLine(" <div class='weui_mask'></div>");
			A_0.AppendLine("<div class='weui_dialog'>");
			A_0.AppendLine("<div class='weui_dialog_hd'>");
			A_0.AppendLine("<strong class='weui_dialog_title'>" + this.o0OO0o._0. + "</strong>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_dialog_bd'>" + this.o_0oOO_0_._o. + "</div>");
			A_0.AppendLine("<div class='weui_dialog_ft'>");
			try
			{
				foreach (wButton wButton in this.o_0.o_.)
				{
					wButton.Oo0.0O__0o0o00.(A_0, A_1);
				}
			}
			finally
			{
				List<wButton>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A6C RID: 2668
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A6D RID: 2669
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A6E RID: 2670
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000A6F RID: 2671
		private bool <<EMPTY_NAME>>;
	}
}
