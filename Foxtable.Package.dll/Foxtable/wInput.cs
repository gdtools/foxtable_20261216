using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000212 RID: 530
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0045")]
	public class wInput : wElement, O__O__OoO_
	{
		// Token: 0x060018E0 RID: 6368 RVA: 0x000A207B File Offset: 0x000A027B
		internal wInput(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo00o0O.o. = true;
			this.oo_.00. = false;
			this.OO._000oo0_Oo_. = true;
			this.o0OOOO.o0o. = A_2;
		}

		// Token: 0x060018E1 RID: 6369 RVA: 0x000A20A1 File Offset: 0x000A02A1
		public wInput(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.oo00o0O.o. = true;
			this.oo_.00. = false;
			this.OO._000oo0_Oo_. = true;
			this.o0OOOO.o0o. = A_2;
			this.o.O00__o_. = A_3;
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060018E2 RID: 6370 RVA: 0x000A20CF File Offset: 0x000A02CF
		// (set) Token: 0x060018E3 RID: 6371 RVA: 0x000A20D7 File Offset: 0x000A02D7
		public bool Enabled
		{
			get
			{
				return this.oo00o0O.o.;
			}
			set
			{
				this.oo00o0O.o. = value;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060018E4 RID: 6372 RVA: 0x000A20E0 File Offset: 0x000A02E0
		// (set) Token: 0x060018E5 RID: 6373 RVA: 0x000A20E8 File Offset: 0x000A02E8
		public bool Readonly
		{
			get
			{
				return this.oo_.00.;
			}
			set
			{
				this.oo_.00. = value;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x000A20F1 File Offset: 0x000A02F1
		// (set) Token: 0x060018E7 RID: 6375 RVA: 0x000A20F9 File Offset: 0x000A02F9
		public string Placeholder
		{
			get
			{
				return this.O.0_ooOOO0_ooO.;
			}
			set
			{
				this.O.0_ooOOO0_ooO. = value;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060018E8 RID: 6376 RVA: 0x000A2102 File Offset: 0x000A0302
		// (set) Token: 0x060018E9 RID: 6377 RVA: 0x000A210A File Offset: 0x000A030A
		public string Value
		{
			get
			{
				return this.O0O_o__Oo.0o0.;
			}
			set
			{
				this.O0O_o__Oo.0o0. = value;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060018EA RID: 6378 RVA: 0x000A2113 File Offset: 0x000A0313
		// (set) Token: 0x060018EB RID: 6379 RVA: 0x000A211B File Offset: 0x000A031B
		[o_00__("A0047")]
		public string Max
		{
			get
			{
				return this.OO._000oo0_Oo_.;
			}
			set
			{
				this.OO._000oo0_Oo_. = value;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060018EC RID: 6380 RVA: 0x000A2124 File Offset: 0x000A0324
		// (set) Token: 0x060018ED RID: 6381 RVA: 0x000A212C File Offset: 0x000A032C
		[o_00__("A0047")]
		public string Min
		{
			get
			{
				return this.O_o.ooOoO00_0_.;
			}
			set
			{
				this.O_o.ooOoO00_0_. = value;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060018EE RID: 6382 RVA: 0x000A2135 File Offset: 0x000A0335
		// (set) Token: 0x060018EF RID: 6383 RVA: 0x000A213D File Offset: 0x000A033D
		public bool Required
		{
			get
			{
				return this.o.O00__o_.;
			}
			set
			{
				this.o.O00__o_. = value;
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060018F0 RID: 6384 RVA: 0x000A2146 File Offset: 0x000A0346
		private string baseClass
		{
			get
			{
				return "weui_input";
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x000A214D File Offset: 0x000A034D
		// (set) Token: 0x060018F2 RID: 6386 RVA: 0x000A2155 File Offset: 0x000A0355
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.OoOO._O_oo__0_.;
			}
			set
			{
				this.OoOO._O_oo__0_. = value;
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060018F3 RID: 6387 RVA: 0x000A215E File Offset: 0x000A035E
		// (set) Token: 0x060018F4 RID: 6388 RVA: 0x000A2166 File Offset: 0x000A0366
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string list
		{
			get
			{
				return this.oo_OO00O.o0o0o.;
			}
			set
			{
				this.oo_OO00O.o0o0o. = value;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x000A216F File Offset: 0x000A036F
		// (set) Token: 0x060018F6 RID: 6390 RVA: 0x000A2177 File Offset: 0x000A0377
		[o_00__("A0047")]
		public string Step
		{
			get
			{
				return this.o0OoOO0oo._O.;
			}
			set
			{
				this.o0OoOO0oo._O. = value;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x000A2180 File Offset: 0x000A0380
		// (set) Token: 0x060018F8 RID: 6392 RVA: 0x000A2188 File Offset: 0x000A0388
		public bool Post
		{
			get
			{
				return this.OO._000oo0_Oo_.;
			}
			set
			{
				this.OO._000oo0_Oo_. = value;
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000A2194 File Offset: 0x000A0394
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
			if (Operators.CompareString(this.o0OOOO.o0o., "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_cell_hd'><label class='weui_label'>" + this.o0OOOO.o0o. + "</label></div>");
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			this.oo00o0O.o.(A_0, A_1);
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000A225C File Offset: 0x000A045C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<input id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.o.O00__o_., "", true) > 0)
			{
				text = text + " type='" + this.o.O00__o_. + "'";
			}
			if (Operators.CompareString(this.O.0_ooOOO0_ooO., "", true) > 0)
			{
				text = text + " placeholder='" + this.O.0_ooOOO0_ooO. + "'";
			}
			if (Operators.CompareString(this.OO._000oo0_Oo_., "", true) > 0)
			{
				text = text + " max='" + this.OO._000oo0_Oo_. + "'";
			}
			if (Operators.CompareString(this.O_o.ooOoO00_0_., "", true) > 0)
			{
				text = text + " min='" + this.O_o.ooOoO00_0_. + "'";
			}
			if (Operators.CompareString(this.o0OoOO0oo._O., "", true) > 0)
			{
				text = text + " step='" + this.o0OoOO0oo._O. + "'";
			}
			if (!this.oo00o0O.o.)
			{
				text += " disabled";
			}
			if (this.oo_.00.)
			{
				text += " readonly";
			}
			if (this.o.O00__o_.)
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
			if (Operators.CompareString(this.O0O_o__Oo.0o0., "", true) > 0)
			{
				text = text + " value='" + this.O0O_o__Oo.0o0. + "'";
			}
			if (Operators.CompareString(this.oo_OO00O.o0o0o., "", true) > 0)
			{
				text = text + " list='" + this.oo_OO00O.o0o0o. + "'";
			}
			A_0.AppendLine(text + "/>");
		}

		// Token: 0x04000A74 RID: 2676
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A75 RID: 2677
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A76 RID: 2678
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A77 RID: 2679
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A78 RID: 2680
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A79 RID: 2681
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7A RID: 2682
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7B RID: 2683
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7C RID: 2684
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7D RID: 2685
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7E RID: 2686
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A7F RID: 2687
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A80 RID: 2688
		private bool <<EMPTY_NAME>>;
	}
}
