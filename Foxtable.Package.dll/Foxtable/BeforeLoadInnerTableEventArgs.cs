using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002E9 RID: 745
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0669")]
	public class BeforeLoadInnerTableEventArgs
	{
		// Token: 0x06002761 RID: 10081 RVA: 0x0010BBEB File Offset: 0x00109DEB
		public BeforeLoadInnerTableEventArgs(string A_0, string A_1, string A_2, UserInfo A_3)
		{
			this.OoOOoO0o__.O. = A_0;
			this.oO_.0. = A_1;
			this.O00.0. = A_2;
			this.O._000_OOO. = A_3;
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x0010BC10 File Offset: 0x00109E10
		public string DataTableName
		{
			get
			{
				string result;
				if (this.OoOOoO0o__.O..StartsWith("~TMPCLP"))
				{
					result = this.OoOOoO0o__.O..Substring(7);
				}
				else
				{
					result = this.OoOOoO0o__.O.;
				}
				return result;
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x0010BC46 File Offset: 0x00109E46
		// (set) Token: 0x06002764 RID: 10084 RVA: 0x0010BC4E File Offset: 0x00109E4E
		public string Fields
		{
			get
			{
				return this.oO_.0.;
			}
			set
			{
				this.oO_.0. = value;
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0010BC57 File Offset: 0x00109E57
		// (set) Token: 0x06002766 RID: 10086 RVA: 0x0010BC5F File Offset: 0x00109E5F
		public string Filter
		{
			get
			{
				return this.O00.0.;
			}
			set
			{
				this.O00.0. = value;
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06002767 RID: 10087 RVA: 0x0010BC68 File Offset: 0x00109E68
		public UserInfo User
		{
			get
			{
				return this.O._000_OOO.;
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06002768 RID: 10088 RVA: 0x0010BC70 File Offset: 0x00109E70
		// (set) Token: 0x06002769 RID: 10089 RVA: 0x0010BC78 File Offset: 0x00109E78
		public string SelectString
		{
			get
			{
				return this.O.o__oO.;
			}
			set
			{
				this.O.o__oO. = value;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x0600276A RID: 10090 RVA: 0x0010BC81 File Offset: 0x00109E81
		// (set) Token: 0x0600276B RID: 10091 RVA: 0x0010BC89 File Offset: 0x00109E89
		public bool Cancel
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
			set
			{
				this.OoOOoO0o__.O. = value;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0010BC92 File Offset: 0x00109E92
		public bool HideSplashForm
		{
			set
			{
				if (value)
				{
					OO_00oOO.CloseSplashForm();
				}
			}
		}

		// Token: 0x04001052 RID: 4178
		private string <<EMPTY_NAME>>;

		// Token: 0x04001053 RID: 4179
		private string <<EMPTY_NAME>>;

		// Token: 0x04001054 RID: 4180
		private string <<EMPTY_NAME>>;

		// Token: 0x04001055 RID: 4181
		private UserInfo <<EMPTY_NAME>>;

		// Token: 0x04001056 RID: 4182
		private string <<EMPTY_NAME>>;

		// Token: 0x04001057 RID: 4183
		private bool <<EMPTY_NAME>>;
	}
}
