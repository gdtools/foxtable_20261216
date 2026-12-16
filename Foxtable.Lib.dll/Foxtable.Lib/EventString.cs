using System;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200002F RID: 47
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class EventString : StringCollection
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00003374 File Offset: 0x00001574
		public override string ToString()
		{
			string result;
			if (base.Count > 0)
			{
				result = "代码";
			}
			else
			{
				result = null;
			}
			return result;
		}
	}
}
