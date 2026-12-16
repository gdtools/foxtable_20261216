using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200020B RID: 523
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wCheck : wElement, O__O__OoO_
	{
		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x000A14E0 File Offset: 0x0009F6E0
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x000A14E8 File Offset: 0x0009F6E8
		public string Text
		{
			get
			{
				return this.o_0.o_.;
			}
			set
			{
				this.o_0.o_. = value;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x000A14F1 File Offset: 0x0009F6F1
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x000A14F9 File Offset: 0x0009F6F9
		public bool Checked
		{
			get
			{
				return this.oO00.O_.;
			}
			set
			{
				this.oO00.O_. = value;
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x000A1502 File Offset: 0x0009F702
		internal wCheck(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Ooo0OOo0O.00_. = true;
			this.Text = A_2;
		}

		// Token: 0x060018BC RID: 6332 RVA: 0x000A151A File Offset: 0x0009F71A
		internal wCheck(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.Ooo0OOo0O.00_. = true;
			this.Checked = A_3;
			this.Text = A_2;
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x000A153A File Offset: 0x0009F73A
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x000A1542 File Offset: 0x0009F742
		public bool Enabled
		{
			get
			{
				return this.Ooo0OOo0O.00_.;
			}
			set
			{
				this.Ooo0OOo0O.00_. = value;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x000A154B File Offset: 0x0009F74B
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x000A1553 File Offset: 0x0009F753
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.O_0oO_._oO0_0.;
			}
			set
			{
				this.O_0oO_._oO0_0. = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000A155C File Offset: 0x0009F75C
		private string baseclass
		{
			get
			{
				return "weui_check";
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000A1563 File Offset: 0x0009F763
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x000A156B File Offset: 0x0009F76B
		public string Value
		{
			get
			{
				return this.OoO0OOo_00.0O.;
			}
			set
			{
				this.OoO0OOo_00.0O. = value;
			}
		}

		// Token: 0x060018C4 RID: 6340 RVA: 0x000A1574 File Offset: 0x0009F774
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
			A_0.AppendLine("<div class='weui_cell_hd'>");
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<input type='checkbox' class='" + this.baseclass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<input type='checkbox' class='",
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
				base.ID,
				"' id='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(this.OoO0OOo_00.0O., "", true) > 0)
			{
				text = text + " value='" + this.OoO0OOo_00.0O. + "'";
			}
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
			A_0.AppendLine("<i class='weui_icon_checked'></i>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			A_0.AppendLine("<p>" + this.Text + "</p>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</label>");
		}

		// Token: 0x04000A64 RID: 2660
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A65 RID: 2661
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A66 RID: 2662
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A67 RID: 2663
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A68 RID: 2664
		private string <<EMPTY_NAME>>;
	}
}
