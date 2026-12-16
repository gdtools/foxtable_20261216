using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020000FF RID: 255
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class DataMapJs
	{
		// Token: 0x06000D85 RID: 3461 RVA: 0x0005F722 File Offset: 0x0005D922
		public DataMapJs()
		{
			this.oo._o. = new ListDictionary();
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0005F735 File Offset: 0x0005D935
		public void Add(object Key, object Value)
		{
			this.oo._o..Add(RuntimeHelpers.GetObjectValue(Key), RuntimeHelpers.GetObjectValue(Value));
		}

		// Token: 0x0400052C RID: 1324
		internal ListDictionary <<EMPTY_NAME>>;
	}
}
