using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	// Token: 0x02000525 RID: 1317
	[ComVisible(true)]
	public class TabControl : Control
	{
		// Token: 0x0600567F RID: 22143 RVA: 0x002237F9 File Offset: 0x002219F9
		public TabControl(C1DockingTab A_0) : base(A_0, ControlTypeEnum.TabControl)
		{
			this.ooO_O0oo.oO. = A_0;
			A_0.TabsCanFocus = false;
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06005680 RID: 22144 RVA: 0x00223814 File Offset: 0x00221A14
		// (set) Token: 0x06005681 RID: 22145 RVA: 0x00223822 File Offset: 0x00221A22
		public override Color BackColor
		{
			get
			{
				Color result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06005682 RID: 22146 RVA: 0x00223824 File Offset: 0x00221A24
		// (set) Token: 0x06005683 RID: 22147 RVA: 0x00223831 File Offset: 0x00221A31
		public TabAlignment TabPosition
		{
			get
			{
				return this.ooO_O0oo.oO..Alignment;
			}
			set
			{
				this.ooO_O0oo.oO..Alignment = value;
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06005684 RID: 22148 RVA: 0x0022383F File Offset: 0x00221A3F
		// (set) Token: 0x06005685 RID: 22149 RVA: 0x0022384C File Offset: 0x00221A4C
		public bool ShowTabs
		{
			get
			{
				return this.ooO_O0oo.oO..ShowTabs;
			}
			set
			{
				this.ooO_O0oo.oO..ShowTabs = value;
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06005686 RID: 22150 RVA: 0x0022385A File Offset: 0x00221A5A
		// (set) Token: 0x06005687 RID: 22151 RVA: 0x00223867 File Offset: 0x00221A67
		public StringAlignment TabAlign
		{
			get
			{
				return this.ooO_O0oo.oO..AlignTabs;
			}
			set
			{
				this.ooO_O0oo.oO..AlignTabs = value;
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06005688 RID: 22152 RVA: 0x00223875 File Offset: 0x00221A75
		// (set) Token: 0x06005689 RID: 22153 RVA: 0x00223882 File Offset: 0x00221A82
		public bool MultiLine
		{
			get
			{
				return this.ooO_O0oo.oO..MultiLine;
			}
			set
			{
				this.ooO_O0oo.oO..MultiLine = value;
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x0600568A RID: 22154 RVA: 0x00223890 File Offset: 0x00221A90
		// (set) Token: 0x0600568B RID: 22155 RVA: 0x0022389D File Offset: 0x00221A9D
		public TabTextDirectionEnum TextDirection
		{
			get
			{
				return this.ooO_O0oo.oO..TextDirection;
			}
			set
			{
				this.ooO_O0oo.oO..TextDirection = value;
			}
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x0600568C RID: 22156 RVA: 0x002238AB File Offset: 0x00221AAB
		// (set) Token: 0x0600568D RID: 22157 RVA: 0x002238B8 File Offset: 0x00221AB8
		public ButtonLayoutEnum TabLayout
		{
			get
			{
				return this.ooO_O0oo.oO..TabLayout;
			}
			set
			{
				this.ooO_O0oo.oO..TabLayout = value;
			}
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x0600568E RID: 22158 RVA: 0x002238C6 File Offset: 0x00221AC6
		// (set) Token: 0x0600568F RID: 22159 RVA: 0x002238D3 File Offset: 0x00221AD3
		public bool SelectedTabBold
		{
			get
			{
				return this.ooO_O0oo.oO..SelectedTabBold;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedTabBold = value;
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06005690 RID: 22160 RVA: 0x002238E1 File Offset: 0x00221AE1
		// (set) Token: 0x06005691 RID: 22161 RVA: 0x002238EE File Offset: 0x00221AEE
		public int TabsSpacing
		{
			get
			{
				return this.ooO_O0oo.oO..TabsSpacing;
			}
			set
			{
				this.ooO_O0oo.oO..TabsSpacing = value;
			}
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06005692 RID: 22162 RVA: 0x002238FC File Offset: 0x00221AFC
		// (set) Token: 0x06005693 RID: 22163 RVA: 0x00223909 File Offset: 0x00221B09
		public int Indent
		{
			get
			{
				return this.ooO_O0oo.oO..Indent;
			}
			set
			{
				this.ooO_O0oo.oO..Indent = value;
			}
		}

		// Token: 0x170014FE RID: 5374
		// (set) Token: 0x06005694 RID: 22164 RVA: 0x00223918 File Offset: 0x00221B18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Pages
		{
			set
			{
				string[] array = value.Split(new char[]
				{
					'\f'
				});
				this.ooO_O0oo.oO..TabPages.Clear();
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					TabPage tabPage = new TabPage();
					this.ooO_O0oo.oO..TabPages.Add(tabPage);
					O__OO0__O.oO_OO0.OOoOO.(tabPage, array[i], '\t');
				}
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06005695 RID: 22165 RVA: 0x0022397C File Offset: 0x00221B7C
		// (set) Token: 0x06005696 RID: 22166 RVA: 0x00223989 File Offset: 0x00221B89
		[o_00__("0831")]
		public int SelectedIndex
		{
			get
			{
				return this.ooO_O0oo.oO..SelectedIndex;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedIndex = value;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06005697 RID: 22167 RVA: 0x00223997 File Offset: 0x00221B97
		// (set) Token: 0x06005698 RID: 22168 RVA: 0x002239A9 File Offset: 0x00221BA9
		public TabPage SelectedPage
		{
			get
			{
				return (TabPage)this.ooO_O0oo.oO..SelectedTab;
			}
			set
			{
				this.ooO_O0oo.oO..SelectedTab = value;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06005699 RID: 22169 RVA: 0x002239B7 File Offset: 0x00221BB7
		[o_00__("0830")]
		public TabPageCollection TabPages
		{
			get
			{
				return new TabPageCollection(this.ooO_O0oo.oO..TabPages);
			}
		}

		// Token: 0x0600569A RID: 22170 RVA: 0x002239CC File Offset: 0x00221BCC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabPage AddPage()
		{
			TabPage tabPage = new TabPage();
			this.ooO_O0oo.oO..TabPages.Add(tabPage);
			return tabPage;
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x0600569B RID: 22171 RVA: 0x002239F4 File Offset: 0x00221BF4
		// (set) Token: 0x0600569C RID: 22172 RVA: 0x00223A02 File Offset: 0x00221C02
		[EditorBrowsable(EditorBrowsableState.Never)]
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

		// Token: 0x0400223D RID: 8765
		private C1DockingTab <<EMPTY_NAME>>;
	}
}
