using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	// Token: 0x0200051B RID: 1307
	[o_00__("0872")]
	[ComVisible(true)]
	public class NavBar : Control
	{
		// Token: 0x0600557E RID: 21886 RVA: 0x00222011 File Offset: 0x00220211
		internal NavBar(oo_0oo00_ A_0) : base(A_0, ControlTypeEnum.NavBar)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x0600557F RID: 21887 RVA: 0x00222023 File Offset: 0x00220223
		// (set) Token: 0x06005580 RID: 21888 RVA: 0x00222030 File Offset: 0x00220230
		public Font ButtonFont
		{
			get
			{
				return this.O0__o00_0_.0_..ButtonFont;
			}
			set
			{
				this.O0__o00_0_.0_..ButtonFont = value;
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06005581 RID: 21889 RVA: 0x0022203E File Offset: 0x0022023E
		// (set) Token: 0x06005582 RID: 21890 RVA: 0x0022204B File Offset: 0x0022024B
		public int ButtonHeight
		{
			get
			{
				return this.O0__o00_0_.0_..ButtonHeight;
			}
			set
			{
				this.O0__o00_0_.0_..ButtonHeight = value;
			}
		}

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06005583 RID: 21891 RVA: 0x00222059 File Offset: 0x00220259
		// (set) Token: 0x06005584 RID: 21892 RVA: 0x00222066 File Offset: 0x00220266
		public Size ButtonImageSize
		{
			get
			{
				return this.O0__o00_0_.0_..ImageScalingSize;
			}
			set
			{
				this.O0__o00_0_.0_..ImageScalingSize = value;
			}
		}

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06005585 RID: 21893 RVA: 0x00222074 File Offset: 0x00220274
		// (set) Token: 0x06005586 RID: 21894 RVA: 0x00222081 File Offset: 0x00220281
		public Font HeaderFont
		{
			get
			{
				return this.O0__o00_0_.0_..PanelHeaderFont;
			}
			set
			{
				this.O0__o00_0_.0_..PanelHeaderFont = value;
			}
		}

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06005587 RID: 21895 RVA: 0x0022208F File Offset: 0x0022028F
		// (set) Token: 0x06005588 RID: 21896 RVA: 0x0022209C File Offset: 0x0022029C
		public int HeaderHeight
		{
			get
			{
				return this.O0__o00_0_.0_..PanelHeaderHeight;
			}
			set
			{
				this.O0__o00_0_.0_..PanelHeaderHeight = value;
			}
		}

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06005589 RID: 21897 RVA: 0x002220AA File Offset: 0x002202AA
		// (set) Token: 0x0600558A RID: 21898 RVA: 0x002220B7 File Offset: 0x002202B7
		public int StackButtonCount
		{
			get
			{
				return this.O0__o00_0_.0_..StackButtonCount;
			}
			set
			{
				this.O0__o00_0_.0_..StackButtonCount = value;
			}
		}

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x0600558B RID: 21899 RVA: 0x002220C5 File Offset: 0x002202C5
		// (set) Token: 0x0600558C RID: 21900 RVA: 0x002220D2 File Offset: 0x002202D2
		public int StripHeight
		{
			get
			{
				return this.O0__o00_0_.0_..StripHeight;
			}
			set
			{
				this.O0__o00_0_.0_..StripHeight = value;
			}
		}

		// Token: 0x1700147F RID: 5247
		// (set) Token: 0x0600558D RID: 21901 RVA: 0x002220E0 File Offset: 0x002202E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public string Panels
		{
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.O0__o00_0_.0_..Panels.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					NavPage navPage = new NavPage();
					this.O0__o00_0_.0_..Panels.Add(navPage);
					O__OO0__O.oO_OO0.OOoOO.(navPage, array[i], '\t');
				}
			}
		}

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x0600558E RID: 21902 RVA: 0x00222144 File Offset: 0x00220344
		// (set) Token: 0x0600558F RID: 21903 RVA: 0x00222151 File Offset: 0x00220351
		[o_00__("0874")]
		public int SelectedIndex
		{
			get
			{
				return this.O0__o00_0_.0_..SelectedButtonIndex;
			}
			set
			{
				this.O0__o00_0_.0_..SelectedButtonIndex = value;
			}
		}

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06005590 RID: 21904 RVA: 0x0022215F File Offset: 0x0022035F
		// (set) Token: 0x06005591 RID: 21905 RVA: 0x00222171 File Offset: 0x00220371
		[o_00__("0875")]
		public NavPage SelectedPage
		{
			get
			{
				return (NavPage)this.O0__o00_0_.0_..SelectedPanel;
			}
			set
			{
				this.O0__o00_0_.0_..SelectedButton = value.Button;
			}
		}

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06005592 RID: 21906 RVA: 0x00222184 File Offset: 0x00220384
		[o_00__("0873")]
		public NavPageCollection NavPages
		{
			get
			{
				return new NavPageCollection(this.O0__o00_0_.0_..Panels);
			}
		}

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06005593 RID: 21907 RVA: 0x00222198 File Offset: 0x00220398
		// (set) Token: 0x06005594 RID: 21908 RVA: 0x002221A6 File Offset: 0x002203A6
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x0400221B RID: 8731
		private oo_0oo00_ <<EMPTY_NAME>>;
	}
}
