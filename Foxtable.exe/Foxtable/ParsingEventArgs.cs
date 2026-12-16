using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015F RID: 351
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ParsingEventArgs : ControlEventArgs
	{
		// Token: 0x060010B6 RID: 4278 RVA: 0x0007E465 File Offset: 0x0007C665
		public ParsingEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ParseEventArgs A_2) : base(A_0, A_1)
		{
			this.o_0O_O0oO_O.00. = A_2;
		}

		/// <summary>
		/// 返回用户输入的内容
		/// </summary>
		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060010B7 RID: 4279 RVA: 0x0007E476 File Offset: 0x0007C676
		public string Text
		{
			get
			{
				return this.o_0O_O0oO_O.00..Text;
			}
		}

		/// <summary>
		/// 返回或设置写入的值
		/// </summary>
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x0007E483 File Offset: 0x0007C683
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x0007E490 File Offset: 0x0007C690
		public object Value
		{
			get
			{
				return this.o_0O_O0oO_O.00..Text;
			}
			set
			{
				this.o_0O_O0oO_O.00..Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x04000677 RID: 1655
		private ParseEventArgs <<EMPTY_NAME>>;
	}
}
