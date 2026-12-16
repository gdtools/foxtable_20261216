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
	// Token: 0x02000157 RID: 343
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormattingEventArgs : ControlEventArgs
	{
		// Token: 0x06001087 RID: 4231 RVA: 0x0007E124 File Offset: 0x0007C324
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

		/// <summary>
		/// 返回或设置控件要显示的内容
		/// </summary>
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0007E194 File Offset: 0x0007C394
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x0007E1A1 File Offset: 0x0007C3A1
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

		/// <summary>
		/// 返回控件的值
		/// </summary>
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0007E1B0 File Offset: 0x0007C3B0
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x0007E1E0 File Offset: 0x0007C3E0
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

		// Token: 0x04000667 RID: 1639
		private FormatEventArgs <<EMPTY_NAME>>;
	}
}
