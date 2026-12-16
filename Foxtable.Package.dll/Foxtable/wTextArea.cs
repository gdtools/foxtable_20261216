using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000226 RID: 550
	[o_00__("A0050")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTextArea : wElement, O__O__OoO_
	{
		// Token: 0x0600199A RID: 6554 RVA: 0x000A612D File Offset: 0x000A432D
		internal wTextArea(string A_0, string A_1, int A_2) : base(A_0, A_1)
		{
			this.o0o._0O0o0. = true;
			this.ooOOo._0oO_o_. = false;
			this.O000Oooo0.____. = true;
			this.o0o._0O0o0. = A_2;
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x0600199B RID: 6555 RVA: 0x000A6153 File Offset: 0x000A4353
		// (set) Token: 0x0600199C RID: 6556 RVA: 0x000A615B File Offset: 0x000A435B
		public bool Enabled
		{
			get
			{
				return this.o0o._0O0o0.;
			}
			set
			{
				this.o0o._0O0o0. = value;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x0600199D RID: 6557 RVA: 0x000A6164 File Offset: 0x000A4364
		// (set) Token: 0x0600199E RID: 6558 RVA: 0x000A616C File Offset: 0x000A436C
		public bool Readonly
		{
			get
			{
				return this.ooOOo._0oO_o_.;
			}
			set
			{
				this.ooOOo._0oO_o_. = value;
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600199F RID: 6559 RVA: 0x000A6175 File Offset: 0x000A4375
		// (set) Token: 0x060019A0 RID: 6560 RVA: 0x000A617D File Offset: 0x000A437D
		public string Placeholder
		{
			get
			{
				return this.o0o._0O0o0.;
			}
			set
			{
				this.o0o._0O0o0. = value;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060019A1 RID: 6561 RVA: 0x000A6186 File Offset: 0x000A4386
		// (set) Token: 0x060019A2 RID: 6562 RVA: 0x000A618E File Offset: 0x000A438E
		public string Value
		{
			get
			{
				return this.ooOOo._0oO_o_.;
			}
			set
			{
				this.ooOOo._0oO_o_. = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060019A3 RID: 6563 RVA: 0x000A6197 File Offset: 0x000A4397
		// (set) Token: 0x060019A4 RID: 6564 RVA: 0x000A619F File Offset: 0x000A439F
		public bool required
		{
			get
			{
				return this.o0O_0Ooo.0O0.;
			}
			set
			{
				this.o0O_0Ooo.0O0. = value;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x000A61A8 File Offset: 0x000A43A8
		internal string baseClass
		{
			get
			{
				return "weui_textarea";
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000A61AF File Offset: 0x000A43AF
		// (set) Token: 0x060019A7 RID: 6567 RVA: 0x000A61B7 File Offset: 0x000A43B7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.o0O_0Ooo.0O0.;
			}
			set
			{
				this.o0O_0Ooo.0O0. = value;
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060019A8 RID: 6568 RVA: 0x000A61C0 File Offset: 0x000A43C0
		// (set) Token: 0x060019A9 RID: 6569 RVA: 0x000A61C8 File Offset: 0x000A43C8
		public bool Post
		{
			get
			{
				return this.O000Oooo0.____.;
			}
			set
			{
				this.O000Oooo0.____. = value;
			}
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x000A61D4 File Offset: 0x000A43D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<div class='weui_cell'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<div class='weui_cell' id='",
					this.HID,
					"' name='",
					this.HID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			string text = "<textarea id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.Placeholder, "", true) > 0)
			{
				text = text + " placeholder='" + this.Placeholder + "'";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			if (this.Readonly)
			{
				text += " readonly";
			}
			if (this.required)
			{
				text += " required";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.baseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				});
			}
			if (this.o0o._0O0o0. > 0)
			{
				text = text + " rows='" + Conversions.ToString(this.o0o._0O0o0.) + "'";
			}
			A_0.AppendLine(text + ">" + this.Value + "</textarea>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000ACB RID: 2763
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000ACC RID: 2764
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000ACD RID: 2765
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000ACE RID: 2766
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ACF RID: 2767
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD0 RID: 2768
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AD1 RID: 2769
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AD2 RID: 2770
		private bool <<EMPTY_NAME>>;
	}
}
