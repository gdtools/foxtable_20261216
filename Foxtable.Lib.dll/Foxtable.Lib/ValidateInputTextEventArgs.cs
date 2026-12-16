using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000044 RID: 68
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ValidateInputTextEventArgs
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00006228 File Offset: 0x00004428
		public ValidateInputTextEventArgs(object Sender, string Value, string OriginalValue)
		{
			this.Value = Value;
			this.Sender = RuntimeHelpers.GetObjectValue(Sender);
			this.OriginalValue = OriginalValue;
		}

		// Token: 0x040001AB RID: 427
		public string Value;

		// Token: 0x040001AC RID: 428
		public string OriginalValue;

		// Token: 0x040001AD RID: 429
		public bool Cancel;

		// Token: 0x040001AE RID: 430
		public object Sender;

		// Token: 0x040001AF RID: 431
		public TreeNode parentNode;
	}
}
