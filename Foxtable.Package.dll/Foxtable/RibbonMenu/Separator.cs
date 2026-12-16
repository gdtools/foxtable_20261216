using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000012 RID: 18
	[ComVisible(true)]
	public class Separator : RibbonItem
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00002CD1 File Offset: 0x00000ED1
		internal Separator(RibbonSeparator A_0) : base(A_0)
		{
			this.o._0oO. = A_0;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00002CE1 File Offset: 0x00000EE1
		public Separator(string A_0)
		{
			this.o._0oO. = new RibbonSeparator();
			this.o_0O.O_ooo_O0. = this.o._0oO.;
			this.o._0oO..ID = A_0;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002D13 File Offset: 0x00000F13
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Text
		{
			get
			{
				return "";
			}
			set
			{
			}
		}

		// Token: 0x04000017 RID: 23
		internal RibbonSeparator <<EMPTY_NAME>>;
	}
}
