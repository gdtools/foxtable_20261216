using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021E RID: 542
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wImage : wElement, O__O__OoO_
	{
		// Token: 0x06001A2B RID: 6699 RVA: 0x000BA328 File Offset: 0x000B8528
		internal wImage(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o.oo_O00oOo0. = A_2;
		}

		/// <summary>
		/// 图片文件，含路径
		/// </summary>
		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000BA339 File Offset: 0x000B8539
		// (set) Token: 0x06001A2D RID: 6701 RVA: 0x000BA341 File Offset: 0x000B8541
		public string Image
		{
			get
			{
				return this.o.oo_O00oOo0.;
			}
			set
			{
				this.o.oo_O00oOo0. = value;
			}
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x000BA34C File Offset: 0x000B854C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildHtml(StringBuilder sb, wui wui)
		{
			if (this.o.oo_O00oOo0..StartsWith("weui_icon", StringComparison.CurrentCultureIgnoreCase))
			{
				sb.Append("<i id='" + base.ID + "' class='" + this.o.oo_O00oOo0.);
				if (Operators.CompareString(base.Class, "", true) > 0)
				{
					sb.Append(" " + base.Class);
				}
				sb.Append("'");
				if (Operators.CompareString(base.Attribute, "", true) > 0)
				{
					sb.AppendLine(" " + base.Attribute);
				}
				sb.AppendLine("></i>");
				return;
			}
			sb.Append(string.Concat(new string[]
			{
				"<img id='",
				base.ID,
				"' src='",
				this.o.oo_O00oOo0.,
				"'"
			}));
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				sb.Append(" class='" + base.Class + "'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				sb.AppendLine(" " + base.Attribute);
			}
			sb.AppendLine("/>");
		}

		// Token: 0x04000B00 RID: 2816
		private string <<EMPTY_NAME>>;
	}
}
