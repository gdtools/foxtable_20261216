using System;
using System.ComponentModel;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000410 RID: 1040
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PrintPageProperty
	{
		// Token: 0x06004485 RID: 17541 RVA: 0x001C3D90 File Offset: 0x001C1F90
		public PrintPageProperty()
		{
			this.o0._0_. = PaperKind.A4;
			this.O_o0_o.O_. = PaperSourceKind.FormSource;
			this.o_o.0o0_. = 25.4;
			this.o.O_o0. = 25.4;
			this.o_o0.o. = 25.4;
			this.o0.00oO_0o. = 25.4;
			this.O_o0_o.O_. = new PrinterSettings();
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06004486 RID: 17542 RVA: 0x001C3DFC File Offset: 0x001C1FFC
		// (set) Token: 0x06004487 RID: 17543 RVA: 0x001C3E41 File Offset: 0x001C2041
		public string PrinterName
		{
			get
			{
				if (this.O_o0_o.O_. == null)
				{
					this.O_o0_o.O_. = new PrinterSettings();
					if (Operators.CompareString(this.O_o0_o.O_..PrinterName, this.O_o0_o.O_., true) == 0)
					{
						return null;
					}
				}
				return this.O_o0_o.O_.;
			}
			set
			{
				this.O_o0_o.O_. = value;
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06004488 RID: 17544 RVA: 0x001C3E4A File Offset: 0x001C204A
		// (set) Token: 0x06004489 RID: 17545 RVA: 0x001C3E52 File Offset: 0x001C2052
		[DefaultValue(9)]
		public PaperKind PaperKind
		{
			get
			{
				return this.o0._0_.;
			}
			set
			{
				this.o0._0_. = value;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x0600448A RID: 17546 RVA: 0x001C3E5B File Offset: 0x001C205B
		// (set) Token: 0x0600448B RID: 17547 RVA: 0x001C3E63 File Offset: 0x001C2063
		[DefaultValue(15)]
		public PaperSourceKind PaperSourceKind
		{
			get
			{
				return this.O_o0_o.O_.;
			}
			set
			{
				this.O_o0_o.O_. = value;
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x0600448C RID: 17548 RVA: 0x001C3E6C File Offset: 0x001C206C
		// (set) Token: 0x0600448D RID: 17549 RVA: 0x001C3E74 File Offset: 0x001C2074
		[DefaultValue(false)]
		public bool Landscape
		{
			get
			{
				return this.o0._0_.;
			}
			set
			{
				this.o0._0_. = value;
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x0600448E RID: 17550 RVA: 0x001C3E7D File Offset: 0x001C207D
		// (set) Token: 0x0600448F RID: 17551 RVA: 0x001C3E85 File Offset: 0x001C2085
		public double Width
		{
			get
			{
				return this.O_o0_o.O_.;
			}
			set
			{
				this.O_o0_o.O_. = value;
			}
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06004490 RID: 17552 RVA: 0x001C3E8E File Offset: 0x001C208E
		// (set) Token: 0x06004491 RID: 17553 RVA: 0x001C3E96 File Offset: 0x001C2096
		public double Height
		{
			get
			{
				return this.o000OOO_oO.O.;
			}
			set
			{
				this.o000OOO_oO.O. = value;
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06004492 RID: 17554 RVA: 0x001C3E9F File Offset: 0x001C209F
		// (set) Token: 0x06004493 RID: 17555 RVA: 0x001C3EA7 File Offset: 0x001C20A7
		[DefaultValue(25.4)]
		public double LeftMargin
		{
			get
			{
				return this.o_o.0o0_.;
			}
			set
			{
				this.o_o.0o0_. = value;
			}
		}

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06004494 RID: 17556 RVA: 0x001C3EB0 File Offset: 0x001C20B0
		// (set) Token: 0x06004495 RID: 17557 RVA: 0x001C3EB8 File Offset: 0x001C20B8
		[DefaultValue(25.4)]
		public double RightMargin
		{
			get
			{
				return this.o.O_o0.;
			}
			set
			{
				this.o.O_o0. = value;
			}
		}

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x06004496 RID: 17558 RVA: 0x001C3EC1 File Offset: 0x001C20C1
		// (set) Token: 0x06004497 RID: 17559 RVA: 0x001C3EC9 File Offset: 0x001C20C9
		[DefaultValue(25.4)]
		public double TopMargin
		{
			get
			{
				return this.o_o0.o.;
			}
			set
			{
				this.o_o0.o. = value;
			}
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x06004498 RID: 17560 RVA: 0x001C3ED2 File Offset: 0x001C20D2
		// (set) Token: 0x06004499 RID: 17561 RVA: 0x001C3EDA File Offset: 0x001C20DA
		[DefaultValue(25.4)]
		public double BottomMargin
		{
			get
			{
				return this.o0.00oO_0o.;
			}
			set
			{
				this.o0.00oO_0o. = value;
			}
		}

		// Token: 0x04001BE9 RID: 7145
		private PaperKind <<EMPTY_NAME>>;

		// Token: 0x04001BEA RID: 7146
		private PaperSourceKind <<EMPTY_NAME>>;

		// Token: 0x04001BEB RID: 7147
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BEC RID: 7148
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BED RID: 7149
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BEE RID: 7150
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BEF RID: 7151
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BF0 RID: 7152
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BF1 RID: 7153
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BF2 RID: 7154
		private double <<EMPTY_NAME>>;

		// Token: 0x04001BF3 RID: 7155
		private PrinterSettings <<EMPTY_NAME>>;
	}
}
