using System;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 查询表生成器
	/// </summary>
	// Token: 0x0200029C RID: 668
	[o_00__("0695")]
	[ComVisible(true)]
	public class QueryBuilder
	{
		// Token: 0x060021E2 RID: 8674 RVA: 0x000F105E File Offset: 0x000EF25E
		public QueryBuilder()
		{
			this.oOoo._o_oO. = false;
			this.oo.O__Oo0__00O. = true;
			this.o__OO._ooO. = 30;
		}

		/// <param name="TableName">表名</param>
		// Token: 0x060021E3 RID: 8675 RVA: 0x000F107C File Offset: 0x000EF27C
		public QueryBuilder(string A_0)
		{
			this.oOoo._o_oO. = false;
			this.oo.O__Oo0__00O. = true;
			this.o__OO._ooO. = 30;
			this.TableName = A_0;
		}

		/// <summary>
		/// Select语句
		/// </summary>
		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000F10A1 File Offset: 0x000EF2A1
		// (set) Token: 0x060021E5 RID: 8677 RVA: 0x000F10A9 File Offset: 0x000EF2A9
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

		/// <summary>
		/// 数据源名称
		/// </summary>
		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x000F10B2 File Offset: 0x000EF2B2
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x000F10BA File Offset: 0x000EF2BA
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

		/// <summary>
		/// 表名
		/// </summary>
		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x000F10C3 File Offset: 0x000EF2C3
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x000F10CB File Offset: 0x000EF2CB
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

		/// <summary>
		/// 表标题
		/// </summary>
		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000F10D4 File Offset: 0x000EF2D4
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x000F10DC File Offset: 0x000EF2DC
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

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000F10E5 File Offset: 0x000EF2E5
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x000F10ED File Offset: 0x000EF2ED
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

		/// <summary>
		/// 设置生成的Table的Visible属性
		/// </summary>
		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000F10F6 File Offset: 0x000EF2F6
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x000F10FE File Offset: 0x000EF2FE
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

		/// <summary>
		/// 超时时限，默认30秒
		/// </summary>
		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000F1107 File Offset: 0x000EF307
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x000F110F File Offset: 0x000EF30F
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

		/// <summary>
		/// 生成表
		/// </summary>
		// Token: 0x060021F2 RID: 8690 RVA: 0x000F1118 File Offset: 0x000EF318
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

		// Token: 0x04000E21 RID: 3617
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E22 RID: 3618
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E23 RID: 3619
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E24 RID: 3620
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E25 RID: 3621
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E26 RID: 3622
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E27 RID: 3623
		private int <<EMPTY_NAME>>;
	}
}
