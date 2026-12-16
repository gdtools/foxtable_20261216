using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022A RID: 554
	[o_00__("A0082")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wToast : wElement, O__O__OoO_
	{
		// Token: 0x060019BE RID: 6590 RVA: 0x000A6944 File Offset: 0x000A4B44
		internal wToast(string A_0, string A_1, string A_2, int A_3) : base(A_0, A_1)
		{
			this.O0O__o_.o00_O0. = "default";
			this.oo0.00____0. = A_2;
			this.oo0.00____0. = A_3;
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x000A6968 File Offset: 0x000A4B68
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x000A6970 File Offset: 0x000A4B70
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

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000A6979 File Offset: 0x000A4B79
		// (set) Token: 0x060019C2 RID: 6594 RVA: 0x000A6981 File Offset: 0x000A4B81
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

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x000A698A File Offset: 0x000A4B8A
		// (set) Token: 0x060019C4 RID: 6596 RVA: 0x000A6992 File Offset: 0x000A4B92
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

		// Token: 0x060019C5 RID: 6597 RVA: 0x000A699C File Offset: 0x000A4B9C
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

		// Token: 0x04000ADC RID: 2780
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ADD RID: 2781
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ADE RID: 2782
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ADF RID: 2783
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AE0 RID: 2784
		private int <<EMPTY_NAME>>;
	}
}
