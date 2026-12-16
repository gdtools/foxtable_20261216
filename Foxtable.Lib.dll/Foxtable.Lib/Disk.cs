using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000036 RID: 54
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Disk
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004C06 File Offset: 0x00002E06
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00004C0E File Offset: 0x00002E0E
		public string Model
		{
			get
			{
				return this._Model;
			}
			internal set
			{
				this._Model = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004C17 File Offset: 0x00002E17
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00004C1F File Offset: 0x00002E1F
		public string Signature
		{
			get
			{
				return this._Signature;
			}
			internal set
			{
				this._Signature = value;
			}
		}

		// Token: 0x04000162 RID: 354
		private string _Signature;

		// Token: 0x04000163 RID: 355
		private string _Model;
	}
}
