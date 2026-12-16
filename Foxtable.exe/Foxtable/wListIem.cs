using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000216 RID: 534
	[o_00__("A0076")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wListIem : wElement, O__O__OoO_
	{
		// Token: 0x060019F4 RID: 6644 RVA: 0x000B93A7 File Offset: 0x000B75A7
		internal wListIem(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5) : base(A_0, A_1)
		{
			this.O0.OOO0. = A_2;
			this.O_0o0O0_o.0_. = A_3;
			this.o_OooOoo_.o00o. = A_4;
			this.O000oOO__._. = A_5;
		}

		/// <summary>
		/// 列表内容
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000B93D0 File Offset: 0x000B75D0
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x000B93D8 File Offset: 0x000B75D8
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

		/// <summary>
		/// 列表说明
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x000B93E1 File Offset: 0x000B75E1
		// (set) Token: 0x060019F8 RID: 6648 RVA: 0x000B93E9 File Offset: 0x000B75E9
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

		/// <summary>
		/// 超链接地址
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000B93F2 File Offset: 0x000B75F2
		// (set) Token: 0x060019FA RID: 6650 RVA: 0x000B93FA File Offset: 0x000B75FA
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

		/// <summary>
		/// 列表图片，含路径
		/// </summary>
		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x000B9403 File Offset: 0x000B7603
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x000B940B File Offset: 0x000B760B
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

		/// <summary>
		/// 徽章
		/// </summary>
		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x000B9414 File Offset: 0x000B7614
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x000B941C File Offset: 0x000B761C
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

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x000B9425 File Offset: 0x000B7625
		private string baseClass
		{
			get
			{
				return "weui_cell";
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x000B942C File Offset: 0x000B762C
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

		// Token: 0x04000AEA RID: 2794
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AEB RID: 2795
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AEC RID: 2796
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AED RID: 2797
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AEE RID: 2798
		private string <<EMPTY_NAME>>;
	}
}
