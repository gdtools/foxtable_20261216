using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200028C RID: 652
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossExpressionGroupCollections : List<CrossExpressionGroup>
	{
		// Token: 0x0600209F RID: 8351 RVA: 0x000E3388 File Offset: 0x000E1588
		public void Adddef(string Name, string Expression)
		{
			base.Add(new CrossExpressionGroup(Name, Expression, ""));
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000E339C File Offset: 0x000E159C
		public void Adddef(string Name, string Expression, string Pattern)
		{
			base.Add(new CrossExpressionGroup(Name, Expression, Pattern));
		}
	}
}
