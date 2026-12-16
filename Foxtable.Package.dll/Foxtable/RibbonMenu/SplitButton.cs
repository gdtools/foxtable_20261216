using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000014 RID: 20
	[ComVisible(true)]
	public class SplitButton : RibbonItem
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00002DA1 File Offset: 0x00000FA1
		internal SplitButton(RibbonSplitButton A_0) : base(A_0)
		{
			this.o._0oO. = A_0;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002DB1 File Offset: 0x00000FB1
		public SplitButton(string A_0)
		{
			this.o._0oO. = new RibbonSplitButton();
			this.o_0O.O_ooo_O0. = this.o._0oO.;
			this.o._0oO..ID = A_0;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002DDC File Offset: 0x00000FDC
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002DE9 File Offset: 0x00000FE9
		public string Text
		{
			get
			{
				return this.o._0oO..Text;
			}
			set
			{
				this.o._0oO..Text = value;
			}
		}

		// Token: 0x1700003E RID: 62
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002E05 File Offset: 0x00001005
		public RibbonItemCollection Items
		{
			get
			{
				if (this.o._0oO. == null)
				{
					this.o._0oO. = new RibbonItemCollection(this.o._0oO..Items);
				}
				return this.o._0oO.;
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00002E2C File Offset: 0x0000102C
		public void PerformClick()
		{
			SplitButton splitButton = new SplitButton(this.o._0oO.);
			RibbonSplitButtonEventArgs ribbonSplitButtonEventArgs = new RibbonSplitButtonEventArgs(splitButton);
			string a_ = "Click_" + Conversions.ToString(splitButton.o._0oO..Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, new object[]
			{
				ribbonSplitButtonEventArgs
			}, false, "菜单" + splitButton.Name, false);
		}

		// Token: 0x04000019 RID: 25
		internal RibbonSplitButton <<EMPTY_NAME>>;

		// Token: 0x0400001A RID: 26
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
