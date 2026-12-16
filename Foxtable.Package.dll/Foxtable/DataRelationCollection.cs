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
	// Token: 0x02000303 RID: 771
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("1942")]
	[ComVisible(true)]
	public class DataRelationCollection : IEnumerable<Relation>
	{
		// Token: 0x17000959 RID: 2393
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

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002855 RID: 10325 RVA: 0x0010E474 File Offset: 0x0010C674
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

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002856 RID: 10326 RVA: 0x0010E4C4 File Offset: 0x0010C6C4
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

		// Token: 0x06002857 RID: 10327 RVA: 0x0010E51B File Offset: 0x0010C71B
		public bool Contains(string RelationName)
		{
			return O00O0_oo_.o0._OO.().Relations.Contains(RelationName);
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06002858 RID: 10328 RVA: 0x0010E52D File Offset: 0x0010C72D
		public int Count
		{
			get
			{
				return O00O0_oo_.o0._OO.().Relations.Count;
			}
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x0010E540 File Offset: 0x0010C740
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

		// Token: 0x0600285A RID: 10330 RVA: 0x0010E8F4 File Offset: 0x0010CAF4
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

		// Token: 0x0600285B RID: 10331 RVA: 0x0010EA58 File Offset: 0x0010CC58
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols)
		{
			return this.Add(RelationName, ParentCols, ChildCols, true, RelationPathEnum.One);
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x0010EA65 File Offset: 0x0010CC65
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols, bool Visible)
		{
			return this.Add(RelationName, ParentCols, ChildCols, Visible, RelationPathEnum.One);
		}

		// Token: 0x0600285D RID: 10333 RVA: 0x0010EA73 File Offset: 0x0010CC73
		public Relation Add(string RelationName, DataCol[] ParentCols, DataCol[] ChildCols, RelationPathEnum RelationPath)
		{
			return this.Add(RelationName, ParentCols, ChildCols, true, RelationPath);
		}

		// Token: 0x0600285E RID: 10334 RVA: 0x0010EA81 File Offset: 0x0010CC81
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

		// Token: 0x0600285F RID: 10335 RVA: 0x0010EAA0 File Offset: 0x0010CCA0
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

		// Token: 0x06002860 RID: 10336 RVA: 0x0010EAC0 File Offset: 0x0010CCC0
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

		// Token: 0x06002861 RID: 10337 RVA: 0x0010EAE0 File Offset: 0x0010CCE0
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

		// Token: 0x06002862 RID: 10338 RVA: 0x0010EB04 File Offset: 0x0010CD04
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

		// Token: 0x06002863 RID: 10339 RVA: 0x0010EB55 File Offset: 0x0010CD55
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Relation> GetEnumerator()
		{
			return new o_0O_oo_0o00();
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x0010EB5C File Offset: 0x0010CD5C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o_0O_oo_0o00();
		}
	}
}
