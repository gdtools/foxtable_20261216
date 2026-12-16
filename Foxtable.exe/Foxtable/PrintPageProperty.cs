using System;
using System.ComponentModel;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000420 RID: 1056
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PrintPageProperty
	{
		// Token: 0x06004734 RID: 18228 RVA: 0x001F3A7C File Offset: 0x001F1C7C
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

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06004735 RID: 18229 RVA: 0x001F3AE8 File Offset: 0x001F1CE8
		// (set) Token: 0x06004736 RID: 18230 RVA: 0x001F3B2D File Offset: 0x001F1D2D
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

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06004737 RID: 18231 RVA: 0x001F3B36 File Offset: 0x001F1D36
		// (set) Token: 0x06004738 RID: 18232 RVA: 0x001F3B3E File Offset: 0x001F1D3E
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

		// Token: 0x17000F92 RID: 3986
		// (get) Token: 0x06004739 RID: 18233 RVA: 0x001F3B47 File Offset: 0x001F1D47
		// (set) Token: 0x0600473A RID: 18234 RVA: 0x001F3B4F File Offset: 0x001F1D4F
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

		// Token: 0x17000F93 RID: 3987
		// (get) Token: 0x0600473B RID: 18235 RVA: 0x001F3B58 File Offset: 0x001F1D58
		// (set) Token: 0x0600473C RID: 18236 RVA: 0x001F3B60 File Offset: 0x001F1D60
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

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x0600473D RID: 18237 RVA: 0x001F3B69 File Offset: 0x001F1D69
		// (set) Token: 0x0600473E RID: 18238 RVA: 0x001F3B71 File Offset: 0x001F1D71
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

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x0600473F RID: 18239 RVA: 0x001F3B7A File Offset: 0x001F1D7A
		// (set) Token: 0x06004740 RID: 18240 RVA: 0x001F3B82 File Offset: 0x001F1D82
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

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x06004741 RID: 18241 RVA: 0x001F3B8B File Offset: 0x001F1D8B
		// (set) Token: 0x06004742 RID: 18242 RVA: 0x001F3B93 File Offset: 0x001F1D93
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

		// Token: 0x17000F97 RID: 3991
		// (get) Token: 0x06004743 RID: 18243 RVA: 0x001F3B9C File Offset: 0x001F1D9C
		// (set) Token: 0x06004744 RID: 18244 RVA: 0x001F3BA4 File Offset: 0x001F1DA4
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

		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x06004745 RID: 18245 RVA: 0x001F3BAD File Offset: 0x001F1DAD
		// (set) Token: 0x06004746 RID: 18246 RVA: 0x001F3BB5 File Offset: 0x001F1DB5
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

		// Token: 0x17000F99 RID: 3993
		// (get) Token: 0x06004747 RID: 18247 RVA: 0x001F3BBE File Offset: 0x001F1DBE
		// (set) Token: 0x06004748 RID: 18248 RVA: 0x001F3BC6 File Offset: 0x001F1DC6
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

		// Token: 0x04001CBE RID: 7358
		private PaperKind <<EMPTY_NAME>>;

		// Token: 0x04001CBF RID: 7359
		private PaperSourceKind <<EMPTY_NAME>>;

		// Token: 0x04001CC0 RID: 7360
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CC1 RID: 7361
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CC2 RID: 7362
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC3 RID: 7363
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC4 RID: 7364
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC5 RID: 7365
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC6 RID: 7366
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC7 RID: 7367
		private double <<EMPTY_NAME>>;

		// Token: 0x04001CC8 RID: 7368
		private PrinterSettings <<EMPTY_NAME>>;
	}
}
