using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000298 RID: 664
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class GroupCollection : IEnumerable<GroupOn>
	{
		// Token: 0x06002176 RID: 8566 RVA: 0x000EA768 File Offset: 0x000E8968
		public GroupCollection()
		{
			this.oo00.__OO. = new List<GroupOn>();
			this.oo00.__OO. = new List<ExpressionGroup>();
		}

		// Token: 0x06002177 RID: 8567 RVA: 0x000EA786 File Offset: 0x000E8986
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Add(GroupOn Item)
		{
			this.oo00.__OO..Add(Item);
		}

		// Token: 0x06002178 RID: 8568 RVA: 0x000EA794 File Offset: 0x000E8994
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

		/// <summary>
		/// 增加分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		// Token: 0x06002179 RID: 8569 RVA: 0x000EA939 File Offset: 0x000E8B39
		public void AddDef(string Name)
		{
			this.oo00.__OO..Add(new GroupOn(Name));
		}

		/// <summary>
		/// 增加分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="NewName">给分组列指定一个新的名称，这个名称在统计表中显示</param>
		// Token: 0x0600217A RID: 8570 RVA: 0x000EA94C File Offset: 0x000E8B4C
		public void AddDef(string Name, string NewName)
		{
			this.oo00.__OO..Add(new GroupOn(Name, NewName));
		}

		/// <summary>
		/// 增加分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="NewName">给分组列指定一个新的名称，这个名称在统计表中显示</param>&gt;
		/// <param name="NewCaption">给分组列指定标题</param>
		// Token: 0x0600217B RID: 8571 RVA: 0x000EA960 File Offset: 0x000E8B60
		public void AddDef(string Name, string NewName, string NewCaption)
		{
			this.oo00.__OO..Add(new GroupOn(Name, NewName, NewCaption));
		}

		/// <summary>
		/// 增加日期型分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="DateGroup">日期列的分组方式</param>
		// Token: 0x0600217C RID: 8572 RVA: 0x000EA975 File Offset: 0x000E8B75
		public void AddDef(string Name, DateGroupEnum DateGroup)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup));
		}

		/// <summary>
		/// 增加日期型分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="DateGroup">日期列的分组方式</param>
		/// <param name="NewName">给分组列指定一个新的名称，这个名称在统计表中显示</param>
		// Token: 0x0600217D RID: 8573 RVA: 0x000EA989 File Offset: 0x000E8B89
		public void AddDef(string Name, DateGroupEnum DateGroup, string NewName)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup, NewName));
		}

		/// <summary>
		/// 增加日期型分组列
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="DateGroup">日期列的分组方式</param>
		/// <param name="NewName">给分组列指定一个新的名称，这个名称在统计表中显示</param>
		/// <param name="NewCaption">给分组列指定标题</param>
		// Token: 0x0600217E RID: 8574 RVA: 0x000EA99E File Offset: 0x000E8B9E
		public void AddDef(string Name, DateGroupEnum DateGroup, string NewName, string NewCaption)
		{
			this.oo00.__OO..Add(new GroupOn(Name, DateGroup, NewName, NewCaption));
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000EA9B8 File Offset: 0x000E8BB8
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

		/// <summary>
		/// 增加表达式分组列，仅对SQLGroupTableBuilder和SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="Expression">表达式</param>
		// Token: 0x06002180 RID: 8576 RVA: 0x000EAA1C File Offset: 0x000E8C1C
		public void AddExp(string Name, string Expression)
		{
			this.Exprs.Add(new ExpressionGroup(Name, Expression, ""));
		}

		/// <summary>
		/// 增加表达式分组列，仅对SQLGroupTableBuilder和SQLCrossTableBuilder有效
		/// </summary>
		/// <param name="Name">分组列名</param>
		/// <param name="Expression">表达式</param>
		/// <param name="Caption">给分组列指定标题</param>
		// Token: 0x06002181 RID: 8577 RVA: 0x000EAA35 File Offset: 0x000E8C35
		public void AddExp(string Name, string Expression, string Caption)
		{
			this.Exprs.Add(new ExpressionGroup(Name, Expression, Caption));
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000EAA4A File Offset: 0x000E8C4A
		public IEnumerator<GroupOn> GetEnumerator()
		{
			return (IEnumerator<GroupOn>)this.oo00.__OO..GetEnumerator();
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000EAA61 File Offset: 0x000E8C61
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x000EAA69 File Offset: 0x000E8C69
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<ExpressionGroup> Exprs
		{
			get
			{
				return this.oo00.__OO.;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x000EAA71 File Offset: 0x000E8C71
		public int Count
		{
			get
			{
				return this.oo00.__OO..Count;
			}
		}

		// Token: 0x17000717 RID: 1815
		public GroupOn this[int A_0]
		{
			get
			{
				return this.oo00.__OO.[A_0];
			}
		}

		// Token: 0x06002187 RID: 8583 RVA: 0x000EAA8C File Offset: 0x000E8C8C
		public void RemoveAt(int index)
		{
			this.oo00.__OO..RemoveAt(index);
		}

		// Token: 0x06002188 RID: 8584 RVA: 0x000EAA9A File Offset: 0x000E8C9A
		public void AddRange(IEnumerable<GroupOn> items)
		{
			this.oo00.__OO..AddRange(items);
		}

		// Token: 0x04000DFC RID: 3580
		private List<GroupOn> <<EMPTY_NAME>>;

		// Token: 0x04000DFD RID: 3581
		private List<ExpressionGroup> <<EMPTY_NAME>>;
	}
}
