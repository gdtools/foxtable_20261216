using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000327 RID: 807
	internal class DockSetting
	{
		// Token: 0x06002D12 RID: 11538 RVA: 0x001322AF File Offset: 0x001304AF
		public DockSetting(DataTable A_0)
		{
			this.o_oOo0o.O00oO. = A_0;
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06002D13 RID: 11539 RVA: 0x001322BE File Offset: 0x001304BE
		// (set) Token: 0x06002D14 RID: 11540 RVA: 0x001322CB File Offset: 0x001304CB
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

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06002D15 RID: 11541 RVA: 0x001322D9 File Offset: 0x001304D9
		// (set) Token: 0x06002D16 RID: 11542 RVA: 0x001322E6 File Offset: 0x001304E6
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

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06002D17 RID: 11543 RVA: 0x001322F4 File Offset: 0x001304F4
		// (set) Token: 0x06002D18 RID: 11544 RVA: 0x00132301 File Offset: 0x00130501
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

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002D19 RID: 11545 RVA: 0x0013230F File Offset: 0x0013050F
		// (set) Token: 0x06002D1A RID: 11546 RVA: 0x0013231C File Offset: 0x0013051C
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

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x0013232A File Offset: 0x0013052A
		// (set) Token: 0x06002D1C RID: 11548 RVA: 0x00132337 File Offset: 0x00130537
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

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x00132345 File Offset: 0x00130545
		// (set) Token: 0x06002D1E RID: 11550 RVA: 0x00132352 File Offset: 0x00130552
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

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x00132360 File Offset: 0x00130560
		// (set) Token: 0x06002D20 RID: 11552 RVA: 0x0013236D File Offset: 0x0013056D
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

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002D21 RID: 11553 RVA: 0x0013237B File Offset: 0x0013057B
		// (set) Token: 0x06002D22 RID: 11554 RVA: 0x00132388 File Offset: 0x00130588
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

		// Token: 0x04001202 RID: 4610
		private DataTable <<EMPTY_NAME>>;
	}
}
