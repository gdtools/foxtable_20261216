using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022B RID: 555
	[o_00__("A0083")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wToptips : wElement, O__O__OoO_
	{
		// Token: 0x060019C6 RID: 6598 RVA: 0x000A6B9F File Offset: 0x000A4D9F
		internal wToptips(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo0.00____0. = A_2;
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060019C7 RID: 6599 RVA: 0x000A6BB0 File Offset: 0x000A4DB0
		// (set) Token: 0x060019C8 RID: 6600 RVA: 0x000A6BB8 File Offset: 0x000A4DB8
		public int msec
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

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060019C9 RID: 6601 RVA: 0x000A6BC1 File Offset: 0x000A4DC1
		private string baseClass
		{
			get
			{
				return "weui_toptips weui_warn fox_toptips";
			}
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000A6BC8 File Offset: 0x000A4DC8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<div";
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
				"'style='display:none'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text = text + ">" + this.oo0.00____0. + "</div>";
			A_0.AppendLine(text);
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

		// Token: 0x04000AE1 RID: 2785
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE2 RID: 2786
		private int <<EMPTY_NAME>>;
	}
}
