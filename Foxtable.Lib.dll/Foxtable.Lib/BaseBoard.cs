using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000033 RID: 51
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BaseBoard
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00004B5C File Offset: 0x00002D5C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00004B64 File Offset: 0x00002D64
		public string Manufacturer
		{
			get
			{
				return this._Manufacturer;
			}
			internal set
			{
				this._Manufacturer = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00004B6D File Offset: 0x00002D6D
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00004B75 File Offset: 0x00002D75
		public string Product
		{
			get
			{
				return this._Product;
			}
			internal set
			{
				this._Product = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00004B7E File Offset: 0x00002D7E
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00004B86 File Offset: 0x00002D86
		public string SerialNumber
		{
			get
			{
				return this._SerialNumber;
			}
			internal set
			{
				this._SerialNumber = value;
			}
		}

		// Token: 0x04000158 RID: 344
		private string _Manufacturer;

		// Token: 0x04000159 RID: 345
		private string _Product;

		// Token: 0x0400015A RID: 346
		private string _SerialNumber;
	}
}
