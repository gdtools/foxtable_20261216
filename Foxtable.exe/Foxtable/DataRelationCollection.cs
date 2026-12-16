using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000312 RID: 786
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	[o_00__("1942")]
	public class DataRelationCollection : IEnumerable<Relation>
	{
		// Token: 0x1700095E RID: 2398
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Relation this[object A_0]
		{
			get
			{
				int a_ = -1;
				Relation result;
				if (int.TryParse(A_0.ToString(), out a_))
				{
					result = this.OO.0oo__o_o.(a_);
				}
				else
				{
					result = this.OO.0oo__o_o.(A_0.ToString());
				}
				return result;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x0012D918 File Offset: 0x0012BB18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Relation Item
		{
			get
			{
				Relation result;
				if (this.Contains(A_0))
				{
					result = new Relation(O00O0_oo_.o0._OO.().Relations[A_0]);
				}
				else
				{
					MessageBox.Show("关联[" + A_0 + "]不存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x0012D968 File Offset: 0x0012BB68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Relation Item
		{
			get
			{
				Relation result;
				if (O00O0_oo_.o0._OO.().Relations.Count > A_0 & A_0 >= 0)
				{
					result = new Relation(O00O0_oo_.o0._OO.().Relations[A_0]);
				}
				else
				{
					MessageBox.Show("关联索引超出范围！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 判断是否包括指定名称的关联
		/// </summary>
		/// <param name="RelationName"></param>
		// Token: 0x06002A76 RID: 10870 RVA: 0x0012D9BF File Offset: 0x0012BBBF
		public bool Contains(string RelationName)
		{
			return O00O0_oo_.o0._OO.().Relations.Contains(RelationName);
		}

		/// <summary>
		/// 关联数量
		/// </summary>
		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x0012D9D1 File Offset: 0x0012BBD1
		public int Count
		{
			get
			{
				return O00O0_oo_.o0._OO.().Relations.Count;
			}
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x0012D9E4 File Offset: 0x0012BBE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Relation Add(params object[] args)
		{
			switch (args.Length)
			{
			case 3:
			{
				object objectValue = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue2 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue3 = RuntimeHelpers.GetObjectValue(args[2]);
				if (objectValue is string && objectValue2 is DataCol && objectValue3 is DataCol)
				{
					string relationName = Conversions.ToString(objectValue).Trim();
					DataCol parentCol = (DataCol)objectValue2;
					DataCol childCol = (DataCol)objectValue3;
					return this.Add(relationName, parentCol, childCol);
				}
				if (objectValue is string && objectValue2 is object[] && objectValue3 is object[])
				{
					string relationName2 = Conversions.ToString(objectValue).Trim();
					DataCol[] parentCols = (DataCol[])objectValue2;
					DataCol[] childCols = (DataCol[])objectValue3;
					return this.Add(relationName2, parentCols, childCols);
				}
				break;
			}
			case 4:
			{
				object objectValue4 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue5 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue6 = RuntimeHelpers.GetObjectValue(args[2]);
				object objectValue7 = RuntimeHelpers.GetObjectValue(args[3]);
				if (objectValue4 is string && objectValue5 is DataCol && objectValue6 is DataCol && objectValue7 is bool)
				{
					string relationName3 = Conversions.ToString(objectValue4).Trim();
					DataCol parentCol2 = (DataCol)objectValue5;
					DataCol childCol2 = (DataCol)objectValue6;
					bool visible = Conversions.ToBoolean(objectValue7);
					return this.Add(relationName3, parentCol2, childCol2, visible);
				}
				if (objectValue4 is string && objectValue5 is DataCol && objectValue6 is DataCol && objectValue7 is int)
				{
					string relationName4 = Conversions.ToString(objectValue4).Trim();
					DataCol parentCol3 = (DataCol)objectValue5;
					DataCol childCol3 = (DataCol)objectValue6;
					RelationPathEnum relationPath = (RelationPathEnum)Conversions.ToInteger(objectValue7);
					return this.Add(relationName4, parentCol3, childCol3, relationPath);
				}
				if (objectValue4 is string && objectValue5 is object[] && objectValue6 is object[] && objectValue7 is bool)
				{
					string relationName5 = Conversions.ToString(objectValue4).Trim();
					DataCol[] parentCols2 = (DataCol[])objectValue5;
					DataCol[] childCols2 = (DataCol[])objectValue6;
					bool visible2 = Conversions.ToBoolean(objectValue7);
					return this.Add(relationName5, parentCols2, childCols2, visible2);
				}
				if (objectValue4 is string && objectValue5 is object[] && objectValue6 is object[] && objectValue7 is int)
				{
					string relationName6 = Conversions.ToString(objectValue4).Trim();
					DataCol[] parentCols3 = (DataCol[])objectValue5;
					DataCol[] childCols3 = (DataCol[])objectValue6;
					RelationPathEnum relationPath2 = (RelationPathEnum)Conversions.ToInteger(objectValue7);
					return this.Add(relationName6, parentCols3, childCols3, relationPath2);
				}
				break;
			}
			case 5:
			{
				object objectValue8 = RuntimeHelpers.GetObjectValue(args[0]);
				object objectValue9 = RuntimeHelpers.GetObjectValue(args[1]);
				object objectValue10 = RuntimeHelpers.GetObjectValue(args[2]);
				object objectValue11 = RuntimeHelpers.GetObjectValue(args[3]);
				object objectValue12 = RuntimeHelpers.GetObjectValue(args[4]);
				if (objectValue8 is string && objectValue9 is DataCol && objectValue10 is DataCol && objectValue11 is bool && objectValue12 is int)
				{
					string relationName7 = Conversions.ToString(objectValue8).Trim();
					DataCol parentCol4 = (DataCol)objectValue9;
					DataCol childCol4 = (DataCol)objectValue10;
					bool visible3 = Conversions.ToBoolean(objectValue11);
					RelationPathEnum relationPath3 = (RelationPathEnum)Conversions.ToInteger(objectValue12);
					return this.Add(relationName7, parentCol4, childCol4, visible3, relationPath3);
				}
				if (objectValue8 is string && objectValue9 is object[] && objectValue10 is object[] && objectValue11 is bool && objectValue12 is int)
				{
					string relationName8 = Conversions.ToString(objectValue8).Trim();
					DataCol[] parentCols4 = (DataCol[])objectValue9;
					DataCol[] childCols4 = (DataCol[])objectValue10;
					bool visible4 = Conversions.ToBoolean(objectValue11);
					RelationPathEnum relationPath4 = (RelationPathEnum)Conversions.ToInteger(objectValue12);
					return this.Add(relationName8, parentCols4, childCols4, visible4, relationPath4);
				}
				break;
			}
			}
			return null;
		}

		/// <summary>
		/// 增加多列关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCols">父表关联列数组</param>
		/// <param name="ChildCols">子表关联列数组</param>
		/// <param name="Visible">是否显示关联表 </param>
		/// <param name="RelationPath">关联表生成模式</param>
		// Token: 0x06002A79 RID: 10873 RVA: 0x0012DD98 File Offset: 0x0012BF98
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols, bool Visible, RelationPathEnum RelationPath)
		{
			DataColumn[] array = new DataColumn[ParentCols.Length - 1 + 1];
			DataColumn[] array2 = new DataColumn[ChildCols.Length - 1 + 1];
			Relation result;
			if (this.Contains(RelationName))
			{
				MessageBox.Show("关联[" + RelationName + "]已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else if (ParentCols.Length != ChildCols.Length)
			{
				MessageBox.Show("创建关联[" + RelationName + "[失败，父表和子表的关联列数量必须相同！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else
			{
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					array[i] = ParentCols[i].BaseColumn;
					array2[i] = ChildCols[i].BaseColumn;
					if (array[i].DataType != array2[i].DataType)
					{
						MessageBox.Show("创建关联[" + RelationName + "[失败，父表和子表对应关联列的数据类型必须相同！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return null;
					}
				}
				if (OooOOoOOo.o0oo.0O00_o.(array[0].Table.TableName, array2[0].Table.TableName, null))
				{
					MessageBox.Show("表之间已经存在关联，无法再增加新的关联" + RelationName + "\"！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				else
				{
					Oo0_0_OOO oo0_0_OOO = new Oo0_0_OOO(RelationName, array, array2, null);
					oo0_0_OOO.O0o___0O.O.(RelationPath);
					O00O0_oo_.o0._OO.().Relations.Add(oo0_0_OOO);
					OooOOoOOo.Oo._oOo0Oo__oo.(RelationName, Visible, true);
					result = new Relation(oo0_0_OOO);
				}
			}
			return result;
		}

		/// <summary>
		/// 增加多列关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCols">父表关联列数组</param>
		/// <param name="ChildCols">子表关联列数组</param>
		// Token: 0x06002A7A RID: 10874 RVA: 0x0012DEFC File Offset: 0x0012C0FC
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols)
		{
			return this.Add(RelationName, ParentCols, ChildCols, true, RelationPathEnum.One);
		}

		/// <summary>
		/// 增加多列关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCols">父表关联列数组</param>
		/// <param name="ChildCols">子表关联列数组</param>
		/// <param name="Visible">是否显示关联表 </param>
		// Token: 0x06002A7B RID: 10875 RVA: 0x0012DF09 File Offset: 0x0012C109
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols, bool Visible)
		{
			return this.Add(RelationName, ParentCols, ChildCols, Visible, RelationPathEnum.One);
		}

		/// <summary>
		/// 增加多列关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCols">父表关联列数组</param>
		/// <param name="ChildCols">子表关联列数组</param>
		/// <param name="RelationPath">关联表生成模式</param>
		// Token: 0x06002A7C RID: 10876 RVA: 0x0012DF17 File Offset: 0x0012C117
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols, RelationPathEnum RelationPath)
		{
			return this.Add(RelationName, ParentCols, ChildCols, true, RelationPath);
		}

		/// <summary>
		/// 增加关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCol">父表关联列</param>
		/// <param name="ChildCol">子表关联列</param>
		// Token: 0x06002A7D RID: 10877 RVA: 0x0012DF25 File Offset: 0x0012C125
		public Relation Add(string RelationName, DataCol ParentCol, DataCol ChildCol)
		{
			return this.Add(RelationName, new DataCol[]
			{
				ParentCol
			}, new DataCol[]
			{
				ChildCol
			}, true, RelationPathEnum.One);
		}

		/// <summary>
		/// 增加关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCol">父表关联列</param>
		/// <param name="ChildCol">子表关联列</param>
		/// <param name="Visible">是否显示关联表 </param>
		// Token: 0x06002A7E RID: 10878 RVA: 0x0012DF44 File Offset: 0x0012C144
		public Relation Add(string RelationName, DataCol ParentCol, DataCol ChildCol, bool Visible)
		{
			return this.Add(RelationName, new DataCol[]
			{
				ParentCol
			}, new DataCol[]
			{
				ChildCol
			}, Visible, RelationPathEnum.One);
		}

		/// <summary>
		/// 增加关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCol">父表关联列</param>
		/// <param name="ChildCol">子表关联列</param>
		/// <param name="RelationPath">关联表生成模式</param>
		// Token: 0x06002A7F RID: 10879 RVA: 0x0012DF64 File Offset: 0x0012C164
		public Relation Add(string RelationName, DataCol ParentCol, DataCol ChildCol, RelationPathEnum RelationPath)
		{
			return this.Add(RelationName, new DataCol[]
			{
				ParentCol
			}, new DataCol[]
			{
				ChildCol
			}, true, RelationPath);
		}

		/// <summary>
		/// 增加关联
		/// </summary>
		/// <param name="RelationName">关联名</param>
		/// <param name="ParentCol">父表关联列</param>
		/// <param name="ChildCol">子表关联列</param>
		/// <param name="Visible">是否显示关联表 </param>
		/// <param name="RelationPath">关联表生成模式</param>
		// Token: 0x06002A80 RID: 10880 RVA: 0x0012DF84 File Offset: 0x0012C184
		public Relation Add(string RelationName, DataCol ParentCol, DataCol ChildCol, bool Visible, RelationPathEnum RelationPath)
		{
			return this.Add(RelationName, new DataCol[]
			{
				ParentCol
			}, new DataCol[]
			{
				ChildCol
			}, Visible, RelationPath);
		}

		/// <summary>
		/// 删除指定名称的关联
		/// </summary>
		/// <param name="RelationName"></param>
		// Token: 0x06002A81 RID: 10881 RVA: 0x0012DFA8 File Offset: 0x0012C1A8
		public void Delete(string RelationName)
		{
			if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows.Find(RelationName) != null)
			{
				MessageBox.Show("固有关联只能通过菜单命令删除，不能通过代码删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (this.Contains(RelationName))
			{
				OooOOoOOo.OoO___._O0.(RelationName);
			}
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x0012DFF9 File Offset: 0x0012C1F9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Relation> GetEnumerator()
		{
			return new o_0O_oo_0o00();
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x0012E000 File Offset: 0x0012C200
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o_0O_oo_0o00();
		}
	}
}
