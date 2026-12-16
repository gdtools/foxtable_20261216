using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000222 RID: 546
	[o_00__("A0058")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wMsgPage : wElement, O__O__OoO_
	{
		// Token: 0x06001A5A RID: 6746 RVA: 0x000BAD64 File Offset: 0x000B8F64
		internal wMsgPage(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.O_0o0O0_o.0_. = "success";
			this.O000oOO__._. = new List<wButton>();
			this.O000oOO__._. = new List<string>();
			this.O000oOO__._. = A_2;
			this.O0.OOO0. = A_3;
		}

		/// <summary>
		/// 添加按钮
		/// </summary>
		/// <param name="ID">按钮ID</param>
		/// <param name="Text">按钮标题</param>
		/// <param name="href">可选参数，字符型，指定单击按钮之后跳转的目标网页的URL</param>
		/// <returns></returns>
		// Token: 0x06001A5B RID: 6747 RVA: 0x000BADA0 File Offset: 0x000B8FA0
		public wButton AddButton(string ID, string Text, string href = "")
		{
			wButton wButton = new wButton(base.ID, ID, Text, "button", href);
			this.O000oOO__._..Add(wButton);
			return wButton;
		}

		/// <summary>
		/// 添加要在页面底部显示的内容
		/// </summary>
		/// <param name="text">内容</param>
		/// <param name="link">可选参数，指定单击底部内容后跳转的目标网页地址</param>
		// Token: 0x06001A5C RID: 6748 RVA: 0x000BADCE File Offset: 0x000B8FCE
		public void AddExtra(string text, string link = "")
		{
			this.O000oOO__._..Add(text + "\t" + link);
		}

		/// <summary>
		/// 字符型：指定显示的图标，可选值有"success","info","warn",
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001A5D RID: 6749 RVA: 0x000BADE7 File Offset: 0x000B8FE7
		// (set) Token: 0x06001A5E RID: 6750 RVA: 0x000BADEF File Offset: 0x000B8FEF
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

		// Token: 0x06001A5F RID: 6751 RVA: 0x000BADF8 File Offset: 0x000B8FF8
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

		// Token: 0x04000B11 RID: 2833
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B12 RID: 2834
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B13 RID: 2835
		public string <<EMPTY_NAME>>;

		// Token: 0x04000B14 RID: 2836
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000B15 RID: 2837
		private List<string> <<EMPTY_NAME>>;
	}
}
