using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000517 RID: 1303
	[ComVisible(true)]
	public class GroupBox : Control
	{
		// Token: 0x06005537 RID: 21815 RVA: 0x00221542 File Offset: 0x0021F742
		public GroupBox(GroupBox A_0) : base(A_0, ControlTypeEnum.GroupBox)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06005538 RID: 21816 RVA: 0x00221554 File Offset: 0x0021F754
		// (set) Token: 0x06005539 RID: 21817 RVA: 0x00221561 File Offset: 0x0021F761
		public string Text
		{
			get
			{
				return this.oO_o0oO0O.oO..Text;
			}
			set
			{
				this.oO_o0oO0O.oO..Text = value;
			}
		}

		// Token: 0x0600553A RID: 21818 RVA: 0x00221570 File Offset: 0x0021F770
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.oO_o0oO0O.oO..Controls.Add(Control.BaseControl);
			if (Control.BaseControl is oO0__0Oo0)
			{
				Table o.OoO00OOo0O0o. = ((oO0__0Oo0)Control.BaseControl).o.OoO00OOo0O0o.;
				if (o.OoO00OOo0O0o..TableType != TableTypeEnum.Normal || o.OoO00OOo0O0o..IsCopy)
				{
					o.OoO00OOo0O0o..o0000o0.00_.(true);
				}
			}
			Control.TopMost = true;
		}

		// Token: 0x0600553B RID: 21819 RVA: 0x002215D4 File Offset: 0x0021F7D4
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.oO_o0oO0O.oO..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.oO_o0oO0O.oO..Controls, control);
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			O_0_OoOoO.OO0.Oo.(this.oO_o0oO0O.oO.);
		}

		// Token: 0x0600553C RID: 21820 RVA: 0x0022165C File Offset: 0x0021F85C
		public void ClearControl()
		{
			for (int i = this.oO_o0oO0O.oO..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.oO_o0oO0O.oO..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.oO_o0oO0O.oO..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.oO_o0oO0O.oO.);
		}

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x0600553D RID: 21821 RVA: 0x002216B4 File Offset: 0x0021F8B4
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.oO_o0oO0O.oO.);
			}
		}

		// Token: 0x04002217 RID: 8727
		private GroupBox <<EMPTY_NAME>>;
	}
}
