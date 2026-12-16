using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000194 RID: 404
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_ChangeUserPasswordEventArgs
	{
		// Token: 0x06001328 RID: 4904 RVA: 0x00083E34 File Offset: 0x00082034
		internal Server_ChangeUserPasswordEventArgs(string A_0, IMServer A_1, string A_2, string A_3, O_oO_ A_4)
		{
			this.o0Oo_00.0. = A_0;
			this.o0Oo_00.0. = A_1;
			this.ooooo_.O_O_0. = A_2;
			this.O00._o. = A_3;
			this.o0Oo_00.0. = A_4;
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x00083E61 File Offset: 0x00082061
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x00083E69 File Offset: 0x00082069
		public bool AsyncExecute
		{
			get
			{
				return this.o0Oo_00.0.;
			}
			set
			{
				this.o0Oo_00.0. = true;
			}
		}

		/// <summary>
		/// 字符型，返回用户名
		/// </summary>
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00083E72 File Offset: 0x00082072
		public string UserName
		{
			get
			{
				return this.o0Oo_00.0.;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x00083E7A File Offset: 0x0008207A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.o0Oo_00.0.;
			}
		}

		/// <summary>
		/// 原密码
		/// </summary>
		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x00083E82 File Offset: 0x00082082
		public string OldPassword
		{
			get
			{
				return this.ooooo_.O_O_0.;
			}
		}

		/// <summary>
		/// 新密码
		/// </summary>
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x00083E8A File Offset: 0x0008208A
		public string NewPassword
		{
			get
			{
				return this.O00._o.;
			}
		}

		/// <summary>
		/// 字符型，返回给用户的信息
		/// </summary>
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x00083E92 File Offset: 0x00082092
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x00083E9A File Offset: 0x0008209A
		public string ReturnMessage
		{
			get
			{
				return this.o__oOO_.Oo.;
			}
			set
			{
				this.o__oOO_.Oo. = value;
			}
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x00083EA3 File Offset: 0x000820A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.o__oOO_.Oo., "", true) > 0)
			{
				this.o0Oo_00.0..o0O.ooo0_0.(this.o0Oo_00.0..OoO_oOo.00o00o.(), this.ReturnMessage);
			}
		}

		// Token: 0x170003EC RID: 1004
		// (set) Token: 0x06001332 RID: 4914 RVA: 0x00083ED8 File Offset: 0x000820D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Handled
		{
			set
			{
				if (value)
				{
					O0_0 method = new O0_0(this.O0.__o0.);
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(method);
					}
				}
			}
		}

		// Token: 0x0400076F RID: 1903
		private string <<EMPTY_NAME>>;

		// Token: 0x04000770 RID: 1904
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000771 RID: 1905
		private string <<EMPTY_NAME>>;

		// Token: 0x04000772 RID: 1906
		private string <<EMPTY_NAME>>;

		// Token: 0x04000773 RID: 1907
		private string <<EMPTY_NAME>>;

		// Token: 0x04000774 RID: 1908
		private O_oO_ <<EMPTY_NAME>>;

		// Token: 0x04000775 RID: 1909
		private bool <<EMPTY_NAME>>;
	}
}
