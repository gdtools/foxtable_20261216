using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021F RID: 543
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0052")]
	public class wRadion : wElement, O__O__OoO_
	{
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x000A412C File Offset: 0x000A232C
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x000A4134 File Offset: 0x000A2334
		public string Text
		{
			get
			{
				return this.oO._o_O_.;
			}
			set
			{
				this.oO._o_O_. = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x0600193E RID: 6462 RVA: 0x000A413D File Offset: 0x000A233D
		// (set) Token: 0x0600193F RID: 6463 RVA: 0x000A4145 File Offset: 0x000A2345
		public bool Checked
		{
			get
			{
				return this.oo.O0o_oo.;
			}
			set
			{
				this.oo.O0o_oo. = value;
			}
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x000A414E File Offset: 0x000A234E
		internal wRadion(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.O.00000___o. = true;
			this.Text = A_2;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000A4166 File Offset: 0x000A2366
		internal wRadion(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.O.00000___o. = true;
			this.Checked = A_3;
			this.Text = A_2;
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x000A4186 File Offset: 0x000A2386
		// (set) Token: 0x06001943 RID: 6467 RVA: 0x000A418E File Offset: 0x000A238E
		public bool Enabled
		{
			get
			{
				return this.O.00000___o.;
			}
			set
			{
				this.O.00000___o. = value;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x000A4197 File Offset: 0x000A2397
		// (set) Token: 0x06001945 RID: 6469 RVA: 0x000A419F File Offset: 0x000A239F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.ooOoOo__o_._.;
			}
			set
			{
				this.ooOoOo__o_._. = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x000A41A8 File Offset: 0x000A23A8
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x000A41B0 File Offset: 0x000A23B0
		public string Value
		{
			get
			{
				return this.O.00000___o.;
			}
			set
			{
				this.O.00000___o. = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x000A41B9 File Offset: 0x000A23B9
		private string baseclass
		{
			get
			{
				return "weui_check";
			}
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x000A41C0 File Offset: 0x000A23C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<label class='weui_cell weui_check_label' for='" + base.ID + "'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<label id='",
					this.HID,
					"' name='",
					this.HID,
					"' class='weui_cell weui_check_label' for='",
					base.ID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			A_0.AppendLine(" <p>" + this.Text + "</p>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_cell_ft'>");
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<input type='radio' class='" + this.baseclass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<input type='radio' class='",
					this.baseclass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" name='",
				base.PID,
				"' id='",
				base.ID,
				"' value = '",
				Interaction.IIf(Operators.CompareString(this.O.00000___o., "", true) > 0, this.O.00000___o., base.ID).ToString(),
				"'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (this.Checked)
			{
				text += " checked";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			text += "/>";
			A_0.AppendLine(text);
			A_0.AppendLine(" <span class='weui_icon_checked'></span>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</label>");
		}

		// Token: 0x04000AA5 RID: 2725
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AA6 RID: 2726
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AA7 RID: 2727
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AA8 RID: 2728
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AA9 RID: 2729
		private string <<EMPTY_NAME>>;
	}
}
