using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001B6 RID: 438
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserLoggingEventArgs
	{
		// Token: 0x06001483 RID: 5251 RVA: 0x000810D1 File Offset: 0x0007F2D1
		internal Server_UserLoggingEventArgs(string A_0, string A_1, IMServer A_2, O_oO_ A_3, string[] A_4)
		{
			this.oO.000_. = new List<string>();
			this.O0O0o_.0__Oo_. = A_0;
			this.OOO_.0_. = A_1;
			this.O0O0o_.0__Oo_. = A_2;
			this.O0O0o_.0__Oo_. = A_3;
			this.O0O0o_.0__Oo_. = A_4;
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x00081109 File Offset: 0x0007F309
		public string Password
		{
			get
			{
				return this.OOO_.0_.;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x00081111 File Offset: 0x0007F311
		public string UserName
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x00081119 File Offset: 0x0007F319
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x00081121 File Offset: 0x0007F321
		// (set) Token: 0x06001488 RID: 5256 RVA: 0x00081129 File Offset: 0x0007F329
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AsyncExecute
		{
			get
			{
				return this.o0_.o__.;
			}
			set
			{
				this.o0_.o__. = true;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (set) Token: 0x06001489 RID: 5257 RVA: 0x00081134 File Offset: 0x0007F334
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Handled
		{
			set
			{
				if (value)
				{
					O0O_ method = new O0O_(o0000O___0.O_00o._O.);
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(method, new object[]
						{
							this.O0O0o_.0__Oo_.,
							this,
							this.O0O0o_.0__Oo_.,
							this.O0O0o_.0__Oo_.
						});
					}
				}
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x00081195 File Offset: 0x0007F395
		// (set) Token: 0x0600148B RID: 5259 RVA: 0x0008119D File Offset: 0x0007F39D
		public bool Success
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
			set
			{
				this.O0O0o_.0__Oo_. = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000811A6 File Offset: 0x0007F3A6
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x000811AE File Offset: 0x0007F3AE
		public string Message
		{
			get
			{
				return this.o_OOOo__._o_00.;
			}
			set
			{
				this.o_OOOo__._o_00. = value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x000811B7 File Offset: 0x0007F3B7
		public List<string> Buddies
		{
			get
			{
				return this.oO.000_.;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x000811BF File Offset: 0x0007F3BF
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x000811C7 File Offset: 0x0007F3C7
		internal bool BuildIn
		{
			get
			{
				return this.ooo00o.ooOo.;
			}
			set
			{
				this.ooo00o.ooOo. = value;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x000811D0 File Offset: 0x0007F3D0
		public UserInfo User
		{
			get
			{
				UserInfo result;
				if (this.a == 1)
				{
					result = this.a;
				}
				else
				{
					this.a = 1;
					if (this.Server.Buildin)
					{
						string[] array = this.UserName.Split(new char[]
						{
							'.'
						});
						UserInfo userInfo = null;
						string text;
						if (array.Length == 2)
						{
							text = array[1];
						}
						else
						{
							text = this.UserName;
						}
						if (OO_00oOO.Users.Contains(text))
						{
							userInfo = OO_00oOO.Users[text];
							if (userInfo.Type == UserTypeEnum.User)
							{
								if (Operators.CompareString(userInfo.Password, this.Password, true) != 0)
								{
									O00O0_oo_.OOoo0_00.O0o_O.(text, OO_00oOO.Users.UserView.Table);
									userInfo = OO_00oOO.Users[text];
								}
							}
							else
							{
								string text2 = O00O0_oo_.O.oO__o.();
								if (Operators.CompareString(userInfo.Password, o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(this.Password, text2.Substring(0, 8), text2.Substring(text2.Length - 8))), true) != 0)
								{
									O00O0_oo_.OOoo0_00.O0o_O.(text, OO_00oOO.Users.UserView.Table);
									userInfo = OO_00oOO.Users[text];
								}
							}
						}
						else
						{
							O00O0_oo_.OOoo0_00.O0o_O.(text, OO_00oOO.Users.UserView.Table);
							if (OO_00oOO.Users.Contains(text))
							{
								userInfo = OO_00oOO.Users[text];
							}
						}
						if (userInfo != null)
						{
							if (userInfo.Type == UserTypeEnum.User)
							{
								if (Operators.CompareString(userInfo.Password, this.Password, true) == 0)
								{
									this.a = userInfo;
									return this.a;
								}
							}
							else
							{
								string text3 = O00O0_oo_.O.oO__o.();
								if (Operators.CompareString(userInfo.Password, o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(this.Password, text3.Substring(0, 8), text3.Substring(text3.Length - 8))), true) == 0)
								{
									this.a = userInfo;
									return this.a;
								}
							}
						}
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x040007F9 RID: 2041
		private string <<EMPTY_NAME>>;

		// Token: 0x040007FA RID: 2042
		private string <<EMPTY_NAME>>;

		// Token: 0x040007FB RID: 2043
		private bool <<EMPTY_NAME>>;

		// Token: 0x040007FC RID: 2044
		private string <<EMPTY_NAME>>;

		// Token: 0x040007FD RID: 2045
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x040007FE RID: 2046
		private bool <<EMPTY_NAME>>;

		// Token: 0x040007FF RID: 2047
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000800 RID: 2048
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04000801 RID: 2049
		internal O_oO_ <<EMPTY_NAME>>;

		// Token: 0x04000802 RID: 2050
		internal string[] <<EMPTY_NAME>>;

		// Token: 0x04000803 RID: 2051
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000804 RID: 2052
		private UserInfo a;

		// Token: 0x04000805 RID: 2053
		private int a;
	}
}
