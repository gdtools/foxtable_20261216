using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000288 RID: 648
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class GroupCollection : IEnumerable<GroupOn>
	{
		// Token: 0x06001F51 RID: 8017 RVA: 0x000CABCC File Offset: 0x000C8DCC
		public GroupCollection()
		{
			this.oo00.__OO. = new List<GroupOn>();
			this.oo00.__OO. = new List<ExpressionGroup>();
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000CABEA File Offset: 0x000C8DEA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(GroupOn Item)
		{
			this.oo00.__OO..Add(Item);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x000CABF8 File Offset: 0x000C8DF8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddDef(params object[] args)
		{
			List<object> list = new List<object>();
			checked
			{
				for (int i = 0; i < args.Length; i++)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(args[i]);
					if (objectValue != null)
					{
						if (objectValue is string)
						{
							list.Add(Conversions.ToString(objectValue).Trim());
						}
						else
						{
							list.Add(RuntimeHelpers.GetObjectValue(objectValue));
						}
					}
				}
				switch (list.Count)
				{
				case 1:
				{
					string name = Conversions.ToString(list[0]);
					this.AddDef(name);
					return;
				}
				case 2:
				{
					string name2 = Conversions.ToString(list[0]);
					object objectValue2 = RuntimeHelpers.GetObjectValue(list[1]);
					if (objectValue2 is int || objectValue2 is DateGroupEnum)
					{
						DateGroupEnum dateGroup = (DateGroupEnum)Conversions.ToInteger(objectValue2);
						this.AddDef(name2, dateGroup);
						return;
					}
					string newName = Conversions.ToString(objectValue2);
					this.AddDef(name2, newName);
					return;
				}
				case 3:
				{
					string name3 = Conversions.ToString(list[0]);
					object objectValue3 = RuntimeHelpers.GetObjectValue(list[1]);
					object objectValue4 = RuntimeHelpers.GetObjectValue(list[2]);
					if (objectValue3 is int || objectValue3 is DateGroupEnum)
					{
						DateGroupEnum dateGroup2 = (DateGroupEnum)Conversions.ToInteger(objectValue3);
						string newName2 = Conversions.ToString(objectValue4);
						this.AddDef(name3, dateGroup2, newName2);
						return;
					}
					string newName3 = Conversions.ToString(objectValue3);
					string newCaption = Conversions.ToString(objectValue4);
					this.AddDef(name3, newName3, newCaption);
					return;
				}
				case 4:
				{
					string name4 = Conversions.ToString(list[0]);
					DateGroupEnum dateGroup3 = (DateGroupEnum)Conversions.ToInteger(list[1]);
					string newName4 = Conversions.ToString(list[2]);
					string newCaption2 = Conversions.ToString(list[3]);
					this.AddDef(name4, dateGroup3, newName4, newCaption2);
					return;
				}
				default:
					return;
				}
			}
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000CAD9D File Offset: 0x000C8F9D
		public void AddDef(string Name)
		{
			this.oo00.__OO..Add(new GroupOn(Name));
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000CADB0 File Offset: 0x000C8FB0
		public void AddDef(string Name, string NewName)
		{
			this.oo00.__OO..Add(new GroupOn(Name, NewName));
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000CADC4 File Offset: 0x000C8FC4
		public void AddDef(string Name, string NewName, string NewCaption)
		{
			this.oo00.__OO..Add(new GroupOn(Name, NewName, NewCaption));
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000CADD9 File Offset: 0x000C8FD9
		public void AddDef(string Name, DateGroupEnum DateGroup)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup));
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x000CADED File Offset: 0x000C8FED
		public void AddDef(string Name, DateGroupEnum DateGroup, string NewName)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup, NewName));
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x000CAE02 File Offset: 0x000C9002
		public void AddDef(string Name, DateGroupEnum DateGroup, string NewName, string NewCaption)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup, NewName, NewCaption));
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x000CAE1C File Offset: 0x000C901C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddExp(params object[] args)
		{
			string[] array = new string[args.Length - 1 + 1];
			int num = args.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				array[i] = Conversions.ToString(args[i]).Trim();
			}
			if (args.Length == 2)
			{
				this.AddExp(array[0], array[1]);
				return;
			}
			if (args.Length == 3)
			{
				this.AddExp(array[0], array[1], array[2]);
			}
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x000CAE80 File Offset: 0x000C9080
		public void AddExp(string Name, string Expression)
		{
			this.Exprs.Add(new ExpressionGroup(Name, Expression, ""));
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000CAE99 File Offset: 0x000C9099
		public void AddExp(string Name, string Expression, string Caption)
		{
			this.Exprs.Add(new ExpressionGroup(Name, Expression, Caption));
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000CAEAE File Offset: 0x000C90AE
		public IEnumerator<GroupOn> GetEnumerator()
		{
			return (IEnumerator<GroupOn>)this.oo00.__OO..GetEnumerator();
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x000CAEC5 File Offset: 0x000C90C5
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001F5F RID: 8031 RVA: 0x000CAECD File Offset: 0x000C90CD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<ExpressionGroup> Exprs
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x000CAED5 File Offset: 0x000C90D5
		public int Count
		{
			get
			{
				return this.oo00.__OO..Count;
			}
		}

		// Token: 0x17000712 RID: 1810
		public GroupOn this[int A_0]
		{
			get
			{
				return this.oo00.__OO.[A_0];
			}
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000CAEF0 File Offset: 0x000C90F0
		public void RemoveAt(int index)
		{
			this.oo00.__OO..RemoveAt(index);
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x000CAEFE File Offset: 0x000C90FE
		public void AddRange(IEnumerable<GroupOn> items)
		{
			this.oo00.__OO..AddRange(items);
		}

		// Token: 0x04000D16 RID: 3350
		private List<GroupOn> <<EMPTY_NAME>>;

		// Token: 0x04000D17 RID: 3351
		private List<ExpressionGroup> <<EMPTY_NAME>>;
	}
}
