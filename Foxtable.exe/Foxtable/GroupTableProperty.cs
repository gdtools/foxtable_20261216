using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000337 RID: 823
	internal class GroupTableProperty
	{
		// Token: 0x06002F42 RID: 12098 RVA: 0x00151886 File Offset: 0x0014FA86
		public GroupTableProperty(GroupTableBuilder A_0)
		{
			this.oo.0OoO. = 4;
			this.o___.OO_. = A_0;
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06002F43 RID: 12099 RVA: 0x0015189C File Offset: 0x0014FA9C
		// (set) Token: 0x06002F44 RID: 12100 RVA: 0x001518A9 File Offset: 0x0014FAA9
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

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x001518B2 File Offset: 0x0014FAB2
		// (set) Token: 0x06002F46 RID: 12102 RVA: 0x001518BF File Offset: 0x0014FABF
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

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x001518C8 File Offset: 0x0014FAC8
		// (set) Token: 0x06002F48 RID: 12104 RVA: 0x001518D5 File Offset: 0x0014FAD5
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

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x001518DE File Offset: 0x0014FADE
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x001518EB File Offset: 0x0014FAEB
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

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x001518F9 File Offset: 0x0014FAF9
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x00151906 File Offset: 0x0014FB06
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

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x00151914 File Offset: 0x0014FB14
		// (set) Token: 0x06002F4E RID: 12110 RVA: 0x00151921 File Offset: 0x0014FB21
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

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06002F4F RID: 12111 RVA: 0x0015192A File Offset: 0x0014FB2A
		// (set) Token: 0x06002F50 RID: 12112 RVA: 0x00151937 File Offset: 0x0014FB37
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

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06002F51 RID: 12113 RVA: 0x00151940 File Offset: 0x0014FB40
		// (set) Token: 0x06002F52 RID: 12114 RVA: 0x0015194D File Offset: 0x0014FB4D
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

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06002F53 RID: 12115 RVA: 0x00151956 File Offset: 0x0014FB56
		// (set) Token: 0x06002F54 RID: 12116 RVA: 0x00151963 File Offset: 0x0014FB63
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

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x0015196C File Offset: 0x0014FB6C
		// (set) Token: 0x06002F56 RID: 12118 RVA: 0x00151979 File Offset: 0x0014FB79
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

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06002F57 RID: 12119 RVA: 0x00151982 File Offset: 0x0014FB82
		// (set) Token: 0x06002F58 RID: 12120 RVA: 0x0015198F File Offset: 0x0014FB8F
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

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06002F59 RID: 12121 RVA: 0x00151998 File Offset: 0x0014FB98
		// (set) Token: 0x06002F5A RID: 12122 RVA: 0x001519A5 File Offset: 0x0014FBA5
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

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x001519AE File Offset: 0x0014FBAE
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x001519BB File Offset: 0x0014FBBB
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

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x001519C4 File Offset: 0x0014FBC4
		// (set) Token: 0x06002F5E RID: 12126 RVA: 0x00151A44 File Offset: 0x0014FC44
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

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x00151A50 File Offset: 0x0014FC50
		// (set) Token: 0x06002F60 RID: 12128 RVA: 0x00151AD0 File Offset: 0x0014FCD0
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

		// Token: 0x06002F61 RID: 12129 RVA: 0x00151ADC File Offset: 0x0014FCDC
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

		// Token: 0x040012D3 RID: 4819
		private GroupTableBuilder <<EMPTY_NAME>>;

		// Token: 0x040012D4 RID: 4820
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D5 RID: 4821
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D6 RID: 4822
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D7 RID: 4823
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D8 RID: 4824
		private string <<EMPTY_NAME>>;

		// Token: 0x040012D9 RID: 4825
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012DA RID: 4826
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012DB RID: 4827
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012DC RID: 4828
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012DD RID: 4829
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012DE RID: 4830
		private int <<EMPTY_NAME>>;

		// Token: 0x040012DF RID: 4831
		private bool <<EMPTY_NAME>>;

		// Token: 0x040012E0 RID: 4832
		private bool <<EMPTY_NAME>>;
	}
}
