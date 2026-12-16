using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000228 RID: 552
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0049")]
	public class wSwitch : wElement, O__O__OoO_
	{
		// Token: 0x060019B0 RID: 6576 RVA: 0x000A64E7 File Offset: 0x000A46E7
		internal wSwitch(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.OO00._00o_. = true;
			this.o0O0.o0. = true;
			this.o.00O_O. = A_2;
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x000A6506 File Offset: 0x000A4706
		internal wSwitch(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.OO00._00o_. = true;
			this.o0O0.o0. = true;
			this.o.00O_O. = A_3;
			this.o.00O_O. = A_2;
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060019B2 RID: 6578 RVA: 0x000A652D File Offset: 0x000A472D
		// (set) Token: 0x060019B3 RID: 6579 RVA: 0x000A6535 File Offset: 0x000A4735
		public bool Enabled
		{
			get
			{
				return this.OO00._00o_.;
			}
			set
			{
				this.OO00._00o_. = value;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060019B4 RID: 6580 RVA: 0x000A653E File Offset: 0x000A473E
		// (set) Token: 0x060019B5 RID: 6581 RVA: 0x000A6546 File Offset: 0x000A4746
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.o0O0.o0.;
			}
			set
			{
				this.o0O0.o0. = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060019B6 RID: 6582 RVA: 0x000A654F File Offset: 0x000A474F
		// (set) Token: 0x060019B7 RID: 6583 RVA: 0x000A6557 File Offset: 0x000A4757
		public string Value
		{
			get
			{
				return this.OO00._00o_.;
			}
			set
			{
				this.OO00._00o_. = value;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060019B8 RID: 6584 RVA: 0x000A6560 File Offset: 0x000A4760
		private string BaseClass
		{
			get
			{
				return "weui_switch";
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x000A6567 File Offset: 0x000A4767
		// (set) Token: 0x060019BA RID: 6586 RVA: 0x000A656F File Offset: 0x000A476F
		public bool Post
		{
			get
			{
				return this.o0O0.o0.;
			}
			set
			{
				this.o0O0.o0. = value;
			}
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000A6578 File Offset: 0x000A4778
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<div class='weui_cell weui_cell_switch'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<div class='weui_cell weui_cell_switch' id='",
					this.HID,
					"' name='",
					this.HID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_hd weui_cell_primary'>" + this.o.00O_O. + "</div>");
			A_0.AppendLine("  <div class='weui_cell_ft'>");
			string text = "<input type='checkbox'";
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.BaseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.BaseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = text + " id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.OO00._00o_., "", true) > 0)
			{
				text = text + " value='" + this.OO00._00o_. + "'";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (this.o.00O_O.)
			{
				text += " checked";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			text += "/>";
			A_0.AppendLine(text);
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AD4 RID: 2772
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD5 RID: 2773
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AD6 RID: 2774
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AD7 RID: 2775
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD8 RID: 2776
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD9 RID: 2777
		private bool <<EMPTY_NAME>>;
	}
}
