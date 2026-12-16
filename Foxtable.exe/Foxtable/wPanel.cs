using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000225 RID: 549
	[o_00__("A0078")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPanel : wElement, O__O__OoO_
	{
		// Token: 0x06001A65 RID: 6757 RVA: 0x000BB2D1 File Offset: 0x000B94D1
		internal wPanel(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O_0oOo00o.0. = new List<string>();
			this.o.oOO_0o. = A_2;
			this.o0O_00o0O.__. = A_3;
			this.O_0oOo00o.0. = A_4;
			this.o00O_._0_. = A_5;
		}

		/// <summary>
		/// 设置列表的徽章
		/// </summary>
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001A66 RID: 6758 RVA: 0x000BB305 File Offset: 0x000B9505
		// (set) Token: 0x06001A67 RID: 6759 RVA: 0x000BB30D File Offset: 0x000B950D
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

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001A68 RID: 6760 RVA: 0x000BB318 File Offset: 0x000B9518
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

		/// <summary>
		/// 在列表项的下方添加脚注
		/// </summary>
		/// <param name="text">脚注内容</param>
		/// <param name="link">可选参数，单击脚注要跳转到的目标URL</param>
		// Token: 0x06001A69 RID: 6761 RVA: 0x000BB35C File Offset: 0x000B955C
		public void AddFoot(string text, string link = "")
		{
			this.O_0oOo00o.0..Add(text + "\t" + link);
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x000BB378 File Offset: 0x000B9578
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

		// Token: 0x04000B19 RID: 2841
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1A RID: 2842
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1B RID: 2843
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1C RID: 2844
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1D RID: 2845
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B1E RID: 2846
		private List<string> <<EMPTY_NAME>>;
	}
}
