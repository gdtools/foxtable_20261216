using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000211 RID: 529
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wImage : wElement, O__O__OoO_
	{
		// Token: 0x060018DC RID: 6364 RVA: 0x000A1F00 File Offset: 0x000A0100
		internal wImage(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o.oo_O00oOo0. = A_2;
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x000A1F11 File Offset: 0x000A0111
		// (set) Token: 0x060018DE RID: 6366 RVA: 0x000A1F19 File Offset: 0x000A0119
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

		// Token: 0x060018DF RID: 6367 RVA: 0x000A1F24 File Offset: 0x000A0124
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

		// Token: 0x04000A73 RID: 2675
		private string <<EMPTY_NAME>>;
	}
}
