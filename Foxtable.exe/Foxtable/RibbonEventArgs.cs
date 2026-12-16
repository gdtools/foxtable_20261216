using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004AD RID: 1197
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonEventArgs
	{
		// Token: 0x06005048 RID: 20552 RVA: 0x002398EA File Offset: 0x00237AEA
		public RibbonEventArgs(object A_0)
		{
			this.Oo_0.0oO. = RuntimeHelpers.GetObjectValue(A_0);
		}

		/// <summary>
		/// 触发时间的对象
		/// </summary>
		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06005049 RID: 20553 RVA: 0x002398FE File Offset: 0x00237AFE
		public object Sender
		{
			get
			{
				return this.Oo_0.0oO.;
			}
		}

		// Token: 0x04002104 RID: 8452
		private object <<EMPTY_NAME>>;
	}
}
