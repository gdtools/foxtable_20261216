using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200052B RID: 1323
	[o_00__("1480")]
	[ComVisible(true)]
	public class WebBrowser : Control
	{
		// Token: 0x0600573E RID: 22334 RVA: 0x002255B0 File Offset: 0x002237B0
		public WebBrowser(O00_o0 A_0) : base(A_0, ControlTypeEnum.WebBrowser)
		{
			this.OO_0._0_oO. = A_0;
		}

		// Token: 0x0600573F RID: 22335 RVA: 0x002255C2 File Offset: 0x002237C2
		public void GoBack()
		{
			this.OO_0._0_oO..GoBack();
		}

		// Token: 0x06005740 RID: 22336 RVA: 0x002255D0 File Offset: 0x002237D0
		public void GoForward()
		{
			this.OO_0._0_oO..GoForward();
		}

		// Token: 0x06005741 RID: 22337 RVA: 0x002255DE File Offset: 0x002237DE
		public void GoHome()
		{
			this.OO_0._0_oO..GoHome();
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x06005742 RID: 22338 RVA: 0x002255EC File Offset: 0x002237EC
		// (set) Token: 0x06005743 RID: 22339 RVA: 0x00225620 File Offset: 0x00223820
		public string Address
		{
			get
			{
				string result;
				if (this.OO_0._0_oO..Url != null)
				{
					result = this.OO_0._0_oO..Url.AbsoluteUri;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					try
					{
						this.OO_0._0_oO..Url = new Uri(value);
						return;
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
						return;
					}
				}
				this.OO_0._0_oO..Url = null;
			}
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x00225688 File Offset: 0x00223888
		public void Print()
		{
			this.OO_0._0_oO..ShowPrintDialog();
		}

		// Token: 0x06005745 RID: 22341 RVA: 0x00225695 File Offset: 0x00223895
		public void Preview()
		{
			this.OO_0._0_oO..ShowPrintPreviewDialog();
		}

		// Token: 0x06005746 RID: 22342 RVA: 0x002256A2 File Offset: 0x002238A2
		public void ShowSaveAsDialog()
		{
			this.OO_0._0_oO..ShowSaveAsDialog();
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06005747 RID: 22343 RVA: 0x002256AF File Offset: 0x002238AF
		// (set) Token: 0x06005748 RID: 22344 RVA: 0x002256BC File Offset: 0x002238BC
		public bool OfficeToolBar
		{
			get
			{
				return this.OO_0._0_oO..o0o.O.();
			}
			set
			{
				this.OO_0._0_oO..o0o.O.(value);
			}
		}

		// Token: 0x06005749 RID: 22345 RVA: 0x002256CA File Offset: 0x002238CA
		public void SaveOffice()
		{
			this.OO_0._0_oO..o.00OOO_.();
		}

		// Token: 0x0600574A RID: 22346 RVA: 0x002256D7 File Offset: 0x002238D7
		public void PrintOffice()
		{
			this.OO_0._0_oO..o00._0oO.();
		}

		// Token: 0x0400224C RID: 8780
		private O00_o0 <<EMPTY_NAME>>;
	}
}
