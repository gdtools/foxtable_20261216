using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000099 RID: 153
	[o_00__("1372")]
	[ComVisible(true)]
	public class SubtotalGroup
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0001D673 File Offset: 0x0001B873
		public SubtotalGroup()
		{
			this.Ooo.0_0oOo_. = "";
			this.o_0__oooo_.0. = "";
			this.Ooo.0_0oOo_. = AggregateEnum.Sum;
			this.Ooo.0_0oOo_. = DateGroupEnum.Month;
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001D69F File Offset: 0x0001B89F
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x0001D6A7 File Offset: 0x0001B8A7
		public string GroupOn
		{
			get
			{
				return this.Ooo.0_0oOo_.;
			}
			set
			{
				this.Ooo.0_0oOo_. = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001D6B0 File Offset: 0x0001B8B0
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0001D6B8 File Offset: 0x0001B8B8
		public string TotalOn
		{
			get
			{
				return this.o_0__oooo_.0.;
			}
			set
			{
				this.o_0__oooo_.0. = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001D6C4 File Offset: 0x0001B8C4
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0001D6F9 File Offset: 0x0001B8F9
		[o_00__("3292")]
		public AggregateEnum Aggregate
		{
			get
			{
				AggregateEnum result;
				if (Enum.IsDefined(typeof(AggregateEnum), this.Ooo.0_0oOo_.))
				{
					result = this.Ooo.0_0oOo_.;
				}
				else
				{
					result = AggregateEnum.Sum;
				}
				return result;
			}
			set
			{
				this.Ooo.0_0oOo_. = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001D702 File Offset: 0x0001B902
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0001D70A File Offset: 0x0001B90A
		[o_00__("3296")]
		public string Caption
		{
			get
			{
				return this.OoOO.O0O_.;
			}
			set
			{
				this.OoOO.O0O_. = value;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001D714 File Offset: 0x0001B914
		internal string <<EMPTY_NAME>>(Table A_0)
		{
			string text = "";
			string text2 = "";
			switch (this.Aggregate)
			{
			case AggregateEnum.Sum:
			case AggregateEnum.Percent:
			case AggregateEnum.Count:
				if (this.upto)
				{
					text = "累计";
				}
				else
				{
					text = "小计";
				}
				text2 = "总计";
				break;
			case AggregateEnum.Average:
				text = "平均";
				text2 = "平均";
				break;
			case AggregateEnum.Max:
				text = "最大";
				text2 = "最大";
				break;
			case AggregateEnum.Min:
				text = "最小";
				text2 = "最小";
				break;
			case AggregateEnum.Std:
				text = "标准偏差";
				text2 = "标准偏差";
				break;
			case AggregateEnum.Var:
				text = "采样方差";
				text2 = "采样方差";
				break;
			case AggregateEnum.StdPop:
				text = "总体标准差";
				text2 = "总体标准差";
				break;
			case AggregateEnum.VarPop:
				text = "总体方差";
				text2 = "总体方差";
				break;
			}
			if (Operators.CompareString(this.GroupOn, "*", true) != 0 && A_0.Cols[this.GroupOn].IsDate())
			{
				switch (this.DateGroup)
				{
				case DateGroupEnum.Year:
					text = "{0}年 " + text;
					break;
				case DateGroupEnum.Quarter:
					text = "{0}季 " + text;
					break;
				case DateGroupEnum.Month:
					text = "{0}月 " + text;
					break;
				case DateGroupEnum.Week:
					text = "{0}周 " + text;
					break;
				case DateGroupEnum.Day:
					text = "{0}日 " + text;
					break;
				case DateGroupEnum.Hour:
					text = "{0}时 " + text;
					break;
				case DateGroupEnum.Minute:
					text = "{0}分 " + text;
					break;
				case DateGroupEnum.Second:
					text = "{0}秒 " + text;
					break;
				default:
					text = "{0} " + text;
					break;
				}
			}
			else
			{
				text = "{0} " + text;
			}
			string result;
			if (Operators.CompareString(this.GroupOn, "*", true) == 0)
			{
				result = text2;
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001D8F0 File Offset: 0x0001BAF0
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x0001D8F8 File Offset: 0x0001BAF8
		[o_00__("3291")]
		public DateGroupEnum DateGroup
		{
			get
			{
				return this.Ooo.0_0oOo_.;
			}
			set
			{
				this.Ooo.0_0oOo_. = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001D901 File Offset: 0x0001BB01
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x0001D909 File Offset: 0x0001BB09
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Level
		{
			get
			{
				return this.OoOo.0_o0o.;
			}
			set
			{
				this.OoOo.0_o0o. = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001D912 File Offset: 0x0001BB12
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001D91A File Offset: 0x0001BB1A
		[o_00__("3293")]
		public bool upto
		{
			get
			{
				return this.OoOo.0_o0o.;
			}
			set
			{
				this.OoOo.0_o0o. = value;
			}
		}

		// Token: 0x04000150 RID: 336
		private string <<EMPTY_NAME>>;

		// Token: 0x04000151 RID: 337
		private string <<EMPTY_NAME>>;

		// Token: 0x04000152 RID: 338
		private AggregateEnum <<EMPTY_NAME>>;

		// Token: 0x04000153 RID: 339
		private string <<EMPTY_NAME>>;

		// Token: 0x04000154 RID: 340
		private DateGroupEnum <<EMPTY_NAME>>;

		// Token: 0x04000155 RID: 341
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000156 RID: 342
		private int <<EMPTY_NAME>>;

		// Token: 0x04000157 RID: 343
		internal int <<EMPTY_NAME>>;
	}
}
