using System;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001BB RID: 443
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMBuddy
	{
		// Token: 0x060014AE RID: 5294 RVA: 0x000815F4 File Offset: 0x0007F7F4
		internal IMBuddy(string A_0, IPEndPoint A_1, string A_2)
		{
			this.OoO_o__oOOo.o. = A_0;
			this.OoO_o__oOOo.o. = A_1;
			this.oO0.Oo_. = A_2;
			if (this.OoO_o__oOOo.o..IndexOf(".") > 0)
			{
				this.Oo_O00_.oOO0. = this.OoO_o__oOOo.o..Substring(0, this.OoO_o__oOOo.o..IndexOf("."));
				this.OOO.__. = this.OoO_o__oOOo.o..Substring(this.OoO_o__oOOo.o..IndexOf(".") + 1);
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x00081674 File Offset: 0x0007F874
		public IMBuddy(string A_0, string A_1)
		{
			this.OO.o00_. = true;
			this.OoO_o__oOOo.o. = A_0;
			if (A_1.IndexOf(".") > 0)
			{
				this.Oo_O00_.oOO0. = A_1.Substring(0, A_1.IndexOf("."));
				this.OOO.__. = A_1.Substring(A_1.IndexOf(".") + 1);
				return;
			}
			this.Oo_O00_.oOO0. = "微信用户";
			this.OOO.__. = A_1;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000816E7 File Offset: 0x0007F8E7
		public bool FromWeChat
		{
			get
			{
				return this.OO.o00_.;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x000816F0 File Offset: 0x0007F8F0
		public string WeID
		{
			get
			{
				string result;
				if (this.FromWeChat)
				{
					result = this.oO0.Oo_.;
				}
				else
				{
					result = "";
				}
				return result;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x00081715 File Offset: 0x0007F915
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x0008171D File Offset: 0x0007F91D
		internal IPEndPoint WanIP
		{
			get
			{
				return this.OoO_o__oOOo.o.;
			}
			set
			{
				this.OoO_o__oOOo.o. = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00081726 File Offset: 0x0007F926
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0008172E File Offset: 0x0007F92E
		internal IPEndPoint LanIP
		{
			get
			{
				return this.oO0.Oo_.;
			}
			set
			{
				this.oO0.Oo_. = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00081737 File Offset: 0x0007F937
		public string Name
		{
			get
			{
				return this.OoO_o__oOOo.o.;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x00081740 File Offset: 0x0007F940
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x00081771 File Offset: 0x0007F971
		public string SimpleName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.OOO.__., "", true) == 0)
				{
					result = this.OoO_o__oOOo.o.;
				}
				else
				{
					result = this.OOO.__.;
				}
				return result;
			}
			internal set
			{
				this.OOO.__. = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x0008177C File Offset: 0x0007F97C
		public string UserGroup
		{
			get
			{
				string result;
				if (Operators.CompareString(this.Oo_O00_.oOO0., "", true) == 0)
				{
					result = "未分组";
				}
				else
				{
					result = this.Oo_O00_.oOO0.;
				}
				return result;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x000817AC File Offset: 0x0007F9AC
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x000817BE File Offset: 0x0007F9BE
		public bool OnLine
		{
			get
			{
				return this.OoO_o__oOOo.o. != null && this.oO0OooOo.OOoO_.;
			}
			internal set
			{
				if (!value)
				{
					this.oO0OooOo.OOoO_. = false;
					this.OoO_o__oOOo.o. = null;
					this.oO0.Oo_. = null;
					this.OoO_o__oOOo.o. = 0;
					this.ooOOo__.OO. = 0;
					this.O_.0o_0_0. = 0;
					this.ooOo.ooo. = false;
					this.OOO.__. = false;
				}
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x000817FB File Offset: 0x0007F9FB
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x00081803 File Offset: 0x0007FA03
		internal DateTime LastReceiveHeartbeatTime
		{
			get
			{
				return this.oO0OooOo.OOoO_.;
			}
			set
			{
				this.oO0OooOo.OOoO_. = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0008180C File Offset: 0x0007FA0C
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x00081814 File Offset: 0x0007FA14
		internal string RandKey
		{
			get
			{
				return this.oO0.Oo_.;
			}
			set
			{
				this.oO0.Oo_. = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0008181D File Offset: 0x0007FA1D
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x00081825 File Offset: 0x0007FA25
		internal bool Ready
		{
			get
			{
				return this.oO0OooOo.OOoO_.;
			}
			set
			{
				this.oO0OooOo.OOoO_. = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x00081830 File Offset: 0x0007FA30
		public string WanIPAddress
		{
			get
			{
				string result;
				if (this.WanIP != null)
				{
					result = this.WanIP.ToString();
				}
				else
				{
					result = "None";
				}
				return result;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060014C3 RID: 5315 RVA: 0x0008185C File Offset: 0x0007FA5C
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

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00081886 File Offset: 0x0007FA86
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0008188E File Offset: 0x0007FA8E
		public object Tag
		{
			get
			{
				return this.OoO_o__oOOo.o.;
			}
			set
			{
				this.OoO_o__oOOo.o. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0008189C File Offset: 0x0007FA9C
		public bool p2p
		{
			get
			{
				return this.OoO_o__oOOo.o. > 0 && this.ooOOo__.OO. > 0;
			}
		}

		// Token: 0x0400081A RID: 2074
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400081B RID: 2075
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400081C RID: 2076
		private string <<EMPTY_NAME>>;

		// Token: 0x0400081D RID: 2077
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x0400081E RID: 2078
		internal int <<EMPTY_NAME>>;

		// Token: 0x0400081F RID: 2079
		internal int <<EMPTY_NAME>>;

		// Token: 0x04000820 RID: 2080
		internal int <<EMPTY_NAME>>;

		// Token: 0x04000821 RID: 2081
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000822 RID: 2082
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000823 RID: 2083
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000824 RID: 2084
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000825 RID: 2085
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000826 RID: 2086
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x04000827 RID: 2087
		private object <<EMPTY_NAME>>;

		// Token: 0x04000828 RID: 2088
		private string <<EMPTY_NAME>>;

		// Token: 0x04000829 RID: 2089
		private string <<EMPTY_NAME>>;

		// Token: 0x0400082A RID: 2090
		internal int <<EMPTY_NAME>>;

		// Token: 0x0400082B RID: 2091
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x0400082C RID: 2092
		private bool <<EMPTY_NAME>>;
	}
}
