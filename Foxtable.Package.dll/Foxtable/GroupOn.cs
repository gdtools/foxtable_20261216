using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000289 RID: 649
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupOn
	{
		// Token: 0x06001F64 RID: 8036 RVA: 0x000CAF0C File Offset: 0x000C910C
		internal GroupOn()
		{
			this.O00O0000.__. = DateGroupEnum.Month;
			this.o__o_.__ooO. = true;
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000CAF22 File Offset: 0x000C9122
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

		// Token: 0x06001F66 RID: 8038 RVA: 0x000CAF60 File Offset: 0x000C9160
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

		// Token: 0x06001F67 RID: 8039 RVA: 0x000CAFB0 File Offset: 0x000C91B0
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

		// Token: 0x06001F68 RID: 8040 RVA: 0x000CB008 File Offset: 0x000C9208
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

		// Token: 0x06001F69 RID: 8041 RVA: 0x000CB058 File Offset: 0x000C9258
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

		// Token: 0x06001F6A RID: 8042 RVA: 0x000CB0B0 File Offset: 0x000C92B0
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

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001F6B RID: 8043 RVA: 0x000CB10E File Offset: 0x000C930E
		// (set) Token: 0x06001F6C RID: 8044 RVA: 0x000CB116 File Offset: 0x000C9316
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

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001F6D RID: 8045 RVA: 0x000CB140 File Offset: 0x000C9340
		// (set) Token: 0x06001F6E RID: 8046 RVA: 0x000CB1B5 File Offset: 0x000C93B5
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

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06001F6F RID: 8047 RVA: 0x000CB1C0 File Offset: 0x000C93C0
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

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x000CB218 File Offset: 0x000C9418
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x000CB220 File Offset: 0x000C9420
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

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x000CB229 File Offset: 0x000C9429
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x000CB231 File Offset: 0x000C9431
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

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x000CB23A File Offset: 0x000C943A
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x000CB242 File Offset: 0x000C9442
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

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x000CB24B File Offset: 0x000C944B
		// (set) Token: 0x06001F77 RID: 8055 RVA: 0x000CB253 File Offset: 0x000C9453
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

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x000CB25C File Offset: 0x000C945C
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x000CB264 File Offset: 0x000C9464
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

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x000CB26D File Offset: 0x000C946D
		// (set) Token: 0x06001F7B RID: 8059 RVA: 0x000CB275 File Offset: 0x000C9475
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

		// Token: 0x04000D18 RID: 3352
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D19 RID: 3353
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D1A RID: 3354
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D1B RID: 3355
		private DateGroupEnum <<EMPTY_NAME>>;

		// Token: 0x04000D1C RID: 3356
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D1D RID: 3357
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D1E RID: 3358
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D1F RID: 3359
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D20 RID: 3360
		private bool <<EMPTY_NAME>>;
	}
}
