using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000320 RID: 800
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class TableCollection : IEnumerable<Table>
	{
		// Token: 0x06002CFB RID: 11515 RVA: 0x0014CF5C File Offset: 0x0014B15C
		internal TableCollection(Dictionary<string, OOOoO__0_o0> A_0)
		{
			this.o0Oo._0o. = new Dictionary<string, Table>();
			try
			{
				foreach (OOOoO__0_o0 ooooO__0_o in A_0.Values)
				{
					this.o0Oo._0o..Add(ooooO__0_o.oo0O.oo_O0__O.(), new Table(ooooO__0_o));
				}
			}
			finally
			{
				Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x0014CFD0 File Offset: 0x0014B1D0
		internal void <<EMPTY_NAME>>(Table A_0)
		{
			this.o0Oo._0o..Add(A_0.View.oo0O.oo_O0__O.(), A_0);
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x0014CFE9 File Offset: 0x0014B1E9
		internal void <<EMPTY_NAME>>(OOOoO__0_o0 A_0)
		{
			this.o0Oo._0o..Add(A_0.oo0O.oo_O0__O.(), new Table(A_0));
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x0014D002 File Offset: 0x0014B202
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0Oo._0o..Remove(A_0);
		}

		// Token: 0x06002CFF RID: 11519 RVA: 0x0014D014 File Offset: 0x0014B214
		internal void <<EMPTY_NAME>>(Table A_0)
		{
			try
			{
				foreach (string key in this.o0Oo._0o..Keys)
				{
					if (this.o0Oo._0o.[key] == A_0)
					{
						this.o0Oo._0o..Remove(key);
						break;
					}
				}
			}
			finally
			{
				Dictionary<string, Table>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x06002D00 RID: 11520 RVA: 0x0014D084 File Offset: 0x0014B284
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (OOOoO__0_o0 ooooO__0_o in O00O0_oo_.o.0_o0.().Values)
				{
					if (!this.o0Oo._0o..ContainsKey(ooooO__0_o.oo0O.oo_O0__O.()))
					{
						this.o0Oo._0o..Add(ooooO__0_o.oo0O.oo_O0__O.(), new Table(ooooO__0_o));
					}
				}
			}
			finally
			{
				Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x0014D100 File Offset: 0x0014B300
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Table Item
		{
			get
			{
				if (!this.o0Oo._0o..ContainsKey(Name))
				{
					try
					{
						foreach (string text in this.o0Oo._0o..Keys)
						{
							if (Operators.CompareString(text, Name, true) == 0)
							{
								return this.o0Oo._0o.[text];
							}
						}
					}
					finally
					{
						Dictionary<string, Table>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					throw new Exception("不存在名称为\"" + Name + "\"的Table！");
				}
				return this.o0Oo._0o.[Name];
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x0014D1A0 File Offset: 0x0014B3A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal Table Item
		{
			get
			{
				int num = 0;
				try
				{
					foreach (Table result in this.o0Oo._0o..Values)
					{
						if (num == A_0)
						{
							return result;
						}
						num++;
					}
				}
				finally
				{
					Dictionary<string, Table>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return null;
			}
		}

		// Token: 0x17000A1E RID: 2590
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Table this[object A_0]
		{
			get
			{
				int a_ = -1;
				Table result;
				if (int.TryParse(A_0.ToString(), out a_))
				{
					result = this.o0Oo._0o.(a_);
				}
				else
				{
					result = this.get_Item(A_0.ToString());
				}
				return result;
			}
		}

		/// <summary>
		/// 返回Table数量
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06002D04 RID: 11524 RVA: 0x0014D23A File Offset: 0x0014B43A
		public int Count
		{
			get
			{
				return this.o0Oo._0o..Count;
			}
		}

		/// <summary>
		/// 判断是否存在指定名称的Table
		/// </summary>
		/// <param name="TableName">表名</param>
		/// <returns></returns>
		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06002D05 RID: 11525 RVA: 0x0014D248 File Offset: 0x0014B448
		public bool Contains
		{
			get
			{
				bool result;
				if (this.o0Oo._0o..ContainsKey(TableName))
				{
					result = true;
				}
				else
				{
					try
					{
						Dictionary<string, Table>.KeyCollection.Enumerator enumerator = this.o0Oo._0o..Keys.GetEnumerator();
						while (enumerator.MoveNext())
						{
							if (Operators.CompareString(enumerator.Current, TableName, true) == 0)
							{
								return true;
							}
						}
					}
					finally
					{
						Dictionary<string, Table>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					result = false;
				}
				return result;
			}
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x0014D2BC File Offset: 0x0014B4BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Table> GetEnumerator()
		{
			return (IEnumerator<Table>)this.o0Oo._0o..Values.GetEnumerator();
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x0014D2D8 File Offset: 0x0014B4D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.o0Oo._0o..Values.GetEnumerator();
		}

		// Token: 0x04001237 RID: 4663
		internal Dictionary<string, Table> <<EMPTY_NAME>>;
	}
}
