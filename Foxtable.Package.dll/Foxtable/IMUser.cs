using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020002E0 RID: 736
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMUser
	{
		// Token: 0x0600272D RID: 10029 RVA: 0x0010B8B7 File Offset: 0x00109AB7
		internal IMUser(string A_0, IPEndPoint A_1)
		{
			this.OO0.0o. = new List<string>();
			this.oO_o0O.0__OO. = o00O_O.oo0.0o0_0.(4);
			this.OO0.0o. = A_0;
			this.OO0.0o. = A_1;
			this.OO0.0o. = DateTime.Now;
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x0010B8EF File Offset: 0x00109AEF
		internal IPEndPoint WanIP
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600272F RID: 10031 RVA: 0x0010B8F7 File Offset: 0x00109AF7
		// (set) Token: 0x06002730 RID: 10032 RVA: 0x0010B8FF File Offset: 0x00109AFF
		internal IPEndPoint LanIP
		{
			get
			{
				return this.oO_o0O.0__OO.;
			}
			set
			{
				this.oO_o0O.0__OO. = value;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06002731 RID: 10033 RVA: 0x0010B908 File Offset: 0x00109B08
		// (set) Token: 0x06002732 RID: 10034 RVA: 0x0010B910 File Offset: 0x00109B10
		internal DateTime LastHeartbeatTime
		{
			get
			{
				return this.OO0.0o.;
			}
			set
			{
				this.OO0.0o. = value;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x0010B919 File Offset: 0x00109B19
		public string Name
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x0010B921 File Offset: 0x00109B21
		internal List<string> Buddies
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x0010B929 File Offset: 0x00109B29
		public string WanIPAddress
		{
			get
			{
				return this.WanIP.ToString();
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x0010B938 File Offset: 0x00109B38
		public string LanIPAddress
		{
			get
			{
				string result;
				if (this.LanIP != null)
				{
					result = this.LanIP.ToString();
				}
				else
				{
					result = "None";
				}
				return result;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002737 RID: 10039 RVA: 0x0010B962 File Offset: 0x00109B62
		// (set) Token: 0x06002738 RID: 10040 RVA: 0x0010B96A File Offset: 0x00109B6A
		public object Tag
		{
			get
			{
				return this.OO0.0o.;
			}
			set
			{
				this.OO0.0o. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x04001041 RID: 4161
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04001042 RID: 4162
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001043 RID: 4163
		private string <<EMPTY_NAME>>;

		// Token: 0x04001044 RID: 4164
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001045 RID: 4165
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04001046 RID: 4166
		private object <<EMPTY_NAME>>;

		// Token: 0x04001047 RID: 4167
		internal string <<EMPTY_NAME>>;
	}
}
