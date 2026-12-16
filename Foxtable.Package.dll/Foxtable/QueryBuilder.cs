using System;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200028C RID: 652
	[ComVisible(true)]
	[o_00__("0695")]
	public class QueryBuilder
	{
		// Token: 0x06001FBD RID: 8125 RVA: 0x000D14C2 File Offset: 0x000CF6C2
		public QueryBuilder()
		{
			this.oOoo._o_oO. = false;
			this.oo.O__Oo0__00O. = true;
			this.o__OO._ooO. = 30;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000D14E0 File Offset: 0x000CF6E0
		public QueryBuilder(string A_0)
		{
			this.oOoo._o_oO. = false;
			this.oo.O__Oo0__00O. = true;
			this.o__OO._ooO. = 30;
			this.TableName = A_0;
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x000D1505 File Offset: 0x000CF705
		// (set) Token: 0x06001FC0 RID: 8128 RVA: 0x000D150D File Offset: 0x000CF70D
		public string SelectString
		{
			get
			{
				return this.oOoo._o_oO.;
			}
			set
			{
				this.oOoo._o_oO. = value;
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x000D1516 File Offset: 0x000CF716
		// (set) Token: 0x06001FC2 RID: 8130 RVA: 0x000D151E File Offset: 0x000CF71E
		public string ConnectionName
		{
			get
			{
				return this.oo.O__Oo0__00O.;
			}
			set
			{
				this.oo.O__Oo0__00O. = value;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x000D1527 File Offset: 0x000CF727
		// (set) Token: 0x06001FC4 RID: 8132 RVA: 0x000D152F File Offset: 0x000CF72F
		public string TableName
		{
			get
			{
				return this.oo_O.__oo00__.;
			}
			set
			{
				this.oo_O.__oo00__. = value;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x000D1538 File Offset: 0x000CF738
		// (set) Token: 0x06001FC6 RID: 8134 RVA: 0x000D1540 File Offset: 0x000CF740
		public string TableCaption
		{
			get
			{
				return this.O_o.O_00oo.;
			}
			set
			{
				this.O_o.O_00oo. = value;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x000D1549 File Offset: 0x000CF749
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x000D1551 File Offset: 0x000CF751
		internal bool IsDataTable
		{
			get
			{
				return this.oOoo._o_oO.;
			}
			set
			{
				this.oOoo._o_oO. = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000D155A File Offset: 0x000CF75A
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x000D1562 File Offset: 0x000CF762
		public bool TableVisible
		{
			get
			{
				return this.oo.O__Oo0__00O.;
			}
			set
			{
				this.oo.O__Oo0__00O. = value;
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x000D156B File Offset: 0x000CF76B
		// (set) Token: 0x06001FCC RID: 8140 RVA: 0x000D1573 File Offset: 0x000CF773
		public int TimeOut
		{
			get
			{
				return this.o__OO._ooO.;
			}
			set
			{
				this.o__OO._ooO. = value;
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000D157C File Offset: 0x000CF77C
		public DataTable Build()
		{
			string a_ = "";
			DataTable result;
			if (Operators.CompareString(this.TableName, "", true) == 0 || Operators.CompareString(this.SelectString, "", true) == 0)
			{
				result = null;
			}
			else
			{
				if (this.IsDataTable)
				{
					a_ = "?";
				}
				string left = OO_00oOO.MainTable.Name;
				OleDbConnection oleDbConnection = null;
				OO00OOO oo00OOO = null;
				HttpClient httpClient = null;
				if (OO_00oOO.DataTables.Contains(this.TableName))
				{
					if (OO_00oOO.DataTables[this.TableName].AddByCode)
					{
						OO_00oOO.DataTables.Delete(this.TableName);
					}
					if (OO_00oOO.DataTables.Contains(this.TableName))
					{
						MessageBox.Show("表" + this.TableName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return null;
					}
				}
				if (Operators.CompareString(this.ConnectionName, "", true) > 0)
				{
					if (O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName))
					{
						oleDbConnection = O00O0_oo_.O.o0o_.()[this.ConnectionName];
						this.SelectString = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, this.SelectString, false);
					}
					else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.ConnectionName))
					{
						oo00OOO = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName];
						this.SelectString = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.SelectString, false);
						httpClient = oo00OOO.o_.O0O_O0o0.();
						httpClient.Select = this.SelectString;
						if (this.IsDataTable)
						{
							httpClient.FormData["Action"] = 1.ToString();
						}
						else
						{
							httpClient.FormData["Action"] = 2.ToString();
						}
					}
					if (oleDbConnection == null && oo00OOO == null)
					{
						MessageBox.Show("不存在名为\"" + this.ConnectionName + "\"的数据源！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return null;
					}
				}
				else
				{
					oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
				}
				OooOOo.O0o_ooo.o.(oleDbConnection, this.SelectString, this.TableName, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, a_, true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), this.TimeOut, null, this.ConnectionName, httpClient);
				if (OO_00oOO.DataTables.Contains(this.TableName))
				{
					OO_00oOO.DataTables[this.TableName].Oo0O._.();
					OO_00oOO.DataTables[this.TableName].AddByCode = true;
					OO_00oOO.DataTables[this.TableName].Caption = this.TableCaption;
					OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[this.TableName]);
					Main.O0.oOO00..O.0o_Oo0__.(this.TableName, this.TableVisible, false);
					if (Operators.CompareString(left, this.TableName, true) == 0)
					{
						OO_00oOO.MainTable = OO_00oOO.Tables[this.TableName];
					}
					result = OO_00oOO.DataTables[this.TableName];
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x04000D3B RID: 3387
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D3C RID: 3388
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D3D RID: 3389
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D3E RID: 3390
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D3F RID: 3391
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D40 RID: 3392
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D41 RID: 3393
		private int <<EMPTY_NAME>>;
	}
}
