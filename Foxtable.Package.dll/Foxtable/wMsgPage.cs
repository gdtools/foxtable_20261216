using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000215 RID: 533
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0058")]
	public class wMsgPage : wElement, O__O__OoO_
	{
		// Token: 0x0600190B RID: 6411 RVA: 0x000A293C File Offset: 0x000A0B3C
		internal wMsgPage(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.O_0o0O0_o.0_. = "success";
			this.O000oOO__._. = new List<wButton>();
			this.O000oOO__._. = new List<string>();
			this.O000oOO__._. = A_2;
			this.O0.OOO0. = A_3;
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000A2978 File Offset: 0x000A0B78
		public wButton AddButton(string ID, string Text, string href = "")
		{
			wButton wButton = new wButton(base.ID, ID, Text, "button", href);
			this.O000oOO__._..Add(wButton);
			return wButton;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x000A29A6 File Offset: 0x000A0BA6
		public void AddExtra(string text, string link = "")
		{
			this.O000oOO__._..Add(text + "\t" + link);
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x000A29BF File Offset: 0x000A0BBF
		// (set) Token: 0x0600190F RID: 6415 RVA: 0x000A29C7 File Offset: 0x000A0BC7
		public string Icon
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

		// Token: 0x06001910 RID: 6416 RVA: 0x000A29D0 File Offset: 0x000A0BD0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildHtml(StringBuilder sb, wui wui)
		{
			string o_0o0O0_o.0_. = this.O_0o0O0_o.0_.;
			if (Operators.CompareString(o_0o0O0_o.0_., "success", true) == 0)
			{
				this.O_0o0O0_o.0_. = "weui_icon_success";
			}
			else if (Operators.CompareString(o_0o0O0_o.0_., "warn", true) == 0)
			{
				this.O_0o0O0_o.0_. = "weui_icon_warn";
			}
			else if (Operators.CompareString(o_0o0O0_o.0_., "info", true) == 0)
			{
				this.O_0o0O0_o.0_. = "weui_icon_info";
			}
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				sb.Append("<div class='weui_msg'");
			}
			else
			{
				sb.Append("<div class='weui_msg " + base.Class + "'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				sb.Append(" " + base.Attribute);
			}
			sb.AppendLine(">");
			if (Operators.CompareString(this.O_0o0O0_o.0_., "", true) > 0)
			{
				sb.AppendLine("<div class='weui_icon_area'>");
				if (this.O_0o0O0_o.0_..StartsWith("weui_icon", StringComparison.CurrentCultureIgnoreCase))
				{
					sb.AppendLine("<i class='" + this.O_0o0O0_o.0_. + " weui_icon_msg'></i>");
				}
				else
				{
					sb.AppendLine("<img class = 'weui_icon_msg' src='" + this.O_0o0O0_o.0_. + "'/>");
				}
				sb.AppendLine("</div>");
			}
			sb.AppendLine(" <div class='weui_text_area'>");
			sb.AppendLine("<h2 class='weui_msg_title'>" + this.O000oOO__._. + "</h2>");
			sb.AppendLine("<p class='weui_msg_desc'>" + this.O0.OOO0. + "</p>");
			sb.AppendLine("</div>");
			if (this.O000oOO__._..Count > 0)
			{
				sb.AppendLine(" <div class='weui_opr_area'>");
				sb.AppendLine("<p class='weui_btn_area'>");
				try
				{
					foreach (wButton wButton in this.O000oOO__._.)
					{
						wButton.Oo0.0O__0o0o00.(sb, wui);
					}
				}
				finally
				{
					List<wButton>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				sb.AppendLine("</p>");
				sb.AppendLine("</div>");
			}
			if (this.O000oOO__._..Count > 0)
			{
				sb.AppendLine("<div class='weui_extra_area'>");
				try
				{
					foreach (string text in this.O000oOO__._.)
					{
						string[] array = text.Split(new char[]
						{
							'\t'
						});
						sb.AppendLine(string.Concat(new string[]
						{
							"<a href='",
							array[1],
							"'>",
							array[0],
							"</a>"
						}));
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				sb.AppendLine("</div>");
			}
			sb.AppendLine("</div>");
		}

		// Token: 0x04000A84 RID: 2692
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A85 RID: 2693
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A86 RID: 2694
		public string <<EMPTY_NAME>>;

		// Token: 0x04000A87 RID: 2695
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000A88 RID: 2696
		private List<string> <<EMPTY_NAME>>;
	}
}
