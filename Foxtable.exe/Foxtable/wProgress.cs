using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000228 RID: 552
	[o_00__("A0098")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wProgress : wElement, O__O__OoO_
	{
		// Token: 0x06001A77 RID: 6775 RVA: 0x000BBCE8 File Offset: 0x000B9EE8
		internal wProgress(string A_0, string A_1, bool A_2, int A_3) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = A_2;
			this.oo.O0o_oo. = A_3;
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001A78 RID: 6776 RVA: 0x000BBD01 File Offset: 0x000B9F01
		private string BaseClass
		{
			get
			{
				return "weui_progress";
			}
		}

		/// <summary>
		/// 设置单击取消按钮时执行的js代码
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x000BBD08 File Offset: 0x000B9F08
		// (set) Token: 0x06001A7A RID: 6778 RVA: 0x000BBD10 File Offset: 0x000B9F10
		public string CancelCommand
		{
			get
			{
				return this.oo.O0o_oo.;
			}
			set
			{
				this.oo.O0o_oo. = value;
			}
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x000BBD1C File Offset: 0x000B9F1C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append("<div");
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				A_0.Append(" class='" + this.BaseClass + "'");
			}
			else
			{
				A_0.Append(string.Concat(new string[]
				{
					" class='",
					this.BaseClass,
					" ",
					base.Class,
					"'"
				}));
			}
			A_0.Append(string.Concat(new string[]
			{
				" name='",
				base.ID,
				"' id='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (!this.oo.O0o_oo.)
			{
				A_0.Append(" style='display: none;'");
			}
			A_0.AppendLine(">");
			A_0.Append(" <div class='weui_progress_bar'>");
			A_0.AppendLine("<div class='weui_progress_inner_bar' style='width:" + Conversions.ToString(this.oo.O0o_oo.) + "%;'></div>");
			A_0.AppendLine("</div>");
			if (Operators.CompareString(this.oo.O0o_oo., "", true) > 0)
			{
				A_0.AppendLine("<a href='javascript:;' class='weui_progress_opr'" + this.oo.O0o_oo. + ">");
				A_0.AppendLine("<i class='weui_icon_cancel'></i>");
				A_0.Append("</a>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000B27 RID: 2855
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B28 RID: 2856
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B29 RID: 2857
		private int <<EMPTY_NAME>>;
	}
}
