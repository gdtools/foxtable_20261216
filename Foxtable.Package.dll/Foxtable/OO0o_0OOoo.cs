using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000254 RID: 596
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OO0o_0OOoo : IEnumerator<UserInfo>
	{
		// Token: 0x06001B8A RID: 7050 RVA: 0x000AE7CC File Offset: 0x000AC9CC
		public OO0o_0OOoo(DataView A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.UserDataView = A_0;
		}

		// Token: 0x06001B8B RID: 7051 RVA: 0x000AE7E9 File Offset: 0x000AC9E9
		public UserInfo get_Current()
		{
			return this.GetUserInfo();
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000AE7F1 File Offset: 0x000AC9F1
		public object get_Current1()
		{
			return this.GetUserInfo();
		}

		// Token: 0x06001B8D RID: 7053 RVA: 0x000AE7FC File Offset: 0x000AC9FC
		public bool MoveNext()
		{
			this.Index++;
			return this.Index < this.UserDataView.Count;
		}

		// Token: 0x06001B8E RID: 7054 RVA: 0x000AE831 File Offset: 0x000ACA31
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x000AE83A File Offset: 0x000ACA3A
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x000AE850 File Offset: 0x000ACA50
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

		// Token: 0x06001B91 RID: 7057 RVA: 0x000AE90C File Offset: 0x000ACB0C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000BBA RID: 3002
		private int Index;

		// Token: 0x04000BBB RID: 3003
		private DataView UserDataView;

		// Token: 0x04000BBC RID: 3004
		private bool disposedValue;
	}
}
