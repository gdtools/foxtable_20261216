using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000285 RID: 645
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ExpressionGroup
	{
		// Token: 0x06001F25 RID: 7973 RVA: 0x000CA4D0 File Offset: 0x000C86D0
		public ExpressionGroup(string A_0, string A_1, string A_2)
		{
			this.O.00oo_0O0. = A_0;
			this.Oo00__.O. = A_1;
			this.o0.0O00OoOo. = A_2;
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x000CA4ED File Offset: 0x000C86ED
		// (set) Token: 0x06001F27 RID: 7975 RVA: 0x000CA4F5 File Offset: 0x000C86F5
		public string Name
		{
			get
			{
				return this.O.00oo_0O0.;
			}
			set
			{
				this.O.00oo_0O0. = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x000CA4FE File Offset: 0x000C86FE
		// (set) Token: 0x06001F29 RID: 7977 RVA: 0x000CA506 File Offset: 0x000C8706
		public string Caption
		{
			get
			{
				return this.o0.0O00OoOo.;
			}
			set
			{
				this.o0.0O00OoOo. = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x000CA50F File Offset: 0x000C870F
		// (set) Token: 0x06001F2B RID: 7979 RVA: 0x000CA517 File Offset: 0x000C8717
		public string Expression
		{
			get
			{
				return this.Oo00__.O.;
			}
			set
			{
				this.Oo00__.O. = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x000CA520 File Offset: 0x000C8720
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x000CA528 File Offset: 0x000C8728
		internal string Pattern
		{
			get
			{
				return this.o00_o.o.;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && value.IndexOf("{0}") >= 0)
				{
					this.o00_o.o. = value;
				}
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x000CA54E File Offset: 0x000C874E
		// (set) Token: 0x06001F2F RID: 7983 RVA: 0x000CA556 File Offset: 0x000C8756
		internal bool Vertical
		{
			get
			{
				return this.oooOOOO.o.;
			}
			set
			{
				this.oooOOOO.o. = value;
			}
		}

		// Token: 0x04000D03 RID: 3331
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D04 RID: 3332
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D05 RID: 3333
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D06 RID: 3334
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D07 RID: 3335
		private bool <<EMPTY_NAME>>;
	}
}
