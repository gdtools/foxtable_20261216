using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000292 RID: 658
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossTotalOn
	{
		// Token: 0x0600211A RID: 8474 RVA: 0x000E9569 File Offset: 0x000E7769
		internal CrossTotalOn(bool A_0 = false)
		{
			this.oo0o0.OoO. = AggregateEnum.Sum;
			this.oo0o0.OoO. = A_0;
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000E957F File Offset: 0x000E777F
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

		// Token: 0x0600211C RID: 8476 RVA: 0x000E95BC File Offset: 0x000E77BC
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

		// Token: 0x0600211D RID: 8477 RVA: 0x000E960C File Offset: 0x000E780C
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

		// Token: 0x0600211E RID: 8478 RVA: 0x000E965C File Offset: 0x000E785C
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

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x000E96B3 File Offset: 0x000E78B3
		// (set) Token: 0x06002120 RID: 8480 RVA: 0x000E96BB File Offset: 0x000E78BB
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

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x000E96E4 File Offset: 0x000E78E4
		// (set) Token: 0x06002122 RID: 8482 RVA: 0x000E975B File Offset: 0x000E795B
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

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002123 RID: 8483 RVA: 0x000E9764 File Offset: 0x000E7964
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x000E976C File Offset: 0x000E796C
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

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002125 RID: 8485 RVA: 0x000E9775 File Offset: 0x000E7975
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x000E977D File Offset: 0x000E797D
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

		// Token: 0x04000DDC RID: 3548
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DDD RID: 3549
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DDE RID: 3550
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04000DDF RID: 3551
		private bool <<EMPTY_NAME>>;
	}
}
