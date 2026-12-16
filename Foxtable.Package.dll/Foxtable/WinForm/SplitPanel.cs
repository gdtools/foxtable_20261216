using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000524 RID: 1316
	[ComVisible(true)]
	[o_00__("1918")]
	public class SplitPanel : Control
	{
		// Token: 0x06005671 RID: 22129 RVA: 0x002235BE File Offset: 0x002217BE
		public SplitPanel(SplitterPanel A_0) : base(A_0, ControlTypeEnum.Panel)
		{
			this.ooO_O0oo.oO. = A_0;
		}

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06005672 RID: 22130 RVA: 0x002235D0 File Offset: 0x002217D0
		// (set) Token: 0x06005673 RID: 22131 RVA: 0x002235DD File Offset: 0x002217DD
		public BorderStyle BorderStyle
		{
			get
			{
				return this.ooO_O0oo.oO..BorderStyle;
			}
			set
			{
				this.ooO_O0oo.oO..BorderStyle = value;
			}
		}

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06005674 RID: 22132 RVA: 0x002235EB File Offset: 0x002217EB
		// (set) Token: 0x06005675 RID: 22133 RVA: 0x002235F8 File Offset: 0x002217F8
		public bool AutoScroll
		{
			get
			{
				return this.ooO_O0oo.oO..AutoScroll;
			}
			set
			{
				this.ooO_O0oo.oO..AutoScroll = value;
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06005676 RID: 22134 RVA: 0x00223606 File Offset: 0x00221806
		// (set) Token: 0x06005677 RID: 22135 RVA: 0x00223613 File Offset: 0x00221813
		public Size ExtendSize
		{
			get
			{
				return this.ooO_O0oo.oO..AutoScrollMinSize;
			}
			set
			{
				this.ooO_O0oo.oO..AutoScrollMinSize = value;
			}
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06005678 RID: 22136 RVA: 0x00223624 File Offset: 0x00221824
		// (set) Token: 0x06005679 RID: 22137 RVA: 0x00223664 File Offset: 0x00221864
		public bool Collapsed
		{
			get
			{
				SplitContainer splitContainer = (SplitContainer)this.ooO_O0oo.oO..Parent;
				bool result;
				if (this.ooO_O0oo.oO. == splitContainer.Panel1)
				{
					result = splitContainer.Panel1Collapsed;
				}
				else
				{
					result = splitContainer.Panel2Collapsed;
				}
				return result;
			}
			set
			{
				SplitContainer splitContainer = (SplitContainer)this.ooO_O0oo.oO..Parent;
				if (this.ooO_O0oo.oO. == splitContainer.Panel1)
				{
					splitContainer.Panel1Collapsed = value;
					return;
				}
				splitContainer.Panel2Collapsed = value;
			}
		}

		// Token: 0x0600567A RID: 22138 RVA: 0x002236A0 File Offset: 0x002218A0
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.ooO_O0oo.oO..Controls.Add(Control.BaseControl);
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

		// Token: 0x0600567B RID: 22139 RVA: 0x00223704 File Offset: 0x00221904
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.ooO_O0oo.oO..Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.ooO_O0oo.oO..Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.ooO_O0oo.oO.);
		}

		// Token: 0x0600567C RID: 22140 RVA: 0x0022378C File Offset: 0x0022198C
		public void ClearControl()
		{
			for (int i = this.ooO_O0oo.oO..Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.ooO_O0oo.oO..Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.ooO_O0oo.oO..Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.ooO_O0oo.oO.);
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600567D RID: 22141 RVA: 0x002237E4 File Offset: 0x002219E4
		internal new SplitterPanel BaseControl
		{
			get
			{
				return this.ooO_O0oo.oO.;
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x0600567E RID: 22142 RVA: 0x002237EC File Offset: 0x002219EC
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.ooO_O0oo.oO.);
			}
		}

		// Token: 0x0400223C RID: 8764
		private SplitterPanel <<EMPTY_NAME>>;
	}
}
