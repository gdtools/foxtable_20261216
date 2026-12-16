using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001B0 RID: 432
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_MessageEventargs
	{
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x00080F2B File Offset: 0x0007F12B
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x00080F33 File Offset: 0x0007F133
		public DateTime SendTime { get; set; }

		// Token: 0x06001466 RID: 5222 RVA: 0x00080F3C File Offset: 0x0007F13C
		public Client_MessageEventargs(IMClient A_0, string A_1, string A_2)
		{
			this.SendTime = DateTime.MinValue;
			this.O.Oo_O0O0O_. = A_1;
			this.oo.__oO__O0oo. = A_2;
			this.O.Oo_O0O0O_. = A_0;
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06001467 RID: 5223 RVA: 0x00080F64 File Offset: 0x0007F164
		public string UserName
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x00080F6C File Offset: 0x0007F16C
		public string Message
		{
			get
			{
				return this.oo.__oO__O0oo.;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001469 RID: 5225 RVA: 0x00080F74 File Offset: 0x0007F174
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		// Token: 0x040007E9 RID: 2025
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007EA RID: 2026
		private string <<EMPTY_NAME>>;

		// Token: 0x040007EB RID: 2027
		private string <<EMPTY_NAME>>;

		// Token: 0x040007EC RID: 2028
		[CompilerGenerated]
		private DateTime <<EMPTY_NAME>>;
	}
}
