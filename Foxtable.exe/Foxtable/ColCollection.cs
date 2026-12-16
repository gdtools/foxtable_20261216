using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000317 RID: 791
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0561")]
	public class ColCollection : IEnumerable<Col>
	{
		// Token: 0x06002AED RID: 10989 RVA: 0x0013178F File Offset: 0x0012F98F
		internal ColCollection(Table A_0)
		{
			this._Columns = new Dictionary<string, Col>();
			this.Table = A_0;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x001317A9 File Offset: 0x0012F9A9
		internal void Reset()
		{
			this._Columns.Clear();
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06002AEF RID: 10991 RVA: 0x001317B8 File Offset: 0x0012F9B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Col Item
		{
			get
			{
				Col result;
				if (this._Columns.ContainsKey(ColumnName))
				{
					result = this._Columns[ColumnName];
				}
				else
				{
					if (!this.Table.foxGrid.Cols.Contains(ColumnName))
					{
						throw new Exception(this.Table.DataTable.Name + "不存在名为 \"" + ColumnName + "\"的列！");
					}
					ColumnName = this.Table.foxGrid.Cols[ColumnName].Name;
					if (this._Columns.ContainsKey(ColumnName))
					{
						result = this._Columns[ColumnName];
					}
					else
					{
						Col col = new Col(this.Table, ColumnName);
						this._Columns.Add(ColumnName, col);
						result = col;
					}
				}
				return result;
			}
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x0013187C File Offset: 0x0012FA7C
		internal void RenameColumn(string OldName, string NewName)
		{
			if (this._Columns.ContainsKey(OldName))
			{
				if (this._Columns.ContainsKey(NewName))
				{
					this._Columns.Remove(NewName);
				}
				Col col = this._Columns[OldName];
				this._Columns.Remove(OldName);
				col.o_.oooo0.(NewName);
				this._Columns.Add(NewName, col);
			}
		}

		/// <summary>
		/// 判断是否存在指定名称的列
		/// </summary>
		/// <param name="ColumnName">列名</param>
		// Token: 0x06002AF1 RID: 10993 RVA: 0x001318E0 File Offset: 0x0012FAE0
		public bool Contains(string ColumnName)
		{
			bool result;
			try
			{
				result = this.Table.foxGrid.Cols.Contains(ColumnName);
			}
			catch (Exception ex)
			{
			}
			return result;
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06002AF2 RID: 10994 RVA: 0x00131928 File Offset: 0x0012FB28
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Col Item
		{
			get
			{
				return this.get_Item(this.Table.foxGrid.Cols[Index + this.Table.foxGrid.Cols.Fixed].Name);
			}
		}

		// Token: 0x17000992 RID: 2450
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Col this[object A_0]
		{
			get
			{
				Col result;
				if (A_0 is string)
				{
					result = this.get_Item(A_0.ToString());
				}
				else
				{
					int index = -1;
					if (int.TryParse(A_0.ToString(), out index))
					{
						result = this.get_Item(index);
					}
					else
					{
						result = this.get_Item(A_0.ToString());
					}
				}
				return result;
			}
		}

		/// <summary>
		/// 列数
		/// </summary>
		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x001319B1 File Offset: 0x0012FBB1
		public int Count
		{
			get
			{
				return this.Table.foxGrid.Cols.Count - this.Table.foxGrid.Cols.Fixed;
			}
		}

		/// <summary>
		/// 移除指定名称的列
		/// </summary>
		/// <param name="ColumnName">要移除列的名称</param>
		// Token: 0x06002AF5 RID: 10997 RVA: 0x001319DE File Offset: 0x0012FBDE
		public void Remove(string ColumnName)
		{
			if (this.Table.foxGrid.Cols.Contains(ColumnName))
			{
				this.Table.foxGrid.Cols.Remove(ColumnName);
			}
			this._Columns.Remove(ColumnName);
		}

		/// <summary>
		/// 移除多列
		/// </summary>
		/// <param name="ColumnNames">要移除列的名称</param>
		// Token: 0x06002AF6 RID: 10998 RVA: 0x00131A1C File Offset: 0x0012FC1C
		public void Remove(params string[] ColumnNames)
		{
			this.Table.foxGrid.BeginUpdate();
			foreach (string text in ColumnNames)
			{
				this.Table.foxGrid.Cols.Remove(text);
				this._Columns.Remove(text);
			}
			this.Table.foxGrid.EndUpdate();
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x00131A81 File Offset: 0x0012FC81
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Col> GetEnumerator()
		{
			return new OO_00_Ooo_(this.Table);
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x00131A8E File Offset: 0x0012FC8E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OO_00_Ooo_(this.Table);
		}

		/// <summary>
		/// 冻结列数量
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x00131A9B File Offset: 0x0012FC9B
		// (set) Token: 0x06002AFA RID: 11002 RVA: 0x00131AB2 File Offset: 0x0012FCB2
		public int Frozen
		{
			get
			{
				return this.Table.foxGrid.Cols.Frozen;
			}
			set
			{
				this.Table.foxGrid.Cols.Frozen = value;
			}
		}

		// Token: 0x040011A9 RID: 4521
		private Dictionary<string, Col> _Columns;

		// Token: 0x040011AA RID: 4522
		private Table Table;
	}
}
