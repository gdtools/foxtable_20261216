using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000209 RID: 521
	[o_00__("A0076")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wListIem : wElement, O__O__OoO_
	{
		// Token: 0x060018A5 RID: 6309 RVA: 0x000A0F7F File Offset: 0x0009F17F
		internal wListIem(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O0.OOO0. = A_2;
			this.O_0o0O0_o.0_. = A_3;
			this.o_OooOoo_.o00o. = A_4;
			this.O000oOO__._. = A_5;
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060018A6 RID: 6310 RVA: 0x000A0FA8 File Offset: 0x0009F1A8
		// (set) Token: 0x060018A7 RID: 6311 RVA: 0x000A0FB0 File Offset: 0x0009F1B0
		public string Content
		{
			get
			{
				return this.O0.OOO0.;
			}
			set
			{
				this.O0.OOO0. = value;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060018A8 RID: 6312 RVA: 0x000A0FB9 File Offset: 0x0009F1B9
		// (set) Token: 0x060018A9 RID: 6313 RVA: 0x000A0FC1 File Offset: 0x0009F1C1
		public string SubContent
		{
			get
			{
				return this.O_0o0O0_o.0_.;
			}
			set
			{
				this.O_0o0O0_o.0_. = value;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060018AA RID: 6314 RVA: 0x000A0FCA File Offset: 0x0009F1CA
		// (set) Token: 0x060018AB RID: 6315 RVA: 0x000A0FD2 File Offset: 0x0009F1D2
		public string Href
		{
			get
			{
				return this.o_OooOoo_.o00o.;
			}
			set
			{
				this.o_OooOoo_.o00o. = value;
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x000A0FDB File Offset: 0x0009F1DB
		// (set) Token: 0x060018AD RID: 6317 RVA: 0x000A0FE3 File Offset: 0x0009F1E3
		public string Image
		{
			get
			{
				return this.O000oOO__._.;
			}
			set
			{
				this.O000oOO__._. = value;
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060018AE RID: 6318 RVA: 0x000A0FEC File Offset: 0x0009F1EC
		// (set) Token: 0x060018AF RID: 6319 RVA: 0x000A0FF4 File Offset: 0x0009F1F4
		[o_00__("A0141")]
		public string badge
		{
			get
			{
				return this.ooo0OO0._.;
			}
			set
			{
				this.ooo0OO0._. = value;
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060018B0 RID: 6320 RVA: 0x000A0FFD File Offset: 0x0009F1FD
		private string baseClass
		{
			get
			{
				return "weui_cell";
			}
		}

		// Token: 0x060018B1 RID: 6321 RVA: 0x000A1004 File Offset: 0x0009F204
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = Interaction.IIf(Operators.CompareString(this.Href, "", true) > 0, "<a", "<div").ToString();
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
			text = string.Concat(new string[]
			{
				text,
				" name='",
				base.ID,
				"' id='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (Operators.CompareString(this.Href, "", true) > 0)
			{
				text = text + " href='" + this.Href + "'";
			}
			text += ">";
			A_0.AppendLine(text);
			if (Operators.CompareString(this.Image, "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_cell_hd'><img src='" + this.Image + "' style='width:20px;margin-right:5px;display:block'/></div>");
			}
			if (Operators.CompareString(this.Content, "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
				A_0.AppendLine("<span>" + this.Content + "</span>");
				if (Operators.CompareString(this.badge, "", true) > 0)
				{
					if (Operators.CompareString(this.badge.Trim(), "", true) > 0)
					{
						A_0.AppendLine("<span class='weui-badge'>" + this.badge + "</span>");
					}
					else
					{
						A_0.AppendLine("<span class='weui-badge weui-badge_dot'></span>");
					}
				}
				A_0.AppendLine("</div>");
			}
			if (Operators.CompareString(this.SubContent, "", true) > 0)
			{
				A_0.AppendLine("  <div class='weui_cell_ft'>" + this.SubContent + "</div>");
			}
			if (Operators.CompareString(this.Href, "", true) == 0)
			{
				A_0.AppendLine("</div>");
				return;
			}
			A_0.AppendLine("</a>");
		}

		// Token: 0x04000A5D RID: 2653
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A5E RID: 2654
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A5F RID: 2655
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A60 RID: 2656
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A61 RID: 2657
		private string <<EMPTY_NAME>>;
	}
}
