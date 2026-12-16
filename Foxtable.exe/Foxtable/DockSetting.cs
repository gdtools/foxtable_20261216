using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000336 RID: 822
	internal class DockSetting
	{
		// Token: 0x06002F31 RID: 12081 RVA: 0x0015179F File Offset: 0x0014F99F
		public DockSetting(DataTable A_0)
		{
			this.o_oOo0o.O00oO. = A_0;
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x001517AE File Offset: 0x0014F9AE
		// (set) Token: 0x06002F33 RID: 12083 RVA: 0x001517BB File Offset: 0x0014F9BB
		public string RightDockOrder
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_RightDockOrder;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_RightDockOrder = value;
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x001517C9 File Offset: 0x0014F9C9
		// (set) Token: 0x06002F35 RID: 12085 RVA: 0x001517D6 File Offset: 0x0014F9D6
		public string BottomDockOrder
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_BottomDockOrder;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_BottomDockOrder = value;
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x001517E4 File Offset: 0x0014F9E4
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x001517F1 File Offset: 0x0014F9F1
		[DefaultValue("")]
		public string LeftDockOrder
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_LeftDockOrder;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_LeftDockOrder = value;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x001517FF File Offset: 0x0014F9FF
		// (set) Token: 0x06002F39 RID: 12089 RVA: 0x0015180C File Offset: 0x0014FA0C
		public string TopDockOrder
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_TopDockOrder;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_TopDockOrder = value;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x0015181A File Offset: 0x0014FA1A
		// (set) Token: 0x06002F3B RID: 12091 RVA: 0x00151827 File Offset: 0x0014FA27
		[DefaultValue(0)]
		public int RightDockSize
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_RightDockSize;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_RightDockSize = value;
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06002F3C RID: 12092 RVA: 0x00151835 File Offset: 0x0014FA35
		// (set) Token: 0x06002F3D RID: 12093 RVA: 0x00151842 File Offset: 0x0014FA42
		[DefaultValue(0)]
		public int BottomDockSize
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_BottomDockSize;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_BottomDockSize = value;
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x06002F3E RID: 12094 RVA: 0x00151850 File Offset: 0x0014FA50
		// (set) Token: 0x06002F3F RID: 12095 RVA: 0x0015185D File Offset: 0x0014FA5D
		[DefaultValue(0)]
		public int TopDockSize
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_TopDockSize;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_TopDockSize = value;
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002F40 RID: 12096 RVA: 0x0015186B File Offset: 0x0014FA6B
		// (set) Token: 0x06002F41 RID: 12097 RVA: 0x00151878 File Offset: 0x0014FA78
		[DefaultValue(200)]
		public int LeftDockSize
		{
			get
			{
				return this.o_oOo0o.O00oO..frd_LeftDockSize;
			}
			set
			{
				this.o_oOo0o.O00oO..frd_LeftDockSize = value;
			}
		}

		// Token: 0x040012D2 RID: 4818
		private DataTable <<EMPTY_NAME>>;
	}
}
