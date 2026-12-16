using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000255 RID: 597
	[o_00__("0609")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class UserInfo
	{
		// Token: 0x06001B92 RID: 7058 RVA: 0x000AE91B File Offset: 0x000ACB1B
		public UserInfo()
		{
			this.o.O0O_Oo. = new Dictionary<string, object>();
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000AE92E File Offset: 0x000ACB2E
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x000AE936 File Offset: 0x000ACB36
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

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000AE947 File Offset: 0x000ACB47
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x000AE94F File Offset: 0x000ACB4F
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

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000AE960 File Offset: 0x000ACB60
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x000AE968 File Offset: 0x000ACB68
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

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x000AE979 File Offset: 0x000ACB79
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000AE981 File Offset: 0x000ACB81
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

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000AE992 File Offset: 0x000ACB92
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x000AE99A File Offset: 0x000ACB9A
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

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x000AE9AB File Offset: 0x000ACBAB
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x000AE9B3 File Offset: 0x000ACBB3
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

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x000AE9BC File Offset: 0x000ACBBC
		public Dictionary<string, object> ExtendedValues
		{
			get
			{
				return this.o.O0O_Oo.;
			}
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000AE9C4 File Offset: 0x000ACBC4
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

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x000AEA24 File Offset: 0x000ACC24
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x000AEA2C File Offset: 0x000ACC2C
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

		// Token: 0x04000BBD RID: 3005
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BBE RID: 3006
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BBF RID: 3007
		private UserTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000BC0 RID: 3008
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BC1 RID: 3009
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BC2 RID: 3010
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BC3 RID: 3011
		private string <<EMPTY_NAME>>;

		// Token: 0x04000BC4 RID: 3012
		private Dictionary<string, object> <<EMPTY_NAME>>;
	}
}
