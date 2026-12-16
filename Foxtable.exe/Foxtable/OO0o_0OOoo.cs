using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000261 RID: 609
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OO0o_0OOoo : IEnumerator<UserInfo>
	{
		// Token: 0x06001CD9 RID: 7385 RVA: 0x000C6BF4 File Offset: 0x000C4DF4
		public OO0o_0OOoo(DataView A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.UserDataView = A_0;
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x000C6C11 File Offset: 0x000C4E11
		public UserInfo get_Current()
		{
			return this.GetUserInfo();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x000C6C19 File Offset: 0x000C4E19
		public object get_Current1()
		{
			return this.GetUserInfo();
		}

		// Token: 0x06001CDC RID: 7388 RVA: 0x000C6C24 File Offset: 0x000C4E24
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.UserDataView.Count;
		}

		// Token: 0x06001CDD RID: 7389 RVA: 0x000C6C59 File Offset: 0x000C4E59
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06001CDE RID: 7390 RVA: 0x000C6C62 File Offset: 0x000C4E62
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x000C6C78 File Offset: 0x000C4E78
		private UserInfo GetUserInfo()
		{
			DataRow row = this.UserDataView[this.Index].Row;
			UserProperty userProperty = new UserProperty();
			O__OO0__O.oO_OO0.OOoOO.(userProperty, Conversions.ToString(row["Config"]), '\v');
			UserInfo userInfo = new UserInfo();
			userInfo.Name = Conversions.ToString(row["Name"]);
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
				userInfo.Type = (UserTypeEnum)Conversions.ToInteger(row["Type"]);
			}
			return userInfo;
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x000C6D34 File Offset: 0x000C4F34
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000C47 RID: 3143
		private int Index;

		// Token: 0x04000C48 RID: 3144
		private DataView UserDataView;

		// Token: 0x04000C49 RID: 3145
		private bool disposedValue;
	}
}
