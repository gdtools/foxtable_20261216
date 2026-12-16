using System;
using System.ComponentModel;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C8 RID: 456
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class IMBuddy
	{
		// Token: 0x060015FD RID: 5629 RVA: 0x00099A1C File Offset: 0x00097C1C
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

		// Token: 0x060015FE RID: 5630 RVA: 0x00099A9C File Offset: 0x00097C9C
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

		/// <summary>
		/// 是否是微信用户
		/// </summary>
		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060015FF RID: 5631 RVA: 0x00099B0F File Offset: 0x00097D0F
		public bool FromWeChat
		{
			get
			{
				return this.OO.o00_.;
			}
		}

		/// <summary>
		/// 如果是微信用户，可通过此属性获得用户的微信ID
		/// </summary>
		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x00099B18 File Offset: 0x00097D18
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

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001601 RID: 5633 RVA: 0x00099B3D File Offset: 0x00097D3D
		// (set) Token: 0x06001602 RID: 5634 RVA: 0x00099B45 File Offset: 0x00097D45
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

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001603 RID: 5635 RVA: 0x00099B4E File Offset: 0x00097D4E
		// (set) Token: 0x06001604 RID: 5636 RVA: 0x00099B56 File Offset: 0x00097D56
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

		/// <summary>
		/// 字符型,返回好友名称,含分组名
		/// </summary>
		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001605 RID: 5637 RVA: 0x00099B5F File Offset: 0x00097D5F
		public string Name
		{
			get
			{
				return this.OoO_o__oOOo.o.;
			}
		}

		/// <summary>
		/// 字符型,返回好友名称,不含分组名
		/// </summary>
		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00099B68 File Offset: 0x00097D68
		// (set) Token: 0x06001607 RID: 5639 RVA: 0x00099B99 File Offset: 0x00097D99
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

		/// <summary>
		/// 字符型，返回好友分组
		/// </summary>
		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x00099BA4 File Offset: 0x00097DA4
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

		/// <summary>
		/// 逻辑型，用于判断好友是否在线
		/// </summary>
		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00099BD4 File Offset: 0x00097DD4
		// (set) Token: 0x0600160A RID: 5642 RVA: 0x00099BE6 File Offset: 0x00097DE6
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

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x00099C23 File Offset: 0x00097E23
		// (set) Token: 0x0600160C RID: 5644 RVA: 0x00099C2B File Offset: 0x00097E2B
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

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x00099C34 File Offset: 0x00097E34
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00099C3C File Offset: 0x00097E3C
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

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00099C45 File Offset: 0x00097E45
		// (set) Token: 0x06001610 RID: 5648 RVA: 0x00099C4D File Offset: 0x00097E4D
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

		/// <summary>
		/// 好友广域网IP地址
		/// </summary>
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x00099C58 File Offset: 0x00097E58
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

		/// <summary>
		/// 好友局域网IP地址
		/// </summary>
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x00099C84 File Offset: 0x00097E84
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
		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x00099CAE File Offset: 0x00097EAE
		// (set) Token: 0x06001614 RID: 5652 RVA: 0x00099CB6 File Offset: 0x00097EB6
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

		/// <summary>
		/// 逻辑型，用于判断是否已经穿透对方NAT
		/// </summary>
		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x00099CC4 File Offset: 0x00097EC4
		public bool p2p
		{
			get
			{
				return this.OoO_o__oOOo.o. > 0 && this.ooOOo__.OO. > 0;
			}
		}

		// Token: 0x040008A7 RID: 2215
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040008A8 RID: 2216
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040008A9 RID: 2217
		private string <<EMPTY_NAME>>;

		// Token: 0x040008AA RID: 2218
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008AB RID: 2219
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008AC RID: 2220
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008AD RID: 2221
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008AE RID: 2222
		internal string <<EMPTY_NAME>>;

		// Token: 0x040008AF RID: 2223
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008B0 RID: 2224
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008B1 RID: 2225
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008B2 RID: 2226
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008B3 RID: 2227
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x040008B4 RID: 2228
		private object <<EMPTY_NAME>>;

		// Token: 0x040008B5 RID: 2229
		private string <<EMPTY_NAME>>;

		// Token: 0x040008B6 RID: 2230
		private string <<EMPTY_NAME>>;

		// Token: 0x040008B7 RID: 2231
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008B8 RID: 2232
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x040008B9 RID: 2233
		private bool <<EMPTY_NAME>>;
	}
}
