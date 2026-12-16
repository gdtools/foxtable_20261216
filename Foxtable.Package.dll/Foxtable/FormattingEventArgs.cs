using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200014A RID: 330
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormattingEventArgs : ControlEventArgs
	{
		// Token: 0x06000F81 RID: 3969 RVA: 0x00068CF0 File Offset: 0x00066EF0
		public FormattingEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, FormatEventArgs A_2) : base(A_0, A_1)
		{
			this.O.0__OO_oOoOoo. = A_2;
			if (A_2.Value != null)
			{
				if (Operators.CompareString(A_2.FormatInfo.CustomFormat, "", true) > 0)
				{
					A_2.Text = Strings.Format(RuntimeHelpers.GetObjectValue(A_2.Value), A_2.FormatInfo.CustomFormat);
					return;
				}
				A_2.Text = A_2.Value.ToString();
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x00068D60 File Offset: 0x00066F60
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x00068D6D File Offset: 0x00066F6D
		public string Text
		{
			get
			{
				return this.O.0__OO_oOoOoo..Text;
			}
			set
			{
				this.O.0__OO_oOoOoo..Text = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x00068D7C File Offset: 0x00066F7C
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x00068DAC File Offset: 0x00066FAC
		public object Value
		{
			get
			{
				object result;
				if (this.O.0__OO_oOoOoo..Value == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = this.O.0__OO_oOoOoo..Value;
				}
				return result;
			}
			set
			{
				this.O.0__OO_oOoOoo..Text = value.ToString();
			}
		}

		// Token: 0x040005F3 RID: 1523
		private FormatEventArgs <<EMPTY_NAME>>;
	}
}
