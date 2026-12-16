using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000256 RID: 598
	[o_00__("0609")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UserInfos : IEnumerable<UserInfo>
	{
		// Token: 0x06001BA3 RID: 7075 RVA: 0x000AEA35 File Offset: 0x000ACC35
		public UserInfos()
		{
			this.OOO_000.__OO0. = new Dictionary<DataRow, UserInfo>();
		}

		// Token: 0x06001BA4 RID: 7076 RVA: 0x000AEA48 File Offset: 0x000ACC48
		public int Count()
		{
			return this.UserView.Count;
		}

		// Token: 0x06001BA5 RID: 7077 RVA: 0x000AEA55 File Offset: 0x000ACC55
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<UserInfo> GetEnumerator()
		{
			return new OO0o_0OOoo(this.UserView);
		}

		// Token: 0x06001BA6 RID: 7078 RVA: 0x000AEA62 File Offset: 0x000ACC62
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OO0o_0OOoo(this.UserView);
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x000AEA6F File Offset: 0x000ACC6F
		internal DataView UserView
		{
			get
			{
				if (Operators.CompareString(this.a, OO_00oOO.ProjectFile, true) != 0)
				{
					this.a = OO_00oOO.ProjectFile;
					this.OOO_000.__OO0.();
				}
				return this.OOO_000.__OO0.;
			}
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x000AEA9C File Offset: 0x000ACC9C
		internal void <<EMPTY_NAME>>()
		{
			DataTable table = O00O0_oo_.OOoo0_00.O0o_O.();
			this.OOO_000.__OO0..Clear();
			this.OOO_000.__OO0. = new DataView(table, "[Type] <= " + Conversions.ToString(4) + " And [Name] Is Not Null And [Type] Is Not Null", "[Type]", DataViewRowState.CurrentRows);
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x000AEAE2 File Offset: 0x000ACCE2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Load()
		{
			this.OOO_000.__OO0.();
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x000AEAEA File Offset: 0x000ACCEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Load(string UserName)
		{
			O00O0_oo_.OOoo0_00.O0o_O.(UserName, this.UserView.Table);
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x000AEB00 File Offset: 0x000ACD00
		public bool Contains(string UserName)
		{
			int num = this.UserView.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(this.UserView[i]["Name"].ToString(), UserName, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000649 RID: 1609
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UserInfo this[int Index]
		{
			get
			{
				return this.o.O0O_Oo.(this.UserView[Index].Row);
			}
		}

		// Token: 0x1700064A RID: 1610
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UserInfo this[string name]
		{
			get
			{
				int num = this.UserView.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (Operators.CompareString(this.UserView[i]["Name"].ToString(), name, true) == 0)
					{
						return this.o.O0O_Oo.(this.UserView[i].Row);
					}
				}
				MessageBox.Show("不存在名为\"" + name + "\"的用户！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return null;
			}
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x000AEBF4 File Offset: 0x000ACDF4
		private UserInfo <<EMPTY_NAME>>(DataRow A_0)
		{
			UserInfo result;
			if (this.OOO_000.__OO0..ContainsKey(A_0))
			{
				result = this.OOO_000.__OO0.[A_0];
			}
			else
			{
				UserProperty userProperty = new UserProperty();
				O__OO0__O.oO_OO0.OOoOO.(userProperty, Conversions.ToString(A_0["Config"]), '\v');
				UserInfo userInfo = new UserInfo();
				userInfo.Name = Conversions.ToString(A_0["Name"]);
				userInfo.Group = userProperty.Group;
				userInfo.Roles = userProperty.Role;
				userInfo.Password = userProperty.PassWord;
				userInfo.Tag = userProperty.Tag;
				if (userProperty.Type != UserTypeEnum.None)
				{
					userInfo.Type = userProperty.Type;
				}
				else
				{
					userInfo.Type = (UserTypeEnum)Conversions.ToInteger(A_0["Type"]);
				}
				this.OOO_000.__OO0..Add(A_0, userInfo);
				result = userInfo;
			}
			return result;
		}

		// Token: 0x04000BC5 RID: 3013
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04000BC6 RID: 3014
		internal Dictionary<DataRow, UserInfo> <<EMPTY_NAME>>;

		// Token: 0x04000BC7 RID: 3015
		private string a;
	}
}
