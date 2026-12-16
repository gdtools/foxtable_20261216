using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000292 RID: 658
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TotalOn
	{
		// Token: 0x06002032 RID: 8242 RVA: 0x000D6B16 File Offset: 0x000D4D16
		public TotalOn()
		{
			this.O_0__Ooo0.__. = AggregateEnum.Sum;
			this.O00o0oo.OooO_O. = new List<string>();
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000D6B30 File Offset: 0x000D4D30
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

		// Token: 0x06002034 RID: 8244 RVA: 0x000D6B7C File Offset: 0x000D4D7C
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

		// Token: 0x06002035 RID: 8245 RVA: 0x000D6BD0 File Offset: 0x000D4DD0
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

		// Token: 0x06002036 RID: 8246 RVA: 0x000D6C2C File Offset: 0x000D4E2C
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

		// Token: 0x06002037 RID: 8247 RVA: 0x000D6C80 File Offset: 0x000D4E80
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

		// Token: 0x06002038 RID: 8248 RVA: 0x000D6CDC File Offset: 0x000D4EDC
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

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x000D6D3E File Offset: 0x000D4F3E
		// (set) Token: 0x0600203A RID: 8250 RVA: 0x000D6D46 File Offset: 0x000D4F46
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

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x000D6D70 File Offset: 0x000D4F70
		// (set) Token: 0x0600203C RID: 8252 RVA: 0x000D6DE5 File Offset: 0x000D4FE5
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

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x000D6DEE File Offset: 0x000D4FEE
		// (set) Token: 0x0600203E RID: 8254 RVA: 0x000D6DF6 File Offset: 0x000D4FF6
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

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x000D6DFF File Offset: 0x000D4FFF
		// (set) Token: 0x06002040 RID: 8256 RVA: 0x000D6E07 File Offset: 0x000D5007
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

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x000D6E10 File Offset: 0x000D5010
		// (set) Token: 0x06002042 RID: 8258 RVA: 0x000D6E18 File Offset: 0x000D5018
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

		// Token: 0x04000D5E RID: 3422
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D5F RID: 3423
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D60 RID: 3424
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D61 RID: 3425
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04000D62 RID: 3426
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D63 RID: 3427
		internal int <<EMPTY_NAME>>;

		// Token: 0x04000D64 RID: 3428
		internal double <<EMPTY_NAME>>;

		// Token: 0x04000D65 RID: 3429
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000D66 RID: 3430
		internal List<string> <<EMPTY_NAME>>;
	}
}
