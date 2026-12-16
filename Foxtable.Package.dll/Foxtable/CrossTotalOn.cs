using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000282 RID: 642
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossTotalOn
	{
		// Token: 0x06001EF5 RID: 7925 RVA: 0x000C99CD File Offset: 0x000C7BCD
		internal CrossTotalOn(bool A_0 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0;
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x000C99E3 File Offset: 0x000C7BE3
		public CrossTotalOn(string A_0, bool A_1 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.oo0o0.OoO. = A_1;
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x000C9A20 File Offset: 0x000C7C20
		public CrossTotalOn(string A_0, string A_1, bool A_2 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.OO._0_O_O_o0. = A_1;
			this.oo0o0.OoO. = A_2;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x000C9A70 File Offset: 0x000C7C70
		public CrossTotalOn(string A_0, AggregateEnum A_1, bool A_2 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.oo0o0.OoO. = A_1;
			this.oo0o0.OoO. = A_2;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x000C9AC0 File Offset: 0x000C7CC0
		public CrossTotalOn(string A_0, AggregateEnum A_1, string A_2, bool A_3 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0.Trim(new char[]
			{
				'['
			}).Trim(new char[]
			{
				']'
			});
			this.oo0o0.OoO. = A_1;
			this.OO._0_O_O_o0. = A_2;
			this.oo0o0.OoO. = A_3;
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000C9B17 File Offset: 0x000C7D17
		// (set) Token: 0x06001EFB RID: 7931 RVA: 0x000C9B1F File Offset: 0x000C7D1F
		public string Name
		{
			get
			{
				return this.oo0o0.OoO.;
			}
			set
			{
				this.oo0o0.OoO. = value.Trim(new char[]
				{
					'['
				}).Trim(new char[]
				{
					']'
				});
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001EFC RID: 7932 RVA: 0x000C9B48 File Offset: 0x000C7D48
		// (set) Token: 0x06001EFD RID: 7933 RVA: 0x000C9BBF File Offset: 0x000C7DBF
		public string Caption
		{
			get
			{
				string result;
				if (Operators.CompareString(this.OO._0_O_O_o0., "", true) > 0)
				{
					result = this.OO._0_O_O_o0.;
				}
				else if (this.oo0o0.OoO..StartsWith("{") && this.oo0o0.OoO..IndexOf("}.") > 0)
				{
					result = this.oo0o0.OoO..Substring(this.oo0o0.OoO..IndexOf("}.") + 2);
				}
				else
				{
					result = this.oo0o0.OoO.;
				}
				return result;
			}
			set
			{
				this.OO._0_O_O_o0. = value;
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001EFE RID: 7934 RVA: 0x000C9BC8 File Offset: 0x000C7DC8
		// (set) Token: 0x06001EFF RID: 7935 RVA: 0x000C9BD0 File Offset: 0x000C7DD0
		public AggregateEnum Aggregate
		{
			get
			{
				return this.oo0o0.OoO.;
			}
			set
			{
				this.oo0o0.OoO. = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001F00 RID: 7936 RVA: 0x000C9BD9 File Offset: 0x000C7DD9
		// (set) Token: 0x06001F01 RID: 7937 RVA: 0x000C9BE1 File Offset: 0x000C7DE1
		public bool upto
		{
			get
			{
				return this.oo0o0.OoO.;
			}
			set
			{
				this.oo0o0.OoO. = value;
			}
		}

		// Token: 0x04000CF6 RID: 3318
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CF7 RID: 3319
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CF8 RID: 3320
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04000CF9 RID: 3321
		private bool <<EMPTY_NAME>>;
	}
}
