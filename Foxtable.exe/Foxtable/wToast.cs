using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000237 RID: 567
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0082")]
	public class wToast : wElement, O__O__OoO_
	{
		// Token: 0x06001B0D RID: 6925 RVA: 0x000BED6C File Offset: 0x000BCF6C
		internal wToast(string A_0, string A_1, string A_2, int A_3) : base(A_0, A_1)
		{
			this.O0O__o_.o00_O0. = "default";
			this.oo0.00____0. = A_2;
			this.oo0.00____0. = A_3;
		}

		/// <summary>
		/// 字符型，指定Toast显示的图标,可选值有"success","info","warn","default"
		/// </summary>
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x000BED90 File Offset: 0x000BCF90
		// (set) Token: 0x06001B0F RID: 6927 RVA: 0x000BED98 File Offset: 0x000BCF98
		public string Icon
		{
			get
			{
				return this.O0O__o_.o00_O0.;
			}
			set
			{
				this.O0O__o_.o00_O0. = value;
			}
		}

		/// <summary>
		/// 逻辑型，打开网页后是否显示Toast，默认为False
		/// </summary>
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000BEDA1 File Offset: 0x000BCFA1
		// (set) Token: 0x06001B11 RID: 6929 RVA: 0x000BEDA9 File Offset: 0x000BCFA9
		public bool Visible
		{
			get
			{
				return this.oo0.00____0.;
			}
			set
			{
				this.oo0.00____0. = value;
			}
		}

		/// <summary>
		/// 整数型，默认为0，用于设置Toast初始显示的毫秒数
		/// </summary>
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000BEDB2 File Offset: 0x000BCFB2
		// (set) Token: 0x06001B13 RID: 6931 RVA: 0x000BEDBA File Offset: 0x000BCFBA
		public int msec
		{
			get
			{
				return this.O0O__o_.o00_O0.;
			}
			set
			{
				this.O0O__o_.o00_O0. = value;
			}
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x000BEDC4 File Offset: 0x000BCFC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string o0O__o_.o00_O0. = this.O0O__o_.o00_O0.;
			if (Operators.CompareString(o0O__o_.o00_O0., "success", true) == 0)
			{
				this.O0O__o_.o00_O0. = "weui_icon_success";
			}
			else if (Operators.CompareString(o0O__o_.o00_O0., "warn", true) == 0)
			{
				this.O0O__o_.o00_O0. = "weui_icon_warn";
			}
			else if (Operators.CompareString(o0O__o_.o00_O0., "info", true) == 0)
			{
				this.O0O__o_.o00_O0. = "weui_icon_info";
			}
			if (this.oo0.00____0. == 0)
			{
				A_0.AppendLine("<div id='" + base.ID + Interaction.IIf(this.Visible, "'>", "' style='display:none'>").ToString());
			}
			else
			{
				A_0.AppendLine("<div class='weui_loading_toast' id='" + base.ID + Interaction.IIf(this.Visible, "'>", "' style='display:none'>").ToString());
			}
			A_0.AppendLine("<div class='weui_mask_transparent'></div>");
			A_0.AppendLine(" <div class='weui_toast'>");
			if (this.oo0.00____0. == 0)
			{
				if (Operators.CompareString(this.O0O__o_.o00_O0., "", true) > 0 && Operators.CompareString(this.O0O__o_.o00_O0., "default", true) != 0)
				{
					A_0.AppendLine(" <i class='fox_toast_icon " + this.O0O__o_.o00_O0. + "'></i>");
				}
				else
				{
					A_0.AppendLine(" <i class='weui_icon_toast'></i>");
				}
			}
			else
			{
				A_0.AppendLine(" <div class='weui_loading'>");
				int num = 0;
				do
				{
					A_0.AppendLine(" <div class='weui_loading_leaf weui_loading_leaf_" + Conversions.ToString(num) + "'></div>");
					num++;
				}
				while (num <= 11);
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("<p class='weui_toast_content'>" + this.oo0.00____0. + "</p>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
			if (this.msec > 0)
			{
				A_1.Scripts.Add(string.Concat(new string[]
				{
					"show('",
					base.ID,
					"',",
					Conversions.ToString(this.msec),
					");"
				}));
			}
		}

		// Token: 0x04000B69 RID: 2921
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B6A RID: 2922
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B6B RID: 2923
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B6C RID: 2924
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B6D RID: 2925
		private int <<EMPTY_NAME>>;
	}
}
