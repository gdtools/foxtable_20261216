using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000034 RID: 52
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Bios
	{
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00004B8F File Offset: 0x00002D8F
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00004B97 File Offset: 0x00002D97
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00004BA0 File Offset: 0x00002DA0
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00004BA8 File Offset: 0x00002DA8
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

		// Token: 0x0400015B RID: 347
		private string _Manufacturer;

		// Token: 0x0400015C RID: 348
		private string _SerialNumber;
	}
}
