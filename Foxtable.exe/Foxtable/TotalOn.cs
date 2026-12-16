using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002A2 RID: 674
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TotalOn
	{
		// Token: 0x06002257 RID: 8791 RVA: 0x000F66B2 File Offset: 0x000F48B2
		public TotalOn()
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000F66CC File Offset: 0x000F48CC
		public TotalOn(string A_0)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000F6718 File Offset: 0x000F4918
		public TotalOn(string A_0, string A_1)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.oo.0oo0__. = A_1;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000F676C File Offset: 0x000F496C
		public TotalOn(string A_0, string A_1, string A_2)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.oo.0oo0__. = A_1;
			this.oo_O0_Oo.o_o_. = A_2;
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000F67C8 File Offset: 0x000F49C8
		public TotalOn(string A_0, AggregateEnum A_1)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O_0__Ooo0.__. = A_1;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000F681C File Offset: 0x000F4A1C
		public TotalOn(string A_0, AggregateEnum A_1, string A_2)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O_0__Ooo0.__. = A_1;
			this.oo.0oo0__. = A_2;
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000F6878 File Offset: 0x000F4A78
		public TotalOn(string A_0, AggregateEnum A_1, string A_2, string A_3)
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
			this.O_0__Ooo0.__. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.O_0__Ooo0.__. = A_1;
			this.oo.0oo0__. = A_2;
			this.oo_O0_Oo.o_o_. = A_3;
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000F68DA File Offset: 0x000F4ADA
		// (set) Token: 0x0600225F RID: 8799 RVA: 0x000F68E2 File Offset: 0x000F4AE2
		public string Name
		{
			get
			{
				return this.O_0__Ooo0.__.;
			}
			set
			{
				this.O_0__Ooo0.__. = value.Trim(new char[]
				{
					'['
				}).Trim(new char[]
				{
					']'
				});
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x000F690C File Offset: 0x000F4B0C
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x000F6981 File Offset: 0x000F4B81
		public string NewName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.oo.0oo0__., "", true) > 0)
				{
					result = this.oo.0oo0__.;
				}
				else if (this.O_0__Ooo0.__..IndexOf(".") > 0)
				{
					result = this.O_0__Ooo0.__..Split(new char[]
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
					result = this.O_0__Ooo0.__.;
				}
				return result;
			}
			set
			{
				this.oo.0oo0__. = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x000F698A File Offset: 0x000F4B8A
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x000F6992 File Offset: 0x000F4B92
		public string NewCaption
		{
			get
			{
				return this.oo_O0_Oo.o_o_.;
			}
			set
			{
				this.oo_O0_Oo.o_o_. = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x000F699B File Offset: 0x000F4B9B
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x000F69A3 File Offset: 0x000F4BA3
		public AggregateEnum Aggregate
		{
			get
			{
				return this.O_0__Ooo0.__.;
			}
			set
			{
				this.O_0__Ooo0.__. = value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x000F69AC File Offset: 0x000F4BAC
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x000F69B4 File Offset: 0x000F4BB4
		public bool upto
		{
			get
			{
				return this.O00o0oo.OooO_O.;
			}
			set
			{
				this.O00o0oo.OooO_O. = value;
			}
		}

		// Token: 0x04000E44 RID: 3652
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E45 RID: 3653
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E46 RID: 3654
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E47 RID: 3655
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04000E48 RID: 3656
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E49 RID: 3657
		internal int <<EMPTY_NAME>>;

		// Token: 0x04000E4A RID: 3658
		internal double <<EMPTY_NAME>>;

		// Token: 0x04000E4B RID: 3659
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E4C RID: 3660
		internal List<string> <<EMPTY_NAME>>;
	}
}
