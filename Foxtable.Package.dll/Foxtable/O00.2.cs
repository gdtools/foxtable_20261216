using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000423 RID: 1059
	internal class O00 : O0O0_O__0Ooo
	{
		// Token: 0x06004625 RID: 17957 RVA: 0x001C5D05 File Offset: 0x001C3F05
		internal O00(Control A_0)
		{
			this.O.__0O_00O. = new List<O_oo>();
			this.O.__0O_00O. = A_0;
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x001C5D1F File Offset: 0x001C3F1F
		internal void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			this.O.__0O_00O..Add(new O_oo(A_0));
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x001C5D34 File Offset: 0x001C3F34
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

		// Token: 0x04001C97 RID: 7319
		private Control <<EMPTY_NAME>>;

		// Token: 0x04001C98 RID: 7320
		private List<O_oo> <<EMPTY_NAME>>;
	}
}
