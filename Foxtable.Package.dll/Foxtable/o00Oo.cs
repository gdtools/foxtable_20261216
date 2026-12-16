using System;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000274 RID: 628
	internal class o00Oo : ListBox
	{
		// Token: 0x06001E3F RID: 7743 RVA: 0x000C1478 File Offset: 0x000BF678
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Tab || base.IsInputKey(keyData);
		}
	}
}
