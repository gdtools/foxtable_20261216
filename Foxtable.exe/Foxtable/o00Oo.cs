using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000284 RID: 644
	internal class o00Oo : ListBox
	{
		// Token: 0x06002064 RID: 8292 RVA: 0x000E1014 File Offset: 0x000DF214
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Tab || base.IsInputKey(keyData);
		}
	}
}
