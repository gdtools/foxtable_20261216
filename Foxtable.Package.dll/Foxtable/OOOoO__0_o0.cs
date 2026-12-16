using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000300 RID: 768
	[DefaultMember("Item")]
	internal class OOOoO__0_o0 : BindingSource
	{
		// Token: 0x0600281C RID: 10268 RVA: 0x0010CC18 File Offset: 0x0010AE18
		internal OOOoO__0_o0(Dictionary<string, OOOoO__0_o0> A_0, DataTable A_1)
		{
			base.CurrentChanged += this.o_._OO0_o__.;
			base.PositionChanged += this.oo0O.oo_O0__O.;
			if (A_1.DataSet == null)
			{
				base.DataSource = A_1;
			}
			else
			{
				base.DataSource = A_1.DataSet;
				base.DataMember = A_1.TableName;
			}
			this.ooo_.OO00. = A_1.TableName;
			this.oOo____O.O. = true;
			if (A_0 != null)
			{
				A_0.Add(this.oo0O.oo_O0__O.(), this);
			}
			if (A_1.PrimaryKey.Length == 1)
			{
				bool autoIncrement = A_1.PrimaryKey[0].AutoIncrement;
			}
			this.o0_000_O.OoOoo.(true);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x0010CCBC File Offset: 0x0010AEBC
		internal OOOoO__0_o0(DataTable A_0, string A_1)
		{
			base.CurrentChanged += this.o_._OO0_o__.;
			base.PositionChanged += this.oo0O.oo_O0__O.;
			lock (A_0)
			{
				DataView dataSource = new DataView(A_0);
				base.DataSource = dataSource;
				this.ooo_.OO00. = A_1;
				O00O0_oo_.o.0_o0.().Add(this.oo0O.oo_O0__O.(), this);
				if (A_0.PrimaryKey.Length == 1)
				{
					bool autoIncrement = A_0.PrimaryKey[0].AutoIncrement;
				}
				this.o0_000_O.OoOoo.(true);
			}
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x0010CD64 File Offset: 0x0010AF64
		internal OOOoO__0_o0(Dictionary<string, OOOoO__0_o0> A_0, OOOoO__0_o0 A_1, DataRelation A_2)
		{
			base.CurrentChanged += this.o_._OO0_o__.;
			base.PositionChanged += this.oo0O.oo_O0__O.;
			this.ooo_.OO00. = A_1;
			this.ooo_.OO00. = A_2;
			if (A_1.oo_Oo_Oo._oo.() == A_2.ParentTable)
			{
				base.DataSource = A_1;
				base.DataMember = A_2.RelationName;
				this.ooo_.OO00. = true;
				this.ooo_.OO00. = A_1.oo0O.oo_O0__O.() + "." + A_2.ChildTable.TableName;
			}
			else
			{
				base.DataSource = A_2.DataSet;
				base.DataMember = A_2.ParentTable.TableName;
				this.Oo0.0oo_o0. = true;
				this.ooo_.OO00. = A_1.oo0O.oo_O0__O.() + "." + A_2.ParentTable.TableName;
			}
			if (A_0 != null)
			{
				if (A_0.ContainsKey(this.oo0O.oo_O0__O.()))
				{
					return;
				}
				A_0.Add(this.oo0O.oo_O0__O.(), this);
			}
			DataTable table = this.oo_Oo_Oo._oo.().Table;
			if (table.PrimaryKey.Length == 1)
			{
				bool autoIncrement = table.PrimaryKey[0].AutoIncrement;
			}
			this.o0_000_O.OoOoo.(true);
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x0010CE85 File Offset: 0x0010B085
		internal bool <<EMPTY_NAME>>()
		{
			return this.O._OO_O0_ooO.;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x0010CE8D File Offset: 0x0010B08D
		internal void <<EMPTY_NAME>>(bool A_0)
		{
			this.O._OO_O0_ooO. = A_0;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x0010CE98 File Offset: 0x0010B098
		internal void <<EMPTY_NAME>>()
		{
			if (this.Oo_OOooO_.oo.())
			{
				base.Sort = "";
				return;
			}
			if (this.oo_Oo_Oo._oo.().Columns.Contains("_SortKey"))
			{
				base.Sort = "_SortKey";
				return;
			}
			base.Sort = "";
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x0010CEE7 File Offset: 0x0010B0E7
		internal bool <<EMPTY_NAME>>()
		{
			return Operators.CompareString(base.DataMember, "", true) == 0;
		}

		// Token: 0x06002823 RID: 10275 RVA: 0x0010CEFD File Offset: 0x0010B0FD
		internal bool <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x0010CF05 File Offset: 0x0010B105
		internal bool <<EMPTY_NAME>>()
		{
			return this.Oo0.0oo_o0.;
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x0010CF0D File Offset: 0x0010B10D
		internal bool <<EMPTY_NAME>>()
		{
			return this.oOo____O.O.;
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0010CF18 File Offset: 0x0010B118
		internal DataView <<EMPTY_NAME>>()
		{
			DataView result;
			if (this.O_.o_oOo_O.() != null && this.O_.o_oOo_O.().Count == 0)
			{
				result = new DataView(this.oo_Oo_Oo._oo.(), "", "", DataViewRowState.None);
			}
			else if (base.List is DataView)
			{
				result = (DataView)base.List;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x0010CF74 File Offset: 0x0010B174
		internal DataTable <<EMPTY_NAME>>()
		{
			DataTable result;
			if (this.O_.o_oOo_O.() != null)
			{
				if (this.Oo_OOooO_.oo.())
				{
					result = this.O_.o_oOo_O.().ParentTable;
				}
				else
				{
					result = this.O_.o_oOo_O.().ChildTable;
				}
			}
			else
			{
				result = this.oo_Oo_Oo._oo.().Table;
			}
			return result;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x0010CFBA File Offset: 0x0010B1BA
		internal OOOoO__0_o0 <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x0010CFC2 File Offset: 0x0010B1C2
		internal string <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x0010CFCA File Offset: 0x0010B1CA
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.ooo_.OO00. = A_0;
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x0010CFD3 File Offset: 0x0010B1D3
		internal DataRelation <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x0010CFDC File Offset: 0x0010B1DC
		internal DataRowView <<EMPTY_NAME>>()
		{
			DataRowView result;
			if (base.Position < 0 || base.Current == null)
			{
				result = null;
			}
			else
			{
				result = (DataRowView)base.Current;
			}
			return result;
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x0010D00C File Offset: 0x0010B20C
		internal int <<EMPTY_NAME>>(DataRow A_0)
		{
			DataView dataView = this.oo_Oo_Oo._oo.();
			if (A_0.Table == this.oo_Oo_Oo._oo.())
			{
				for (int i = base.Position; i >= 0; i += -1)
				{
					if (dataView[i].Row == A_0)
					{
						return i;
					}
				}
				int num = base.Position + 1;
				int num2 = dataView.Count - 1;
				for (int j = num; j <= num2; j++)
				{
					if (dataView[j].Row == A_0)
					{
						return j;
					}
				}
			}
			else
			{
				int num3 = dataView.Count - 1;
				for (int k = 0; k <= num3; k++)
				{
					bool flag = true;
					foreach (DataColumn dataColumn in this.oo_Oo_Oo._oo.().PrimaryKey)
					{
						if (Operators.CompareString(dataView[k][dataColumn.ColumnName].ToString(), A_0[dataColumn.ColumnName].ToString(), true) != 0)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						return k;
					}
				}
			}
			return -1;
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x0010D11B File Offset: 0x0010B31B
		internal string <<EMPTY_NAME>>()
		{
			return base.Filter;
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x0010D123 File Offset: 0x0010B323
		internal void <<EMPTY_NAME>>(string A_0)
		{
			base.Filter = A_0;
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x0010D12C File Offset: 0x0010B32C
		internal string <<EMPTY_NAME>>()
		{
			return this.o_.0oO.;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x0010D134 File Offset: 0x0010B334
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o_.0oO. = A_0;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x0010D140 File Offset: 0x0010B340
		public override string get_Filter()
		{
			string result;
			if (this.O_o_.00oo__0o.())
			{
				result = this.o._0OO_OoO_o_o.();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x0010D168 File Offset: 0x0010B368
		public override void set_Filter(string value)
		{
			if (this.oo_Oo_Oo._oo.() != null && this.oo_Oo_Oo._oo.().IsEdit)
			{
				this.oo_Oo_Oo._oo.().EndEdit();
			}
			FilterEventArgs filterEventArgs = new FilterEventArgs(OO_00oOO.Tables[this.oo0O.oo_O0__O.()], value);
			string a_ = "BeforeFilter";
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
			{
				filterEventArgs
			}, false, this.oo_Oo_Oo._oo.().TableName, false);
			if (!filterEventArgs.Cancel && OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.BeforeFilter)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					filterEventArgs
				}, false, "全局表事件", false);
			}
			if (!filterEventArgs.Cancel)
			{
				OO_00oOO.Tables[this.oo0O.oo_O0__O.()].Oo0OO__.o.();
				value = filterEventArgs.Filter;
				if (Operators.CompareString(filterEventArgs.Filter, "", true) > 0)
				{
					this.oo0O.oo_O0__O.(filterEventArgs.Filter);
				}
				this.o_.0oO.(Operators.CompareString(value, "", true) > 0);
				DataRow dataRow = null;
				int position = base.Position;
				if (this.oo_Oo_Oo._oo.() != null)
				{
					dataRow = this.oo_Oo_Oo._oo.().Row;
				}
				if (this.O_O_OoO.0O.() || this.oO.0oo0.())
				{
					this.o0_000_O.OoOoo.(false);
					try
					{
						base.Filter = value;
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].foxGrid.O00oOo0.o.(true);
						goto IL_4D5;
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "");
						goto IL_4D5;
					}
					finally
					{
						this.o0_000_O.OoOoo.(true);
						if ((this.oo_Oo_Oo._oo.() != null && this.oo_Oo_Oo._oo.().Row != dataRow) || (this.oo_Oo_Oo._oo.() == null && dataRow != null))
						{
							this.o_._OO0_o__.();
						}
						if (base.Position != position)
						{
							this.oo0O.oo_O0__O.();
						}
					}
				}
				if (!this.Oo_OOooO_.oo.())
				{
					try
					{
						this.o0_000_O.OoOoo.(false);
						try
						{
							foreach (Table table in OO_00oOO.Tables)
							{
								if (table.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
								{
									table.View.o0_000_O.OoOoo.(false);
									table.StopRedraw();
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].StopRedraw();
						base.Filter = "False";
						Dictionary<DataColumn, string> a_3 = OooOOoOOo.OoO___._O0.(this.oo_Oo_Oo._oo.());
						DataRow[] array = this.oo_Oo_Oo._oo.().Select("[System_Filter_Temporary] Is Not Null");
						checked
						{
							for (int i = 0; i < array.Length; i++)
							{
								array[i]["System_Filter_Temporary"] = DBNull.Value;
							}
							if (Operators.CompareString(value, "", true) > 0)
							{
								DataRow[] array2 = this.oo_Oo_Oo._oo.().Select(value);
								for (int j = 0; j < array2.Length; j++)
								{
									array2[j]["System_Filter_Temporary"] = 1;
								}
								value = "[System_Filter_Temporary] = 1";
							}
							OooOOoOOo.o__o0__O_0O.0_.(a_3);
							base.Filter = value;
						}
						base.Position = Math.Max(0, Math.Min(position, this.Count - 1));
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].foxGrid.O00oOo0.o.(true);
						goto IL_4D5;
					}
					catch (Exception a_4)
					{
						O0_0_O__.o0OOo__._o.(a_4, "");
						goto IL_4D5;
					}
					finally
					{
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].ResumeRedraw();
						this.o0_000_O.OoOoo.(true);
						try
						{
							foreach (Table table2 in OO_00oOO.Tables)
							{
								if (table2.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
								{
									table2.ResumeRedraw();
									table2.View.o0_000_O.OoOoo.(true);
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
						if ((this.oo_Oo_Oo._oo.() != null && this.oo_Oo_Oo._oo.().Row != dataRow) || (this.oo_Oo_Oo._oo.() == null && dataRow != null))
						{
							this.o_._OO0_o__.();
							try
							{
								foreach (Table table3 in OO_00oOO.Tables)
								{
									if (table3.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
									{
										table3.View.o_._OO0_o__.();
										table3.View.oo0O.oo_O0__O.();
									}
								}
							}
							finally
							{
								IEnumerator<Table> enumerator3;
								if (enumerator3 != null)
								{
									enumerator3.Dispose();
								}
							}
						}
						if (base.Position != position)
						{
							this.oo0O.oo_O0__O.();
						}
					}
				}
				if (this.O_.o_oOo_O.().oo_Oo_Oo._oo.() == null)
				{
					base.Filter = "False";
				}
				else
				{
					DataRow row = this.O_.o_oOo_O.().oo_Oo_Oo._oo.().Row;
					string text = this.oo0O.oo_O0__O.(row, this.O_.o_oOo_O.());
					if (Operators.CompareString(value, "", true) > 0)
					{
						text = text + " And " + value;
					}
					base.Filter = text;
				}
				IL_4D5:
				a_ = "AfterFilter";
				O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
				{
					filterEventArgs
				}, false, this.oo_Oo_Oo._oo.().TableName, false);
				if (OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.AfterFilter)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						filterEventArgs
					}, false, "全局表事件", false);
				}
			}
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x0010D774 File Offset: 0x0010B974
		internal bool <<EMPTY_NAME>>()
		{
			return this.O0o_0_0o.00oo.;
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x0010D77C File Offset: 0x0010B97C
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0o_0_0o.00oo. = A_0;
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x0010D788 File Offset: 0x0010B988
		private string <<EMPTY_NAME>>(DataRow A_0, DataRelation A_1)
		{
			string text = "";
			int num = A_1.ChildColumns.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(text, "", true) > 0)
				{
					text += " And ";
				}
				if (A_0.IsNull(A_1.ChildColumns[i]))
				{
					text = text + "[" + A_1.ParentColumns[i].ColumnName + "] is null";
				}
				else
				{
					string text2;
					if (A_1.ChildColumns[i].DataType == typeof(string))
					{
						text2 = "'";
					}
					else if (A_1.ChildColumns[i].DataType == typeof(DateTime))
					{
						text2 = "#";
					}
					else
					{
						text2 = "";
					}
					text = string.Concat(new string[]
					{
						text,
						"[",
						A_1.ParentColumns[i].ColumnName,
						"] = ",
						text2,
						A_0[A_1.ChildColumns[i]].ToString(),
						text2
					});
				}
			}
			return text;
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x0010D8A3 File Offset: 0x0010BAA3
		public string <<EMPTY_NAME>>()
		{
			return this.oOo____O.O.;
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x0010D8AB File Offset: 0x0010BAAB
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.oOo____O.O. = A_0;
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x0010D8B4 File Offset: 0x0010BAB4
		public string <<EMPTY_NAME>>()
		{
			string result;
			if (this.oO___O0.oOO.())
			{
				result = this.o_._OO0_o__.();
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x0010D8DC File Offset: 0x0010BADC
		public void <<EMPTY_NAME>>(string A_0)
		{
			if (this.oo_Oo_Oo._oo.() != null && this.oo_Oo_Oo._oo.().IsEdit)
			{
				this.oo_Oo_Oo._oo.().EndEdit();
			}
			SortEventArgs sortEventArgs = new SortEventArgs(OO_00oOO.Tables[this.oo0O.oo_O0__O.()], A_0);
			string a_ = "BeforeSort";
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
			{
				sortEventArgs
			}, false, this.oo_Oo_Oo._oo.().TableName, false);
			if (!sortEventArgs.Cancel && OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.BeforeSort)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					sortEventArgs
				}, false, "全局表事件", false);
			}
			if (!sortEventArgs.Cancel)
			{
				OO_00oOO.Tables[this.oo0O.oo_O0__O.()].ClearCheckedRows();
				OO_00oOO.Tables[this.oo0O.oo_O0__O.()].Oo0OO__.o.();
				if (Operators.CompareString(sortEventArgs.Sort, "", true) > 0)
				{
					this.o_.0oO.(sortEventArgs.Sort);
				}
				A_0 = sortEventArgs.Sort;
				this.O_oo0.Ooo.(Operators.CompareString(A_0, "", true) > 0);
				if (Operators.CompareString(A_0, "", true) == 0)
				{
					this.o0_000_O.OoOoo.();
					OO_00oOO.Tables[this.oo0O.oo_O0__O.()].foxGrid.O00oOo0.o.(true);
				}
				else if (this.O_O_OoO.0O.() || this.oO.0oo0.() || this.Oo_OOooO_.oo.() || Operators.CompareString(A_0.Trim(new char[]
				{
					'[',
					']'
				}), "System_Sort_Temporary", true) == 0)
				{
					base.Sort = A_0;
					OO_00oOO.Tables[this.oo0O.oo_O0__O.()].foxGrid.O00oOo0.o.(true);
				}
				else
				{
					string filter = base.Filter;
					int position = base.Position;
					DataRow dataRow = null;
					if (this.oo_Oo_Oo._oo.() != null)
					{
						dataRow = this.oo_Oo_Oo._oo.().Row;
					}
					DataRow[] array = this.oo_Oo_Oo._oo.().Select(this.oOOo0.oO0oO0.(), A_0);
					try
					{
						this.o0_000_O.OoOoo.(false);
						try
						{
							foreach (Table table in OO_00oOO.Tables)
							{
								if (table.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
								{
									table.View.o0_000_O.OoOoo.(false);
									table.StopRedraw();
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].StopRedraw();
						base.Filter = "False";
						Dictionary<DataColumn, string> a_2 = OooOOoOOo.OoO___._O0.(this.oo_Oo_Oo._oo.());
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							array[i]["System_Sort_Temporary"] = i;
						}
						OooOOoOOo.o__o0__O_0O.0_.(a_2);
						base.Filter = filter;
						base.Sort = "[System_Sort_Temporary]," + this.o_._OO0_o__.();
						base.Position = Math.Max(0, Math.Min(position, this.Count - 1));
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].foxGrid.O00oOo0.o.(true);
					}
					catch (Exception a_3)
					{
						O0_0_O__.o0OOo__._o.(a_3, "");
					}
					finally
					{
						OO_00oOO.Tables[this.oo0O.oo_O0__O.()].ResumeRedraw();
						this.o0_000_O.OoOoo.(true);
						try
						{
							foreach (Table table2 in OO_00oOO.Tables)
							{
								if (table2.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
								{
									table2.ResumeRedraw();
									table2.View.o0_000_O.OoOoo.(true);
								}
							}
						}
						finally
						{
							IEnumerator<Table> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
						if ((this.oo_Oo_Oo._oo.() != null && this.oo_Oo_Oo._oo.().Row != dataRow) || (this.oo_Oo_Oo._oo.() == null && dataRow != null))
						{
							this.o_._OO0_o__.();
							try
							{
								foreach (Table table3 in OO_00oOO.Tables)
								{
									if (table3.Name.StartsWith(this.oo0O.oo_O0__O.() + "."))
									{
										table3.View.o_._OO0_o__.();
										table3.View.oo0O.oo_O0__O.();
									}
								}
							}
							finally
							{
								IEnumerator<Table> enumerator3;
								if (enumerator3 != null)
								{
									enumerator3.Dispose();
								}
							}
						}
						if (base.Position != position)
						{
							this.oo0O.oo_O0__O.();
						}
					}
				}
				a_ = "AfterSort";
				O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
				{
					sortEventArgs
				}, false, this.oo_Oo_Oo._oo.().TableName, false);
				if (OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.AfterSort)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						sortEventArgs
					}, false, "全局表事件", false);
				}
			}
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0010DE38 File Offset: 0x0010C038
		internal bool <<EMPTY_NAME>>()
		{
			return this.Oo0O.O.;
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x0010DE40 File Offset: 0x0010C040
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.Oo0O.O. = A_0;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x0010DE4C File Offset: 0x0010C04C
		internal DataRowView <<EMPTY_NAME>>(int A_0)
		{
			DataRowView result;
			if (A_0 < 0 || A_0 > base.List.Count - 1)
			{
				result = null;
			}
			else
			{
				result = (DataRowView)base.List[A_0];
			}
			return result;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x0010DE84 File Offset: 0x0010C084
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if ((this.O_.o_oOo_O.() & OO_00oOO.SystemReady) && OO_00oOO.Tables.get_Contains(this.oo0O.oo_O0__O.()) && base.List != null && O00O0_oo_.o0._OO.() != null && O00O0_oo_.o0._OO.().Tables.Contains(this.oo_Oo_Oo._oo.().TableName) && O00O0_oo_.o0._OO.().Tables[this.oo_Oo_Oo._oo.().TableName] == this.oo_Oo_Oo._oo.())
			{
				this.o_._OO0_o__.();
			}
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x0010DF04 File Offset: 0x0010C104
		internal void <<EMPTY_NAME>>()
		{
			if (!OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].IsDeletingRows)
			{
				Main.O0.oOO00..o00.oOOo0oOo_. = true;
				TableEventArgs tableEventArgs = new TableEventArgs(OO_00oOO.Tables[this.oo0O.oo_O0__O.()]);
				string a_ = "CurrentChanged";
				if (OO_00oOO.Tables[this.oo0O.oo_O0__O.()].o_O0OO0_o.o0. == null)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
					{
						tableEventArgs
					}, false, this.oo_Oo_Oo._oo.().TableName, false);
				}
				else
				{
					O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Tables[this.oo0O.oo_O0__O.()].o_O0OO0_o.o0., a_, new object[]
					{
						tableEventArgs
					}, false, this.oo_Oo_Oo._oo.().TableName, false);
				}
				if (OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.CurrentChanged)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						tableEventArgs
					}, false, "全局表事件", false);
				}
				a_ = "CurrentChanged_" + Conversions.ToString(Main.O0.oOO00..oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, new object[]
				{
					tableEventArgs
				}, false, "菜单", false);
				try
				{
					foreach (OOOoO__0_o0 ooooO__0_o in O00O0_oo_.o.0_o0.().Values)
					{
						if (ooooO__0_o.O_.o_oOo_O.() == this && ooooO__0_o.Oo_OOooO_.oo.())
						{
							ooooO__0_o.set_Filter(ooooO__0_o.get_Filter());
						}
					}
				}
				finally
				{
					Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x06002840 RID: 10304 RVA: 0x0010E0B8 File Offset: 0x0010C2B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if ((this.O_.o_oOo_O.() & OO_00oOO.SystemReady) && OO_00oOO.Tables.get_Contains(this.oo0O.oo_O0__O.()) && base.List != null && O00O0_oo_.o0._OO.() != null && O00O0_oo_.o0._OO.().Tables.Contains(this.oo_Oo_Oo._oo.().TableName) && O00O0_oo_.o0._OO.().Tables[this.oo_Oo_Oo._oo.().TableName] == this.oo_Oo_Oo._oo.())
			{
				this.oo0O.oo_O0__O.();
			}
		}

		// Token: 0x06002841 RID: 10305 RVA: 0x0010E138 File Offset: 0x0010C338
		internal void <<EMPTY_NAME>>()
		{
			if (!OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].IsDeletingRows)
			{
				TableEventArgs tableEventArgs = new TableEventArgs(OO_00oOO.Tables[this.oo0O.oo_O0__O.()]);
				string a_ = "PositionChanged";
				if (OO_00oOO.Tables[this.oo0O.oo_O0__O.()].o_O0OO0_o.o0. == null)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
					{
						tableEventArgs
					}, false, this.oo_Oo_Oo._oo.().TableName, false);
				}
				else
				{
					O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Tables[this.oo0O.oo_O0__O.()].o_O0OO0_o.o0., a_, new object[]
					{
						tableEventArgs
					}, false, this.oo_Oo_Oo._oo.().TableName, false);
				}
				if (OO_00oOO.DataTables[this.oo_Oo_Oo._oo.().TableName].GlobalHandler.PositionChanged)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						tableEventArgs
					}, false, "全局表事件", false);
				}
				a_ = "PositionChanged_" + Conversions.ToString(Main.O0.oOO00..oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_, new object[]
				{
					tableEventArgs
				}, false, "菜单", false);
			}
		}

		// Token: 0x040010AF RID: 4271
		private OOOoO__0_o0 <<EMPTY_NAME>>;

		// Token: 0x040010B0 RID: 4272
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B1 RID: 4273
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B2 RID: 4274
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B3 RID: 4275
		private string <<EMPTY_NAME>>;

		// Token: 0x040010B4 RID: 4276
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040010B5 RID: 4277
		private DataRelation <<EMPTY_NAME>>;

		// Token: 0x040010B6 RID: 4278
		private string <<EMPTY_NAME>>;

		// Token: 0x040010B7 RID: 4279
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B8 RID: 4280
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010B9 RID: 4281
		private string <<EMPTY_NAME>>;

		// Token: 0x040010BA RID: 4282
		internal bool <<EMPTY_NAME>>;
	}
}
