using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000017 RID: 23
	[ComVisible(true)]
	public class ToggleButton : RibbonItem
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000301A File Offset: 0x0000121A
		internal ToggleButton(RibbonToggleButton A_0) : base(A_0)
		{
			this.oOoo.oO__OO_O. = A_0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000302A File Offset: 0x0000122A
		public ToggleButton(string A_0)
		{
			this.oOoo.oO__OO_O. = new RibbonToggleButton();
			this.o_0O.O_ooo_O0. = this.oOoo.oO__OO_O.;
			this.oOoo.oO__OO_O..ID = A_0;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003055 File Offset: 0x00001255
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00003062 File Offset: 0x00001262
		public string Text
		{
			get
			{
				return this.oOoo.oO__OO_O..Text;
			}
			set
			{
				this.oOoo.oO__OO_O..Text = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003070 File Offset: 0x00001270
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000307D File Offset: 0x0000127D
		public bool Pressed
		{
			get
			{
				return this.oOoo.oO__OO_O..Pressed;
			}
			set
			{
				this.oOoo.oO__OO_O..Pressed = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000308B File Offset: 0x0000128B
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00003098 File Offset: 0x00001298
		public Keys ShortcutKeys
		{
			get
			{
				return this.oOoo.oO__OO_O..ShortcutKeys;
			}
			set
			{
				this.oOoo.oO__OO_O..ShortcutKeys = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000030A6 File Offset: 0x000012A6
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000030B3 File Offset: 0x000012B3
		public string GroupName
		{
			get
			{
				return this.oOoo.oO__OO_O..ToggleGroupName;
			}
			set
			{
				this.oOoo.oO__OO_O..ToggleGroupName = value;
				this.oOoo.oO__OO_O..CanDepress = (Operators.CompareString(value, "", true) == 0);
			}
		}

		// Token: 0x04000020 RID: 32
		internal RibbonToggleButton <<EMPTY_NAME>>;
	}
}
