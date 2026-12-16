using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200030F RID: 783
	[DefaultMember("Item")]
	internal class OOOoO__0_o0 : BindingSource
	{
		// Token: 0x06002A3B RID: 10811 RVA: 0x0012C0BC File Offset: 0x0012A2BC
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

		// Token: 0x06002A3C RID: 10812 RVA: 0x0012C160 File Offset: 0x0012A360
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

		// Token: 0x06002A3D RID: 10813 RVA: 0x0012C208 File Offset: 0x0012A408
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

		// Token: 0x06002A3E RID: 10814 RVA: 0x0012C329 File Offset: 0x0012A529
		internal bool <<EMPTY_NAME>>()
		{
			return this.O._OO_O0_ooO.;
		}

		// Token: 0x06002A3F RID: 10815 RVA: 0x0012C331 File Offset: 0x0012A531
		internal void <<EMPTY_NAME>>(bool A_0)
		{
			this.O._OO_O0_ooO. = A_0;
		}

		// Token: 0x06002A40 RID: 10816 RVA: 0x0012C33C File Offset: 0x0012A53C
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

		// Token: 0x06002A41 RID: 10817 RVA: 0x0012C38B File Offset: 0x0012A58B
		internal bool <<EMPTY_NAME>>()
		{
			return Operators.CompareString(base.DataMember, "", true) == 0;
		}

		// Token: 0x06002A42 RID: 10818 RVA: 0x0012C3A1 File Offset: 0x0012A5A1
		internal bool <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x0012C3A9 File Offset: 0x0012A5A9
		internal bool <<EMPTY_NAME>>()
		{
			return this.Oo0.0oo_o0.;
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x0012C3B1 File Offset: 0x0012A5B1
		internal bool <<EMPTY_NAME>>()
		{
			return this.oOo____O.O.;
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x0012C3BC File Offset: 0x0012A5BC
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

		// Token: 0x06002A46 RID: 10822 RVA: 0x0012C418 File Offset: 0x0012A618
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

		// Token: 0x06002A47 RID: 10823 RVA: 0x0012C45E File Offset: 0x0012A65E
		internal OOOoO__0_o0 <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x0012C466 File Offset: 0x0012A666
		internal string <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x0012C46E File Offset: 0x0012A66E
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.ooo_.OO00. = A_0;
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x0012C477 File Offset: 0x0012A677
		internal DataRelation <<EMPTY_NAME>>()
		{
			return this.ooo_.OO00.;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x0012C480 File Offset: 0x0012A680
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

		// Token: 0x06002A4C RID: 10828 RVA: 0x0012C4B0 File Offset: 0x0012A6B0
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

		// Token: 0x06002A4D RID: 10829 RVA: 0x0012C5BF File Offset: 0x0012A7BF
		internal string <<EMPTY_NAME>>()
		{
			return base.Filter;
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x0012C5C7 File Offset: 0x0012A7C7
		internal void <<EMPTY_NAME>>(string A_0)
		{
			base.Filter = A_0;
		}

		// Token: 0x06002A4F RID: 10831 RVA: 0x0012C5D0 File Offset: 0x0012A7D0
		internal string <<EMPTY_NAME>>()
		{
			return this.o_.0oO.;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x0012C5D8 File Offset: 0x0012A7D8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o_.0oO. = A_0;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x0012C5E4 File Offset: 0x0012A7E4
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

		// Token: 0x06002A52 RID: 10834 RVA: 0x0012C60C File Offset: 0x0012A80C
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

		// Token: 0x06002A53 RID: 10835 RVA: 0x0012CC18 File Offset: 0x0012AE18
		internal bool <<EMPTY_NAME>>()
		{
			return this.O0o_0_0o.00oo.;
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x0012CC20 File Offset: 0x0012AE20
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0o_0_0o.00oo. = A_0;
		}

		// Token: 0x06002A55 RID: 10837 RVA: 0x0012CC2C File Offset: 0x0012AE2C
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

		// Token: 0x06002A56 RID: 10838 RVA: 0x0012CD47 File Offset: 0x0012AF47
		public string <<EMPTY_NAME>>()
		{
			return this.oOo____O.O.;
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x0012CD4F File Offset: 0x0012AF4F
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.oOo____O.O. = A_0;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x0012CD58 File Offset: 0x0012AF58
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

		// Token: 0x06002A59 RID: 10841 RVA: 0x0012CD80 File Offset: 0x0012AF80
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

		// Token: 0x06002A5A RID: 10842 RVA: 0x0012D2DC File Offset: 0x0012B4DC
		internal bool <<EMPTY_NAME>>()
		{
			return this.Oo0O.O.;
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x0012D2E4 File Offset: 0x0012B4E4
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.Oo0O.O. = A_0;
		}

		// Token: 0x06002A5C RID: 10844 RVA: 0x0012D2F0 File Offset: 0x0012B4F0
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

		// Token: 0x06002A5D RID: 10845 RVA: 0x0012D328 File Offset: 0x0012B528
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if ((this.O_.o_oOo_O.() & OO_00oOO.SystemReady) && OO_00oOO.Tables.get_Contains(this.oo0O.oo_O0__O.()) && base.List != null && O00O0_oo_.o0._OO.() != null && O00O0_oo_.o0._OO.().Tables.Contains(this.oo_Oo_Oo._oo.().TableName) && O00O0_oo_.o0._OO.().Tables[this.oo_Oo_Oo._oo.().TableName] == this.oo_Oo_Oo._oo.())
			{
				this.o_._OO0_o__.();
			}
		}

		// Token: 0x06002A5E RID: 10846 RVA: 0x0012D3A8 File Offset: 0x0012B5A8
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

		// Token: 0x06002A5F RID: 10847 RVA: 0x0012D55C File Offset: 0x0012B75C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if ((this.O_.o_oOo_O.() & OO_00oOO.SystemReady) && OO_00oOO.Tables.get_Contains(this.oo0O.oo_O0__O.()) && base.List != null && O00O0_oo_.o0._OO.() != null && O00O0_oo_.o0._OO.().Tables.Contains(this.oo_Oo_Oo._oo.().TableName) && O00O0_oo_.o0._OO.().Tables[this.oo_Oo_Oo._oo.().TableName] == this.oo_Oo_Oo._oo.())
			{
				this.oo0O.oo_O0__O.();
			}
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x0012D5DC File Offset: 0x0012B7DC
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

		// Token: 0x0400117F RID: 4479
		private OOOoO__0_o0 <<EMPTY_NAME>>;

		// Token: 0x04001180 RID: 4480
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001181 RID: 4481
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001182 RID: 4482
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001183 RID: 4483
		private string <<EMPTY_NAME>>;

		// Token: 0x04001184 RID: 4484
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04001185 RID: 4485
		private DataRelation <<EMPTY_NAME>>;

		// Token: 0x04001186 RID: 4486
		private string <<EMPTY_NAME>>;

		// Token: 0x04001187 RID: 4487
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001188 RID: 4488
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001189 RID: 4489
		private string <<EMPTY_NAME>>;

		// Token: 0x0400118A RID: 4490
		internal bool <<EMPTY_NAME>>;
	}
}
