using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000308 RID: 776
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0561")]
	[ComVisible(true)]
	public class ColCollection : IEnumerable<Col>
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x001122EB File Offset: 0x001104EB
		internal ColCollection(Table A_0)
		{
			this._Columns = new Dictionary<string, Col>();
			this.Table = A_0;
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x00112305 File Offset: 0x00110505
		internal void Reset()
		{
			this._Columns.Clear();
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060028D0 RID: 10448 RVA: 0x00112314 File Offset: 0x00110514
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

		// Token: 0x060028D1 RID: 10449 RVA: 0x001123D8 File Offset: 0x001105D8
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

		// Token: 0x060028D2 RID: 10450 RVA: 0x0011243C File Offset: 0x0011063C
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

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x00112484 File Offset: 0x00110684
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Col Item
		{
			get
			{
				return this.get_Item(this.Table.foxGrid.Cols[Index + this.Table.foxGrid.Cols.Fixed].Name);
			}
		}

		// Token: 0x1700098D RID: 2445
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

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x0011250D File Offset: 0x0011070D
		public int Count
		{
			get
			{
				return this.Table.foxGrid.Cols.Count - this.Table.foxGrid.Cols.Fixed;
			}
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x0011253A File Offset: 0x0011073A
		public void Remove(string ColumnName)
		{
			if (this.Table.foxGrid.Cols.Contains(ColumnName))
			{
				this.Table.foxGrid.Cols.Remove(ColumnName);
			}
			this._Columns.Remove(ColumnName);
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x00112578 File Offset: 0x00110778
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

		// Token: 0x060028D8 RID: 10456 RVA: 0x001125DD File Offset: 0x001107DD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Col> GetEnumerator()
		{
			return new OO_00_Ooo_(this.Table);
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x001125EA File Offset: 0x001107EA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new OO_00_Ooo_(this.Table);
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x001125F7 File Offset: 0x001107F7
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x0011260E File Offset: 0x0011080E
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

		// Token: 0x040010D9 RID: 4313
		private Dictionary<string, Col> _Columns;

		// Token: 0x040010DA RID: 4314
		private Table Table;
	}
}
