using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021B RID: 539
	[o_00__("A0098")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wProgress : wElement, O__O__OoO_
	{
		// Token: 0x06001928 RID: 6440 RVA: 0x000A38C0 File Offset: 0x000A1AC0
		internal wProgress(string A_0, string A_1, bool A_2, int A_3) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = A_2;
			this.oo.O0o_oo. = A_3;
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x000A38D9 File Offset: 0x000A1AD9
		private string BaseClass
		{
			get
			{
				return "weui_progress";
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x000A38E0 File Offset: 0x000A1AE0
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x000A38E8 File Offset: 0x000A1AE8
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

		// Token: 0x0600192C RID: 6444 RVA: 0x000A38F4 File Offset: 0x000A1AF4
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

		// Token: 0x04000A9A RID: 2714
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A9B RID: 2715
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A9C RID: 2716
		private int <<EMPTY_NAME>>;
	}
}
