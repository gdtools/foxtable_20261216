using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000263 RID: 611
	[o_00__("0609")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UserInfos : IEnumerable<UserInfo>
	{
		// Token: 0x06001CF2 RID: 7410 RVA: 0x000C6E5D File Offset: 0x000C505D
		public UserInfos()
		{
			this.OOO_000.__OO0. = new Dictionary<DataRow, UserInfo>();
		}

		/// <summary>
		/// 用户数量
		/// </summary>
		// Token: 0x06001CF3 RID: 7411 RVA: 0x000C6E70 File Offset: 0x000C5070
		public int Count()
		{
			return this.UserView.Count;
		}

		// Token: 0x06001CF4 RID: 7412 RVA: 0x000C6E7D File Offset: 0x000C507D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<UserInfo> GetEnumerator()
		{
			return new OO0o_0OOoo(this.UserView);
		}

		// Token: 0x06001CF5 RID: 7413 RVA: 0x000C6E8A File Offset: 0x000C508A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OO0o_0OOoo(this.UserView);
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x000C6E97 File Offset: 0x000C5097
		internal DataView UserView
		{
			get
			{
				if (Operators.CompareString(this.OOO_000.__OO0., OO_00oOO.ProjectFile, true) != 0)
				{
					this.OOO_000.__OO0. = OO_00oOO.ProjectFile;
					this.OOO_000.__OO0.();
				}
				return this.OOO_000.__OO0.;
			}
		}

		// Token: 0x06001CF7 RID: 7415 RVA: 0x000C6EC4 File Offset: 0x000C50C4
		internal void <<EMPTY_NAME>>()
		{
			DataTable table = O00O0_oo_.OOoo0_00.O0o_O.();
			this.OOO_000.__OO0..Clear();
			this.OOO_000.__OO0. = new DataView(table, "[Type] <= " + Conversions.ToString(4) + " And [Name] Is Not Null And [Type] Is Not Null", "[Type]", DataViewRowState.CurrentRows);
		}

		// Token: 0x06001CF8 RID: 7416 RVA: 0x000C6F0A File Offset: 0x000C510A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Load()
		{
			this.OOO_000.__OO0.();
		}

		// Token: 0x06001CF9 RID: 7417 RVA: 0x000C6F12 File Offset: 0x000C5112
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Load(string UserName)
		{
			O00O0_oo_.OOoo0_00.O0o_O.(UserName, this.UserView.Table);
		}

		/// <summary>
		/// 判断是否包括指定名称的用户
		/// </summary>
		/// <param name="UserName"></param>
		// Token: 0x06001CFA RID: 7418 RVA: 0x000C6F28 File Offset: 0x000C5128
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

		// Token: 0x1700064A RID: 1610
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UserInfo this[int Index]
		{
			get
			{
				return this.o.O0O_Oo.(this.UserView[Index].Row);
			}
		}

		// Token: 0x1700064B RID: 1611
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

		// Token: 0x06001CFD RID: 7421 RVA: 0x000C701C File Offset: 0x000C521C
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

		// Token: 0x04000C52 RID: 3154
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04000C53 RID: 3155
		internal Dictionary<DataRow, UserInfo> <<EMPTY_NAME>>;

		// Token: 0x04000C54 RID: 3156
		private string <<EMPTY_NAME>>;
	}
}
