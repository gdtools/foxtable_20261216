using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000291 RID: 657
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossTotalCollection : IEnumerable<CrossTotalOn>
	{
		// Token: 0x06002106 RID: 8454 RVA: 0x000E8DA9 File Offset: 0x000E6FA9
		public CrossTotalCollection()
		{
			this.o.000_00oo. = new List<CrossTotalOn>();
			this.o.000_00oo. = new List<ExpressionTotal>();
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000E8DC7 File Offset: 0x000E6FC7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(CrossTotalOn item)
		{
			this.o.000_00oo..Add(item);
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000E8DD8 File Offset: 0x000E6FD8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddDef(params object[] args)
		{
			switch (args.Length)
			{
			case 1:
			{
				object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
				if (objectValue is string)
				{
					string name = Conversions.ToString(objectValue).Trim();
					this.AddDef(name, false);
					return;
				}
				break;
			}
			case 2:
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[1]);
				if (objectValue2 is string && objectValue3 is bool)
				{
					string name2 = Conversions.ToString(objectValue2).Trim();
					bool upto = Conversions.ToBoolean(objectValue3);
					this.AddDef(name2, upto);
					return;
				}
				if (objectValue2 is string && (objectValue3 is int || objectValue3 is AggregateEnum))
				{
					string name3 = Conversions.ToString(objectValue2).Trim();
					AggregateEnum aggregate = (AggregateEnum)Conversions.ToInteger(objectValue3);
					this.AddDef(name3, aggregate, false);
					return;
				}
				if (objectValue2 is string && objectValue3 is string)
				{
					string name4 = Conversions.ToString(objectValue2).Trim();
					string caption = Conversions.ToString(objectValue3).Trim();
					this.AddDef(name4, caption, false);
					return;
				}
				break;
			}
			case 3:
			{
				object objectValue4 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue5 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue6 = RuntimeHelpers.GetObjectValue(args[2]);
				if (objectValue4 is string && (objectValue5 is int || objectValue5 is AggregateEnum) && objectValue6 is bool)
				{
					string name5 = Conversions.ToString(objectValue4).Trim();
					AggregateEnum aggregate2 = (AggregateEnum)Conversions.ToInteger(objectValue5);
					bool upto2 = Conversions.ToBoolean(objectValue6);
					this.AddDef(name5, aggregate2, upto2);
					return;
				}
				if (objectValue4 is string && objectValue5 is string && objectValue6 is bool)
				{
					string name6 = Conversions.ToString(objectValue4).Trim();
					string caption2 = Conversions.ToString(objectValue5).Trim();
					bool upto3 = Conversions.ToBoolean(objectValue6);
					this.AddDef(name6, caption2, upto3);
					return;
				}
				if (objectValue4 is string && (objectValue5 is int || objectValue5 is AggregateEnum) && objectValue6 is string)
				{
					string name7 = Conversions.ToString(objectValue4).Trim();
					AggregateEnum aggregate3 = (AggregateEnum)Conversions.ToInteger(objectValue5);
					string caption3 = Conversions.ToString(objectValue6).Trim();
					this.AddDef(name7, aggregate3, caption3, false);
					return;
				}
				break;
			}
			case 4:
			{
				object objectValue7 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue8 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue9 = RuntimeHelpers.GetObjectValue(args[2]);
				object objectValue10 = RuntimeHelpers.GetObjectValue(args[3]);
				if (objectValue7 is string && (objectValue8 is int || objectValue8 is AggregateEnum) && objectValue9 is string && objectValue10 is bool)
				{
					string name8 = Conversions.ToString(objectValue7).Trim();
					AggregateEnum aggregate4 = (AggregateEnum)Conversions.ToInteger(objectValue8);
					string caption4 = Conversions.ToString(objectValue9).Trim();
					bool upto4 = Conversions.ToBoolean(objectValue10);
					this.AddDef(name8, aggregate4, caption4, upto4);
				}
				break;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// 增加统计列
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="upto">是否进行截止统计</param>
		// Token: 0x06002109 RID: 8457 RVA: 0x000E9097 File Offset: 0x000E7297
		public void AddDef(string Name, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, upto));
		}

		/// <summary>
		/// 增加统计列
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Aggregate">统计类型</param>
		/// <param name="upto">是否进行截止统计</param>
		// Token: 0x0600210A RID: 8458 RVA: 0x000E90AB File Offset: 0x000E72AB
		public void AddDef(string Name, AggregateEnum Aggregate, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Aggregate, upto));
		}

		/// <summary>
		/// 增加统计列
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Caption">统计列标题</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x0600210B RID: 8459 RVA: 0x000E90C0 File Offset: 0x000E72C0
		public void AddDef(string Name, string Caption, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Caption, upto));
		}

		/// <summary>
		/// 增加统计列
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Aggregate">统计类型</param>
		/// <param name="Caption">统计列标题</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x0600210C RID: 8460 RVA: 0x000E90D5 File Offset: 0x000E72D5
		public void AddDef(string Name, AggregateEnum Aggregate, string Caption, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Aggregate, Caption, upto));
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x000E90EC File Offset: 0x000E72EC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddExp(params object[] args)
		{
			switch (args.Length)
			{
			case 2:
			{
				object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
				if (objectValue is string && objectValue2 is string)
				{
					string name = Conversions.ToString(objectValue).Trim();
					string expression = Conversions.ToString(objectValue2).Trim();
					this.AddExp(name, expression, false);
					return;
				}
				break;
			}
			case 3:
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue4 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue5 = RuntimeHelpers.GetObjectValue(args[2]);
				if (objectValue3 is string && objectValue4 is string && objectValue5 is bool)
				{
					string name2 = Conversions.ToString(objectValue3).Trim();
					string expression2 = Conversions.ToString(objectValue4).Trim();
					bool upto = Conversions.ToBoolean(objectValue5);
					this.AddExp(name2, expression2, upto);
					return;
				}
				if (objectValue3 is string && objectValue4 is string && objectValue5 is int)
				{
					string name3 = Conversions.ToString(objectValue3).Trim();
					string expression3 = Conversions.ToString(objectValue4).Trim();
					AggregateEnum aggregate = (AggregateEnum)Conversions.ToInteger(objectValue5);
					this.AddExp(name3, expression3, aggregate, false);
					return;
				}
				if (objectValue3 is string && objectValue4 is string && objectValue5 is string)
				{
					string name4 = Conversions.ToString(objectValue3).Trim();
					string expression4 = Conversions.ToString(objectValue4).Trim();
					string caption = Conversions.ToString(objectValue5).Trim();
					this.AddExp(name4, expression4, caption, false);
					return;
				}
				break;
			}
			case 4:
			{
				object objectValue6 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue7 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue8 = RuntimeHelpers.GetObjectValue(args[2]);
				object objectValue9 = RuntimeHelpers.GetObjectValue(args[3]);
				if (objectValue6 is string && objectValue7 is string && objectValue8 is int && objectValue9 is bool)
				{
					string name5 = Conversions.ToString(objectValue6).Trim();
					string expression5 = Conversions.ToString(objectValue7).Trim();
					AggregateEnum aggregate2 = (AggregateEnum)Conversions.ToInteger(objectValue8);
					bool upto2 = Conversions.ToBoolean(objectValue9);
					this.AddExp(name5, expression5, aggregate2, upto2);
					return;
				}
				if (objectValue6 is string && objectValue7 is string && objectValue8 is string && objectValue9 is bool)
				{
					string name6 = Conversions.ToString(objectValue6).Trim();
					string expression6 = Conversions.ToString(objectValue7).Trim();
					string caption2 = Conversions.ToString(objectValue8).Trim();
					bool upto3 = Conversions.ToBoolean(objectValue9);
					this.AddExp(name6, expression6, caption2, upto3);
					return;
				}
				if (objectValue6 is string && objectValue7 is string && objectValue8 is string && objectValue9 is int)
				{
					string name7 = Conversions.ToString(objectValue6).Trim();
					string expression7 = Conversions.ToString(objectValue7).Trim();
					string caption3 = Conversions.ToString(objectValue8).Trim();
					AggregateEnum aggregate3 = (AggregateEnum)Conversions.ToInteger(objectValue9);
					this.AddExp(name7, expression7, caption3, aggregate3, false);
					return;
				}
				break;
			}
			case 5:
			{
				object objectValue10 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue11 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue12 = RuntimeHelpers.GetObjectValue(args[2]);
				object objectValue13 = RuntimeHelpers.GetObjectValue(args[3]);
				object objectValue14 = RuntimeHelpers.GetObjectValue(args[4]);
				if (objectValue10 is string && objectValue11 is string && objectValue12 is string && objectValue13 is int && objectValue14 is bool)
				{
					string name8 = Conversions.ToString(objectValue10).Trim();
					string expression8 = Conversions.ToString(objectValue11).Trim();
					string caption4 = Conversions.ToString(objectValue12).Trim();
					AggregateEnum aggregate4 = (AggregateEnum)Conversions.ToInteger(objectValue13);
					bool upto4 = Conversions.ToBoolean(objectValue14);
					this.AddExp(name8, expression8, caption4, aggregate4, upto4);
				}
				break;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// 增加表达式统计列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x0600210E RID: 8462 RVA: 0x000E9484 File Offset: 0x000E7684
		public void AddExp(string Name, string Expression, bool upto = false)
		{
			this.AddExp(Name, Expression, "", AggregateEnum.Sum, upto);
		}

		/// <summary>
		/// 增加表达式统计列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Aggregate">统计类型</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x0600210F RID: 8463 RVA: 0x000E9495 File Offset: 0x000E7695
		public void AddExp(string Name, string Expression, AggregateEnum Aggregate, bool upto = false)
		{
			this.AddExp(Name, Expression, "", Aggregate, upto);
		}

		/// <summary>
		/// 增加表达式统计列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">统计列标题</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x06002110 RID: 8464 RVA: 0x000E94A7 File Offset: 0x000E76A7
		public void AddExp(string Name, string Expression, string Caption, bool upto = false)
		{
			this.AddExp(Name, Expression, Caption, AggregateEnum.Sum, upto);
		}

		/// <summary>
		/// 增加表达式统计列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">统计列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">统计列标题</param>
		/// <param name="Aggregate">统计类型</param>
		/// <param name="upto">是否截止统计</param>
		// Token: 0x06002111 RID: 8465 RVA: 0x000E94B8 File Offset: 0x000E76B8
		public void AddExp(string Name, string Expression, string Caption, AggregateEnum Aggregate, bool upto = false)
		{
			ExpressionTotal expressionTotal = new ExpressionTotal();
			expressionTotal.Name = Name;
			expressionTotal.Expression = Expression;
			expressionTotal.Caption = Caption;
			expressionTotal.Aggregate = Aggregate;
			expressionTotal.upto = upto;
			this.Exprs.Add(expressionTotal);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000E94FC File Offset: 0x000E76FC
		public IEnumerator<CrossTotalOn> GetEnumerator()
		{
			return (IEnumerator<CrossTotalOn>)this.o.000_00oo..GetEnumerator();
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000E9513 File Offset: 0x000E7713
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002114 RID: 8468 RVA: 0x000E951B File Offset: 0x000E771B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<ExpressionTotal> Exprs
		{
			get
			{
				return this.o.000_00oo.;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002115 RID: 8469 RVA: 0x000E9523 File Offset: 0x000E7723
		public int Count
		{
			get
			{
				return this.o.000_00oo..Count;
			}
		}

		// Token: 0x170006F5 RID: 1781
		public CrossTotalOn this[int A_0]
		{
			get
			{
				return this.o.000_00oo.[A_0];
			}
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x000E953E File Offset: 0x000E773E
		public void RemoveAt(int index)
		{
			this.o.000_00oo..RemoveAt(index);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000E954C File Offset: 0x000E774C
		public void Remove(CrossTotalOn item)
		{
			this.o.000_00oo..Remove(item);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x000E955B File Offset: 0x000E775B
		public void AddRange(IEnumerable<CrossTotalOn> items)
		{
			this.o.000_00oo..AddRange(items);
		}

		// Token: 0x04000DDA RID: 3546
		private List<CrossTotalOn> <<EMPTY_NAME>>;

		// Token: 0x04000DDB RID: 3547
		private List<ExpressionTotal> <<EMPTY_NAME>>;
	}
}
