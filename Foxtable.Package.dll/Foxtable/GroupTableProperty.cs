using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000328 RID: 808
	internal class GroupTableProperty
	{
		// Token: 0x06002D23 RID: 11555 RVA: 0x00132396 File Offset: 0x00130596
		public GroupTableProperty(GroupTableBuilder A_0)
		{
			this.oo.0OoO. = 4;
			this.o___.OO_. = A_0;
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002D24 RID: 11556 RVA: 0x001323AC File Offset: 0x001305AC
		// (set) Token: 0x06002D25 RID: 11557 RVA: 0x001323B9 File Offset: 0x001305B9
		public string GroupTableName
		{
			get
			{
				return this.o___.OO_..TableName;
			}
			set
			{
				this.oOOo0_OO_O.O. = value;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06002D26 RID: 11558 RVA: 0x001323C2 File Offset: 0x001305C2
		// (set) Token: 0x06002D27 RID: 11559 RVA: 0x001323CF File Offset: 0x001305CF
		public string GroupTableCaption
		{
			get
			{
				return this.o___.OO_..Caption;
			}
			set
			{
				this.o00.0. = value;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06002D28 RID: 11560 RVA: 0x001323D8 File Offset: 0x001305D8
		// (set) Token: 0x06002D29 RID: 11561 RVA: 0x001323E5 File Offset: 0x001305E5
		public string GroupTableFilter
		{
			get
			{
				return this.o___.OO_..Filter;
			}
			set
			{
				this.o0_OO_o.o0. = value;
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x001323EE File Offset: 0x001305EE
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x001323FB File Offset: 0x001305FB
		public string ExtendFilter
		{
			get
			{
				return this.o___.OO_..ExtendFilter;
			}
			set
			{
				this.o___.OO_..ExtendFilter = value;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x00132409 File Offset: 0x00130609
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x00132416 File Offset: 0x00130616
		public bool FromAll
		{
			get
			{
				return this.o___.OO_..FromAll;
			}
			set
			{
				this.o___.OO_..FromAll = value;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06002D2E RID: 11566 RVA: 0x00132424 File Offset: 0x00130624
		// (set) Token: 0x06002D2F RID: 11567 RVA: 0x00132431 File Offset: 0x00130631
		public bool GrandProportion
		{
			get
			{
				return this.o___.OO_..GrandProportion;
			}
			set
			{
				this.OOoo.OO_. = value;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x0013243A File Offset: 0x0013063A
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x00132447 File Offset: 0x00130647
		public bool FromServer
		{
			get
			{
				return this.o___.OO_..FromServer;
			}
			set
			{
				this.O_._O0_0oO. = value;
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x00132450 File Offset: 0x00130650
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x0013245D File Offset: 0x0013065D
		public bool GroupProportion
		{
			get
			{
				return this.o___.OO_..GroupProportion;
			}
			set
			{
				this.o0.O0oOOo0_O__. = value;
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x00132466 File Offset: 0x00130666
		// (set) Token: 0x06002D35 RID: 11573 RVA: 0x00132473 File Offset: 0x00130673
		public bool SamePeriodGrowth
		{
			get
			{
				return this.o___.OO_..SamePeriodGrowth;
			}
			set
			{
				this.oOOo0_OO_O.O. = value;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x0013247C File Offset: 0x0013067C
		// (set) Token: 0x06002D37 RID: 11575 RVA: 0x00132489 File Offset: 0x00130689
		public bool CircleGrowth
		{
			get
			{
				return this.o___.OO_..CircleGrowth;
			}
			set
			{
				this.oo0__.o0o0. = value;
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x00132492 File Offset: 0x00130692
		// (set) Token: 0x06002D39 RID: 11577 RVA: 0x0013249F File Offset: 0x0013069F
		public bool VerticalTotal
		{
			get
			{
				return this.o___.OO_..VerticalTotal;
			}
			set
			{
				this.o0_OO_o.o0. = value;
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x001324A8 File Offset: 0x001306A8
		// (set) Token: 0x06002D3B RID: 11579 RVA: 0x001324B5 File Offset: 0x001306B5
		public bool Subtotal
		{
			get
			{
				return this.o___.OO_..Subtotal;
			}
			set
			{
				this.OoO0o_oOo.o. = value;
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06002D3C RID: 11580 RVA: 0x001324BE File Offset: 0x001306BE
		// (set) Token: 0x06002D3D RID: 11581 RVA: 0x001324CB File Offset: 0x001306CB
		public int Decimals
		{
			get
			{
				return this.o___.OO_..Decimals;
			}
			set
			{
				this.oo.0OoO. = value;
			}
		}

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06002D3E RID: 11582 RVA: 0x001324D4 File Offset: 0x001306D4
		// (set) Token: 0x06002D3F RID: 11583 RVA: 0x00132554 File Offset: 0x00130754
		public string GroupTableGroups
		{
			get
			{
				string text = "";
				try
				{
					foreach (GroupOn a_ in this.o___.OO_..Groups)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<GroupOn> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.OOoo.OO_. = value;
			}
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002D40 RID: 11584 RVA: 0x00132560 File Offset: 0x00130760
		// (set) Token: 0x06002D41 RID: 11585 RVA: 0x001325E0 File Offset: 0x001307E0
		public string GroupTableTotals
		{
			get
			{
				string text = "";
				try
				{
					foreach (TotalOn a_ in this.o___.OO_..Totals)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<TotalOn> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.o0.O0oOOo0_O__. = value;
			}
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x001325EC File Offset: 0x001307EC
		public void Restore()
		{
			if (Operators.CompareString(this.OOoo.OO_., "", true) > 0 && Operators.CompareString(this.o0.O0oOOo0_O__., "", true) > 0)
			{
				this.o___.OO_..TableName = this.oOOo0_OO_O.O.;
				this.o___.OO_..Caption = this.o00.0.;
				this.o___.OO_..Filter = this.o0_OO_o.o0.;
				this.o___.OO_..VerticalTotal = this.o0_OO_o.o0.;
				this.o___.OO_..SamePeriodGrowth = this.oOOo0_OO_O.O.;
				this.o___.OO_..CircleGrowth = this.oo0__.o0o0.;
				this.o___.OO_..GrandProportion = this.OOoo.OO_.;
				this.o___.OO_..GroupProportion = this.o0.O0oOOo0_O__.;
				this.o___.OO_..Decimals = this.oo.0OoO.;
				this.o___.OO_..FromServer = this.O_._O0_0oO.;
				this.o___.OO_..Subtotal = this.OoO0o_oOo.o.;
				string[] array = this.OOoo.OO_..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = this.o0.O0oOOo0_O__..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string a_ in array)
				{
					GroupOn groupOn = new GroupOn();
					O__OO0__O.oO_OO0.OOoOO.(groupOn, a_, '\n');
					this.o___.OO_..Groups.Add(groupOn);
				}
				foreach (string a_2 in array2)
				{
					TotalOn totalOn = new TotalOn();
					O__OO0__O.oO_OO0.OOoOO.(totalOn, a_2, '\n');
					this.o___.OO_..Totals.Add(totalOn);
				}
			}
		}

		// Token: 0x04001203 RID: 4611
		private GroupTableBuilder <<EMPTY_NAME>>;

		// Token: 0x04001204 RID: 4612
		private string <<EMPTY_NAME>>;

		// Token: 0x04001205 RID: 4613
		private string <<EMPTY_NAME>>;

		// Token: 0x04001206 RID: 4614
		private string <<EMPTY_NAME>>;

		// Token: 0x04001207 RID: 4615
		private string <<EMPTY_NAME>>;

		// Token: 0x04001208 RID: 4616
		private string <<EMPTY_NAME>>;

		// Token: 0x04001209 RID: 4617
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400120A RID: 4618
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400120B RID: 4619
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400120C RID: 4620
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400120D RID: 4621
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400120E RID: 4622
		private int <<EMPTY_NAME>>;

		// Token: 0x0400120F RID: 4623
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001210 RID: 4624
		private bool <<EMPTY_NAME>>;
	}
}
