using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;

namespace Foxtable
{
	// Token: 0x0200021B RID: 539
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0080")]
	public class wDialog : wElement, O__O__OoO_
	{
		// Token: 0x06001A1F RID: 6687 RVA: 0x000B9EC0 File Offset: 0x000B80C0
		internal wDialog(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wButton>();
			this.o0OO0o._0. = A_2;
			this.o_0oOO_0_._o. = A_3;
		}

		/// <summary>
		/// 打开网页后是否显示Dialog，默认为False
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000B9EE4 File Offset: 0x000B80E4
		// (set) Token: 0x06001A21 RID: 6689 RVA: 0x000B9EEC File Offset: 0x000B80EC
		public bool Visible
		{
			get
			{
				return this.o0OO0o._0.;
			}
			set
			{
				this.o0OO0o._0. = value;
			}
		}

		/// <summary>
		/// 添加对话框按钮
		/// </summary>
		/// <param name="ID">按钮ID</param>
		/// <param name="Text">按钮标题</param>
		/// <param name="href">可选参数，字符型，指定单击按钮之后跳转的目标网页的URL</param>
		/// <returns></returns>
		// Token: 0x06001A22 RID: 6690 RVA: 0x000B9EF8 File Offset: 0x000B80F8
		public wButton AddButton(string ID, string Text, string href = "")
		{
			wButton wButton = new wButton(base.ID, ID, Text, "button", href);
			wButton.O_0oO_._oO0_0. = true;
			this.o_0.o_..Add(wButton);
			return wButton;
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x000B9F30 File Offset: 0x000B8130
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.AppendLine(string.Concat(new string[]
			{
				"<div class='weui_dialog_confirm'",
				Interaction.IIf(this.Visible, "", " style='display: none;'").ToString(),
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'>"
			}));
			A_0.AppendLine(" <div class='weui_mask'></div>");
			A_0.AppendLine("<div class='weui_dialog'>");
			A_0.AppendLine("<div class='weui_dialog_hd'>");
			A_0.AppendLine("<strong class='weui_dialog_title'>" + this.o0OO0o._0. + "</strong>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_dialog_bd'>" + this.o_0oOO_0_._o. + "</div>");
			A_0.AppendLine("<div class='weui_dialog_ft'>");
			try
			{
				foreach (wButton wButton in this.o_0.o_.)
				{
					wButton.Oo0.0O__0o0o00.(A_0, A_1);
				}
			}
			finally
			{
				List<wButton>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AF9 RID: 2809
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFA RID: 2810
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFB RID: 2811
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000AFC RID: 2812
		private bool <<EMPTY_NAME>>;
	}
}
