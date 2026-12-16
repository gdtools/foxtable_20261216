using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000433 RID: 1075
	internal class O00 : O0O0_O__0Ooo
	{
		// Token: 0x060048D4 RID: 18644 RVA: 0x001F59F1 File Offset: 0x001F3BF1
		internal O00(Control A_0)
		{
			this.O.__0O_00O. = new List<O_oo>();
			this.O.__0O_00O. = A_0;
		}

		// Token: 0x060048D5 RID: 18645 RVA: 0x001F5A0B File Offset: 0x001F3C0B
		internal void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			this.O.__0O_00O..Add(new O_oo(A_0));
		}

		// Token: 0x060048D6 RID: 18646 RVA: 0x001F5A20 File Offset: 0x001F3C20
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (O_oo o_oo in this.O.__0O_00O.)
				{
					if (o_oo.oOo.oo..Parent != this.O.__0O_00O.)
					{
						this.O.__0O_00O..Controls.Add(o_oo.oOo.oo.);
					}
					o_oo.oOo.oo..Location = o_oo.oOo.oo.;
					o_oo.oOo.oo..Selected = true;
				}
			}
			finally
			{
				List<O_oo>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x04001D6C RID: 7532
		private Control <<EMPTY_NAME>>;

		// Token: 0x04001D6D RID: 7533
		private List<O_oo> <<EMPTY_NAME>>;
	}
}
