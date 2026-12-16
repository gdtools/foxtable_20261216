using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200000B RID: 11
	[ComVisible(true)]
	public class TextBox : RibbonItem
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000279C File Offset: 0x0000099C
		internal TextBox(RibbonTextBox A_0) : base(A_0)
		{
			this.oOoo.oO__OO_O. = A_0;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000027AC File Offset: 0x000009AC
		public TextBox(string A_0)
		{
			this.oOoo.oO__OO_O. = new RibbonTextBox();
			this.o_0O.O_ooo_O0. = this.oOoo.oO__OO_O.;
			this.oOoo.oO__OO_O..ID = A_0;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000027D7 File Offset: 0x000009D7
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000027E4 File Offset: 0x000009E4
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000027F2 File Offset: 0x000009F2
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000027FF File Offset: 0x000009FF
		public string Label
		{
			get
			{
				return this.oOoo.oO__OO_O..Label;
			}
			set
			{
				this.oOoo.oO__OO_O..Label = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000280D File Offset: 0x00000A0D
		// (set) Token: 0x06000042 RID: 66 RVA: 0x0000281A File Offset: 0x00000A1A
		public int TextAreaWidth
		{
			get
			{
				return this.oOoo.oO__OO_O..TextAreaWidth;
			}
			set
			{
				this.oOoo.oO__OO_O..TextAreaWidth = value;
			}
		}

		// Token: 0x04000010 RID: 16
		internal RibbonTextBox <<EMPTY_NAME>>;
	}
}
