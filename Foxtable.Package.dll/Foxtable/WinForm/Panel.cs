using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200051E RID: 1310
	[ComVisible(true)]
	public class Panel : Control
	{
		// Token: 0x060055C2 RID: 21954 RVA: 0x002226B2 File Offset: 0x002208B2
		public Panel(Panel A_0) : base(A_0, ControlTypeEnum.Panel)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060055C3 RID: 21955 RVA: 0x002226C4 File Offset: 0x002208C4
		// (set) Token: 0x060055C4 RID: 21956 RVA: 0x002226D1 File Offset: 0x002208D1
		[o_00__("1915")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0__o00_0_.0_..BorderStyle;
			}
			set
			{
				this.O0__o00_0_.0_..BorderStyle = value;
			}
		}

		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x060055C5 RID: 21957 RVA: 0x002226DF File Offset: 0x002208DF
		// (set) Token: 0x060055C6 RID: 21958 RVA: 0x002226EC File Offset: 0x002208EC
		public bool AutoScroll
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScroll;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScroll = value;
			}
		}

		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x060055C7 RID: 21959 RVA: 0x002226FA File Offset: 0x002208FA
		// (set) Token: 0x060055C8 RID: 21960 RVA: 0x00222707 File Offset: 0x00220907
		[o_00__("2398")]
		public Point ScrollPosition
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollPosition;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollPosition = value;
			}
		}

		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x060055C9 RID: 21961 RVA: 0x00222715 File Offset: 0x00220915
		// (set) Token: 0x060055CA RID: 21962 RVA: 0x00222722 File Offset: 0x00220922
		[o_00__("0811")]
		public Size ExtendSize
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollMinSize;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollMinSize = value;
			}
		}

		// Token: 0x060055CB RID: 21963 RVA: 0x00222730 File Offset: 0x00220930
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.O0__o00_0_.0_..Controls.Add(Control.BaseControl);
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

		// Token: 0x060055CC RID: 21964 RVA: 0x00222794 File Offset: 0x00220994
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.O0__o00_0_.0_..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.O0__o00_0_.0_..Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.O0__o00_0_.0_.);
		}

		// Token: 0x060055CD RID: 21965 RVA: 0x0022281C File Offset: 0x00220A1C
		public void ClearControl()
		{
			for (int i = this.O0__o00_0_.0_..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.O0__o00_0_.0_..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.O0__o00_0_.0_..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.O0__o00_0_.0_.);
		}

		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x060055CE RID: 21966 RVA: 0x00222874 File Offset: 0x00220A74
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.O0__o00_0_.0_.);
			}
		}

		// Token: 0x04002220 RID: 8736
		private Panel <<EMPTY_NAME>>;
	}
}
