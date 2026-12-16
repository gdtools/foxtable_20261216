using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000013 RID: 19
	[ComVisible(true)]
	public class CheckBox : RibbonItem
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00002D15 File Offset: 0x00000F15
		internal CheckBox(RibbonCheckBox A_0) : base(A_0)
		{
			this.o_Oo0.Oo_00. = A_0;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00002D25 File Offset: 0x00000F25
		public CheckBox(string A_0)
		{
			this.o_Oo0.Oo_00. = new RibbonCheckBox();
			this.o_0O.O_ooo_O0. = this.o_Oo0.Oo_00.;
			this.o_Oo0.Oo_00..ID = A_0;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002D50 File Offset: 0x00000F50
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00002D5D File Offset: 0x00000F5D
		public bool Checked
		{
			get
			{
				return this.o_Oo0.Oo_00..Checked;
			}
			set
			{
				this.o_Oo0.Oo_00..Checked = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002D6B File Offset: 0x00000F6B
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00002D78 File Offset: 0x00000F78
		public Keys ShortcutKeys
		{
			get
			{
				return this.o_Oo0.Oo_00..ShortcutKeys;
			}
			set
			{
				this.o_Oo0.Oo_00..ShortcutKeys = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002D86 File Offset: 0x00000F86
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002D93 File Offset: 0x00000F93
		public string Text
		{
			get
			{
				return this.o_Oo0.Oo_00..Text;
			}
			set
			{
				this.o_Oo0.Oo_00..Text = value;
			}
		}

		// Token: 0x04000018 RID: 24
		internal RibbonCheckBox <<EMPTY_NAME>>;
	}
}
