using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001B3 RID: 435
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_MessageEventargs
	{
		// Token: 0x06001472 RID: 5234 RVA: 0x00080FB1 File Offset: 0x0007F1B1
		internal Server_MessageEventargs(IMServer A_0, string A_1, string A_2, O_oO_ A_3, string[] A_4)
		{
			this.O.OOOo00__oO_. = A_0;
			this.O.OOOo00__oO_. = A_1;
			this.O__.O0O_0_oo_. = A_2;
			this.O.OOOo00__oO_. = A_3;
			this.O.OOOo00__oO_. = A_4;
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00080FDE File Offset: 0x0007F1DE
		public string UserName
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x00080FE6 File Offset: 0x0007F1E6
		public string Message
		{
			get
			{
				return this.O__.O0O_0_oo_.;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x00080FEE File Offset: 0x0007F1EE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x00080FF6 File Offset: 0x0007F1F6
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x00080FFE File Offset: 0x0007F1FE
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

		// Token: 0x1700044E RID: 1102
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x00081008 File Offset: 0x0007F208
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

		// Token: 0x06001479 RID: 5241 RVA: 0x00081044 File Offset: 0x0007F244
		private void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.ReturnValue, "", true) > 0)
			{
				string a_ = "$\v\v" + this.ReturnValue + "\v" + this.O.OOOo00__oO_.[3];
				this.O.OOOo00__oO_..o0O.ooo0_0.(this.O.OOOo00__oO_..OoO_oOo.00o00o.(), a_);
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x0008109A File Offset: 0x0007F29A
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x000810A2 File Offset: 0x0007F2A2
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

		// Token: 0x040007F0 RID: 2032
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x040007F1 RID: 2033
		private string <<EMPTY_NAME>>;

		// Token: 0x040007F2 RID: 2034
		private string <<EMPTY_NAME>>;

		// Token: 0x040007F3 RID: 2035
		private string <<EMPTY_NAME>>;

		// Token: 0x040007F4 RID: 2036
		private bool <<EMPTY_NAME>>;

		// Token: 0x040007F5 RID: 2037
		private O_oO_ <<EMPTY_NAME>>;

		// Token: 0x040007F6 RID: 2038
		internal string[] <<EMPTY_NAME>>;
	}
}
