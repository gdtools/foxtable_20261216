using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000035 RID: 53
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CPU
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004BB1 File Offset: 0x00002DB1
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00004BB9 File Offset: 0x00002DB9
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004BC2 File Offset: 0x00002DC2
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00004BCA File Offset: 0x00002DCA
		public string Name
		{
			get
			{
				return this._Name;
			}
			internal set
			{
				this._Name = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00004BD3 File Offset: 0x00002DD3
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00004BDB File Offset: 0x00002DDB
		public string Description
		{
			get
			{
				return this._Description;
			}
			internal set
			{
				this._Description = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00004BE4 File Offset: 0x00002DE4
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00004BEC File Offset: 0x00002DEC
		public string ProcessorId
		{
			get
			{
				return this._ProcessorId;
			}
			internal set
			{
				this._ProcessorId = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004BF5 File Offset: 0x00002DF5
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004BFD File Offset: 0x00002DFD
		public string Revision
		{
			get
			{
				return this._Revision;
			}
			internal set
			{
				this._Revision = value;
			}
		}

		// Token: 0x0400015D RID: 349
		private string _Manufacturer;

		// Token: 0x0400015E RID: 350
		private string _Name;

		// Token: 0x0400015F RID: 351
		private string _Description;

		// Token: 0x04000160 RID: 352
		private string _ProcessorId;

		// Token: 0x04000161 RID: 353
		private string _Revision;
	}
}
