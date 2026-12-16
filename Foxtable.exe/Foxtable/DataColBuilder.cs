using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000293 RID: 659
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColBuilder
	{
		// Token: 0x06002127 RID: 8487 RVA: 0x000E9786 File Offset: 0x000E7986
		public DataColBuilder(string A_0, Type A_1)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x000E97BA File Offset: 0x000E79BA
		public DataColBuilder(string A_0, Type A_1, string A_2)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.O_.OOo_. = A_2;
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x000E97F8 File Offset: 0x000E79F8
		public DataColBuilder(string A_0, Type A_1, string A_2, string A_3)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.O_.OOo_. = A_2;
			this.OO00_._o0O_0. = A_3;
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x000E9846 File Offset: 0x000E7A46
		public DataColBuilder(string A_0, Type A_1, int A_2)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.OO._oOO0_OO. = A_2;
		}

		// Token: 0x0600212B RID: 8491 RVA: 0x000E9884 File Offset: 0x000E7A84
		public DataColBuilder(string A_0, Type A_1, int A_2, string A_3)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.OO._oOO0_OO. = A_2;
			this.O_.OOo_. = A_3;
		}

		// Token: 0x0600212C RID: 8492 RVA: 0x000E98D4 File Offset: 0x000E7AD4
		public DataColBuilder(string A_0, Type A_1, int A_2, string A_3, string A_4)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.OO._oOO0_OO. = A_2;
			this.O_.OOo_. = A_3;
			this.OO00_._o0O_0. = A_4;
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600212D RID: 8493 RVA: 0x000E992A File Offset: 0x000E7B2A
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x000E9932 File Offset: 0x000E7B32
		public string Name
		{
			get
			{
				return this.OO._oOO0_OO.;
			}
			set
			{
				this.OO._oOO0_OO. = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600212F RID: 8495 RVA: 0x000E993B File Offset: 0x000E7B3B
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x000E9943 File Offset: 0x000E7B43
		public Type Type
		{
			get
			{
				return this.OO._oOO0_OO.;
			}
			set
			{
				this.OO._oOO0_OO. = value;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x000E994C File Offset: 0x000E7B4C
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x000E9954 File Offset: 0x000E7B54
		public string Caption
		{
			get
			{
				return this.OO00_._o0O_0.;
			}
			set
			{
				this.OO00_._o0O_0. = value;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06002133 RID: 8499 RVA: 0x000E995D File Offset: 0x000E7B5D
		// (set) Token: 0x06002134 RID: 8500 RVA: 0x000E9965 File Offset: 0x000E7B65
		public int Maxlength
		{
			get
			{
				return this.OO._oOO0_OO.;
			}
			set
			{
				this.OO._oOO0_OO. = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x000E996E File Offset: 0x000E7B6E
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x000E9976 File Offset: 0x000E7B76
		public string Expression
		{
			get
			{
				return this.O_.OOo_.;
			}
			set
			{
				this.O_.OOo_. = value;
			}
		}

		// Token: 0x04000DE0 RID: 3552
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DE1 RID: 3553
		private Type <<EMPTY_NAME>>;

		// Token: 0x04000DE2 RID: 3554
		private int <<EMPTY_NAME>>;

		// Token: 0x04000DE3 RID: 3555
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DE4 RID: 3556
		private string <<EMPTY_NAME>>;
	}
}
