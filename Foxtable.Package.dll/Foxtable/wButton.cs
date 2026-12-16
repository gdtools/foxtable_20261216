using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000206 RID: 518
	[o_00__("A0008")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wButton : wElement, O__O__OoO_
	{
		// Token: 0x0600188E RID: 6286 RVA: 0x000A0844 File Offset: 0x0009EA44
		internal wButton(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000A085C File Offset: 0x0009EA5C
		internal wButton(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
			this.O_O0_oO.OO. = A_3;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000A087C File Offset: 0x0009EA7C
		internal wButton(string A_0, string A_1, string A_2, string A_3, string A_4) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
			this.O_O0_oO.OO. = A_3;
			this.Oo0.0O__0o0o00. = A_4;
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001891 RID: 6289 RVA: 0x000A08A4 File Offset: 0x0009EAA4
		private string TagName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) > 0 || this.O_0oO_._oO0_0.)
				{
					result = "a";
				}
				else
				{
					result = "button";
				}
				return result;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x000A08DC File Offset: 0x0009EADC
		// (set) Token: 0x06001893 RID: 6291 RVA: 0x000A08E4 File Offset: 0x0009EAE4
		public bool Enabled
		{
			get
			{
				return this.Oo0.0O__0o0o00.;
			}
			set
			{
				this.Oo0.0O__0o0o00. = value;
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x000A08ED File Offset: 0x0009EAED
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x000A08F5 File Offset: 0x0009EAF5
		[o_00__("A0008")]
		public int Kind
		{
			get
			{
				return this.Oo0.0O__0o0o00.;
			}
			set
			{
				this.Oo0.0O__0o0o00. = value;
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x000A08FE File Offset: 0x0009EAFE
		// (set) Token: 0x06001897 RID: 6295 RVA: 0x000A0906 File Offset: 0x0009EB06
		public bool Mini
		{
			get
			{
				return this.O0._00.;
			}
			set
			{
				this.O0._00. = value;
			}
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001898 RID: 6296 RVA: 0x000A090F File Offset: 0x0009EB0F
		// (set) Token: 0x06001899 RID: 6297 RVA: 0x000A0917 File Offset: 0x0009EB17
		[o_00__("A0122")]
		public string Value
		{
			get
			{
				return this.o._OOo_0O0.;
			}
			set
			{
				this.o._OOo_0O0. = value;
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600189A RID: 6298 RVA: 0x000A0920 File Offset: 0x0009EB20
		// (set) Token: 0x0600189B RID: 6299 RVA: 0x000A0928 File Offset: 0x0009EB28
		[o_00__("A0122")]
		public string FormAction
		{
			get
			{
				return this.O_.o_0O_0.;
			}
			set
			{
				this.O_.o_0O_0. = value;
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x000A0934 File Offset: 0x0009EB34
		public string baseClass
		{
			get
			{
				string text = Interaction.IIf(this.O_0oO_._oO0_0., "weui_btn_dialog", "weui_btn").ToString();
				if (!this.Enabled)
				{
					text += "  weui_btn_disabled";
				}
				switch (this.Kind)
				{
				case 0:
					if (this.O_0oO_._oO0_0.)
					{
						text += " primary";
					}
					else
					{
						text += " weui_btn_primary";
					}
					break;
				case 1:
					if (this.O_0oO_._oO0_0.)
					{
						text += " default";
					}
					else
					{
						text += " weui_btn_default";
					}
					break;
				case 2:
					text += " weui_btn_warn";
					break;
				}
				if (this.Mini)
				{
					text += " weui_btn_mini";
				}
				return text;
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000A09F4 File Offset: 0x0009EBF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<",
				this.TagName,
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(this.O_O0_oO.OO., "", true) > 0)
			{
				A_0.Append(" type='" + this.O_O0_oO.OO. + "'");
			}
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(string.Concat(new string[]
				{
					" class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				}));
			}
			else
			{
				A_0.Append(" class='" + this.baseClass + "'");
			}
			if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) > 0 || this.O_0oO_._oO0_0.)
			{
				if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) == 0)
				{
					this.Oo0.0O__0o0o00. = "javascript:;";
				}
				A_0.Append(" href='" + this.Oo0.0O__0o0o00. + "'");
			}
			if (Operators.CompareString(this.o._OOo_0O0., "", true) > 0)
			{
				A_0.Append(" value='" + this.o._OOo_0O0. + "'");
			}
			if (Operators.CompareString(this.O_.o_0O_0., "", true) > 0)
			{
				A_0.Append(" formaction='" + this.O_.o_0O_0. + "'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.Append(">");
			A_0.Append(this.O0._00.);
			A_0.AppendLine("</" + this.TagName + ">");
		}

		// Token: 0x04000A4F RID: 2639
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A50 RID: 2640
		private int <<EMPTY_NAME>>;

		// Token: 0x04000A51 RID: 2641
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A52 RID: 2642
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A53 RID: 2643
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A54 RID: 2644
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A55 RID: 2645
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A56 RID: 2646
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A57 RID: 2647
		internal bool <<EMPTY_NAME>>;
	}
}
