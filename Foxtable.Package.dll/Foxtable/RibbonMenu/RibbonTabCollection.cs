using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Ribbon;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000033 RID: 51
	[o_00__("2483")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class RibbonTabCollection : IEnumerable
	{
		// Token: 0x06000195 RID: 405 RVA: 0x0000491A File Offset: 0x00002B1A
		public RibbonTabCollection(RibbonTabCollection A_0)
		{
			this.oOoO_0o_o00._. = A_0;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00004929 File Offset: 0x00002B29
		public void Add(Tab Tab)
		{
			this.oOoO_0o_o00._..Add(Tab.oOoo.oO__OO_O.);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000493D File Offset: 0x00002B3D
		public void Insert(int Index, Tab Tab)
		{
			this.oOoO_0o_o00._..Insert(Index, Tab.oOoo.oO__OO_O.);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00004951 File Offset: 0x00002B51
		public void Remove(Tab Tab)
		{
			if (Tab.oOoo.oO__OO_O..OwnerCollection == this.oOoO_0o_o00._.)
			{
				this.oOoO_0o_o00._..Remove(Tab.oOoo.oO__OO_O.);
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00004977 File Offset: 0x00002B77
		public void Remove(string TabName)
		{
			if (this.oOoO_0o_o00._..Contains(TabName))
			{
				this.oOoO_0o_o00._..Remove(this.oOoO_0o_o00._.[TabName]);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000499E File Offset: 0x00002B9E
		public void RemoveAt(int Index)
		{
			this.oOoO_0o_o00._..RemoveAt(Index);
		}

		// Token: 0x170000B3 RID: 179
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Tab this[object A_0]
		{
			get
			{
				Tab result;
				if (A_0 is string)
				{
					result = this[Conversions.ToString(A_0)];
				}
				else
				{
					result = this[Conversions.ToInteger(A_0)];
				}
				return result;
			}
		}

		// Token: 0x170000B4 RID: 180
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Tab this[int A_0]
		{
			get
			{
				Tab result;
				if (A_0 < 0 | A_0 > this.oOoO_0o_o00._..Count - 1)
				{
					result = null;
				}
				else
				{
					result = new Tab(this.oOoO_0o_o00._.[A_0]);
				}
				return result;
			}
		}

		// Token: 0x170000B5 RID: 181
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Tab this[string A_0]
		{
			get
			{
				Tab result;
				if (this.oOoO_0o_o00._..Contains(A_0))
				{
					result = this[this.oOoO_0o_o00._..IndexOf(this.oOoO_0o_o00._.[A_0])];
				}
				else
				{
					if (this.oOoO_0o_o00._. == Main.O0.oOO00..oOo_Oo.0Oooo.().Tabs)
					{
						try
						{
							foreach (object obj in Main.O0.oOO00..oOo_Oo.0Oooo.().ContextualTabGroups)
							{
								RibbonContextualTabGroup ribbonContextualTabGroup = (RibbonContextualTabGroup)obj;
								if (ribbonContextualTabGroup.Tabs.Contains(A_0))
								{
									return new Tab(ribbonContextualTabGroup.Tabs[A_0]);
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
					MessageBox.Show("菜单中不存在名为\"" + A_0 + "\"的功能区！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00004B08 File Offset: 0x00002D08
		public void Clear()
		{
			this.oOoO_0o_o00._..Clear();
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00004B15 File Offset: 0x00002D15
		public int Count
		{
			get
			{
				return this.oOoO_0o_o00._..Count;
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00004B22 File Offset: 0x00002D22
		public bool Contains(string Name)
		{
			return this.oOoO_0o_o00._..Contains(Name);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00004B30 File Offset: 0x00002D30
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Contains(Tab g)
		{
			return this.oOoO_0o_o00._..Contains(g.oOoo.oO__OO_O.);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00004B43 File Offset: 0x00002D43
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator()
		{
			return new RibbonTabEnumerator(this);
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00004B4B File Offset: 0x00002D4B
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00004B61 File Offset: 0x00002D61
		public Tab SelectedTab
		{
			get
			{
				return new Tab(Main.O0.oOO00..oOo_Oo.0Oooo.().SelectedTab);
			}
			set
			{
				Main.O0.oOO00..oOo_Oo.0Oooo.().SelectedTab = value.oOoo.oO__OO_O.;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00004B78 File Offset: 0x00002D78
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00004B89 File Offset: 0x00002D89
		public bool AllowMinimize
		{
			get
			{
				return Main.O0.oOO00..oOo_Oo.0Oooo.().AllowMinimize;
			}
			set
			{
				Main.O0.oOO00..oOo_Oo.0Oooo.().AllowMinimize = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00004B9B File Offset: 0x00002D9B
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00004BAC File Offset: 0x00002DAC
		public bool Minimized
		{
			get
			{
				return Main.O0.oOO00..oOo_Oo.0Oooo.().Minimized;
			}
			set
			{
				Main.O0.oOO00..oOo_Oo.0Oooo.().Minimized = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00004BBE File Offset: 0x00002DBE
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00004BCF File Offset: 0x00002DCF
		public bool HideTabHeaderRow
		{
			get
			{
				return Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow;
			}
			set
			{
				Main.O0.oOO00..oOo_Oo.0Oooo.().HideTabHeaderRow = value;
			}
		}

		// Token: 0x04000054 RID: 84
		private RibbonTabCollection <<EMPTY_NAME>>;
	}
}
