using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C0 RID: 448
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_MessageEventargs
	{
		// Token: 0x060015C1 RID: 5569 RVA: 0x000993D9 File Offset: 0x000975D9
		internal Server_MessageEventargs(IMServer A_0, string A_1, string A_2, O_oO_ A_3, string[] A_4)
		{
			this.O.OOOo00__oO_. = A_0;
			this.O.OOOo00__oO_. = A_1;
			this.O__.O0O_0_oo_. = A_2;
			this.O.OOOo00__oO_. = A_3;
			this.O.OOOo00__oO_. = A_4;
		}

		/// <summary>
		/// 字符型，返回用户名
		/// </summary>
		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x00099406 File Offset: 0x00097606
		public string UserName
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		/// <summary>
		/// 字符型，返回消息内容
		/// </summary>
		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x060015C3 RID: 5571 RVA: 0x0009940E File Offset: 0x0009760E
		public string Message
		{
			get
			{
				return this.O__.O0O_0_oo_.;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00099416 File Offset: 0x00097616
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x060015C5 RID: 5573 RVA: 0x0009941E File Offset: 0x0009761E
		// (set) Token: 0x060015C6 RID: 5574 RVA: 0x00099426 File Offset: 0x00097626
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AsyncExecute
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
			set
			{
				this.O.OOOo00__oO_. = true;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00099430 File Offset: 0x00097630
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Handled
		{
			set
			{
				if (value)
				{
					O0_0 method = new O0_0(this.o0Oo_00.0.);
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(method);
					}
				}
			}
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x0009946C File Offset: 0x0009766C
		private void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.ReturnValue, "", true) > 0)
			{
				string a_ = "$\v\v" + this.ReturnValue + "\v" + this.O.OOOo00__oO_.[3];
				this.O.OOOo00__oO_..o0O.ooo0_0.(this.O.OOOo00__oO_..OoO_oOo.00o00o.(), a_);
			}
		}

		/// <summary>
		/// 字符型，用于设置需要给用户返回的信息
		/// </summary>
		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000994C2 File Offset: 0x000976C2
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x000994CA File Offset: 0x000976CA
		public string ReturnValue
		{
			get
			{
				return this.O.o00o0_.;
			}
			set
			{
				this.O.o00o0_. = value;
			}
		}

		// Token: 0x0400087D RID: 2173
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x0400087E RID: 2174
		private string <<EMPTY_NAME>>;

		// Token: 0x0400087F RID: 2175
		private string <<EMPTY_NAME>>;

		// Token: 0x04000880 RID: 2176
		private string <<EMPTY_NAME>>;

		// Token: 0x04000881 RID: 2177
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000882 RID: 2178
		private O_oO_ <<EMPTY_NAME>>;

		// Token: 0x04000883 RID: 2179
		internal string[] <<EMPTY_NAME>>;
	}
}
