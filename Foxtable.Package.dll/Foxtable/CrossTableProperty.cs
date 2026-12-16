using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000324 RID: 804
	internal class CrossTableProperty
	{
		// Token: 0x06002B8C RID: 11148 RVA: 0x00130AD5 File Offset: 0x0012ECD5
		public CrossTableProperty(CrossTableBuilder A_0)
		{
			this.ooO__o0o.0O. = 4;
			this.o.000_00oo. = A_0;
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x00130AEB File Offset: 0x0012ECEB
		// (set) Token: 0x06002B8E RID: 11150 RVA: 0x00130AF8 File Offset: 0x0012ECF8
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

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x00130B01 File Offset: 0x0012ED01
		// (set) Token: 0x06002B90 RID: 11152 RVA: 0x00130B0E File Offset: 0x0012ED0E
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

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002B91 RID: 11153 RVA: 0x00130B17 File Offset: 0x0012ED17
		// (set) Token: 0x06002B92 RID: 11154 RVA: 0x00130B24 File Offset: 0x0012ED24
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

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002B93 RID: 11155 RVA: 0x00130B2D File Offset: 0x0012ED2D
		// (set) Token: 0x06002B94 RID: 11156 RVA: 0x00130B3A File Offset: 0x0012ED3A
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

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002B95 RID: 11157 RVA: 0x00130B48 File Offset: 0x0012ED48
		// (set) Token: 0x06002B96 RID: 11158 RVA: 0x00130B55 File Offset: 0x0012ED55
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

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002B97 RID: 11159 RVA: 0x00130B63 File Offset: 0x0012ED63
		// (set) Token: 0x06002B98 RID: 11160 RVA: 0x00130B70 File Offset: 0x0012ED70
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

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002B99 RID: 11161 RVA: 0x00130B79 File Offset: 0x0012ED79
		// (set) Token: 0x06002B9A RID: 11162 RVA: 0x00130B86 File Offset: 0x0012ED86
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

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x00130B8F File Offset: 0x0012ED8F
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x00130B9C File Offset: 0x0012ED9C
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

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x00130BA5 File Offset: 0x0012EDA5
		// (set) Token: 0x06002B9E RID: 11166 RVA: 0x00130BB2 File Offset: 0x0012EDB2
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

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06002B9F RID: 11167 RVA: 0x00130BBB File Offset: 0x0012EDBB
		// (set) Token: 0x06002BA0 RID: 11168 RVA: 0x00130BC8 File Offset: 0x0012EDC8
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

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06002BA1 RID: 11169 RVA: 0x00130BD1 File Offset: 0x0012EDD1
		// (set) Token: 0x06002BA2 RID: 11170 RVA: 0x00130BDE File Offset: 0x0012EDDE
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

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06002BA3 RID: 11171 RVA: 0x00130BE7 File Offset: 0x0012EDE7
		// (set) Token: 0x06002BA4 RID: 11172 RVA: 0x00130BF4 File Offset: 0x0012EDF4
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

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x00130C00 File Offset: 0x0012EE00
		// (set) Token: 0x06002BA6 RID: 11174 RVA: 0x00130C80 File Offset: 0x0012EE80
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

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x00130C8C File Offset: 0x0012EE8C
		// (set) Token: 0x06002BA8 RID: 11176 RVA: 0x00130D0C File Offset: 0x0012EF0C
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

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x00130D15 File Offset: 0x0012EF15
		// (set) Token: 0x06002BAA RID: 11178 RVA: 0x00130D22 File Offset: 0x0012EF22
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

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002BAB RID: 11179 RVA: 0x00130D2B File Offset: 0x0012EF2B
		// (set) Token: 0x06002BAC RID: 11180 RVA: 0x00130D38 File Offset: 0x0012EF38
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

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002BAD RID: 11181 RVA: 0x00130D41 File Offset: 0x0012EF41
		// (set) Token: 0x06002BAE RID: 11182 RVA: 0x00130D4E File Offset: 0x0012EF4E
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

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002BAF RID: 11183 RVA: 0x00130D58 File Offset: 0x0012EF58
		// (set) Token: 0x06002BB0 RID: 11184 RVA: 0x00130DD8 File Offset: 0x0012EFD8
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

		// Token: 0x06002BB1 RID: 11185 RVA: 0x00130DE4 File Offset: 0x0012EFE4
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

		// Token: 0x040011A9 RID: 4521
		private CrossTableBuilder <<EMPTY_NAME>>;

		// Token: 0x040011AA RID: 4522
		private string <<EMPTY_NAME>>;

		// Token: 0x040011AB RID: 4523
		private string <<EMPTY_NAME>>;

		// Token: 0x040011AC RID: 4524
		private string <<EMPTY_NAME>>;

		// Token: 0x040011AD RID: 4525
		private string <<EMPTY_NAME>>;

		// Token: 0x040011AE RID: 4526
		private string <<EMPTY_NAME>>;

		// Token: 0x040011AF RID: 4527
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B0 RID: 4528
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B1 RID: 4529
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B2 RID: 4530
		private string <<EMPTY_NAME>>;

		// Token: 0x040011B3 RID: 4531
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B4 RID: 4532
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B5 RID: 4533
		private string <<EMPTY_NAME>>;

		// Token: 0x040011B6 RID: 4534
		private string <<EMPTY_NAME>>;

		// Token: 0x040011B7 RID: 4535
		private int <<EMPTY_NAME>>;

		// Token: 0x040011B8 RID: 4536
		private bool <<EMPTY_NAME>>;

		// Token: 0x040011B9 RID: 4537
		private bool <<EMPTY_NAME>>;
	}
}
