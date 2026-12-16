using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000333 RID: 819
	internal class CrossTableProperty
	{
		// Token: 0x06002DAB RID: 11691 RVA: 0x0015001D File Offset: 0x0014E21D
		public CrossTableProperty(CrossTableBuilder A_0)
		{
			this.ooO__o0o.0O. = 4;
			this.o.000_00oo. = A_0;
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002DAC RID: 11692 RVA: 0x00150033 File Offset: 0x0014E233
		// (set) Token: 0x06002DAD RID: 11693 RVA: 0x00150040 File Offset: 0x0014E240
		public string CrossTableName
		{
			get
			{
				return this.o.000_00oo..TableName;
			}
			set
			{
				this.o.oo. = value;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002DAE RID: 11694 RVA: 0x00150049 File Offset: 0x0014E249
		// (set) Token: 0x06002DAF RID: 11695 RVA: 0x00150056 File Offset: 0x0014E256
		public string CrossTableCaption
		{
			get
			{
				return this.o.000_00oo..Caption;
			}
			set
			{
				this.Oo0_0.0. = value;
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x0015005F File Offset: 0x0014E25F
		// (set) Token: 0x06002DB1 RID: 11697 RVA: 0x0015006C File Offset: 0x0014E26C
		public string CrossTableFilter
		{
			get
			{
				return this.o.000_00oo..Filter;
			}
			set
			{
				this.ooO00ooo._. = value;
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x00150075 File Offset: 0x0014E275
		// (set) Token: 0x06002DB3 RID: 11699 RVA: 0x00150082 File Offset: 0x0014E282
		public string ExtendFilter
		{
			get
			{
				return this.o.000_00oo..ExtendFilter;
			}
			set
			{
				this.o.000_00oo..ExtendFilter = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x00150090 File Offset: 0x0014E290
		// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x0015009D File Offset: 0x0014E29D
		public bool FromAll
		{
			get
			{
				return this.o.000_00oo..FromAll;
			}
			set
			{
				this.o.000_00oo..FromAll = value;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x001500AB File Offset: 0x0014E2AB
		// (set) Token: 0x06002DB7 RID: 11703 RVA: 0x001500B8 File Offset: 0x0014E2B8
		public bool FromServer
		{
			get
			{
				return this.o.000_00oo..FromServer;
			}
			set
			{
				this.OOo.Oo. = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x001500C1 File Offset: 0x0014E2C1
		// (set) Token: 0x06002DB9 RID: 11705 RVA: 0x001500CE File Offset: 0x0014E2CE
		public bool HorizontalProportion
		{
			get
			{
				return this.o.000_00oo..HorizontalProportion;
			}
			set
			{
				this.o.oo. = value;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002DBA RID: 11706 RVA: 0x001500D7 File Offset: 0x0014E2D7
		// (set) Token: 0x06002DBB RID: 11707 RVA: 0x001500E4 File Offset: 0x0014E2E4
		public bool VerticalProportion
		{
			get
			{
				return this.o.000_00oo..VerticalProportion;
			}
			set
			{
				this.OOOO.0. = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002DBC RID: 11708 RVA: 0x001500ED File Offset: 0x0014E2ED
		// (set) Token: 0x06002DBD RID: 11709 RVA: 0x001500FA File Offset: 0x0014E2FA
		public string HorizontalProportionCaption
		{
			get
			{
				return this.o.000_00oo..HorizontalProportionCaption;
			}
			set
			{
				this.O0.O__. = value;
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002DBE RID: 11710 RVA: 0x00150103 File Offset: 0x0014E303
		// (set) Token: 0x06002DBF RID: 11711 RVA: 0x00150110 File Offset: 0x0014E310
		public string VerticalProportionCaption
		{
			get
			{
				return this.o.000_00oo..VerticalProportionCaption;
			}
			set
			{
				this.o_O.__o. = value;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x00150119 File Offset: 0x0014E319
		// (set) Token: 0x06002DC1 RID: 11713 RVA: 0x00150126 File Offset: 0x0014E326
		public int Decimals
		{
			get
			{
				return this.o.000_00oo..Decimals;
			}
			set
			{
				this.ooO__o0o.0O. = value;
			}
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002DC2 RID: 11714 RVA: 0x0015012F File Offset: 0x0014E32F
		// (set) Token: 0x06002DC3 RID: 11715 RVA: 0x0015013C File Offset: 0x0014E33C
		public bool Subtotal
		{
			get
			{
				return this.o.000_00oo..Subtotal;
			}
			set
			{
				this.o_Oo_O0Oo0.o. = value;
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x00150148 File Offset: 0x0014E348
		// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x001501C8 File Offset: 0x0014E3C8
		public string CrossTableHGroups
		{
			get
			{
				string text = "";
				try
				{
					foreach (GroupOn a_ in this.o.000_00oo..HGroups)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<GroupOn> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.O_O_oooO.0. = value;
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06002DC6 RID: 11718 RVA: 0x001501D4 File Offset: 0x0014E3D4
		// (set) Token: 0x06002DC7 RID: 11719 RVA: 0x00150254 File Offset: 0x0014E454
		public string CrossTableVGroups
		{
			get
			{
				string text = "";
				try
				{
					foreach (CrossGroupOn a_ in this.o.000_00oo..VGroups)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<CrossGroupOn> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.Ooo_0.0. = value;
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x0015025D File Offset: 0x0014E45D
		// (set) Token: 0x06002DC9 RID: 11721 RVA: 0x0015026A File Offset: 0x0014E46A
		public bool CrossTableOrderByTotal
		{
			get
			{
				return this.o.000_00oo..OrderByTotal;
			}
			set
			{
				this.ooO__o0o.0O. = value;
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x00150273 File Offset: 0x0014E473
		// (set) Token: 0x06002DCB RID: 11723 RVA: 0x00150280 File Offset: 0x0014E480
		public bool CrossTableHorizontalTotal
		{
			get
			{
				return this.o.000_00oo..HorizontalTotal;
			}
			set
			{
				this.Ooo_0.0. = value;
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x00150289 File Offset: 0x0014E489
		// (set) Token: 0x06002DCD RID: 11725 RVA: 0x00150296 File Offset: 0x0014E496
		public bool CrossTableVerticalTotal
		{
			get
			{
				return this.o.000_00oo..VerticalTotal;
			}
			set
			{
				this.O._00_oO. = value;
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002DCE RID: 11726 RVA: 0x001502A0 File Offset: 0x0014E4A0
		// (set) Token: 0x06002DCF RID: 11727 RVA: 0x00150320 File Offset: 0x0014E520
		public string CrossTableTotals
		{
			get
			{
				string text = "";
				try
				{
					foreach (CrossTotalOn a_ in this.o.000_00oo..Totals)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\r";
						}
						text += O__OO0__O.O.__.(a_, false, '\n', false);
					}
				}
				finally
				{
					IEnumerator<CrossTotalOn> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				return text;
			}
			set
			{
				this.O._00_oO. = value;
			}
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x0015032C File Offset: 0x0014E52C
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.O_O_oooO.0., "", true) > 0 && Operators.CompareString(this.Ooo_0.0., "", true) > 0 && Operators.CompareString(this.O._00_oO., "", true) > 0)
			{
				this.o.000_00oo..TableName = this.o.oo.;
				this.o.000_00oo..Caption = this.Oo0_0.0.;
				this.o.000_00oo..Filter = this.ooO00ooo._.;
				this.o.000_00oo..OrderByTotal = this.ooO__o0o.0O.;
				this.o.000_00oo..HorizontalTotal = this.Ooo_0.0.;
				this.o.000_00oo..VerticalTotal = this.O._00_oO.;
				this.o.000_00oo..HorizontalProportion = this.o.oo.;
				this.o.000_00oo..HorizontalProportionCaption = this.O0.O__.;
				this.o.000_00oo..VerticalProportion = this.OOOO.0.;
				this.o.000_00oo..VerticalProportionCaption = this.o_O.__o.;
				this.o.000_00oo..Decimals = this.ooO__o0o.0O.;
				this.o.000_00oo..FromServer = this.OOo.Oo.;
				this.o.000_00oo..Subtotal = this.o_Oo_O0Oo0.o.;
				string[] array = this.O_O_oooO.0..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array2 = this.Ooo_0.0..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				string[] array3 = this.O._00_oO..Split(new char[]
				{
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string a_ in array)
				{
					GroupOn groupOn = new GroupOn();
					O__OO0__O.oO_OO0.OOoOO.(groupOn, a_, '\n');
					this.o.000_00oo..HGroups.Add(groupOn);
				}
				foreach (string a_2 in array2)
				{
					CrossGroupOn crossGroupOn = new CrossGroupOn();
					O__OO0__O.oO_OO0.OOoOO.(crossGroupOn, a_2, '\n');
					this.o.000_00oo..VGroups.Add(crossGroupOn);
				}
				foreach (string a_3 in array3)
				{
					CrossTotalOn crossTotalOn = new CrossTotalOn(false);
					O__OO0__O.oO_OO0.OOoOO.(crossTotalOn, a_3, '\n');
					this.o.000_00oo..Totals.Add(crossTotalOn);
				}
			}
		}

		// Token: 0x04001279 RID: 4729
		private CrossTableBuilder <<EMPTY_NAME>>;

		// Token: 0x0400127A RID: 4730
		private string <<EMPTY_NAME>>;

		// Token: 0x0400127B RID: 4731
		private string <<EMPTY_NAME>>;

		// Token: 0x0400127C RID: 4732
		private string <<EMPTY_NAME>>;

		// Token: 0x0400127D RID: 4733
		private string <<EMPTY_NAME>>;

		// Token: 0x0400127E RID: 4734
		private string <<EMPTY_NAME>>;

		// Token: 0x0400127F RID: 4735
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001280 RID: 4736
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001281 RID: 4737
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001282 RID: 4738
		private string <<EMPTY_NAME>>;

		// Token: 0x04001283 RID: 4739
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001284 RID: 4740
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001285 RID: 4741
		private string <<EMPTY_NAME>>;

		// Token: 0x04001286 RID: 4742
		private string <<EMPTY_NAME>>;

		// Token: 0x04001287 RID: 4743
		private int <<EMPTY_NAME>>;

		// Token: 0x04001288 RID: 4744
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001289 RID: 4745
		private bool <<EMPTY_NAME>>;
	}
}
