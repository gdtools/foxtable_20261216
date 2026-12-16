using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200027E RID: 638
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class CrossGroupCollection : IEnumerable<CrossGroupOn>
	{
		// Token: 0x06001E83 RID: 7811 RVA: 0x000C3860 File Offset: 0x000C1A60
		public CrossGroupCollection()
		{
			this.o._O_0. = new List<CrossGroupOn>();
			this.o._O_0. = new List<CrossExpressionGroup>();
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x000C387E File Offset: 0x000C1A7E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(CrossGroupOn item)
		{
			this.o._O_0..Add(item);
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x000C388C File Offset: 0x000C1A8C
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

		// Token: 0x06001E86 RID: 7814 RVA: 0x000C39D0 File Offset: 0x000C1BD0
		public void AddDef(string Name)
		{
			this.o._O_0..Add(new CrossGroupOn(Name));
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000C39E3 File Offset: 0x000C1BE3
		public void AddDef(string Name, string Pattern)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, Pattern));
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000C39F7 File Offset: 0x000C1BF7
		public void AddDef(string Name, DateGroupEnum DateGroup)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, DateGroup));
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000C3A0B File Offset: 0x000C1C0B
		public void AddDef(string Name, DateGroupEnum DateGroup, string Pattern)
		{
			this.o._O_0..Add(new CrossGroupOn(Name, DateGroup, Pattern));
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000C3A20 File Offset: 0x000C1C20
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

		// Token: 0x06001E8B RID: 7819 RVA: 0x000C3A99 File Offset: 0x000C1C99
		public void AddExp(string Name, string Expression)
		{
			this.Exprs.Add(new CrossExpressionGroup(Name, Expression, ""));
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000C3AB2 File Offset: 0x000C1CB2
		public void AddExp(string Name, string Expression, string Pattern)
		{
			this.Exprs.Add(new CrossExpressionGroup(Name, Expression, Pattern));
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000C3AC7 File Offset: 0x000C1CC7
		public IEnumerator<CrossGroupOn> GetEnumerator()
		{
			return (IEnumerator<CrossGroupOn>)this.o._O_0..GetEnumerator();
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000C3ADE File Offset: 0x000C1CDE
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000C3AE6 File Offset: 0x000C1CE6
		public List<CrossExpressionGroup> Exprs
		{
			get
			{
				return this.o._O_0.;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000C3AEE File Offset: 0x000C1CEE
		public int Count
		{
			get
			{
				return this.o._O_0..Count;
			}
		}

		// Token: 0x170006CE RID: 1742
		public CrossGroupOn this[int A_0]
		{
			get
			{
				return this.o._O_0.[A_0];
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000C3B09 File Offset: 0x000C1D09
		public void RemoveAt(int index)
		{
			this.o._O_0..RemoveAt(index);
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x000C3B17 File Offset: 0x000C1D17
		public void AddRange(IEnumerable<CrossGroupOn> items)
		{
			this.o._O_0..AddRange(items);
		}

		// Token: 0x04000CCC RID: 3276
		private List<CrossGroupOn> <<EMPTY_NAME>>;

		// Token: 0x04000CCD RID: 3277
		private List<CrossExpressionGroup> <<EMPTY_NAME>>;
	}
}
