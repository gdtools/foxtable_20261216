using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000009 RID: 9
	[ComVisible(true)]
	public class Button : RibbonItem
	{
		// Token: 0x06000033 RID: 51 RVA: 0x000026BE File Offset: 0x000008BE
		internal Button(RibbonButton A_0) : base(A_0)
		{
			this.o_Oo0.Oo_00. = A_0;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000026CE File Offset: 0x000008CE
		public Button(string A_0)
		{
			this.o_Oo0.Oo_00. = new RibbonButton();
			this.o_0O.O_ooo_O0. = this.o_Oo0.Oo_00.;
			this.o_Oo0.Oo_00..ID = A_0;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000026F9 File Offset: 0x000008F9
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002706 File Offset: 0x00000906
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002714 File Offset: 0x00000914
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002721 File Offset: 0x00000921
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

		// Token: 0x06000039 RID: 57 RVA: 0x00002730 File Offset: 0x00000930
		[o_00__("1103")]
		public void PerformClick()
		{
			Button button = new Button(this.o_Oo0.Oo_00.);
			RibbonButtonEventArgs ribbonButtonEventArgs = new RibbonButtonEventArgs(button);
			string a_ = "Click_" + Conversions.ToString(button.o_Oo0.Oo_00..Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, new object[]
			{
				ribbonButtonEventArgs
			}, false, "菜单," + button.Name, false);
		}

		// Token: 0x0400000F RID: 15
		internal RibbonButton <<EMPTY_NAME>>;
	}
}
