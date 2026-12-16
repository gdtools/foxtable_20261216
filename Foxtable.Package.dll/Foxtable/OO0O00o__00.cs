using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200013F RID: 319
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class OO0O00o__00 : Form
	{
		// Token: 0x06000F5A RID: 3930 RVA: 0x00068609 File Offset: 0x00066809
		public OO0O00o__00()
		{
			base.KeyDown += this.o___O.__oOo0o.;
			base.KeyPreview = true;
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0006862C File Offset: 0x0006682C
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.Control && A_1.Shift && A_1.KeyCode == Keys.F6)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
				try
				{
					Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator = OO_00oOO.IMClients.Values.GetEnumerator();
					if (enumerator.MoveNext())
					{
						enumerator.Current.O_0__o00._O0o0.(this);
					}
				}
				finally
				{
					Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}
	}
}
