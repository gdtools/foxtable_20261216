using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000218 RID: 536
	[o_00__("A0078")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPanel : wElement, O__O__OoO_
	{
		// Token: 0x06001916 RID: 6422 RVA: 0x000A2EA9 File Offset: 0x000A10A9
		internal wPanel(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O_0oOo00o.0. = new List<string>();
			this.o.oOO_0o. = A_2;
			this.o0O_00o0O.__. = A_3;
			this.O_0oOo00o.0. = A_4;
			this.o00O_._0_. = A_5;
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x000A2EDD File Offset: 0x000A10DD
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x000A2EE5 File Offset: 0x000A10E5
		[o_00__("A0142")]
		public string badge
		{
			get
			{
				return this.O0o_oo.O0.;
			}
			set
			{
				this.O0o_oo.O0. = value;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x000A2EF0 File Offset: 0x000A10F0
		private string BaseClass
		{
			get
			{
				string result;
				if (Operators.CompareString(this.O_0oOo00o.0., "", true) > 0 || Operators.CompareString(this.o00O_._0_., "", true) > 0)
				{
					result = "weui_media_box weui_media_text weui_media_appmsg";
				}
				else
				{
					result = "weui_media_box weui_media_text";
				}
				return result;
			}
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x000A2F34 File Offset: 0x000A1134
		public void AddFoot(string text, string link = "")
		{
			this.O_0oOo00o.0..Add(text + "\t" + link);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000A2F50 File Offset: 0x000A1150
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = Interaction.IIf(Operators.CompareString(this.o00O_._0_., "", true) > 0, "<a", "<div").ToString();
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
			if (Operators.CompareString(this.o00O_._0_., "", true) > 0)
			{
				text = text + " href='" + this.o00O_._0_. + "'";
			}
			text += ">";
			A_0.AppendLine(text);
			if (Operators.CompareString(this.O_0oOo00o.0., "", true) > 0)
			{
				A_0.AppendLine(" <div class='weui_media_hd'>");
				A_0.AppendLine("<img class='weui_media_appmsg_thumb' src='" + this.O_0oOo00o.0. + "'/>");
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("<div class='weui_media_bd'>");
			if (Operators.CompareString(this.badge, "", true) > 0)
			{
				if (Operators.CompareString(this.badge.Trim(), "", true) == 0)
				{
					A_0.AppendLine("<h4 class='weui_media_title'>" + this.o.oOO_0o. + "<span class='weui-badge weui-badge_dot'></span></h4>");
				}
				else
				{
					A_0.AppendLine(string.Concat(new string[]
					{
						"<h4 class='weui_media_title'>",
						this.o.oOO_0o.,
						"<span class='weui-badge'>",
						this.badge,
						"</span></h4>"
					}));
				}
			}
			else
			{
				A_0.AppendLine("<h4 class='weui_media_title'>" + this.o.oOO_0o. + "</h4>");
			}
			A_0.AppendLine("<p class='weui_media_desc'>" + this.o0O_00o0O.__. + "</p>");
			if (this.O_0oOo00o.0..Count > 0)
			{
				A_0.AppendLine(" <ul class='weui_media_info'>");
				try
				{
					foreach (string text2 in this.O_0oOo00o.0.)
					{
						string[] array = text2.Split(new char[]
						{
							'\t'
						});
						string text3;
						if (array[0].StartsWith("|"))
						{
							text3 = "<li class='weui_media_info_meta weui_media_info_meta_extra'>";
							array[0] = array[0].Trim(new char[]
							{
								'|'
							});
						}
						else
						{
							text3 = "<li class='weui_media_info_meta'>";
						}
						if (Operators.CompareString(array[1], "", true) > 0)
						{
							text3 = string.Concat(new string[]
							{
								text3,
								"<a href='",
								array[1],
								"'>",
								array[0],
								"</a></li>"
							});
						}
						else
						{
							text3 = text3 + array[0] + "</li>";
						}
						A_0.AppendLine(text3);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				A_0.AppendLine("</ul>");
			}
			A_0.AppendLine("</div>");
			if (Operators.CompareString(this.o00O_._0_., "", true) == 0)
			{
				A_0.AppendLine("</div>");
				return;
			}
			A_0.AppendLine("</a>");
		}

		// Token: 0x04000A8C RID: 2700
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A8D RID: 2701
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A8E RID: 2702
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A8F RID: 2703
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A90 RID: 2704
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A91 RID: 2705
		private List<string> <<EMPTY_NAME>>;
	}
}
