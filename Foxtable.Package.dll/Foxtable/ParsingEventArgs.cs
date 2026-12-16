using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000152 RID: 338
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ParsingEventArgs : ControlEventArgs
	{
		// Token: 0x06000FB0 RID: 4016 RVA: 0x00069031 File Offset: 0x00067231
		public ParsingEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ParseEventArgs A_2) : base(A_0, A_1)
		{
			this.o_0O_O0oO_O.00. = A_2;
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x00069042 File Offset: 0x00067242
		public string Text
		{
			get
			{
				return this.o_0O_O0oO_O.00..Text;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x0006904F File Offset: 0x0006724F
		// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x0006905C File Offset: 0x0006725C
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

		// Token: 0x04000603 RID: 1539
		private ParseEventArgs <<EMPTY_NAME>>;
	}
}
