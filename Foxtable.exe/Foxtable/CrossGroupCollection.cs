using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200028E RID: 654
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossGroupCollection : IEnumerable<CrossGroupOn>
	{
		// Token: 0x060020A8 RID: 8360 RVA: 0x000E33FC File Offset: 0x000E15FC
		public CrossGroupCollection()
		{
			this.o._O_0. = new List<CrossGroupOn>();
			this.o._O_0. = new List<CrossExpressionGroup>();
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000E341A File Offset: 0x000E161A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(CrossGroupOn item)
		{
			this.o._O_0..Add(item);
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000E3428 File Offset: 0x000E1628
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
					this.AddDef(name);
					return;
				}
				break;
			}
			case 2:
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[1]);
				if (objectValue2 is string)
				{
					if (objectValue3 is string)
					{
						string name2 = Conversions.ToString(objectValue2).Trim();
						string pattern = Conversions.ToString(objectValue3).Trim();
						this.AddDef(name2, pattern);
						return;
					}
					if (objectValue3 is int || objectValue3 is DateGroupEnum)
					{
						string name3 = Conversions.ToString(objectValue2).Trim();
						DateGroupEnum dateGroup = (DateGroupEnum)Conversions.ToInteger(objectValue3);
						this.AddDef(name3, dateGroup);
						return;
					}
				}
				break;
			}
			case 3:
			{
				object objectValue4 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue5 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue6 = RuntimeHelpers.GetObjectValue(args[2]);
				if (objectValue4 is string && (objectValue5 is int || objectValue5 is DateGroupEnum) && objectValue6 is string)
				{
					string name4 = Conversions.ToString(objectValue4).Trim();
					DateGroupEnum dateGroup2 = (DateGroupEnum)Conversions.ToInteger(objectValue5);
					string pattern2 = Conversions.ToString(objectValue6).Trim();
					this.AddDef(name4, dateGroup2, pattern2);
				}
				break;
			}
			default:
				return;
			}
		}

		/// <summary>
		/// 增加分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		// Token: 0x060020AB RID: 8363 RVA: 0x000E356C File Offset: 0x000E176C
		public void AddDef(string Name)
		{
			this.o._O_0..Add(new CrossGroupOn(Name));
		}

		/// <summary>
		/// 增加分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="Pattern">指定生成标题的模式，用字符"{0}"表示分组值；假定分组值是10，模式是"第{0}周"，生成的分组标题将是"第10周"</param>
		// Token: 0x060020AC RID: 8364 RVA: 0x000E357F File Offset: 0x000E177F
		public void AddDef(string Name, string Pattern)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, Pattern));
		}

		/// <summary>
		/// 增加日期型分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="DateGroup">日期列的分组方式</param>
		// Token: 0x060020AD RID: 8365 RVA: 0x000E3593 File Offset: 0x000E1793
		public void AddDef(string Name, DateGroupEnum DateGroup)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, DateGroup));
		}

		/// <summary>
		/// 增加日期型分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="DateGroup">日期列的分组方式</param>
		/// <param name="Pattern">指定生成标题的模式，用字符"{0}"表示分组值；假定分组值是10，模式是"第{0}周"，生成的分组标题将是"第10周"</param>
		// Token: 0x060020AE RID: 8366 RVA: 0x000E35A7 File Offset: 0x000E17A7
		public void AddDef(string Name, DateGroupEnum DateGroup, string Pattern)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, DateGroup, Pattern));
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000E35BC File Offset: 0x000E17BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddExp(params object[] args)
		{
			string[] array = new string[args.Length - 1 + 1];
			int num = args.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = Conversions.ToString(args[i]).Trim();
			}
			int num2 = array.Length;
			if (num2 == 2)
			{
				string name = array[0];
				string expression = array[1];
				this.AddExp(name, expression);
				return;
			}
			if (num2 != 3)
			{
				return;
			}
			string name2 = array[0];
			string expression2 = array[1];
			string pattern = array[2];
			this.AddExp(name2, expression2, pattern);
		}

		/// <summary>
		/// 增加表达式分组列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x060020B0 RID: 8368 RVA: 0x000E3635 File Offset: 0x000E1835
		public void AddExp(string Name, string Expression)
		{
			this.Exprs.Add(new CrossExpressionGroup(Name, Expression, ""));
		}

		/// <summary>
		/// 增加表达式分组列，仅对SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x060020B1 RID: 8369 RVA: 0x000E364E File Offset: 0x000E184E
		public void AddExp(string Name, string Expression, string Pattern)
		{
			this.Exprs.Add(new CrossExpressionGroup(Name, Expression, Pattern));
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000E3663 File Offset: 0x000E1863
		public IEnumerator<CrossGroupOn> GetEnumerator()
		{
			return (IEnumerator<CrossGroupOn>)this.o._O_0..GetEnumerator();
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000E367A File Offset: 0x000E187A
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		/// <param name="Pattern">指定生成标题的模式，用字符"{0}"表示分组值；假定分组值是10，模式是"第{0}周"，生成的分组标题将是"第10周"</param>
		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000E3682 File Offset: 0x000E1882
		public List<CrossExpressionGroup> Exprs
		{
			get
			{
				return this.o._O_0.;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x000E368A File Offset: 0x000E188A
		public int Count
		{
			get
			{
				return this.o._O_0..Count;
			}
		}

		// Token: 0x170006D3 RID: 1747
		public CrossGroupOn this[int A_0]
		{
			get
			{
				return this.o._O_0.[A_0];
			}
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000E36A5 File Offset: 0x000E18A5
		public void RemoveAt(int index)
		{
			this.o._O_0..RemoveAt(index);
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000E36B3 File Offset: 0x000E18B3
		public void AddRange(IEnumerable<CrossGroupOn> items)
		{
			this.o._O_0..AddRange(items);
		}

		// Token: 0x04000DB2 RID: 3506
		private List<CrossGroupOn> <<EMPTY_NAME>>;

		// Token: 0x04000DB3 RID: 3507
		private List<CrossExpressionGroup> <<EMPTY_NAME>>;
	}
}
