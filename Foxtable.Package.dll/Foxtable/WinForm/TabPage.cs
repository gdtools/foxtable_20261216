using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003BB RID: 955
	[ComVisible(true)]
	public class TabPage : C1DockingTabPage
	{
		// Token: 0x06003D2D RID: 15661 RVA: 0x001ABD44 File Offset: 0x001A9F44
		public TabPage()
		{
			base.GotFocus += this.TabPage_GotFocus;
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06003D2E RID: 15662 RVA: 0x001ABD5E File Offset: 0x001A9F5E
		// (set) Token: 0x06003D2F RID: 15663 RVA: 0x001ABD66 File Offset: 0x001A9F66
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return this.Ooo_.o.;
			}
			set
			{
				this.Ooo_.o. = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					base.Image = OO_00oOO.GetImage(value);
					return;
				}
				base.Image = null;
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06003D30 RID: 15664 RVA: 0x001ABD92 File Offset: 0x001A9F92
		// (set) Token: 0x06003D31 RID: 15665 RVA: 0x001ABD9A File Offset: 0x001A9F9A
		public new bool Visible
		{
			get
			{
				return base.TabVisible;
			}
			set
			{
				base.TabVisible = value;
			}
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x001ABDA3 File Offset: 0x001A9FA3
		private void TabPage_GotFocus(object sender, EventArgs e)
		{
			base.SelectNextControl(this, true, true, true, true);
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x001ABDB4 File Offset: 0x001A9FB4
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			base.Controls.Add(Control.BaseControl);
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

		// Token: 0x06003D34 RID: 15668 RVA: 0x001ABE10 File Offset: 0x001AA010
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(base.Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this);
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x001ABE88 File Offset: 0x001AA088
		public void ClearControl()
		{
			for (int i = base.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = base.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(base.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this);
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06003D36 RID: 15670 RVA: 0x001ABECC File Offset: 0x001AA0CC
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this);
			}
		}

		// Token: 0x04001917 RID: 6423
		private string <<EMPTY_NAME>>;
	}
}
