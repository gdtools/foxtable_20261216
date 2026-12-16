using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C3 RID: 451
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserLoggingEventArgs
	{
		// Token: 0x060015D2 RID: 5586 RVA: 0x000994F9 File Offset: 0x000976F9
		internal Server_UserLoggingEventArgs(string A_0, string A_1, IMServer A_2, O_oO_ A_3, string[] A_4)
		{
			this.oO.000_. = new List<string>();
			this.O0O0o_.0__Oo_. = A_0;
			this.OOO_.0_. = A_1;
			this.O0O0o_.0__Oo_. = A_2;
			this.O0O0o_.0__Oo_. = A_3;
			this.O0O0o_.0__Oo_. = A_4;
		}

		/// <summary>
		/// 字符型，返回登录用户密码
		/// </summary>
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x00099531 File Offset: 0x00097731
		public string Password
		{
			get
			{
				return this.OOO_.0_.;
			}
		}

		/// <summary>
		/// 字符型，返回登录用户名
		/// </summary>
		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00099539 File Offset: 0x00097739
		public string UserName
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x00099541 File Offset: 0x00097741
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00099549 File Offset: 0x00097749
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x00099551 File Offset: 0x00097751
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

		// Token: 0x17000457 RID: 1111
		// (set) Token: 0x060015D8 RID: 5592 RVA: 0x0009955C File Offset: 0x0009775C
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

		/// <summary>
		/// 默认为False，设置为True，则允许用户登录
		/// </summary>
		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x000995BD File Offset: 0x000977BD
		// (set) Token: 0x060015DA RID: 5594 RVA: 0x000995C5 File Offset: 0x000977C5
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

		/// <summary>
		/// 字符型，通常在禁止用户登陆时，返回一个错误提示给用户；或者在登录成功时，给用户返回一个欢迎信息
		/// </summary>
		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x000995CE File Offset: 0x000977CE
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x000995D6 File Offset: 0x000977D6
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

		/// <summary>
		/// 字符型集合，用于设置登录者的好友名单
		/// </summary>
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x000995DF File Offset: 0x000977DF
		public List<string> Buddies
		{
			get
			{
				return this.oO.000_.;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x000995E7 File Offset: 0x000977E7
		// (set) Token: 0x060015DF RID: 5599 RVA: 0x000995EF File Offset: 0x000977EF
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

		/// <summary>
		/// UserInfo类型，当用户使用内置身份验证登录OpenQQ， 通过验证后此属性返回登录用户，否则返回Nothing
		/// </summary>
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x000995F8 File Offset: 0x000977F8
		public UserInfo User
		{
			get
			{
				UserInfo result;
				if (this.oO.000_. == 1)
				{
					result = this.ooo00o.ooOo.;
				}
				else
				{
					this.oO.000_. = 1;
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
									this.ooo00o.ooOo. = userInfo;
									return this.ooo00o.ooOo.;
								}
							}
							else
							{
								string text3 = O00O0_oo_.O.oO__o.();
								if (Operators.CompareString(userInfo.Password, o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(this.Password, text3.Substring(0, 8), text3.Substring(text3.Length - 8))), true) == 0)
								{
									this.ooo00o.ooOo. = userInfo;
									return this.ooo00o.ooOo.;
								}
							}
						}
					}
					result = null;
				}
				return result;
			}
		}

		// Token: 0x04000886 RID: 2182
		private string <<EMPTY_NAME>>;

		// Token: 0x04000887 RID: 2183
		private string <<EMPTY_NAME>>;

		// Token: 0x04000888 RID: 2184
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000889 RID: 2185
		private string <<EMPTY_NAME>>;

		// Token: 0x0400088A RID: 2186
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x0400088B RID: 2187
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400088C RID: 2188
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x0400088D RID: 2189
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x0400088E RID: 2190
		internal O_oO_ <<EMPTY_NAME>>;

		// Token: 0x0400088F RID: 2191
		internal string[] <<EMPTY_NAME>>;

		// Token: 0x04000890 RID: 2192
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000891 RID: 2193
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04000892 RID: 2194
		private int <<EMPTY_NAME>>;
	}
}
