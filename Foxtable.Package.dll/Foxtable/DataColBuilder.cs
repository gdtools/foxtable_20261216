using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000283 RID: 643
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataColBuilder
	{
		// Token: 0x06001F02 RID: 7938 RVA: 0x000C9BEA File Offset: 0x000C7DEA
		public DataColBuilder(string A_0, Type A_1)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x000C9C1E File Offset: 0x000C7E1E
		public DataColBuilder(string A_0, Type A_1, string A_2)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.O_.OOo_. = A_2;
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x000C9C5C File Offset: 0x000C7E5C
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

		// Token: 0x06001F05 RID: 7941 RVA: 0x000C9CAA File Offset: 0x000C7EAA
		public DataColBuilder(string A_0, Type A_1, int A_2)
		{
			this.OO._oOO0_OO. = 32;
			this.OO00_._o0O_0. = "";
			this.O_.OOo_. = "";
			this.OO._oOO0_OO. = A_0;
			this.OO._oOO0_OO. = A_1;
			this.OO._oOO0_OO. = A_2;
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x000C9CE8 File Offset: 0x000C7EE8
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

		// Token: 0x06001F07 RID: 7943 RVA: 0x000C9D38 File Offset: 0x000C7F38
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

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x000C9D8E File Offset: 0x000C7F8E
		// (set) Token: 0x06001F09 RID: 7945 RVA: 0x000C9D96 File Offset: 0x000C7F96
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

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x000C9D9F File Offset: 0x000C7F9F
		// (set) Token: 0x06001F0B RID: 7947 RVA: 0x000C9DA7 File Offset: 0x000C7FA7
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

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x000C9DB0 File Offset: 0x000C7FB0
		// (set) Token: 0x06001F0D RID: 7949 RVA: 0x000C9DB8 File Offset: 0x000C7FB8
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

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x000C9DC1 File Offset: 0x000C7FC1
		// (set) Token: 0x06001F0F RID: 7951 RVA: 0x000C9DC9 File Offset: 0x000C7FC9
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

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x000C9DD2 File Offset: 0x000C7FD2
		// (set) Token: 0x06001F11 RID: 7953 RVA: 0x000C9DDA File Offset: 0x000C7FDA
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

		// Token: 0x04000CFA RID: 3322
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CFB RID: 3323
		private Type <<EMPTY_NAME>>;

		// Token: 0x04000CFC RID: 3324
		private int <<EMPTY_NAME>>;

		// Token: 0x04000CFD RID: 3325
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CFE RID: 3326
		private string <<EMPTY_NAME>>;
	}
}
