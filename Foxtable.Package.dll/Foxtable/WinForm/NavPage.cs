using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020003B8 RID: 952
	[o_00__("0877")]
	[ComVisible(true)]
	public class NavPage : C1NavBarPanel
	{
		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06003D0C RID: 15628 RVA: 0x001AB8F0 File Offset: 0x001A9AF0
		// (set) Token: 0x06003D0D RID: 15629 RVA: 0x001AB8FD File Offset: 0x001A9AFD
		[o_00__("0880")]
		public string HeaderText
		{
			get
			{
				return base.Button.PanelHeader;
			}
			set
			{
				base.Button.PanelHeader = value;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06003D0E RID: 15630 RVA: 0x001AB90B File Offset: 0x001A9B0B
		// (set) Token: 0x06003D0F RID: 15631 RVA: 0x001AB918 File Offset: 0x001A9B18
		public string ButtonText
		{
			get
			{
				return base.Button.Text;
			}
			set
			{
				base.Button.Text = value;
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06003D10 RID: 15632 RVA: 0x001AB926 File Offset: 0x001A9B26
		// (set) Token: 0x06003D11 RID: 15633 RVA: 0x001AB92E File Offset: 0x001A9B2E
		[o_00__("0881")]
		public string ButtonImageFile
		{
			get
			{
				return this.O0__o00_0_.0_.;
			}
			set
			{
				this.O0__o00_0_.0_. = value;
				base.Button.Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06003D12 RID: 15634 RVA: 0x001AB948 File Offset: 0x001A9B48
		// (set) Token: 0x06003D13 RID: 15635 RVA: 0x001AB950 File Offset: 0x001A9B50
		public string ButtonSmallImageFile
		{
			get
			{
				return this.Oo00O0_OO._0.;
			}
			set
			{
				this.Oo00O0_OO._0. = value;
				base.Button.SmallImage = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06003D14 RID: 15636 RVA: 0x001AB96A File Offset: 0x001A9B6A
		// (set) Token: 0x06003D15 RID: 15637 RVA: 0x001AB972 File Offset: 0x001A9B72
		public new bool Visible
		{
			get
			{
				return base.PanelVisible;
			}
			set
			{
				base.PanelVisible = value;
			}
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x001AB97C File Offset: 0x001A9B7C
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

		// Token: 0x06003D17 RID: 15639 RVA: 0x001AB9D8 File Offset: 0x001A9BD8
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

		// Token: 0x06003D18 RID: 15640 RVA: 0x001ABA50 File Offset: 0x001A9C50
		public void ClearControl()
		{
			for (int i = base.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = base.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(base.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this);
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06003D19 RID: 15641 RVA: 0x001ABA94 File Offset: 0x001A9C94
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this);
			}
		}

		// Token: 0x04001911 RID: 6417
		private string <<EMPTY_NAME>>;

		// Token: 0x04001912 RID: 6418
		private string <<EMPTY_NAME>>;
	}
}
