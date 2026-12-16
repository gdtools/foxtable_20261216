using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 用户
	/// </summary>
	// Token: 0x02000262 RID: 610
	[o_00__("0609")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class UserInfo
	{
		// Token: 0x06001CE1 RID: 7393 RVA: 0x000C6D43 File Offset: 0x000C4F43
		public UserInfo()
		{
			this.o.O0O_Oo. = new Dictionary<string, object>();
		}

		/// <summary>
		/// 用户名
		/// </summary>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x000C6D56 File Offset: 0x000C4F56
		// (set) Token: 0x06001CE3 RID: 7395 RVA: 0x000C6D5E File Offset: 0x000C4F5E
		public string Name
		{
			get
			{
				return this.o.O0O_Oo.;
			}
			internal set
			{
				if (OO_00oOO.User != this)
				{
					this.o.O0O_Oo. = value;
				}
			}
		}

		/// <summary>
		/// 用户分组
		/// </summary>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x000C6D6F File Offset: 0x000C4F6F
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x000C6D77 File Offset: 0x000C4F77
		public string Group
		{
			get
			{
				return this.o._0oo00_O0O_.;
			}
			internal set
			{
				if (OO_00oOO.User != this)
				{
					this.o._0oo00_O0O_. = value;
				}
			}
		}

		/// <summary>
		/// 用户类型
		/// </summary>
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x000C6D88 File Offset: 0x000C4F88
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x000C6D90 File Offset: 0x000C4F90
		public UserTypeEnum Type
		{
			get
			{
				return this.o.O0O_Oo.;
			}
			internal set
			{
				if (OO_00oOO.User != this)
				{
					this.o.O0O_Oo. = value;
				}
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x000C6DA1 File Offset: 0x000C4FA1
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x000C6DA9 File Offset: 0x000C4FA9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Tag
		{
			get
			{
				return this.O0o_oo.O_.;
			}
			set
			{
				if (OO_00oOO.User != this)
				{
					this.O0o_oo.O_. = value;
				}
			}
		}

		/// <summary>
		/// 用户角色
		/// </summary>
		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x000C6DBA File Offset: 0x000C4FBA
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x000C6DC2 File Offset: 0x000C4FC2
		public string Roles
		{
			get
			{
				return this.O_o_o00oo._Ooo.;
			}
			internal set
			{
				if (OO_00oOO.User != this)
				{
					this.O_o_o00oo._Ooo. = value;
				}
			}
		}

		/// <summary>
		/// 是否是默认用户
		/// </summary>
		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x000C6DD3 File Offset: 0x000C4FD3
		// (set) Token: 0x06001CED RID: 7405 RVA: 0x000C6DDB File Offset: 0x000C4FDB
		public bool Default
		{
			get
			{
				return this.o.O0O_Oo.;
			}
			internal set
			{
				this.o.O0O_Oo. = value;
			}
		}

		/// <summary>
		/// 扩展用户属性集合
		/// </summary>
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x000C6DE4 File Offset: 0x000C4FE4
		public Dictionary<string, object> ExtendedValues
		{
			get
			{
				return this.o.O0O_Oo.;
			}
		}

		/// <summary>
		/// 判断用户是否具备某个角色
		/// </summary>
		/// <param name="Role">角色名</param>
		// Token: 0x06001CEF RID: 7407 RVA: 0x000C6DEC File Offset: 0x000C4FEC
		public bool IsRole(string Role)
		{
			bool result;
			if (Operators.CompareString(this.Roles, "", true) == 0)
			{
				result = false;
			}
			else
			{
				string[] array = this.Roles.Split(new char[]
				{
					','
				});
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(array[i], Role, true) == 0)
					{
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x000C6E4C File Offset: 0x000C504C
		// (set) Token: 0x06001CF1 RID: 7409 RVA: 0x000C6E54 File Offset: 0x000C5054
		internal string Password
		{
			get
			{
				return this.o_o_._0O_.;
			}
			set
			{
				this.o_o_._0O_. = value;
			}
		}

		// Token: 0x04000C4A RID: 3146
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C4B RID: 3147
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C4C RID: 3148
		private UserTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000C4D RID: 3149
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C4E RID: 3150
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C4F RID: 3151
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C50 RID: 3152
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C51 RID: 3153
		private Dictionary<string, object> <<EMPTY_NAME>>;
	}
}
