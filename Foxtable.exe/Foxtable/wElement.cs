using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200020D RID: 525
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wElement
	{
		// Token: 0x060019C1 RID: 6593 RVA: 0x000B8244 File Offset: 0x000B6444
		internal wElement(string A_0, string A_1)
		{
			this.O00O.__. = A_0.ToLower();
			this.oo.__ooO. = A_1.ToLower();
		}

		/// <summary>
		/// 父容器ID
		/// </summary>
		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000B8264 File Offset: 0x000B6464
		public string PID
		{
			get
			{
				return this.O00O.__.;
			}
		}

		/// <summary>
		/// 组件ID
		/// </summary>
		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060019C3 RID: 6595 RVA: 0x000B826C File Offset: 0x000B646C
		public string ID
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		/// <summary>
		/// Class属性
		/// </summary>
		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x000B8274 File Offset: 0x000B6474
		// (set) Token: 0x060019C5 RID: 6597 RVA: 0x000B827C File Offset: 0x000B647C
		[o_00__("A0056")]
		public string Class
		{
			get
			{
				return this.oO._O_OooO.;
			}
			set
			{
				this.oO._O_OooO. = value;
			}
		}

		/// <summary>
		/// Attribute属性
		/// </summary>
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060019C6 RID: 6598 RVA: 0x000B8285 File Offset: 0x000B6485
		// (set) Token: 0x060019C7 RID: 6599 RVA: 0x000B828D File Offset: 0x000B648D
		[o_00__("A0056")]
		public string Attribute
		{
			get
			{
				return this.O_0_O_O.o.;
			}
			set
			{
				this.O_0_O_O.o. = value;
			}
		}

		// Token: 0x04000ACA RID: 2762
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ACB RID: 2763
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ACC RID: 2764
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ACD RID: 2765
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ACE RID: 2766
		internal bool <<EMPTY_NAME>>;
	}
}
