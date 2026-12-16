using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x020002EF RID: 751
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class IMUser
	{
		// Token: 0x0600294C RID: 10572 RVA: 0x0012AD5B File Offset: 0x00128F5B
		internal IMUser(string A_0, IPEndPoint A_1)
		{
			this.OO0.0o. = new List<string>();
			this.oO_o0O.0__OO. = o00O_O.oo0.0o0_0.(4);
			this.OO0.0o. = A_0;
			this.OO0.0o. = A_1;
			this.OO0.0o. = DateTime.Now;
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600294D RID: 10573 RVA: 0x0012AD93 File Offset: 0x00128F93
		internal IPEndPoint WanIP
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600294E RID: 10574 RVA: 0x0012AD9B File Offset: 0x00128F9B
		// (set) Token: 0x0600294F RID: 10575 RVA: 0x0012ADA3 File Offset: 0x00128FA3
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

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002950 RID: 10576 RVA: 0x0012ADAC File Offset: 0x00128FAC
		// (set) Token: 0x06002951 RID: 10577 RVA: 0x0012ADB4 File Offset: 0x00128FB4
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

		/// <summary>
		/// 用户名
		/// </summary>
		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002952 RID: 10578 RVA: 0x0012ADBD File Offset: 0x00128FBD
		public string Name
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002953 RID: 10579 RVA: 0x0012ADC5 File Offset: 0x00128FC5
		internal List<string> Buddies
		{
			get
			{
				return this.OO0.0o.;
			}
		}

		/// <summary>
		/// 用户的广域网IP
		/// </summary>
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002954 RID: 10580 RVA: 0x0012ADCD File Offset: 0x00128FCD
		public string WanIPAddress
		{
			get
			{
				return this.WanIP.ToString();
			}
		}

		/// <summary>
		/// 用户的局域网IP
		/// </summary>
		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002955 RID: 10581 RVA: 0x0012ADDC File Offset: 0x00128FDC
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

		/// <summary>
		/// 返回或设置用户附加信息
		/// </summary>
		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06002956 RID: 10582 RVA: 0x0012AE06 File Offset: 0x00129006
		// (set) Token: 0x06002957 RID: 10583 RVA: 0x0012AE0E File Offset: 0x0012900E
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

		// Token: 0x04001111 RID: 4369
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04001112 RID: 4370
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001113 RID: 4371
		private string <<EMPTY_NAME>>;

		// Token: 0x04001114 RID: 4372
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001115 RID: 4373
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04001116 RID: 4374
		private object <<EMPTY_NAME>>;

		// Token: 0x04001117 RID: 4375
		internal string <<EMPTY_NAME>>;
	}
}
