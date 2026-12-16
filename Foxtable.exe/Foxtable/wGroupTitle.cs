using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000234 RID: 564
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wGroupTitle : wElement, O__O__OoO_
	{
		// Token: 0x06001AFA RID: 6906 RVA: 0x000BE7F4 File Offset: 0x000BC9F4
		internal wGroupTitle(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Text = A_2;
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001AFB RID: 6907 RVA: 0x000BE805 File Offset: 0x000BCA05
		// (set) Token: 0x06001AFC RID: 6908 RVA: 0x000BE80D File Offset: 0x000BCA0D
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

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001AFD RID: 6909 RVA: 0x000BE816 File Offset: 0x000BCA16
		public string baseClass
		{
			get
			{
				return "weui_cells_title";
			}
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x000BE820 File Offset: 0x000BCA20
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

		// Token: 0x04000B60 RID: 2912
		private string <<EMPTY_NAME>>;
	}
}
