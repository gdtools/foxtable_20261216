using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000311 RID: 785
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TableCollection : IEnumerable<Table>
	{
		// Token: 0x06002ADC RID: 10972 RVA: 0x0012D9EC File Offset: 0x0012BBEC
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

		// Token: 0x06002ADD RID: 10973 RVA: 0x0012DA60 File Offset: 0x0012BC60
		internal void <<EMPTY_NAME>>(Table A_0)
		{
			this.o0Oo._0o..Add(A_0.View.oo0O.oo_O0__O.(), A_0);
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0012DA79 File Offset: 0x0012BC79
		internal void <<EMPTY_NAME>>(OOOoO__0_o0 A_0)
		{
			this.o0Oo._0o..Add(A_0.oo0O.oo_O0__O.(), new Table(A_0));
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x0012DA92 File Offset: 0x0012BC92
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0Oo._0o..Remove(A_0);
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x0012DAA4 File Offset: 0x0012BCA4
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

		// Token: 0x06002AE1 RID: 10977 RVA: 0x0012DB14 File Offset: 0x0012BD14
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

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x0012DB90 File Offset: 0x0012BD90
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

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06002AE3 RID: 10979 RVA: 0x0012DC30 File Offset: 0x0012BE30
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

		// Token: 0x17000A19 RID: 2585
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

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x0012DCCA File Offset: 0x0012BECA
		public int Count
		{
			get
			{
				return this.o0Oo._0o..Count;
			}
		}

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06002AE6 RID: 10982 RVA: 0x0012DCD8 File Offset: 0x0012BED8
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

		// Token: 0x06002AE7 RID: 10983 RVA: 0x0012DD4C File Offset: 0x0012BF4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Table> GetEnumerator()
		{
			return (IEnumerator<Table>)this.o0Oo._0o..Values.GetEnumerator();
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x0012DD68 File Offset: 0x0012BF68
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.o0Oo._0o..Values.GetEnumerator();
		}

		// Token: 0x04001167 RID: 4455
		internal Dictionary<string, Table> <<EMPTY_NAME>>;
	}
}
