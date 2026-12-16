using System;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000018 RID: 24
	[ComVisible(true)]
	public class ColorPicker : RibbonItem
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x000030DB File Offset: 0x000012DB
		internal ColorPicker(RibbonColorPicker A_0) : base(A_0)
		{
			this.o_Oo0.Oo_00. = A_0;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000030EB File Offset: 0x000012EB
		public ColorPicker(string A_0)
		{
			this.o_Oo0.Oo_00. = new RibbonColorPicker();
			this.o_0O.O_ooo_O0. = this.o_Oo0.Oo_00.;
			this.o_Oo0.Oo_00..ID = A_0;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003116 File Offset: 0x00001316
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00003123 File Offset: 0x00001323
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

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003131 File Offset: 0x00001331
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x0000313E File Offset: 0x0000133E
		public Color Color
		{
			get
			{
				return this.o_Oo0.Oo_00..Color;
			}
			set
			{
				this.o_Oo0.Oo_00..Color = value;
			}
		}

		// Token: 0x04000021 RID: 33
		internal RibbonColorPicker <<EMPTY_NAME>>;
	}
}
