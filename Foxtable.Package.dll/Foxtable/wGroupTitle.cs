using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000227 RID: 551
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wGroupTitle : wElement, O__O__OoO_
	{
		// Token: 0x060019AB RID: 6571 RVA: 0x000A63CC File Offset: 0x000A45CC
		internal wGroupTitle(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Text = A_2;
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x000A63DD File Offset: 0x000A45DD
		// (set) Token: 0x060019AD RID: 6573 RVA: 0x000A63E5 File Offset: 0x000A45E5
		public string Text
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

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x000A63EE File Offset: 0x000A45EE
		public string baseClass
		{
			get
			{
				return "weui_cells_title";
			}
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x000A63F8 File Offset: 0x000A45F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = string.Concat(new string[]
			{
				"<div id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(base.Class, "", true) > 0)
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
			else
			{
				text = text + " class='" + this.baseClass + "'";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text = text + ">" + this.Text + "</div>";
			A_0.AppendLine(text);
		}

		// Token: 0x04000AD3 RID: 2771
		private string <<EMPTY_NAME>>;
	}
}
