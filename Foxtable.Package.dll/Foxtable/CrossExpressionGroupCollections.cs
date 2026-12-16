using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200027C RID: 636
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossExpressionGroupCollections : List<CrossExpressionGroup>
	{
		// Token: 0x06001E7A RID: 7802 RVA: 0x000C37EC File Offset: 0x000C19EC
		public void Adddef(string Name, string Expression)
		{
			base.Add(new CrossExpressionGroup(Name, Expression, ""));
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000C3800 File Offset: 0x000C1A00
		public void Adddef(string Name, string Expression, string Pattern)
		{
			base.Add(new CrossExpressionGroup(Name, Expression, Pattern));
		}
	}
}
