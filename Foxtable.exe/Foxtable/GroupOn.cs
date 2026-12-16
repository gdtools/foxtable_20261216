using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000299 RID: 665
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupOn
	{
		// Token: 0x06002189 RID: 8585 RVA: 0x000EAAA8 File Offset: 0x000E8CA8
		internal GroupOn()
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x000EAABE File Offset: 0x000E8CBE
		public GroupOn(string A_0)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
		}

		// Token: 0x0600218B RID: 8587 RVA: 0x000EAAFC File Offset: 0x000E8CFC
		public GroupOn(string A_0, string A_1)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.o__o_.__ooO. = A_1;
		}

		// Token: 0x0600218C RID: 8588 RVA: 0x000EAB4C File Offset: 0x000E8D4C
		public GroupOn(string A_0, string A_1, string A_2)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.o__o_.__ooO. = A_1;
			this.Oo0O.oO. = A_2;
		}

		// Token: 0x0600218D RID: 8589 RVA: 0x000EABA4 File Offset: 0x000E8DA4
		public GroupOn(string A_0, DateGroupEnum A_1)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O00O0000.__. = A_1;
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x000EABF4 File Offset: 0x000E8DF4
		public GroupOn(string A_0, DateGroupEnum A_1, string A_2)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O00O0000.__. = A_1;
			this.o__o_.__ooO. = A_2;
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x000EAC4C File Offset: 0x000E8E4C
		public GroupOn(string A_0, DateGroupEnum A_1, string A_2, string A_3)
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
			this.O00O0000.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O00O0000.__. = A_1;
			this.o__o_.__ooO. = A_2;
			this.Oo0O.oO. = A_3;
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x000EACAA File Offset: 0x000E8EAA
		// (set) Token: 0x06002191 RID: 8593 RVA: 0x000EACB2 File Offset: 0x000E8EB2
		public string Name
		{
			get
			{
				return this.O00O0000.__.;
			}
			set
			{
				this.O00O0000.__. = value.Trim(new char[]
				{
					'['
				}).Trim(new char[]
				{
					']'
				});
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x000EACDC File Offset: 0x000E8EDC
		// (set) Token: 0x06002193 RID: 8595 RVA: 0x000EAD51 File Offset: 0x000E8F51
		public string NewName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.o__o_.__ooO., "", true) > 0)
				{
					result = this.o__o_.__ooO.;
				}
				else if (this.O00O0000.__..IndexOf(".") > 0)
				{
					result = this.O00O0000.__..Split(new char[]
					{
						'.'
					})[1].Trim(new char[]
					{
						'[',
						']'
					});
				}
				else
				{
					result = this.O00O0000.__.;
				}
				return result;
			}
			set
			{
				this.o__o_.__ooO. = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x000EAD5C File Offset: 0x000E8F5C
		internal string SourceName
		{
			get
			{
				string result;
				if (this.O00O0000.__..IndexOf(".") > 0)
				{
					result = this.O00O0000.__..Split(new char[]
					{
						'.'
					})[1].Trim(new char[]
					{
						'[',
						']'
					});
				}
				else
				{
					result = this.O00O0000.__.;
				}
				return result;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000EADB4 File Offset: 0x000E8FB4
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x000EADBC File Offset: 0x000E8FBC
		public string NewCaption
		{
			get
			{
				return this.Oo0O.oO.;
			}
			set
			{
				this.Oo0O.oO. = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000EADC5 File Offset: 0x000E8FC5
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x000EADCD File Offset: 0x000E8FCD
		public DateGroupEnum DateGroup
		{
			get
			{
				return this.O00O0000.__.;
			}
			set
			{
				this.O00O0000.__. = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x000EADD6 File Offset: 0x000E8FD6
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x000EADDE File Offset: 0x000E8FDE
		internal bool IsValid
		{
			get
			{
				return this.o__o_.__ooO.;
			}
			set
			{
				this.o__o_.__ooO. = value;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x000EADE7 File Offset: 0x000E8FE7
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x000EADEF File Offset: 0x000E8FEF
		internal bool IsDate
		{
			get
			{
				return this.Oo0O.oO.;
			}
			set
			{
				this.Oo0O.oO. = value;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x000EADF8 File Offset: 0x000E8FF8
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x000EAE00 File Offset: 0x000E9000
		internal string Pattern
		{
			get
			{
				return this.O0O.O0_O00OOOO.;
			}
			set
			{
				this.O0O.O0_O00OOOO. = value;
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x000EAE09 File Offset: 0x000E9009
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x000EAE11 File Offset: 0x000E9011
		internal bool Vertical
		{
			get
			{
				return this.O00O0000.__.;
			}
			set
			{
				this.O00O0000.__. = value;
			}
		}

		// Token: 0x04000DFE RID: 3582
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFF RID: 3583
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E00 RID: 3584
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E01 RID: 3585
		private DateGroupEnum <<EMPTY_NAME>>;

		// Token: 0x04000E02 RID: 3586
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E03 RID: 3587
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E04 RID: 3588
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E05 RID: 3589
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E06 RID: 3590
		private bool <<EMPTY_NAME>>;
	}
}
