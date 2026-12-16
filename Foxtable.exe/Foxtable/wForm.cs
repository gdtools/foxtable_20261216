using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021C RID: 540
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0007")]
	public class wForm : wElement, O__O__OoO_
	{
		// Token: 0x06001A24 RID: 6692 RVA: 0x000BA07C File Offset: 0x000B827C
		internal wForm(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o.0o0oOo0__o_. = "post";
			this.OO_o._OoO0. = A_2;
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x000BA098 File Offset: 0x000B8298
		internal wForm(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.o.0o0oOo0__o_. = "post";
			this.OO_o._OoO0. = A_2;
			this.o.0o0oOo0__o_. = A_3;
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x000BA0BC File Offset: 0x000B82BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append("<form method='" + this.o.0o0oOo0__o_. + "' enctype='multipart/form-data'");
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" class='" + base.Class + "'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(string.Concat(new string[]
			{
				" id='",
				base.ID,
				"' name ='",
				base.ID,
				"' action ='",
				this.OO_o._OoO0.,
				"'>"
			}));
			try
			{
				foreach (wElement wElement in A_1.OoOOO_.o..Values)
				{
					if (Operators.CompareString(wElement.PID, base.ID, true) == 0)
					{
						((O__O__OoO_)wElement).O.O_oO__00_OO.(A_0, A_1);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</form>");
		}

		// Token: 0x04000AFD RID: 2813
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AFE RID: 2814
		private string <<EMPTY_NAME>>;
	}
}
