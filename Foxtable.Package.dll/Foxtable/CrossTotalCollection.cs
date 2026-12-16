using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000281 RID: 641
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class CrossTotalCollection : IEnumerable<CrossTotalOn>
	{
		// Token: 0x06001EE1 RID: 7905 RVA: 0x000C920D File Offset: 0x000C740D
		public CrossTotalCollection()
		{
			this.o.000_00oo. = new List<CrossTotalOn>();
			this.o.000_00oo. = new List<ExpressionTotal>();
		}

		// Token: 0x06001EE2 RID: 7906 RVA: 0x000C922B File Offset: 0x000C742B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(CrossTotalOn item)
		{
			this.o.000_00oo..Add(item);
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000C923C File Offset: 0x000C743C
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

		// Token: 0x06001EE4 RID: 7908 RVA: 0x000C94FB File Offset: 0x000C76FB
		public void AddDef(string Name, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, upto));
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x000C950F File Offset: 0x000C770F
		public void AddDef(string Name, AggregateEnum Aggregate, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Aggregate, upto));
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x000C9524 File Offset: 0x000C7724
		public void AddDef(string Name, string Caption, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Caption, upto));
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x000C9539 File Offset: 0x000C7739
		public void AddDef(string Name, AggregateEnum Aggregate, string Caption, bool upto = false)
		{
			this.o.000_00oo..Add(new CrossTotalOn(Name, Aggregate, Caption, upto));
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000C9550 File Offset: 0x000C7750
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

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000C98E8 File Offset: 0x000C7AE8
		public void AddExp(string Name, string Expression, bool upto = false)
		{
			this.AddExp(Name, Expression, "", AggregateEnum.Sum, upto);
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000C98F9 File Offset: 0x000C7AF9
		public void AddExp(string Name, string Expression, AggregateEnum Aggregate, bool upto = false)
		{
			this.AddExp(Name, Expression, "", Aggregate, upto);
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x000C990B File Offset: 0x000C7B0B
		public void AddExp(string Name, string Expression, string Caption, bool upto = false)
		{
			this.AddExp(Name, Expression, Caption, AggregateEnum.Sum, upto);
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x000C991C File Offset: 0x000C7B1C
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

		// Token: 0x06001EED RID: 7917 RVA: 0x000C9960 File Offset: 0x000C7B60
		public IEnumerator<CrossTotalOn> GetEnumerator()
		{
			return (IEnumerator<CrossTotalOn>)this.o.000_00oo..GetEnumerator();
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x000C9977 File Offset: 0x000C7B77
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x000C997F File Offset: 0x000C7B7F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<ExpressionTotal> Exprs
		{
			get
			{
				return this.o.000_00oo.;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000C9987 File Offset: 0x000C7B87
		public int Count
		{
			get
			{
				return this.o.000_00oo..Count;
			}
		}

		// Token: 0x170006F0 RID: 1776
		public CrossTotalOn this[int A_0]
		{
			get
			{
				return this.o.000_00oo.[A_0];
			}
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x000C99A2 File Offset: 0x000C7BA2
		public void RemoveAt(int index)
		{
			this.o.000_00oo..RemoveAt(index);
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x000C99B0 File Offset: 0x000C7BB0
		public void Remove(CrossTotalOn item)
		{
			this.o.000_00oo..Remove(item);
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x000C99BF File Offset: 0x000C7BBF
		public void AddRange(IEnumerable<CrossTotalOn> items)
		{
			this.o.000_00oo..AddRange(items);
		}

		// Token: 0x04000CF4 RID: 3316
		private List<CrossTotalOn> <<EMPTY_NAME>>;

		// Token: 0x04000CF5 RID: 3317
		private List<ExpressionTotal> <<EMPTY_NAME>>;
	}
}
