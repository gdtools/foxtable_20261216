using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Foxtable.My.Resources;
using Foxtable.RibbonMenu;
using Foxtable.Syscmd;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200029C RID: 668
	[ComVisible(true)]
	[o_00__("1584")]
	public class DataTable
	{
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x000DE3C5 File Offset: 0x000DC5C5
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x000DE3D0 File Offset: 0x000DC5D0
		internal virtual DataTable _DataTable
		{
			[CompilerGenerated]
			get
			{
				return this.oO_O_O_.oOoO0_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DataColumnChangeEventHandler value2 = new DataColumnChangeEventHandler(this.O_O__O0o0.oO.);
				DataColumnChangeEventHandler value3 = new DataColumnChangeEventHandler(this.o.O0OoOOo.);
				DataTableNewRowEventHandler value4 = new DataTableNewRowEventHandler(this.ooo_oO0O_.o0O.);
				DataRowChangeEventHandler value5 = new DataRowChangeEventHandler(this.o_.o_OOOoo.);
				DataRowChangeEventHandler value6 = new DataRowChangeEventHandler(this.O_O__O0o0.oO.);
				DataRowChangeEventHandler value7 = new DataRowChangeEventHandler(this.o.O0OoOOo.);
				DataTable dataTable = this.oO_O_O_.oOoO0_.;
				if (dataTable != null)
				{
					dataTable.ColumnChanged -= value2;
					dataTable.ColumnChanging -= value3;
					dataTable.TableNewRow -= value4;
					dataTable.RowChanged -= value5;
					dataTable.RowDeleted -= value6;
					dataTable.RowDeleting -= value7;
				}
				this.oO_O_O_.oOoO0_. = value;
				dataTable = this.oO_O_O_.oOoO0_.;
				if (dataTable != null)
				{
					dataTable.ColumnChanged += value2;
					dataTable.ColumnChanging += value3;
					dataTable.TableNewRow += value4;
					dataTable.RowChanged += value5;
					dataTable.RowDeleted += value6;
					dataTable.RowDeleting += value7;
				}
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000DE4B0 File Offset: 0x000DC6B0
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x000DE4B8 File Offset: 0x000DC6B8
		internal virtual OleDbDataAdapter _Adapter
		{
			[CompilerGenerated]
			get
			{
				return this.oO_O_O_.oOoO0_.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				OleDbRowUpdatedEventHandler value2 = new OleDbRowUpdatedEventHandler(this.o0__o_.00_0000.);
				OleDbDataAdapter oleDbDataAdapter = this.oO_O_O_.oOoO0_.;
				if (oleDbDataAdapter != null)
				{
					oleDbDataAdapter.RowUpdated -= value2;
				}
				this.oO_O_O_.oOoO0_. = value;
				oleDbDataAdapter = this.oO_O_O_.oOoO0_.;
				if (oleDbDataAdapter != null)
				{
					oleDbDataAdapter.RowUpdated += value2;
				}
			}
		}

		// Token: 0x06002193 RID: 8595 RVA: 0x000DE4FB File Offset: 0x000DC6FB
		internal DataTable(DataTable A_0, OleDbDataAdapter A_1, OleDbConnection A_2, string A_3, DataSet A_4) : this(A_0, A_1, A_2, A_3, A_4, null)
		{
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x000DE50C File Offset: 0x000DC70C
		internal DataTable(DataTable A_0, OleDbDataAdapter A_1, OleDbConnection A_2, string A_3, DataSet A_4, HttpClient A_5)
		{
			this.O.O00_O. = new GlobalEvents();
			this.OO_o0._O0O0. = null;
			this.o._oo. = null;
			this.OO_o0._O0O0. = null;
			this.o_0o._o0OO__O0. = null;
			this.o_oO._. = null;
			this.o_0o._o0OO__O0. = new DataTableProperty(this);
			this.o_.o__OOo. = new LookAndFeelProperty();
			this.o._o0Oo_o. = true;
			this.o.O_o___Ooo00. = false;
			this.O__0O00oO0.0O. = true;
			this.o0OOoOo._Oo0__. = true;
			this.oo.O0. = true;
			this.ooO0O._. = true;
			this.OO0_0_O_.0__0O. = true;
			this.O0oOO_.O_O_O0. = true;
			this.O._Oo. = true;
			this.o0o__O.OO. = true;
			this.OOo_._oo00_0. = true;
			this.O0O.Oo0. = true;
			this.oOOO.O. = false;
			this.o00_0oo.0. = true;
			this.o.OOo_Oo. = true;
			this.OoOOo0.o. = true;
			this.OooO000_O.o0oo. = true;
			this.O__.O0o. = true;
			this.OOo._00o_O0_. = null;
			this.o00_.0OoOO_. = null;
			this.O_ooOO__oo.O. = null;
			this.O0_Oo0O.00o_. = null;
			this.o._oo. = 0;
			this.O00_.OoO0Oo. = 0;
			this.oo.o00_. = 0;
			this.o._oo0_oOO0_. = 0;
			this.oo0o0_O0.o. = 30;
			this.o._oo. = DockArrageTypeEnum.TabPage;
			this.O00_.OoO0Oo. = DockArrageTypeEnum.TabPage;
			this.oO0O__O0_.0_. = null;
			this.o0_0OoOo.O. = false;
			this.Oo_.0Oo. = false;
			this.oooo0.0_oo. = null;
			this.O._0OOO. = null;
			this.O00.0O_OoO____. = null;
			this.oO.O0o. = -1;
			this.O00_O_O.O0Oo0. = false;
			this.OO.O0O0o__. = null;
			this.oo0O.0O. = null;
			this.O_O__.O. = false;
			this.oOoOO.oO0O. = true;
			this.OO_Oo.O____00. = null;
			this.o.0o_O. = null;
			this.OO0o._. = null;
			this.oO.O0oo0. = null;
			this.oo0o0_O0.o. = null;
			this.oo0_0oOo.O_O_. = null;
			this.O__O.o0OO_oO0o. = null;
			this.Oo0.0__0. = null;
			this.O_OoO0o.oo. = null;
			this.OO_.0o0O. = null;
			this.o0ooO.0. = null;
			this.o0_oOO0.0. = null;
			this.o.0O_. = null;
			this.o000___O.00O_. = null;
			this.o00_0.OO_0. = null;
			this.OOo__.0oo. = null;
			this.o__0oOo.__. = null;
			this.Ooo.OO. = null;
			this.o.O_o0oOo000OO. = null;
			this.o.___. = null;
			this.OOooOo.o. = false;
			this.oOo._. = new List<string>();
			this.O0OO.oO0OOO. = 200;
			this.oo_o0__.O. = "";
			this.o._oo. = BooleanEnum.Default;
			this.O0._oO_0O. = "(default)";
			this._DataTable = A_0;
			this._Adapter = A_1;
			this.OO_o0._O0O0. = A_2;
			this.o_oO._. = A_3;
			this.o._oo. = new DataRowCollection(A_0);
			if (!this._DataTable.Columns.Contains("_Locked"))
			{
				this._DataTable.Columns.Add("_Locked", typeof(bool));
				this.oOoOO.oO0O. = false;
			}
			if (this._DataTable.PrimaryKey.Length == 1 && !this._DataTable.PrimaryKey[0].AutoIncrement && A_2 != null && O__OO0__O.OO_.0oo00Oo0O_.(A_2) && O__OO0__O.O_0.Oooo.(this._DataTable.PrimaryKey[0].DataType))
			{
				DataRow dataRow = A_4.Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows.Find(new object[]
				{
					this.Name,
					"SEQUENCE",
					ExtendTablePropertyTypeEnum.SEQUENCE
				});
				if (dataRow != null && !dataRow.IsNull("Property"))
				{
					this.SEQUENCE = dataRow["Property"].ToString();
					this._DataTable.PrimaryKey[0].AutoIncrement = true;
					if (this._DataTable.Rows.Count == 0)
					{
						this._DataTable.PrimaryKey[0].AutoIncrementSeed = 1L;
					}
					else
					{
						this._DataTable.PrimaryKey[0].AutoIncrementSeed = Convert.ToInt64(RuntimeHelpers.GetObjectValue(this._DataTable.Compute("Max([" + this._DataTable.PrimaryKey[0].ColumnName + "])", ""))) + 1L;
					}
				}
				else
				{
					this.SEQUENCE = "@@@";
				}
			}
			if (this._DataTable.PrimaryKey.Length == 1 && this._DataTable.PrimaryKey[0].AutoIncrement)
			{
				this.o_0._. = this._DataTable.PrimaryKey[0].ColumnName;
			}
			if (this._DataTable.Columns.Contains("_SortKey"))
			{
				this.o._oo0oo0.(A_5);
			}
			if (!this._DataTable.Columns.Contains("System_Sort_Temporary"))
			{
				this._DataTable.Columns.Add("System_Sort_Temporary", typeof(double));
				this._DataTable.Columns.Add("System_Filter_Temporary", typeof(int));
				this._DataTable.Columns.Add("System_Filter_Unique", typeof(int));
			}
			if (this._Adapter != null)
			{
				if (this._Adapter.UpdateCommand == null)
				{
					this.o0OOoOo._Oo0__. = false;
				}
				string a_ = this.frd_SelectCommandString;
				string a_2 = this.LoadFilter;
				string a_3 = this.LoadTop;
				string a_4 = this.LoadOrder;
				OooOOoOOo.O.o__.(a_, ref a_2, ref a_3, ref this.OO.O0O0o__., ref this.oo0O.0O., ref a_4);
				this.LoadOrder = a_4;
				this.LoadTop = a_3;
				this.LoadFilter = a_2;
				this.O0_0oO.0o0_. = false;
			}
			else
			{
				Operators.CompareString(this.DataServer, "", true);
			}
			if (this._DataTable.ExtendedProperties.ContainsKey("foxtable.datatable"))
			{
				this._DataTable.ExtendedProperties.Remove("foxtable.datatable");
			}
			this._DataTable.ExtendedProperties.Add("foxtable.datatable", this);
			if (this._DataTable.Columns.Contains("sys_Hierarchy_Level"))
			{
				this.oO000.O000_o. = true;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000DEABA File Offset: 0x000DCCBA
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x000DEAC2 File Offset: 0x000DCCC2
		internal bool IsDeletingRows { get; set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000DEACB File Offset: 0x000DCCCB
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x000DEAD4 File Offset: 0x000DCCD4
		public DataTable BaseTable
		{
			get
			{
				return this._DataTable;
			}
			set
			{
				this._DataTable = value;
				if (this.oOO0Oo0._O_OO0. != null)
				{
					this.oOO0Oo0._O_OO0..ExtendedProperties.Clear();
					this.oOO0Oo0._O_OO0. = null;
				}
				this.o._oo. = null;
				this._Adapter = null;
				this.OO_o0._O0O0. = null;
				this.o_oO._. = null;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x000DEB23 File Offset: 0x000DCD23
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x000DEB2B File Offset: 0x000DCD2B
		internal DataTableProperty frd_Setting
		{
			get
			{
				return this.o_0o._o0OO__O0.;
			}
			set
			{
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x000DEB2D File Offset: 0x000DCD2D
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x000DEB35 File Offset: 0x000DCD35
		internal LookAndFeelProperty frd_LookAndFeel
		{
			get
			{
				return this.o_.o__OOo.;
			}
			set
			{
				this.o_.o__OOo. = value;
			}
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x000DEB3E File Offset: 0x000DCD3E
		internal void <<EMPTY_NAME>>()
		{
			this.OO_o0._O0O0. = new DataColCollection(this._DataTable);
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x000DEB54 File Offset: 0x000DCD54
		internal void <<EMPTY_NAME>>()
		{
			this.OO_o0._O0O0. = new DataColCollection(this._DataTable);
			if (this._DataTable.DataSet != null)
			{
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					this._DataTable.TableName,
					""
				});
				if (dataRow != null)
				{
					O__OO0__O.oO_OO0.OOoOO.(this.o_0o._o0OO__O0., Conversions.ToString(dataRow["Config"]), '\v');
				}
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					"{" + this._DataTable.TableName + "}",
					""
				});
				if (dataRow != null && !dataRow.IsNull("Config"))
				{
					O__OO0__O.oO_OO0.OOoOO.(this.frd_LookAndFeel, Conversions.ToString(dataRow["Config"]), '\v');
				}
				if (OO_00oOO.User.Type == UserTypeEnum.Developer && OO_00oOO.ModifierKey == Keys.Control)
				{
					this.O.O00_O. = Ooo_.O._00o.("", "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
				}
				else
				{
					this.o0o0.o.(false);
				}
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows.Find(new object[]
				{
					this.Name,
					"",
					ExtendTablePropertyTypeEnum.DockSetting
				});
				if (dataRow != null)
				{
					O__OO0__O.oO_OO0.OOoOO.(new DockSetting(this), Conversions.ToString(dataRow["Property"]), '\v');
				}
			}
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x000DED04 File Offset: 0x000DCF04
		internal void <<EMPTY_NAME>>(bool A_0)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = string.Concat(new string[]
				{
					OO_00oOO.ProjectPath,
					"Bin\\",
					OooOOo.ooo_O.0.(""),
					".DataTable.",
					OooOOo.o_o_.O_.(this.Name),
					".dll"
				});
				IL_50:
				num2 = 3;
				this.oOoo.oO__. = false;
				IL_59:
				num2 = 4;
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					goto IL_83;
				}
				IL_68:
				num2 = 5;
				byte[] rawAssembly = File.ReadAllBytes(text);
				IL_72:
				num2 = 6;
				this.O.O00_O. = Assembly.Load(rawAssembly);
				goto IL_8C;
				IL_83:
				num2 = 8;
				this.O.O00_O. = null;
				IL_8C:
				num2 = 9;
				this.O0O0._O0__0o.(this.O.O00_O.);
				IL_9B:
				goto IL_112;
				IL_9D:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_D3:
				goto IL_107;
				IL_D5:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_E5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_D5;
			}
			IL_107:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_112:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060021A0 RID: 8608 RVA: 0x000DEE3C File Offset: 0x000DD03C
		internal void <<EMPTY_NAME>>(Assembly A_0)
		{
			Type type = null;
			if (A_0 != null)
			{
				type = A_0.GetType("UserCode");
			}
			if (type != null)
			{
				this.oo0_0oOo.O_O_. = type.GetMethod("FilterRow");
				this.OO_Oo.O____00. = type.GetMethod("DrawCell");
				this.o.0o_O. = type.GetMethod("MouseEnterCell");
				this.OO0o._. = type.GetMethod("MouseLeaveCell");
				this.oO.O0oo0. = type.GetMethod("MouseHoverCell");
				this.oo0o0_O0.o. = type.GetMethod("BeforeDrawRow");
				this.O__O.o0OO_oO0o. = type.GetMethod("PrepareEdit");
				this.Oo0.0__0. = type.GetMethod("StartEdit");
				this.O_OoO0o.oo. = type.GetMethod("AfterEdit");
				this.OO_.0o0O. = type.GetMethod("BeforeSaveDataRow");
				this.o0ooO.0. = type.GetMethod("AfterSaveDataRow");
				this.o0_oOO0.0. = type.GetMethod("BeforeDeleteDataRow");
				this.o.0O_. = type.GetMethod("DataRowLockedChanging");
				this.o000___O.00O_. = type.GetMethod("DataRowLockedChanged");
				this.o00_0.OO_0. = type.GetMethod("DataColChanged");
				this.OOo__.0oo. = type.GetMethod("DataColChanging");
				this.o__0oOo.__. = type.GetMethod("DataRowAdding");
				this.Ooo.OO. = type.GetMethod("DataRowAdded");
				this.o.O_o0oOo000OO. = type.GetMethod("DataRowDeleted");
				this.o.___. = type.GetMethod("DataRowDeleting");
				return;
			}
			this.oo0_0oOo.O_O_. = null;
			this.OO_Oo.O____00. = null;
			this.o.0o_O. = null;
			this.OO0o._. = null;
			this.oO.O0oo0. = null;
			this.oo0o0_O0.o. = null;
			this.O__O.o0OO_oO0o. = null;
			this.Oo0.0__0. = null;
			this.O_OoO0o.oo. = null;
			this.OO_.0o0O. = null;
			this.o0ooO.0. = null;
			this.o0_oOO0.0. = null;
			this.o.0O_. = null;
			this.o000___O.00O_. = null;
			this.o00_0.OO_0. = null;
			this.OOo__.0oo. = null;
			this.o__0oOo.__. = null;
			this.Ooo.OO. = null;
			this.o.O_o0oOo000OO. = null;
			this.o.___. = null;
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x000DF041 File Offset: 0x000DD241
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x000DF049 File Offset: 0x000DD249
		internal OleDbConnection frd_Connection
		{
			get
			{
				return this.OO_o0._O0O0.;
			}
			set
			{
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000DF04C File Offset: 0x000DD24C
		[o_00__("2343")]
		public int SourceType
		{
			get
			{
				int result;
				if (this.OO_o0._O0O0. != null)
				{
					result = (int)OooOOoOOo.oOooo_.OO_0o0.(this.OO_o0._O0O0.);
				}
				else if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					int oo.o00. = (int)O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].Oo.o00.;
					if (oo.o00. >= 1 && oo.o00. <= 3)
					{
						result = oo.o00.;
					}
				}
				else
				{
					result = 0;
				}
				return result;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x000DF0A8 File Offset: 0x000DD2A8
		// (set) Token: 0x060021A5 RID: 8613 RVA: 0x000DF0B0 File Offset: 0x000DD2B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string SEQUENCE
		{
			get
			{
				return this.o_0o._o0OO__O0.;
			}
			set
			{
				this.o_0o._o0OO__O0. = value;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x000DF0B9 File Offset: 0x000DD2B9
		// (set) Token: 0x060021A7 RID: 8615 RVA: 0x000DF0C4 File Offset: 0x000DD2C4
		internal string frd_ActualName
		{
			get
			{
				return this.o_oO._.;
			}
			set
			{
				if (Operators.CompareString(this.o_oO._., value, true) != 0)
				{
					string text = this._Adapter.SelectCommand.CommandText;
					string text2;
					string str;
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
					{
						text2 = this.o_oO._.;
						str = value;
					}
					else
					{
						text2 = "[" + this.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}) + "]";
						str = "[" + value + "]";
					}
					int num = text.LastIndexOf(text2);
					if (num + text2.Length < text.Length)
					{
						text = text.Substring(0, num) + str + text.Substring(num + text2.Length);
					}
					else
					{
						text = text.Substring(0, num) + str;
					}
					this.o_oO._. = value;
					this._Adapter.SelectCommand.CommandText = text;
					this.oO0._o.();
				}
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000DF1AC File Offset: 0x000DD3AC
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x000DF1BE File Offset: 0x000DD3BE
		internal string frd_SelectCommandString
		{
			get
			{
				return this._Adapter.SelectCommand.CommandText;
			}
			set
			{
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		private void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.Tables != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.Ooo_O0ooO.o.();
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
			}
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000DF228 File Offset: 0x000DD428
		internal void <<EMPTY_NAME>>(DataCol A_0)
		{
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this._DataTable.Select("", "", DataViewRowState.CurrentRows);
			}
			foreach (DataRow dataRow in array)
			{
				DataColEventArgs dataColEventArgs = new DataColEventArgs(this, new DataRow(dataRow), A_0, RuntimeHelpers.GetObjectValue(dataRow[A_0.Name]), RuntimeHelpers.GetObjectValue(dataRow[A_0.Name]));
				if (this.o00_0.OO_0. != null)
				{
					try
					{
						this.o00_0.OO_0..Invoke(null, new object[]
						{
							dataColEventArgs
						});
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "， DataColChanged");
						break;
					}
				}
				if (this.GlobalHandler.DataColChanged && O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o. != null)
				{
					try
					{
						O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o..Invoke(null, new object[]
						{
							dataColEventArgs
						});
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "全局表事件, DataColChanged");
					}
				}
			}
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000DF388 File Offset: 0x000DD588
		internal void <<EMPTY_NAME>>(DataCol A_0, DataRow A_1)
		{
			DataColEventArgs dataColEventArgs = new DataColEventArgs(this, A_1, A_0, RuntimeHelpers.GetObjectValue(A_1[A_0.Name]), RuntimeHelpers.GetObjectValue(A_1[A_0.Name]));
			if (this.o00_0.OO_0. != null)
			{
				try
				{
					this.o00_0.OO_0..Invoke(null, new object[]
					{
						dataColEventArgs
					});
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "， DataColChanged");
				}
			}
			if (this.GlobalHandler.DataColChanged && O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o. != null)
			{
				try
				{
					O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o..Invoke(null, new object[]
					{
						dataColEventArgs
					});
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "全局表事件, DataColChanged");
				}
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000DF478 File Offset: 0x000DD678
		private void <<EMPTY_NAME>>(object A_0, DataColumnChangeEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Column.ColumnName, this.oO.Oo_., true) != 0 && this._DataTable.DataSet != null && !this.OoO.OO0.)
			{
				object obj = null;
				this.oO_O_OO.__oO. = false;
				if (Operators.CompareString(A_1.Column.ColumnName, "_SortKey", true) != 0)
				{
					if (Operators.CompareString(A_1.Column.ColumnName, "_Locked", true) == 0 && A_1.Row.RowState != DataRowState.Detached)
					{
						if (!this.oOoOO.oO0O.)
						{
							if (A_1.Row.RowState == DataRowState.Unchanged)
							{
								this.oO_O_OO.__oO. = true;
								return;
							}
							return;
						}
						else
						{
							try
							{
								A_1.Row.EndEdit();
								return;
							}
							catch (Exception a_)
							{
								O0_0_O__.o0OOo__._o.(a_, "");
								A_1.Row.CancelEdit();
								return;
							}
						}
					}
					if (O__OO0__O.oO0.o0O..Contains(A_1.Column.ColumnName))
					{
						if (A_1.Row.RowState == DataRowState.Unchanged)
						{
							this.oO_O_OO.__oO. = true;
							return;
						}
					}
					else
					{
						if (A_1.Column.ExtendedProperties.Contains("ov"))
						{
							Dictionary<DataRow, object> dictionary = (Dictionary<DataRow, object>)A_1.Column.ExtendedProperties["ov"];
							if (dictionary.ContainsKey(A_1.Row))
							{
								obj = RuntimeHelpers.GetObjectValue(dictionary[A_1.Row]);
								dictionary.Remove(A_1.Row);
							}
						}
						if (A_1.Row.HasVersion(DataRowVersion.Current) && string.Compare(A_1.ProposedValue.ToString(), A_1.Row[A_1.Column, DataRowVersion.Current].ToString(), false) == 0)
						{
							if (A_1.Row.RowState == DataRowState.Unchanged)
							{
								this.oO_O_OO.__oO. = true;
								return;
							}
						}
						else if (OO_00oOO.SystemReady)
						{
							if (this.DataCols[A_1.Column.ColumnName].IsTemporary && A_1.Row.RowState == DataRowState.Unchanged && (this.frd_IsOuterTable || this.frd_IsInnerTable))
							{
								this.oO_O_OO.__oO. = true;
							}
							try
							{
								A_1.Row.EndEdit();
							}
							catch (Exception a_2)
							{
								O0_0_O__.o0OOo__._o.(a_2, "");
								A_1.Row.CancelEdit();
								return;
							}
							DataColEventArgs dataColEventArgs = new DataColEventArgs(this, new DataRow(A_1.Row), this.DataCols[A_1.Column.ColumnName], RuntimeHelpers.GetObjectValue(A_1.ProposedValue), RuntimeHelpers.GetObjectValue(obj));
							if (this.o00_0.OO_0. != null)
							{
								try
								{
									this.o00_0.OO_0..Invoke(null, new object[]
									{
										dataColEventArgs
									});
								}
								catch (Exception a_3)
								{
									O0_0_O__.o0OOo__._o.(a_3, "表，" + this.Name + "，DataColChanged");
								}
							}
							if (this.GlobalHandler.DataColChanged && O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o. != null)
							{
								try
								{
									O00O0_oo_.O__o00o0.Ooo..O0___OOO0.o..Invoke(null, new object[]
									{
										dataColEventArgs
									});
								}
								catch (Exception a_4)
								{
									O0_0_O__.o0OOo__._o.(a_4, "全局表事件, DataColChanged");
								}
							}
							if (this.DataCols[A_1.Column.ColumnName].IsNumeric)
							{
								try
								{
									foreach (Table table in OO_00oOO.Tables)
									{
										if (table.DataTable.BaseTable == this.BaseTable)
										{
											if (table.GridTreeVisible && table.OO.oOOO0o. != null)
											{
												try
												{
													foreach (string text in table.OO.oOOO0o.)
													{
														if (Operators.CompareString(text, A_1.Column.ColumnName, true) == 0)
														{
															table.OOO0._o_O_.(A_1.Row, A_1.Column.ColumnName, RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(A_1.ProposedValue));
														}
														else
														{
															DataColumn dataColumn = table.DataTable.BaseTable.Columns[text];
															if (Operators.CompareString(dataColumn.Expression, "", true) > 0 && dataColumn.Expression.IndexOf(A_1.Column.ColumnName, StringComparison.OrdinalIgnoreCase) >= 0)
															{
																table.OOO0._o_O_.(A_1.Row, text);
															}
														}
													}
													continue;
												}
												finally
												{
													HashSet<string>.Enumerator enumerator2;
													((IDisposable)enumerator2).Dispose();
												}
											}
											if (table.foxGrid.o0O__._O.())
											{
												try
												{
													foreach (string text2 in table.OO.oOOO0o.)
													{
														if (Operators.CompareString(text2, A_1.Column.ColumnName, true) == 0)
														{
															table.o_O_.0.(A_1.Row, A_1.Column.ColumnName, RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(A_1.ProposedValue));
														}
														else
														{
															DataColumn dataColumn2 = table.DataTable.BaseTable.Columns[text2];
															if (Operators.CompareString(dataColumn2.Expression, "", true) > 0 && dataColumn2.Expression.IndexOf(A_1.Column.ColumnName, StringComparison.OrdinalIgnoreCase) >= 0)
															{
																table.o_0_O.o.(A_1.Row, text2);
															}
														}
													}
												}
												finally
												{
													HashSet<string>.Enumerator enumerator3;
													((IDisposable)enumerator3).Dispose();
												}
											}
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
							}
						}
					}
				}
			}
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000DFA88 File Offset: 0x000DDC88
		private void <<EMPTY_NAME>>(object A_0, DataColumnChangeEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Column.ColumnName, this.oO.Oo_., true) != 0 && this._DataTable.DataSet != null && !this.OoO.OO0.)
			{
				if (A_1.ProposedValue == null)
				{
					A_1.ProposedValue = DBNull.Value;
				}
				if (Operators.CompareString(A_1.Column.ColumnName, "_SortKey", true) != 0)
				{
					if (A_1.Column.DataType == typeof(bool) && A_1.ProposedValue == DBNull.Value)
					{
						A_1.ProposedValue = false;
					}
					if (Operators.CompareString(A_1.Column.ColumnName, "System_Sort_Temporary", true) != 0)
					{
						if (A_1.Column.DataType == typeof(string) && A_1.ProposedValue != DBNull.Value && A_1.ProposedValue != null)
						{
							string text = Conversions.ToString(A_1.ProposedValue).Trim();
							if (text.Length == 0)
							{
								A_1.ProposedValue = DBNull.Value;
							}
							else if (A_1.Column.MaxLength >= 0 && text.Length > A_1.Column.MaxLength)
							{
								MessageBox.Show(string.Concat(new string[]
								{
									"\"",
									A_1.ProposedValue.ToString(),
									"\" 的长度超出了[",
									A_1.Column.ColumnName,
									"]列允许的最大长度",
									Conversions.ToString(A_1.Column.MaxLength),
									"，将被自动截短！"
								}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								A_1.ProposedValue = text.Substring(0, A_1.Column.MaxLength);
							}
						}
						else if (A_1.Column.DataType == typeof(float) || A_1.Column.DataType == typeof(double) || A_1.Column.DataType == typeof(decimal))
						{
							if (A_1.ProposedValue != DBNull.Value && A_1.Column.DataType != typeof(decimal))
							{
								double d = Conversion.Val(RuntimeHelpers.GetObjectValue(A_1.ProposedValue));
								if (double.IsInfinity(d) || double.IsNaN(d))
								{
									A_1.ProposedValue = DBNull.Value;
								}
							}
							if (A_1.ProposedValue != DBNull.Value)
							{
								int decimals = this.OO_o0._O0O0.[A_1.Column.ColumnName].Decimals;
								if (A_1.Column.DataType == typeof(decimal))
								{
									A_1.ProposedValue = Math.Round(Conversions.ToDecimal(A_1.ProposedValue), decimals);
								}
								else if (A_1.Column.DataType == typeof(double))
								{
									A_1.ProposedValue = Math.Round(Conversions.ToDouble(A_1.ProposedValue), decimals);
								}
								else if (A_1.Column.DataType == typeof(float))
								{
									A_1.ProposedValue = Math.Round((double)Conversions.ToSingle(A_1.ProposedValue), decimals);
								}
							}
						}
						else if (A_1.Column.DataType == typeof(DateTime) && A_1.ProposedValue != DBNull.Value)
						{
							DateTime dateTime = Conversions.ToDate(A_1.ProposedValue);
							if (DateTime.Compare(dateTime, DateTime.MinValue) == 0)
							{
								A_1.ProposedValue = DBNull.Value;
							}
							else
							{
								switch (this.DataCols[A_1.Column.ColumnName].DateTimeFormat)
								{
								case DateTimeFormatEnum.Date:
									A_1.ProposedValue = dateTime.Date;
									break;
								case DateTimeFormatEnum.Time:
									A_1.ProposedValue = new DateTime(599266080000000000L).AddHours((double)dateTime.Hour).AddMinutes((double)dateTime.Minute);
									break;
								case DateTimeFormatEnum.LongTime:
									A_1.ProposedValue = new DateTime(599266080000000000L).AddHours((double)dateTime.Hour).AddMinutes((double)dateTime.Minute).AddSeconds((double)dateTime.Second);
									break;
								case DateTimeFormatEnum.DateTime:
									A_1.ProposedValue = dateTime.AddSeconds((double)(-(double)dateTime.Second));
									break;
								case DateTimeFormatEnum.DateLongTime:
									A_1.ProposedValue = dateTime;
									break;
								}
								A_1.ProposedValue = Conversions.ToDate(A_1.ProposedValue);
							}
						}
					}
					if (OO_00oOO.SystemReady)
					{
						if (O__OO0__O.oO0.o0O..Contains(A_1.Column.ColumnName))
						{
							if (Operators.CompareString(A_1.Column.ColumnName, "_Identify", true) != 0)
							{
								if (Operators.CompareString(A_1.Column.ColumnName, "_Locked", true) != 0 || A_1.Row.RowState == DataRowState.Detached)
								{
									return;
								}
								DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(A_1.Row));
								if (this.o.0O_. != null)
								{
									try
									{
										this.o.0O_..Invoke(null, new object[]
										{
											dataRowEventArgs
										});
									}
									catch (Exception a_)
									{
										O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "，DataRowLockedChanging");
									}
									if (dataRowEventArgs.Cancel)
									{
										A_1.ProposedValue = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
									}
								}
								if (dataRowEventArgs.Cancel || !this.GlobalHandler.DataRowLockedChanging)
								{
									return;
								}
								try
								{
									if (O00O0_oo_.O__o00o0.Ooo..o00O0_.o0O. != null)
									{
										O00O0_oo_.O__o00o0.Ooo..o00O0_.o0O..Invoke(null, new object[]
										{
											dataRowEventArgs
										});
									}
								}
								catch (Exception a_2)
								{
									O0_0_O__.o0OOo__._o.(a_2, "全局表事件，DataRowLockedChanging");
								}
								if (dataRowEventArgs.Cancel)
								{
									A_1.ProposedValue = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
									return;
								}
								return;
							}
						}
						else
						{
							if (!A_1.Column.ExtendedProperties.Contains("ov"))
							{
								A_1.Column.ExtendedProperties.Add("ov", new Dictionary<DataRow, object>());
							}
							((Dictionary<DataRow, object>)A_1.Column.ExtendedProperties["ov"])[A_1.Row] = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
							if ((A_1.ProposedValue == DBNull.Value & A_1.Row.IsNull(A_1.Column)) || string.Compare(A_1.ProposedValue.ToString(), A_1.Row[A_1.Column].ToString(), false) == 0)
							{
								return;
							}
							DataColEventArgs dataColEventArgs = new DataColEventArgs(this, new DataRow(A_1.Row), this.DataCols[A_1.Column.ColumnName], RuntimeHelpers.GetObjectValue(A_1.ProposedValue), RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]));
							if (this.OOo__.0oo. != null)
							{
								try
								{
									this.OOo__.0oo..Invoke(null, new object[]
									{
										dataColEventArgs
									});
								}
								catch (Exception a_3)
								{
									O0_0_O__.o0OOo__._o.(a_3, "表，" + this.Name + "，DataColChanging");
								}
							}
							if (!dataColEventArgs.Cancel && this.GlobalHandler.DataColChanging && O00O0_oo_.O__o00o0.Ooo..oOOOO0O.Oo_Oo_. != null)
							{
								try
								{
									O00O0_oo_.O__o00o0.Ooo..oOOOO0O.Oo_Oo_..Invoke(null, new object[]
									{
										dataColEventArgs
									});
								}
								catch (Exception a_4)
								{
									O0_0_O__.o0OOo__._o.(a_4, "全局表事件, DataColChanging");
								}
							}
							if (dataColEventArgs.Cancel)
							{
								if (A_1.Column.DataType != typeof(bool))
								{
									A_1.ProposedValue = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
									return;
								}
								if (A_1.Row.IsNull(A_1.Column))
								{
									A_1.ProposedValue = false;
									return;
								}
								A_1.ProposedValue = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
								return;
							}
							else
							{
								if (dataColEventArgs.NewValue == null)
								{
									dataColEventArgs.NewValue = DBNull.Value;
								}
								A_1.ProposedValue = RuntimeHelpers.GetObjectValue(dataColEventArgs.NewValue);
							}
						}
						try
						{
							foreach (object obj in this._DataTable.ChildRelations)
							{
								Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)obj;
								if (oo0_0_OOO.Oo_O0O0_._.())
								{
									int num = oo0_0_OOO.ParentColumns.Length - 1;
									for (int i = 0; i <= num; i++)
									{
										checked
										{
											if (oo0_0_OOO.ParentColumns[i] == A_1.Column)
											{
												DataColumn column = oo0_0_OOO.ChildColumns[i];
												DataRow[] childRows = A_1.Row.GetChildRows(oo0_0_OOO);
												if (A_1.ProposedValue == DBNull.Value)
												{
													if (childRows.Length > 0)
													{
														A_1.ProposedValue = RuntimeHelpers.GetObjectValue(A_1.Row[A_1.Column]);
													}
												}
												else
												{
													DataRow[] array = childRows;
													for (int j = 0; j < array.Length; j++)
													{
														array[j][column] = RuntimeHelpers.GetObjectValue(A_1.ProposedValue);
													}
												}
											}
										}
									}
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
				}
			}
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000E0444 File Offset: 0x000DE644
		private void <<EMPTY_NAME>>(object A_0, DataTableNewRowEventArgs A_1)
		{
			if (this._DataTable.DataSet == null)
			{
				if (this._DataTable.Columns.Contains("_SortKey"))
				{
					A_1.Row["_SortKey"] = this.O.O00_O.;
					this.O.O00_O. = decimal.Add(this.O.O00_O., 1m);
					return;
				}
			}
			else if (!this.OoO.OO0.)
			{
				A_1.Row["System_Filter_Temporary"] = 1;
				OOOoO__0_o0 ooooO__0_o = OO_00oOO.Tables[this.Name].View;
				if (ooooO__0_o.Count > 0 && !ooooO__0_o.O_.o_oOo_O.(ooooO__0_o.Count - 1).Row.IsNull("System_Sort_Temporary"))
				{
					A_1.Row["System_Sort_Temporary"] = Conversion.Val(RuntimeHelpers.GetObjectValue(ooooO__0_o.O_.o_oOo_O.(ooooO__0_o.Count - 1)["System_Sort_Temporary"])) + 1.0;
				}
				else
				{
					A_1.Row["System_Sort_Temporary"] = 1;
				}
				if (this._DataTable.Columns.Contains("_SortKey"))
				{
					A_1.Row["_SortKey"] = this.O.O00_O.;
					this.O.O00_O. = decimal.Add(this.O.O00_O., 1m);
				}
				try
				{
					foreach (object obj in this._DataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (dataColumn.DataType == typeof(bool) && Operators.CompareString(dataColumn.ColumnName, "_Locked", true) == 0)
						{
							A_1.Row[dataColumn] = false;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				if (this.DataCols != null)
				{
					try
					{
						foreach (DataCol dataCol in this.DataCols)
						{
							if (Operators.CompareString(dataCol.DefaultValue, "", true) > 0)
							{
								try
								{
									A_1.Row[dataCol.Name] = RuntimeHelpers.GetObjectValue(OO_00oOO.Eval(dataCol.DefaultValue, new DataRow(A_1.Row)));
								}
								catch (Exception a_)
								{
									O0_0_O__.o0OOo__._o.(a_, string.Concat(new string[]
									{
										"[",
										this.Name,
										"]表的[",
										dataCol.Name,
										"]列的默认值计算错误。"
									}));
								}
							}
						}
					}
					finally
					{
						IEnumerator<DataCol> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
				DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(A_1.Row));
				if (this.o__0oOo.__. != null && OO_00oOO.SystemReady)
				{
					try
					{
						this.o__0oOo.__..Invoke(null, new object[]
						{
							dataRowEventArgs
						});
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "表，" + this.Name + "，DataRowAdding");
					}
				}
				if (this.GlobalHandler.DataRowAdding && O00O0_oo_.O__o00o0.Ooo..o0.0o_O_o_O_. != null && OO_00oOO.SystemReady)
				{
					try
					{
						O00O0_oo_.O__o00o0.Ooo..o0.0o_O_o_O_..Invoke(null, new object[]
						{
							dataRowEventArgs
						});
					}
					catch (Exception a_3)
					{
						O0_0_O__.o0OOo__._o.(a_3, "全局事件, DataRowAdding");
					}
				}
			}
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000E07F0 File Offset: 0x000DE9F0
		private void <<EMPTY_NAME>>(object A_0, DataRowChangeEventArgs A_1)
		{
			if (A_1.Action == DataRowAction.Add)
			{
				try
				{
					foreach (object obj in this._DataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (dataColumn.DataType == typeof(bool) && A_1.Row.IsNull(dataColumn))
						{
							A_1.Row[dataColumn] = false;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			if (this._DataTable.DataSet == null)
			{
				if (A_1.Action == DataRowAction.Add)
				{
					this.o._oo. = null;
				}
				if (A_1.Action == DataRowAction.Rollback && A_1.Row.RowState == DataRowState.Detached)
				{
					this.o._oo. = null;
					return;
				}
			}
			else if (Operators.CompareString(A_1.Row.RowError, "", true) <= 0 && !this.OoO.OO0.)
			{
				if (A_1.Action == DataRowAction.Change && this.oO_O_OO.__oO. && A_1.Row.RowState == DataRowState.Modified)
				{
					A_1.Row.AcceptChanges();
					return;
				}
				if (A_1.Action == DataRowAction.Add || (A_1.Action == DataRowAction.Rollback && A_1.Row.RowState == DataRowState.Detached))
				{
					this.o._oo. = null;
				}
				if (A_1.Action == DataRowAction.Add && OO_00oOO.SystemReady && this.DataCols != null)
				{
					DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(A_1.Row));
					if (this.Ooo.OO. != null)
					{
						try
						{
							this.Ooo.OO..Invoke(null, new object[]
							{
								dataRowEventArgs
							});
						}
						catch (Exception a_)
						{
							O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "，DataRowAdded");
						}
					}
					if (this.GlobalHandler.DataRowAdded && O00O0_oo_.O__o00o0.Ooo..o0O0.OO. != null)
					{
						try
						{
							O00O0_oo_.O__o00o0.Ooo..o0O0.OO..Invoke(null, new object[]
							{
								dataRowEventArgs
							});
						}
						catch (Exception a_2)
						{
							O0_0_O__.o0OOo__._o.(a_2, "全局事件, DataRowAdded");
						}
					}
				}
			}
		}

		// Token: 0x060021B1 RID: 8625 RVA: 0x000E0A2C File Offset: 0x000DEC2C
		private void <<EMPTY_NAME>>(object A_0, DataRowChangeEventArgs A_1)
		{
			this.o._oo. = null;
			if (this._DataTable.DataSet != null && !this.OoO.OO0. && Operators.CompareString(A_1.Row.RowError, "", true) <= 0)
			{
				if (this.o.O_o0oOo000OO. != null && OO_00oOO.SystemReady)
				{
					DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(A_1.Row));
					try
					{
						this.o.O_o0oOo000OO..Invoke(null, new object[]
						{
							dataRowEventArgs
						});
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "，DataRowDeleted");
					}
				}
				if (this.GlobalHandler.DataRowDeleted && O00O0_oo_.O__o00o0.Ooo..oOO0o.o_. != null && OO_00oOO.SystemReady)
				{
					DataRowEventArgs dataRowEventArgs2 = new DataRowEventArgs(this, new DataRow(A_1.Row));
					try
					{
						O00O0_oo_.O__o00o0.Ooo..oOO0o.o_..Invoke(null, new object[]
						{
							dataRowEventArgs2
						});
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "全局表事件, DataRowDeleted");
					}
				}
			}
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000E0B60 File Offset: 0x000DED60
		private void <<EMPTY_NAME>>(object A_0, DataRowChangeEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Row.RowError, "", true) <= 0 && !this.OoO.OO0.)
			{
				if (this.o.___. != null && OO_00oOO.SystemReady)
				{
					DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(A_1.Row));
					try
					{
						this.o.___..Invoke(null, new object[]
						{
							dataRowEventArgs
						});
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "，DataRowDeleting");
					}
				}
				if (this.GlobalHandler.DataRowDeleting && O00O0_oo_.O__o00o0.Ooo..OOOo0o.o_0. != null && OO_00oOO.SystemReady)
				{
					DataRowEventArgs dataRowEventArgs2 = new DataRowEventArgs(this, new DataRow(A_1.Row));
					try
					{
						O00O0_oo_.O__o00o0.Ooo..OOOo0o.o_0..Invoke(null, new object[]
						{
							dataRowEventArgs2
						});
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "全局表事件, DataRowDeleting");
					}
				}
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable.BaseTable == this.BaseTable)
						{
							table.OOO0._o_O_.(A_1.Row, false);
							table.o_oo.O_O.(A_1.Row);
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
				try
				{
					foreach (object obj in this.BaseTable.ChildRelations)
					{
						Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)obj;
						if (oo0_0_OOO.O.0O0O0_OOOo.())
						{
							foreach (DataRow a_3 in A_1.Row.GetChildRows(oo0_0_OOO))
							{
								new DataRow(a_3).Delete();
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
			}
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000E0D74 File Offset: 0x000DEF74
		internal void <<EMPTY_NAME>>(bool A_0 = false)
		{
			if (!this.AddByCode)
			{
				try
				{
					DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
					{
						this.Name,
						""
					});
					if (dataRow == null)
					{
						dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].NewRow();
						dataRow["Table"] = this.Name;
						dataRow["Column"] = "";
						O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Add(dataRow);
					}
					dataRow["Config"] = O__OO0__O.O.__.(this.frd_Setting, false, '\v', false);
					if (A_0)
					{
						string text = O__OO0__O.O.__.(this.frd_Setting, true, '\v', false);
						if (Operators.CompareString(text, "", true) > 0)
						{
							dataRow["Code"] = o__Oo__OOO0_.o__0__.o0o0O_.(text, O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o0.0oo0_.());
						}
						else
						{
							dataRow["Code"] = null;
						}
					}
					dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
					{
						"{" + this.Name + "}",
						""
					});
					if (dataRow == null)
					{
						dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].NewRow();
						dataRow["Table"] = "{" + this.Name + "}";
						dataRow["Column"] = "";
						O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Add(dataRow);
					}
					dataRow["Config"] = O__OO0__O.O.__.(this.frd_LookAndFeel, false, '\v', false);
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000E0FA4 File Offset: 0x000DF1A4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return o__Oo__OOO0_.oo00__O0_._oO.(A_0, O00O0_oo_.O.oO__o.(), o0oO0O0_0__.o0.0oo0_.());
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x000E0FB6 File Offset: 0x000DF1B6
		// (set) Token: 0x060021B6 RID: 8630 RVA: 0x000E0FDC File Offset: 0x000DF1DC
		internal bool frd_AutoIncrement
		{
			get
			{
				return this.BaseTable.PrimaryKey.Length == 1 && this.BaseTable.PrimaryKey[0].AutoIncrement;
			}
			set
			{
			}
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000E0FE0 File Offset: 0x000DF1E0
		internal void <<EMPTY_NAME>>(DataRow[] A_0)
		{
			if (!this.frd_IsTemporary && !this.frd_IsInnerQuery && !this.frd_IsOuterQuery && this._Adapter.InsertCommand != null)
			{
				this._Adapter.InsertCommand.CommandTimeout = this.FillLoadTimeOut;
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.ClearEditInfos();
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
				ConnectionState state = this.OO_o0._O0O0..State;
				OleDbCommand oleDbCommand = new OleDbCommand("", this.OO_o0._O0O0.);
				if (A_0.Length == 0)
				{
					object obj = this._DataTable;
					lock (obj)
					{
						A_0 = this._DataTable.Select("", "", DataViewRowState.Added);
					}
				}
				if (A_0.Length > 0)
				{
					try
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Open();
						}
						this.StopRedraw();
						if (this.frd_IsOuterTable)
						{
							this.oOo._. = null;
							this.oo.0O__O. = (A_0.Length == 1);
							if (this.frd_AutoIncrement)
							{
								string provider = this.OO_o0._O0O0..Provider;
								if (O__OO0__O.OO_.0oo00Oo0O_.(this.OO_o0._O0O0.))
								{
									if (Operators.CompareString(this.SEQUENCE, "", true) > 0 && Operators.CompareString(this.SEQUENCE, "@@@", true) != 0)
									{
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT " + this.SEQUENCE + ".NEXTVAl FROM DUAL", this.OO_o0._O0O0.);
										string columnName = this.BaseTable.PrimaryKey[0].ColumnName;
										List<long> list = new List<long>();
										int num = A_0.Length - 1;
										for (int i = 0; i <= num; i++)
										{
											list.Add(Convert.ToInt64(RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar())));
										}
										for (int j = A_0.Length - 1; j >= 0; j += -1)
										{
											A_0[j][columnName] = list[j];
										}
									}
								}
								else
								{
									this.oOo._. = new OleDbCommand("Select @@IDENTITY", this.OO_o0._O0O0.);
									this.oOo._..Transaction = this._Adapter.SelectCommand.Transaction;
								}
							}
							try
							{
								try
								{
									this._DataTable.BeginLoadData();
									this._Adapter.Update(A_0);
								}
								catch (Exception a_)
								{
									O0_0_O__.o0OOo__._o.(a_, "");
								}
								goto IL_524;
							}
							finally
							{
								this._DataTable.EndLoadData();
							}
						}
						OleDbCommand oleDbCommand3 = new OleDbCommand(string.Concat(new string[]
						{
							"Select [Identify] From [",
							o0oO0O0_0__.Oo_.O.(),
							"] Where [Table] = '",
							this.o_oO._.,
							"'"
						}), this.OO_o0._O0O0.);
						OleDbCommand oleDbCommand4 = new OleDbCommand("Select Max([_Identify]) From [" + this.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}) + "]", this.OO_o0._O0O0.);
						int num3;
						for (;;)
						{
							int num2 = Conversions.ToInteger(oleDbCommand3.ExecuteScalar());
							object obj2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
							if (obj2 == DBNull.Value)
							{
								obj2 = 0;
							}
							num3 = Math.Max(num2, Conversions.ToInteger(obj2) + 1);
							oleDbCommand.CommandText = string.Concat(new string[]
							{
								"Update [",
								o0oO0O0_0__.Oo_.O.(),
								"] Set [Identify]  = ",
								Conversions.ToString(num3 + A_0.Length),
								" where [Table] = '",
								this.o_oO._.,
								"' And [Identify] = ",
								Conversions.ToString(num2)
							});
							if (oleDbCommand.ExecuteNonQuery() > 0)
							{
								break;
							}
							this.O_O._O0OoOo.();
						}
						this.o0__o_.00_0000.(num3);
						if (A_0.Length == 1)
						{
							DataRow dataRow = A_0[0];
							object obj3 = this._DataTable;
							DataRow[] array;
							lock (obj3)
							{
								array = this._DataTable.Select("", "", DataViewRowState.Added);
							}
							foreach (DataRow dataRow2 in array)
							{
								if (dataRow2 != dataRow && Conversions.ToInteger(dataRow2["_Identify"]) == num3)
								{
									dataRow2["_Identify"] = Conversions.ToInteger(this.BaseTable.Compute("Max([_Identify])", "")) + 1;
									break;
								}
							}
						}
						int num4 = num3;
						int num5 = Conversions.ToInteger(A_0[0]["_Identify"]);
						try
						{
							this._DataTable.BeginLoadData();
							if (num4 <= num5)
							{
								int num6 = A_0.Length - 1;
								for (int l = 0; l <= num6; l++)
								{
									A_0[l]["_Identify"] = num3 + l;
								}
							}
							else
							{
								for (int m = A_0.Length - 1; m >= 0; m += -1)
								{
									A_0[m]["_Identify"] = num3 + m;
								}
							}
							this._Adapter.Update(A_0);
						}
						catch (Exception a_2)
						{
							O0_0_O__.o0OOo__._o.(a_2, "");
						}
						finally
						{
							this._DataTable.EndLoadData();
						}
						IL_524:;
					}
					catch (Exception a_3)
					{
						O0_0_O__.o0OOo__._o.(a_3, "");
					}
					finally
					{
						this.ResumeRedraw();
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Close();
						}
					}
					if (A_0.Length > 0 && DateTime.Now.Second % 7 == 3)
					{
						this.a();
					}
				}
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000E1640 File Offset: 0x000DF840
		private void <<EMPTY_NAME>>(int A_0)
		{
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this._DataTable.Select("[_Identify] >= " + Conversions.ToString(A_0));
			}
			if (array.Length > 0)
			{
				foreach (DataRow dataRow in array)
				{
					if (dataRow.RowState != DataRowState.Added)
					{
						dataRow.RowError = "a";
						this._DataTable.Rows.Remove(dataRow);
					}
				}
			}
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000E16E0 File Offset: 0x000DF8E0
		internal void <<EMPTY_NAME>>(DataRow[] A_0)
		{
			if (!this.frd_IsTemporary && !this.frd_IsInnerQuery && !this.frd_IsOuterQuery && this._Adapter.UpdateCommand != null)
			{
				this._Adapter.UpdateCommand.CommandTimeout = this.FillLoadTimeOut;
				ConnectionState state = this.OO_o0._O0O0..State;
				if (A_0.Length == 0)
				{
					object obj = this._DataTable;
					lock (obj)
					{
						A_0 = this._DataTable.Select("", "", DataViewRowState.ModifiedCurrent);
					}
				}
				if (A_0.Length > 0)
				{
					int num;
					foreach (DataRow dataRow in A_0)
					{
						OooOOoOOo.o__o0__O_0O.0_.(dataRow);
						if (dataRow.RowState == DataRowState.Modified)
						{
							num++;
						}
					}
					if (num != 0)
					{
						try
						{
							if (state != ConnectionState.Open)
							{
								this.OO_o0._O0O0..Open();
							}
							this._Adapter.Update(A_0);
						}
						catch (Exception a_)
						{
							O0_0_O__.o0OOo__._o.(a_, "");
						}
						finally
						{
							if (state != ConnectionState.Open)
							{
								this.OO_o0._O0O0..Close();
							}
						}
					}
				}
			}
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000E1824 File Offset: 0x000DFA24
		internal void <<EMPTY_NAME>>(DataRow[] A_0)
		{
			if (!this.frd_IsTemporary && !this.frd_IsInnerQuery && !this.frd_IsOuterQuery && this._Adapter.DeleteCommand != null)
			{
				this._Adapter.DeleteCommand.CommandTimeout = this.FillLoadTimeOut;
				ConnectionState state = this.OO_o0._O0O0..State;
				if (A_0.Length == 0)
				{
					object obj = this._DataTable;
					lock (obj)
					{
						A_0 = this._DataTable.Select("", "", DataViewRowState.Deleted);
					}
				}
				if (A_0.Length > 0)
				{
					try
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Open();
						}
						this._Adapter.Update(A_0);
						if (this.frd_IsInnerTable)
						{
							this.O00Oo_.OOOo_0_.();
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Close();
						}
					}
				}
			}
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000E1944 File Offset: 0x000DFB44
		internal void <<EMPTY_NAME>>()
		{
			OleDbCommand oleDbCommand = new OleDbCommand("Select Max([_Identify]) From [" + this.o_oO._..Trim(new char[]
			{
				'[',
				']'
			}) + "]", this.OO_o0._O0O0.);
			long num = (long)Conversions.ToInteger(new OleDbCommand(string.Concat(new string[]
			{
				"Select [Identify] From [",
				o0oO0O0_0__.Oo_.O.(),
				"] Where [Table] = '",
				this.o_oO._.,
				"'"
			}), this.OO_o0._O0O0.).ExecuteScalar());
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			long num2;
			if (objectValue == DBNull.Value)
			{
				num2 = 1L;
			}
			else
			{
				num2 = (long)(Conversions.ToInteger(objectValue) + 1);
			}
			if (num > num2)
			{
				oleDbCommand.CommandText = string.Concat(new string[]
				{
					"Update [",
					o0oO0O0_0__.Oo_.O.(),
					"] Set [Identify]  = ",
					Conversions.ToString(num2),
					" Where [Table] = '",
					this.o_oO._.,
					"' And [Identify] = ",
					Conversions.ToString(num)
				});
				oleDbCommand.ExecuteNonQuery();
			}
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000E1A54 File Offset: 0x000DFC54
		internal void <<EMPTY_NAME>>()
		{
			OleDbCommand oleDbCommand = new OleDbCommand("", this.OO_o0._O0O0.);
			OleDbCommand oleDbCommand2 = new OleDbCommand("", this.OO_o0._O0O0.);
			oleDbCommand.CommandText = string.Concat(new string[]
			{
				"Select Count(*) From [",
				o0oO0O0_0__.Oo_.O.(),
				"] Where [Table] = '",
				this.o_oO._.,
				"'"
			});
			oleDbCommand2.CommandText = "Select Max([_Identify]) From [" + this.o_oO._..Trim(new char[]
			{
				'[',
				']'
			}) + "]";
			int value;
			if (this.BaseTable.Rows.Count > 0)
			{
				value = Conversions.ToInteger(this.Compute("Max([_Identify])")) + 1;
			}
			else
			{
				value = 1;
			}
			oleDbCommand2.CommandText = string.Concat(new string[]
			{
				"Insert into [",
				o0oO0O0_0__.Oo_.O.(),
				"] ([Table],[Identify]) values ('",
				this.o_oO._.,
				"',",
				Conversions.ToString(value),
				")"
			});
			int state = (int)this.OO_o0._O0O0..State;
			if (this.OO_o0._O0O0..State != ConnectionState.Open)
			{
				this.OO_o0._O0O0..Open();
			}
			if (Conversions.ToInteger(oleDbCommand.ExecuteScalar()) == 0)
			{
				oleDbCommand2.ExecuteNonQuery();
			}
			if (state != 1)
			{
				this.OO_o0._O0O0..Close();
			}
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000E1BA8 File Offset: 0x000DFDA8
		internal bool <<EMPTY_NAME>>(bool A_0, bool A_1)
		{
			bool result;
			if (this.frd_IsTemporary || this.frd_IsInnerQuery || this.frd_IsOuterQuery)
			{
				this._DataTable.AcceptChanges();
				result = true;
			}
			else if (A_1 && !this.O00Oo_.OOOo_0_.())
			{
				result = false;
			}
			else
			{
				this.O_0._.(new DataRow[0]);
				this.O0O0._O0__0o.(new DataRow[0]);
				this.O.o000o__O_oo0.(new DataRow[0]);
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.foxGrid.Invalidate();
							table.foxGrid.Refresh();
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
				if (A_0)
				{
					try
					{
						foreach (Table table2 in OO_00oOO.Tables)
						{
							if (table2.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table2.O_000.o0_0_0O_.();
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
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000E1CCC File Offset: 0x000DFECC
		internal void <<EMPTY_NAME>>()
		{
			if (!this.AddByCode)
			{
				DockSetting a_ = new DockSetting(this);
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()];
				DataRow dataRow = dataTable.Rows.Find(new object[]
				{
					this.Name,
					"",
					ExtendTablePropertyTypeEnum.DockSetting
				});
				if (dataRow == null)
				{
					dataRow = dataTable.NewRow();
					dataRow["Table"] = this.Name;
					dataRow["Type"] = ExtendTablePropertyTypeEnum.DockSetting;
					dataRow["Name"] = "";
					dataTable.Rows.Add(dataRow);
				}
				dataRow["Property"] = O__OO0__O.O.__.(a_, false, '\v', false);
			}
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000E1D8C File Offset: 0x000DFF8C
		internal bool <<EMPTY_NAME>>()
		{
			DataRow[] array = this.BaseTable.Select("", "", DataViewRowState.ModifiedCurrent);
			List<DataRow> list = new List<DataRow>();
			int num = array.Length - 1;
			bool result;
			for (int i = 0; i <= num; i++)
			{
				list.Add(array[i]);
				if (list.Count >= this.BatchUpdateSize || i == array.Length - 1)
				{
					if (!o0__O_O_.O0_0.0o__.(this, list.ToArray()))
					{
						result = false;
						return result;
					}
					list.Clear();
				}
			}
			array = this.BaseTable.Select("", "", DataViewRowState.Deleted);
			int num2 = array.Length - 1;
			for (int j = 0; j <= num2; j++)
			{
				list.Add(array[j]);
				if (list.Count >= this.BatchUpdateSize || j == array.Length - 1)
				{
					if (!o0__O_O_.Oo.o00.(this, list.ToArray()))
					{
						return false;
					}
					list.Clear();
				}
			}
			try
			{
				this.StopRedraw();
				this.BaseTable.BeginLoadData();
				array = this.BaseTable.Select("", "", DataViewRowState.Added);
				int num3 = array.Length - 1;
				for (int k = 0; k <= num3; k++)
				{
					list.Add(array[k]);
					if (list.Count >= this.BatchUpdateSize || k == array.Length - 1)
					{
						if (!o0__O_O_.OOO_oo0oOO._O_.(this, list.ToArray()))
						{
							return false;
						}
						list.Clear();
					}
				}
				result = true;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.BaseTable.EndLoadData();
				this.ResumeRedraw();
			}
			return result;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000E1F3C File Offset: 0x000E013C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Save(params object[] args)
		{
			if (args.Length == 0)
			{
				this.Save();
				return;
			}
			if (args.Length == 1)
			{
				this.Save(Conversions.ToBoolean(args[0]));
			}
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000E1F60 File Offset: 0x000E0160
		[o_00__("0399")]
		public void Save()
		{
			if (Operators.CompareString(this.DataServer, "", true) > 0)
			{
				if (Operators.CompareString(this.UpdateServer, "", true) <= 0)
				{
					this._DataTable.AcceptChanges();
					return;
				}
				if (this.O00Oo_.OOOo_0_.())
				{
					this.O00.o_OO0o.();
					return;
				}
			}
			else if (this.frd_IsTemporary || this.frd_IsInnerQuery || this.frd_IsOuterQuery)
			{
				if (this._DataTable.GetChanges() != null)
				{
					this._DataTable.AcceptChanges();
					return;
				}
			}
			else if (this.O00Oo_.OOOo_0_.())
			{
				this.O_0._.(new DataRow[0]);
				this.O0O0._O0__0o.(new DataRow[0]);
				this.O.o000o__O_oo0.(new DataRow[0]);
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.foxGrid.Invalidate();
							table.foxGrid.Refresh();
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
			}
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000E2078 File Offset: 0x000E0278
		[o_00__("0399")]
		public void Save(bool saveSetting)
		{
			this.Save();
			if (saveSetting)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.O.O0_00o.(true);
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
			}
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000E20E0 File Offset: 0x000E02E0
		internal void <<EMPTY_NAME>>()
		{
			O__OO0__O.oO_OO0.OOoOO.(this._Adapter);
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000E20F0 File Offset: 0x000E02F0
		internal StructureCompareResult <<EMPTY_NAME>>(DataTable A_0)
		{
			List<string> list = new List<string>();
			DataTable dataTable = new DataTable();
			StructureCompareResult structureCompareResult = new StructureCompareResult();
			if (this._Adapter != null)
			{
				this._Adapter.FillSchema(dataTable, SchemaType.Source);
			}
			else if (this.DataServer != null)
			{
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				httpClient.Select = this.HttpSelect;
				httpClient.FormData["Action"] = 12.ToString();
				dataTable = httpClient.GetBaseDataTable();
			}
			if (dataTable.PrimaryKey.Length != A_0.PrimaryKey.Length || dataTable.PrimaryKey.Length == 0)
			{
				structureCompareResult.O_o.oO_o_o. = false;
			}
			else
			{
				foreach (DataColumn dataColumn in dataTable.PrimaryKey)
				{
					bool flag;
					foreach (DataColumn dataColumn2 in A_0.PrimaryKey)
					{
						if (Operators.CompareString(dataColumn.ColumnName, dataColumn2.ColumnName, true) == 0 && dataColumn.DataType == dataColumn2.DataType)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						structureCompareResult.O_o.oO_o_o. = false;
						break;
					}
				}
			}
			try
			{
				foreach (object obj in this._DataTable.Columns)
				{
					DataColumn dataColumn3 = (DataColumn)obj;
					if (dataTable.Columns.Contains(dataColumn3.ColumnName))
					{
						try
						{
							foreach (object obj2 in O00O0_oo_.o0._OO.().Relations)
							{
								DataRelation dataRelation = (DataRelation)obj2;
								int num = dataRelation.ParentColumns.Length - 1;
								for (int k = 0; k <= num; k++)
								{
									if (dataRelation.ParentColumns[k] == dataColumn3 | dataRelation.ChildColumns[k] == dataColumn3)
									{
										list.Add(dataColumn3.ColumnName);
										break;
									}
								}
								if (list.Contains(dataColumn3.ColumnName))
								{
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			try
			{
				foreach (string text in list)
				{
					if (!A_0.Columns.Contains(text) || dataTable.Columns[text].DataType != A_0.Columns[text].DataType)
					{
						MessageBox.Show(string.Concat(new string[]
						{
							"[",
							this.Name,
							"]通过列[",
							text,
							"]和其他表建立了关联，新的数据源必须包括此列！"
						}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						structureCompareResult.O_.0o_O0Oo0_oo. = false;
						break;
					}
				}
			}
			finally
			{
				List<string>.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
			return structureCompareResult;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000E23E8 File Offset: 0x000E05E8
		internal string <<EMPTY_NAME>>(string A_0, bool A_1 = true)
		{
			DataColumn dataColumn = this._DataTable.Columns.Add();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if ((table.Name.StartsWith(this.Name + ".") || table.View.oo_Oo_Oo._oo.() == this._DataTable) && table.foxGrid.Cols.Contains(dataColumn.ColumnName))
					{
						table.foxGrid.Cols.Remove(dataColumn.ColumnName);
					}
					table.o.____O_.(true, false);
					if ((table.Name.StartsWith(this.Name + ".") || table.View.oo_Oo_Oo._oo.() == this._DataTable) && table.foxGrid.FindForm() != null)
					{
						table._frdTableLayout.O0oO_.o___0_o.();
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
			string result;
			try
			{
				O\u3000o\u3000o\u3000\u3000 o_u3000o_u3000o_u3000_u = new O\u3000o\u3000o\u3000\u3000(this._DataTable, dataColumn, A_0, A_1);
				if (o_u3000o_u3000o_u3000_u.ShowDialog() == DialogResult.OK)
				{
					result = o_u3000o_u3000o_u3000_u.o_.o0_0.().Text;
				}
				else
				{
					result = A_0;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				result = A_0;
			}
			finally
			{
				OO_00oOO.SystemReady = false;
				this._DataTable.Columns.Remove(dataColumn);
				OO_00oOO.SystemReady = true;
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						table2.o.____O_.(true, false);
						if ((table2.Name.StartsWith(this.Name + ".") || table2.View.oo_Oo_Oo._oo.() == this._DataTable) && table2.foxGrid.FindForm() != null)
						{
							table2._frdTableLayout.ooO._O.();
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
			}
			return result;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000E2610 File Offset: 0x000E0810
		private void <<EMPTY_NAME>>(object A_0, OleDbRowUpdatedEventArgs A_1)
		{
			if (this.oOo._. != null && A_1.Status == UpdateStatus.Continue && A_1.StatementType == StatementType.Insert && A_1.RecordsAffected == 1)
			{
				if (this.oo.0O__O.)
				{
					this.oo.0O__O. = false;
					object objectValue = RuntimeHelpers.GetObjectValue(this.oOo._..ExecuteScalar());
					DataRow dataRow = this._DataTable.Rows.Find(RuntimeHelpers.GetObjectValue(objectValue));
					if (dataRow != null && dataRow != A_1.Row)
					{
						dataRow[this._DataTable.PrimaryKey[0].ColumnName] = Conversions.ToInteger(this.BaseTable.Compute("Max([" + this._DataTable.PrimaryKey[0].ColumnName + "])", "")) + 1;
					}
					A_1.Row[this._DataTable.PrimaryKey[0].ColumnName] = RuntimeHelpers.GetObjectValue(objectValue);
				}
				else
				{
					A_1.Row[this._DataTable.PrimaryKey[0].ColumnName] = RuntimeHelpers.GetObjectValue(this.oOo._..ExecuteScalar());
				}
			}
			UpdateRowEventArgs updateRowEventArgs = new UpdateRowEventArgs(this, new DataRow(A_1.Row), A_1);
			if (this.o0ooO.0. != null && OO_00oOO.SystemReady)
			{
				try
				{
					this.o0ooO.0..Invoke(null, new object[]
					{
						updateRowEventArgs
					});
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "表，" + this.Name + "，AfterSaveDataRow");
				}
			}
			if (!updateRowEventArgs.Cancel && this.GlobalHandler.AfterSaveDataRow && OO_00oOO.SystemReady && O00O0_oo_.O__o00o0.Ooo..oOO.oo_O0. != null)
			{
				try
				{
					O00O0_oo_.O__o00o0.Ooo..oOO.oo_O0..Invoke(null, new object[]
					{
						updateRowEventArgs
					});
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "全局表事件, AfterSaveDataRow");
				}
			}
			if (A_1.RecordsAffected == 0)
			{
				if (A_1.StatementType == StatementType.Delete)
				{
					if (A_1.Errors is DBConcurrencyException)
					{
						A_1.Status = UpdateStatus.SkipCurrentRow;
					}
					else
					{
						O0_0_O__.o0OOo__._o.(A_1.Errors, "");
						A_1.Status = UpdateStatus.SkipAllRemainingRows;
					}
					A_1.Row.AcceptChanges();
					return;
				}
				if (A_1.StatementType == StatementType.Update)
				{
					if (A_1.Errors is DBConcurrencyException)
					{
						A_1.Row.RowError = "a";
						A_1.Row.Delete();
						A_1.Row.AcceptChanges();
						A_1.Status = UpdateStatus.SkipCurrentRow;
						return;
					}
					O0_0_O__.o0OOo__._o.(A_1.Errors, "");
					A_1.Status = UpdateStatus.SkipAllRemainingRows;
					return;
				}
				else if (A_1.StatementType == StatementType.Insert)
				{
					O0_0_O__.o0OOo__._o.(A_1.Errors, "");
					if (this.frd_IsInnerTable)
					{
						A_1.Status = UpdateStatus.SkipCurrentRow;
						return;
					}
					A_1.Status = UpdateStatus.SkipAllRemainingRows;
				}
			}
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000E28F4 File Offset: 0x000E0AF4
		internal bool <<EMPTY_NAME>>()
		{
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this._DataTable.Select("", "", DataViewRowState.Added | DataViewRowState.ModifiedCurrent);
			}
			bool result;
			if (array.Length == 0)
			{
				result = true;
			}
			else
			{
				foreach (DataRow a_ in array)
				{
					DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, new DataRow(a_));
					if (this.OO_.0o0O. != null && OO_00oOO.SystemReady)
					{
						try
						{
							this.OO_.0o0O..Invoke(null, new object[]
							{
								dataRowEventArgs
							});
						}
						catch (Exception a_2)
						{
							O0_0_O__.o0OOo__._o.(a_2, "表，" + this.Name + "，BeforeSaveDataRow");
						}
					}
					if (!dataRowEventArgs.Cancel && this.GlobalHandler.BeforeSaveDataRow && OO_00oOO.SystemReady && O00O0_oo_.O__o00o0.Ooo..o_00___.0. != null)
					{
						try
						{
							O00O0_oo_.O__o00o0.Ooo..o_00___.0..Invoke(null, new object[]
							{
								dataRowEventArgs
							});
						}
						catch (Exception a_3)
						{
							O0_0_O__.o0OOo__._o.(a_3, "全局表事件, BeforeSaveDataRow");
						}
					}
					if (dataRowEventArgs.Cancel)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x000E2A64 File Offset: 0x000E0C64
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x000E2AF4 File Offset: 0x000E0CF4
		internal string frd_RightDockOrder
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O.o0ooo_0_oo_.())
							{
								return ooOOoOoOo_O.O0.0OO0_00o__.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return null;
			}
			set
			{
				this.OOo._00o_O0_. = value;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x000E2B00 File Offset: 0x000E0D00
		// (set) Token: 0x060021CB RID: 8651 RVA: 0x000E2BA8 File Offset: 0x000E0DA8
		internal int frd_RightDockSize
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O.o0ooo_0_oo_.() && ooOOoOoOo_O.O0.0OO0_00o__.().Controls.Count > 0)
							{
								return ooOOoOoOo_O.O0.0OO0_00o__.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return this.o._oo.;
			}
			set
			{
				this.o._oo. = value;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060021CC RID: 8652 RVA: 0x000E2BB4 File Offset: 0x000E0DB4
		// (set) Token: 0x060021CD RID: 8653 RVA: 0x000E2C44 File Offset: 0x000E0E44
		internal string frd_BottomDockOrder
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O.oo.())
							{
								return ooOOoOoOo_O.OOoo_O0__.00O.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return null;
			}
			set
			{
				this.o00_.0OoOO_. = value;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000E2C50 File Offset: 0x000E0E50
		// (set) Token: 0x060021CF RID: 8655 RVA: 0x000E2CF8 File Offset: 0x000E0EF8
		internal int frd_BottomDockSize
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O.oo.() && ooOOoOoOo_O.OOoo_O0__.00O.().Controls.Count > 0)
							{
								return ooOOoOoOo_O.OOoo_O0__.00O.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return this.oo.o00_.;
			}
			set
			{
				this.oo.o00_. = value;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000E2D04 File Offset: 0x000E0F04
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x000E2D94 File Offset: 0x000E0F94
		internal string frd_TopDockOrder
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O0.0OO0_00o__.())
							{
								return ooOOoOoOo_O.O.o0ooo_0_oo_.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return null;
			}
			set
			{
				this.O_ooOO__oo.O. = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000E2DA0 File Offset: 0x000E0FA0
		// (set) Token: 0x060021D3 RID: 8659 RVA: 0x000E2E48 File Offset: 0x000E1048
		internal int frd_TopDockSize
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.O0.0OO0_00o__.() && ooOOoOoOo_O.O.o0ooo_0_oo_.().Controls.Count > 0)
							{
								return ooOOoOoOo_O.O.o0ooo_0_oo_.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return this.o._oo0_oOO0_.;
			}
			set
			{
				this.o._oo0_oOO0_. = value;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000E2E54 File Offset: 0x000E1054
		// (set) Token: 0x060021D5 RID: 8661 RVA: 0x000E2EE4 File Offset: 0x000E10E4
		internal string frd_LeftDockOrder
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.Oo0_000_0Oo.0.())
							{
								return ooOOoOoOo_O.O.oo.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				return null;
			}
			set
			{
				this.O0_Oo0O.00o_. = value;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000E2EF0 File Offset: 0x000E10F0
		// (set) Token: 0x060021D7 RID: 8663 RVA: 0x000E2FA8 File Offset: 0x000E11A8
		internal int frd_LeftDockSize
		{
			get
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
						{
							if (ooOOoOoOo_O.Oo0_000_0Oo.0.() && ooOOoOoOo_O.O.oo.().Controls.Count > 0)
							{
								return ooOOoOoOo_O.O.oo.().oO0_ooO._o0_O0.();
							}
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				int result;
				if (this.O00_.OoO0Oo. == 0)
				{
					result = 200;
				}
				else
				{
					result = this.O00_.OoO0Oo.;
				}
				return result;
			}
			set
			{
				this.O00_.OoO0Oo. = value;
			}
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000E2FB1 File Offset: 0x000E11B1
		// (set) Token: 0x060021D9 RID: 8665 RVA: 0x000E2FB9 File Offset: 0x000E11B9
		internal string frd_AsmCrcString
		{
			get
			{
				return this.o_.O0o.;
			}
			set
			{
				this.o_.O0o. = value;
			}
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x000E2FC4 File Offset: 0x000E11C4
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
				{
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
					if (Operators.CompareString(ooOOoOoOo_O.O.o0ooo_0_oo_.().Name, this.Name, true) == 0)
					{
						if (ooOOoOoOo_O.O.o0ooo_0_oo_.())
						{
							ooOOoOoOo_O.O0.0OO0_00o__.().oO0_ooO._o0_O0.(this.OOo._00o_O0_.);
							ooOOoOoOo_O.O0.0OO0_00o__.().O_Oo____.o__.();
						}
						if (ooOOoOoOo_O.Oo0_000_0Oo.0.())
						{
							ooOOoOoOo_O.O.oo.().oO0_ooO._o0_O0.(this.O0_Oo0O.00o_.);
							ooOOoOoOo_O.O.oo.().O_Oo____.o__.();
						}
						if (ooOOoOoOo_O.O.oo.())
						{
							ooOOoOoOo_O.OOoo_O0__.00O.().oO0_ooO._o0_O0.(this.o00_.0OoOO_.);
							ooOOoOoOo_O.OOoo_O0__.00O.().O_Oo____.o__.();
						}
						if (ooOOoOoOo_O.O0.0OO0_00o__.())
						{
							ooOOoOoOo_O.O.o0ooo_0_oo_.().oO0_ooO._o0_O0.(this.O_ooOO__oo.O.);
							ooOOoOoOo_O.O.o0ooo_0_oo_.().O_Oo____.o__.();
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000E30D4 File Offset: 0x000E12D4
		// (set) Token: 0x060021DC RID: 8668 RVA: 0x000E30DC File Offset: 0x000E12DC
		internal string frd_CustomImage
		{
			get
			{
				return this.oO0O__O0_.0_.;
			}
			set
			{
				this.oO0O__O0_.0_. = value;
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000E30E8 File Offset: 0x000E12E8
		// (set) Token: 0x060021DE RID: 8670 RVA: 0x000E3126 File Offset: 0x000E1326
		internal Image frd_Icon
		{
			get
			{
				Image image = null;
				if (Operators.CompareString(this.frd_CustomImage, "", true) > 0)
				{
					image = OO_00oOO.GetImage(this.frd_CustomImage);
				}
				if (image == null)
				{
					image = Foxtable.My.Resources.a.oOO_oOO000._.().ToBitmap();
				}
				return image;
			}
			set
			{
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000E3128 File Offset: 0x000E1328
		// (set) Token: 0x060021E0 RID: 8672 RVA: 0x000E319F File Offset: 0x000E139F
		internal bool frd_IsOuterQuery
		{
			get
			{
				return !this.O0O0_0.o. && ((this._Adapter != null && this._Adapter.UpdateCommand == null && this._Adapter.SelectCommand.Connection != O00O0_oo_.O_._0o_Oo0.()) || (Operators.CompareString(this.DataServer, "", true) > 0 && Operators.CompareString(this.UpdateServer, "", true) == 0));
			}
			set
			{
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x000E31A4 File Offset: 0x000E13A4
		// (set) Token: 0x060021E2 RID: 8674 RVA: 0x000E321C File Offset: 0x000E141C
		internal bool frd_IsOuterTable
		{
			get
			{
				return !this.O0O0_0.o. && ((this._Adapter != null && this._Adapter.UpdateCommand != null && this._Adapter.SelectCommand.Connection != O00O0_oo_.O_._0o_Oo0.()) || (Operators.CompareString(this.DataServer, "", true) > 0 && Operators.CompareString(this.UpdateServer, "", true) > 0));
			}
			set
			{
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000E3220 File Offset: 0x000E1420
		// (set) Token: 0x060021E4 RID: 8676 RVA: 0x000E326C File Offset: 0x000E146C
		internal bool frd_IsInnerQuery
		{
			get
			{
				return !this.O0O0_0.o. && (this._Adapter != null && this._Adapter.UpdateCommand == null && this._Adapter.SelectCommand.Connection == O00O0_oo_.O_._0o_Oo0.());
			}
			set
			{
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x000E3270 File Offset: 0x000E1470
		// (set) Token: 0x060021E6 RID: 8678 RVA: 0x000E32BC File Offset: 0x000E14BC
		internal bool frd_IsInnerTable
		{
			get
			{
				return this.O0O0_0.o. || (this._Adapter != null && this._Adapter.UpdateCommand != null && this._Adapter.SelectCommand.Connection == O00O0_oo_.O_._0o_Oo0.());
			}
			set
			{
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x000E32BE File Offset: 0x000E14BE
		// (set) Token: 0x060021E8 RID: 8680 RVA: 0x000E32DE File Offset: 0x000E14DE
		internal bool frd_IsTemporary
		{
			get
			{
				return Operators.CompareString(this.DataServer, "", true) == 0 && this._Adapter == null;
			}
			set
			{
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x000E32E0 File Offset: 0x000E14E0
		// (set) Token: 0x060021EA RID: 8682 RVA: 0x000E32E8 File Offset: 0x000E14E8
		[o_00__("0372")]
		public bool AllowDragColumn
		{
			get
			{
				return this.ooO0O._.;
			}
			set
			{
				this.ooO0O._. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.o00.0o_oO.();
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
				}
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x000E3354 File Offset: 0x000E1554
		// (set) Token: 0x060021EC RID: 8684 RVA: 0x000E335C File Offset: 0x000E155C
		[o_00__("0373")]
		public bool AllowFreezeColumn
		{
			get
			{
				return this.o0o__O.OO.;
			}
			set
			{
				this.o0o__O.OO. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.OOOO0O.OO_.();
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
				}
				this.O0oOO__.Oo.();
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x000E33D0 File Offset: 0x000E15D0
		// (set) Token: 0x060021EE RID: 8686 RVA: 0x000E33D8 File Offset: 0x000E15D8
		[o_00__("0374")]
		public bool AllowResizeColumn
		{
			get
			{
				return this.O0oOO_.O_O_O0.;
			}
			set
			{
				this.O0oOO_.O_O_O0. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O_O_o_.o0o__o.();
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
				}
				this.O0oOO__.Oo.();
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x000E344C File Offset: 0x000E164C
		// (set) Token: 0x060021F0 RID: 8688 RVA: 0x000E3454 File Offset: 0x000E1654
		[o_00__("0375")]
		public bool AllowResizeRow
		{
			get
			{
				return this.O._Oo.;
			}
			set
			{
				this.O._Oo. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.o00.O0_O.();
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
				}
				this.O0oOO__.Oo.();
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000E34C8 File Offset: 0x000E16C8
		// (set) Token: 0x060021F2 RID: 8690 RVA: 0x000E34F4 File Offset: 0x000E16F4
		[o_00__("0379")]
		public bool AutoAddNew
		{
			get
			{
				return !this.frd_IsOuterQuery && !this.frd_IsInnerQuery && this.o.O_o___Ooo00.;
			}
			set
			{
				this.o.O_o___Ooo00. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O_oOO0.0Oo_oo.();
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
				}
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000E3560 File Offset: 0x000E1760
		// (set) Token: 0x060021F4 RID: 8692 RVA: 0x000E3568 File Offset: 0x000E1768
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool SystemVisualStyle
		{
			get
			{
				return this.o._o0Oo_o.;
			}
			set
			{
				this.o._o0Oo_o. = value;
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060021F5 RID: 8693 RVA: 0x000E3574 File Offset: 0x000E1774
		// (set) Token: 0x060021F6 RID: 8694 RVA: 0x000E35A0 File Offset: 0x000E17A0
		[o_00__("0377")]
		public bool AllowAddNew
		{
			get
			{
				return !this.frd_IsOuterQuery && !this.frd_IsInnerQuery && this.O__0O00oO0.0O.;
			}
			set
			{
				this.O__0O00oO0.0O. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.Oo.o__O.();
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
				}
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060021F7 RID: 8695 RVA: 0x000E360C File Offset: 0x000E180C
		// (set) Token: 0x060021F8 RID: 8696 RVA: 0x000E3634 File Offset: 0x000E1834
		[o_00__("0378")]
		public bool AllowEdit
		{
			get
			{
				return OO_00oOO.DataTables.AllowEdit && this.o0OOoOo._Oo0__.;
			}
			set
			{
				this.o0OOoOo._Oo0__. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O.O_o0_.();
								table.foxGrid.Rows[0].Invalidate();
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
				}
				Main.O0.oOO00..o00.oOOo0oOo_. = true;
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060021F9 RID: 8697 RVA: 0x000E36C4 File Offset: 0x000E18C4
		// (set) Token: 0x060021FA RID: 8698 RVA: 0x000E36CC File Offset: 0x000E18CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public BooleanEnum PreserveEditMode2
		{
			get
			{
				return this.o._oo.;
			}
			set
			{
				this.o._oo. = value;
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x000E36D8 File Offset: 0x000E18D8
		// (set) Token: 0x060021FC RID: 8700 RVA: 0x000E3705 File Offset: 0x000E1905
		[o_00__("3278")]
		public bool PreserveEditMode
		{
			get
			{
				bool result;
				if (this.o._oo. == BooleanEnum.Default)
				{
					result = OO_00oOO.DataTables.PreserveEditMode;
				}
				else
				{
					result = (this.o._oo. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.o._oo. = BooleanEnum.True;
				}
				else
				{
					this.o._oo. = BooleanEnum.False;
				}
				this.O.O_o0_0_.();
			}
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000E3724 File Offset: 0x000E1924
		internal bool <<EMPTY_NAME>>()
		{
			bool a_ = this.PreserveEditMode;
			if (OO_00oOO.Tables != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table.o.O0__O00__0o.(a_);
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
			}
			bool result;
			return result;
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000E3794 File Offset: 0x000E1994
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x000E37C0 File Offset: 0x000E19C0
		[o_00__("0380")]
		public bool AllowDelete
		{
			get
			{
				return !this.frd_IsOuterQuery && !this.frd_IsInnerQuery && this.oo.O0.;
			}
			set
			{
				this.oo.O0. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.o.o0o0oooO.();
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
				}
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000E382C File Offset: 0x000E1A2C
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x000E3834 File Offset: 0x000E1A34
		[o_00__("0110")]
		public bool DeleteRowPrompt
		{
			get
			{
				return this.OooO000_O.o0oo.;
			}
			set
			{
				this.OooO000_O.o0oo. = value;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000E383D File Offset: 0x000E1A3D
		// (set) Token: 0x06002203 RID: 8707 RVA: 0x000E3848 File Offset: 0x000E1A48
		[o_00__("0381")]
		public bool AllowLockRow
		{
			get
			{
				return this.OOo_._oo00_0.;
			}
			set
			{
				this.OOo_._oo00_0. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.OOO._0__.();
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
				}
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000E38B4 File Offset: 0x000E1AB4
		// (set) Token: 0x06002205 RID: 8709 RVA: 0x000E38EC File Offset: 0x000E1AEC
		[o_00__("3305")]
		public string Theme
		{
			get
			{
				string result;
				if (Operators.CompareString(this.O0._oO_0O., "(default)", true) == 0)
				{
					result = O00O0_oo_.O__o00o0.Ooo..GridThemeName;
				}
				else
				{
					result = this.O0._oO_0O.;
				}
				return result;
			}
			set
			{
				this.O0._oO_0O. = value;
				if (this.BaseTable.DataSet == O00O0_oo_.o0._OO.() && !O00O0_oo_.OO_0.0o.)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.DataTable == this)
							{
								Main.O0.oOO00..O.O_____00.(new object[]
								{
									table.Grid
								});
								Main.O0.oOO00..O_00_ooO_o_.O.(table.Theme, new object[]
								{
									table.Grid
								});
								table.foxGrid.Ooo0_0o0_0.0Oo.();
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
				}
			}
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000E39A0 File Offset: 0x000E1BA0
		internal void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.O0._oO_0O., "(default)", true) == 0)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this && Operators.CompareString(table.O00O.Oo_., "(default)", true) == 0)
						{
							table.Theme = table.O00O.Oo_.;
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
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x000E3A20 File Offset: 0x000E1C20
		// (set) Token: 0x06002208 RID: 8712 RVA: 0x000E3A28 File Offset: 0x000E1C28
		[o_00__("0382")]
		public bool AllowUnlockRow
		{
			get
			{
				return this.O0O.Oo0.;
			}
			set
			{
				this.O0O.Oo0. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O.OO0_.();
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
				}
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x000E3A94 File Offset: 0x000E1C94
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x000E3A9C File Offset: 0x000E1C9C
		[o_00__("0376")]
		public bool AllowResizeSingleRow
		{
			get
			{
				return this.oOOO.O.;
			}
			set
			{
				this.oOOO.O. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.Oo.__0Oo_o.();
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
				}
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000E3B08 File Offset: 0x000E1D08
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x000E3B10 File Offset: 0x000E1D10
		[o_00__("1515")]
		public bool AllowClipBoard
		{
			get
			{
				return this.o00_0oo.0.;
			}
			set
			{
				this.o00_0oo.0. = value;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000E3B19 File Offset: 0x000E1D19
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000E3B21 File Offset: 0x000E1D21
		[o_00__("2630")]
		public bool AllowCopyHeader
		{
			get
			{
				return this.Oo._OoO0o_Oo_o.;
			}
			set
			{
				this.Oo._OoO0o_Oo_o. = value;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000E3B2A File Offset: 0x000E1D2A
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x000E3B32 File Offset: 0x000E1D32
		[o_00__("1527")]
		public bool AllowInitialize
		{
			get
			{
				return this.o.OOo_Oo.;
			}
			set
			{
				this.o.OOo_Oo. = value;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000E3B3B File Offset: 0x000E1D3B
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x000E3B43 File Offset: 0x000E1D43
		[o_00__("2297")]
		public bool AllowRedirect
		{
			get
			{
				return this.OoOOo0.o.;
			}
			set
			{
				this.OoOOo0.o. = value;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000E3B4C File Offset: 0x000E1D4C
		// (set) Token: 0x06002214 RID: 8724 RVA: 0x000E3B54 File Offset: 0x000E1D54
		[o_00__("0371")]
		public string Caption
		{
			get
			{
				return this.oo.o00_.;
			}
			internal set
			{
				this.oo.o00_. = value;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000E3B5D File Offset: 0x000E1D5D
		// (set) Token: 0x06002216 RID: 8726 RVA: 0x000E3B68 File Offset: 0x000E1D68
		[o_00__("0386")]
		public bool TabKeyActionDown
		{
			get
			{
				return this.o0_0OoOo.O.;
			}
			set
			{
				this.o0_0OoOo.O. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O_o.oOoO.();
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
				}
				this.O0oOO__.Oo.();
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06002217 RID: 8727 RVA: 0x000E3BDC File Offset: 0x000E1DDC
		// (set) Token: 0x06002218 RID: 8728 RVA: 0x000E3BE4 File Offset: 0x000E1DE4
		[o_00__("0385")]
		public bool EnterKeyActionDown
		{
			get
			{
				return this.Oo_.0Oo.;
			}
			set
			{
				this.Oo_.0Oo. = value;
				if (OO_00oOO.Tables != null)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
							{
								table.O.Oo0OOo.();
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
				}
				this.O0oOO__.Oo.();
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x000E3C58 File Offset: 0x000E1E58
		[o_00__("1428")]
		public DataColCollection DataCols
		{
			get
			{
				return this.OO_o0._O0O0.;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x000E3C60 File Offset: 0x000E1E60
		[o_00__("0370")]
		public string Name
		{
			get
			{
				return this._DataTable.TableName;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000E3C6D File Offset: 0x000E1E6D
		[o_00__("0419")]
		public DataRowCollection DataRows
		{
			get
			{
				if (this.o._oo. == null)
				{
					this.o._oo. = new DataRowCollection(this._DataTable);
				}
				return this.o._oo.;
			}
		}

		// Token: 0x0600221C RID: 8732 RVA: 0x000E3C90 File Offset: 0x000E1E90
		[o_00__("1579")]
		public void AddUserStyle(string Name, Color? BackColor = null, Color? Forecolor = null)
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this && !table.foxGrid.Styles.Contains("User" + Name))
					{
						CellStyle cellStyle = table.foxGrid.Styles.Add("User" + Name);
						if (BackColor != null)
						{
							cellStyle.BackColor = BackColor.Value;
						}
						if (Forecolor != null)
						{
							cellStyle.ForeColor = Forecolor.Value;
						}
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
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000E3D44 File Offset: 0x000E1F44
		[o_00__("0656")]
		public CellStyle Styles
		{
			get
			{
				return new CellStyle(this, "User" + A_0);
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000E3D57 File Offset: 0x000E1F57
		[o_00__("1577")]
		public CellStyle SysStyles
		{
			get
			{
				return new CellStyle(this, A_0);
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x000E3D60 File Offset: 0x000E1F60
		[o_00__("0387")]
		public bool HasChanges
		{
			get
			{
				object obj = this._DataTable;
				bool result;
				lock (obj)
				{
					result = (this._DataTable.Select("", "", DataViewRowState.Unchanged).Length != this._DataTable.Rows.Count);
				}
				return result;
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000E3DCC File Offset: 0x000E1FCC
		[o_00__("0389")]
		public int Type
		{
			get
			{
				int result;
				if (this.frd_IsInnerTable)
				{
					result = 1;
				}
				else if (this.frd_IsInnerQuery)
				{
					result = 2;
				}
				else if (this.frd_IsOuterTable)
				{
					result = 3;
				}
				else if (this.frd_IsOuterQuery)
				{
					result = 4;
				}
				else if (this.frd_IsTemporary)
				{
					result = 5;
				}
				return result;
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000E3E14 File Offset: 0x000E2014
		// (set) Token: 0x06002222 RID: 8738 RVA: 0x000E3E1C File Offset: 0x000E201C
		public bool AddByCode
		{
			get
			{
				return this.O_O__.O.;
			}
			internal set
			{
				this.O_O__.O. = value;
			}
		}

		// Token: 0x17000811 RID: 2065
		// (set) Token: 0x06002223 RID: 8739 RVA: 0x000E3E25 File Offset: 0x000E2025
		internal string LoadFilter3
		{
			set
			{
				this.oooo0.0_oo. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x06002224 RID: 8740 RVA: 0x000E3E35 File Offset: 0x000E2035
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (Operators.CompareString(this.LoadFilter, this.O._0_., true) == 0)
			{
				this.oOo._..Clear();
			}
			this.oooo0.0_oo. = A_0;
			this.O0_0oO.0o0_. = true;
			this.oOo._..Add(A_1);
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x000E3E70 File Offset: 0x000E2070
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x000E3E78 File Offset: 0x000E2078
		[o_00__("1928")]
		public string LoadFilter
		{
			get
			{
				return this.oooo0.0_oo.;
			}
			set
			{
				this.oooo0.0_oo. = value;
				this.O0_0oO.0o0_. = true;
				this.O._0_. = value;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x000E3E8F File Offset: 0x000E208F
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x000E3E97 File Offset: 0x000E2097
		[o_00__("1928")]
		public string LoadTop
		{
			get
			{
				return this.O._0OOO.;
			}
			set
			{
				this.O._0OOO. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x000E3EA8 File Offset: 0x000E20A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string LoadTop2
		{
			get
			{
				string result;
				if (Operators.CompareString(this.O._0OOO., "", true) == 0 && Operators.CompareString(this.O00.0O_OoO____., "", true) > 0)
				{
					result = "100 PERCENT";
				}
				else
				{
					result = this.O._0OOO.;
				}
				return result;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x000E3EEC File Offset: 0x000E20EC
		// (set) Token: 0x0600222B RID: 8747 RVA: 0x000E3EF4 File Offset: 0x000E20F4
		[o_00__("1928")]
		public bool LoadReverse
		{
			get
			{
				return this.O00_O_O.O0Oo0.;
			}
			set
			{
				this.O00_O_O.O0Oo0. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x000E3F04 File Offset: 0x000E2104
		// (set) Token: 0x0600222D RID: 8749 RVA: 0x000E3F0C File Offset: 0x000E210C
		[o_00__("1928")]
		public string LoadOrder
		{
			get
			{
				return this.O00.0O_OoO____.;
			}
			set
			{
				this.O00.0O_OoO____. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x000E3F1C File Offset: 0x000E211C
		// (set) Token: 0x0600222F RID: 8751 RVA: 0x000E3F24 File Offset: 0x000E2124
		[o_00__("1928")]
		public string LoadOver
		{
			get
			{
				return this.o0O.O__0_OO_00.;
			}
			set
			{
				this.o0O.O__0_OO_00. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x000E3F34 File Offset: 0x000E2134
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x000E3F3C File Offset: 0x000E213C
		[o_00__("1928")]
		public int LoadPage
		{
			get
			{
				return this.oO.O0o.;
			}
			set
			{
				this.oO.O0o. = value;
				this.O0_0oO.0o0_. = true;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x000E3F4C File Offset: 0x000E214C
		[o_00__("1928")]
		public double TotalPages
		{
			get
			{
				int num = this.TotalRows;
				double result;
				if (num >= 0)
				{
					result = Math.Ceiling((double)num / (double)Conversions.ToInteger(this.LoadTop));
				}
				else
				{
					result = -1.0;
				}
				return result;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x000E3F88 File Offset: 0x000E2188
		[o_00__("1928")]
		public int TotalRows
		{
			get
			{
				bool flag;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					flag = (this.DataServerType == DataServerTypeEnum.Oracle);
				}
				else
				{
					flag = O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection);
				}
				int result;
				if (this._Adapter == null && Operators.CompareString(this.DataServer, "", true) == 0)
				{
					result = -1;
				}
				else
				{
					if (Operators.CompareString(this.LoadTop, "", true) > 0 && Versioned.IsNumeric(this.LoadTop) && (this.BaseTable.PrimaryKey.Length == 1 || Operators.CompareString(this.LoadOver, "", true) > 0 || this.BaseTable.Columns.Contains("_SortKey") || this.BaseTable.Columns.Contains("_Identify")))
					{
						string text = "";
						if (Operators.CompareString(this.LoadOver, "", true) > 0)
						{
							text = this.LoadOver;
						}
						else if (this.BaseTable.Columns.Contains("_SortKey"))
						{
							text = "_SortKey";
						}
						else if (this.BaseTable.Columns.Contains("_Identify"))
						{
							text = "_Identify";
						}
						else if (this.BaseTable.PrimaryKey.Length == 1)
						{
							text = this.BaseTable.PrimaryKey[0].ColumnName;
						}
						if (Operators.CompareString(text, "", true) > 0)
						{
							if (flag)
							{
								text = "\"" + text + "\"";
							}
							else if (!text.EndsWith("]"))
							{
								text = "[" + text + "]";
							}
						}
						string str;
						if (Operators.CompareString(this.o_oO._., "", true) > 0)
						{
							if (flag)
							{
								str = this.o_oO._.;
							}
							else
							{
								str = "[" + this.o_oO._..Trim(new char[]
								{
									'[',
									']'
								}) + "]";
							}
						}
						else if (Operators.CompareString(this.DataServer, "", true) > 0)
						{
							str = OooOOoOOo.ooO_.Oo_.(this.HttpSelect);
						}
						else
						{
							str = OooOOoOOo.ooO_.Oo_.(this.frd_SelectCommandString);
						}
						if (Operators.CompareString(text, "", true) > 0 && text.IndexOf(".") < 0)
						{
							text = str + "." + text;
						}
						string text2;
						if (Operators.CompareString(this.DataServer, "", true) > 0)
						{
							text2 = "Select Count(" + text + ") From " + OooOOoOOo.O__.o_OO0oOO0O.(this.HttpSelect);
						}
						else
						{
							text2 = "Select Count(" + text + ") From " + OooOOoOOo.O__.o_OO0oOO0O.(this._Adapter.SelectCommand.CommandText);
						}
						if (Operators.CompareString(this.LoadFilter, "", true) > 0)
						{
							if (Operators.CompareString(this.DataServer, "", true) == 0)
							{
								text2 = text2 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., this.LoadFilter, false);
							}
							else
							{
								text2 = text2 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.DataServerType, this.LoadFilter, false);
							}
						}
						object obj;
						if (Operators.CompareString(this.DataServer, "", true) > 0)
						{
							HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
							httpClient.FormData.Add("Action", 6.ToString());
							httpClient.Select = text2;
							obj = httpClient.GetData();
						}
						else
						{
							OleDbCommand oleDbCommand = new OleDbCommand(text2, this.frd_Connection);
							oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
							ConnectionState state = this.frd_Connection.State;
							if (state != ConnectionState.Open)
							{
								this.frd_Connection.Open();
							}
							obj = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
							if (state != ConnectionState.Open)
							{
								this.frd_Connection.Close();
							}
						}
						if (obj != null)
						{
							return Conversions.ToInteger(obj);
						}
					}
					result = -1;
				}
				return result;
			}
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000E4358 File Offset: 0x000E2558
		[o_00__("2721")]
		public void SQLLoad(string SelectString, bool SaveData = true)
		{
			if (this._Adapter != null || Operators.CompareString(this.DataServer, "", true) > 0)
			{
				LoadEventArgs loadEventArgs = new LoadEventArgs(this);
				string a_ = "BeforeLoad";
				O00O0_oo_.OOoo0_00.O0o_O.(this.O.O00_O., a_, new object[]
				{
					loadEventArgs
				}, false, this.BaseTable.TableName, false);
				if (!loadEventArgs.Cancel && OO_00oOO.DataTables[this.BaseTable.TableName].GlobalHandler.BeforeLoad)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						loadEventArgs
					}, false, "全局表事件", false);
				}
				if (loadEventArgs.Cancel)
				{
					return;
				}
				if (SaveData && (this.frd_IsInnerTable || this.frd_IsOuterTable))
				{
					if (Operators.CompareString(this.DataServer, "", true) > 0)
					{
						if (Operators.CompareString(this.UpdateServer, "", true) > 0)
						{
							if (!this.O00Oo_.OOOo_0_.())
							{
								return;
							}
							if (!this.O00.o_OO0o.())
							{
								return;
							}
						}
					}
					else if (!this.o_o_0__.oO0O_.(false, true))
					{
						return;
					}
				}
			}
			if (this._Adapter != null)
			{
				this._Adapter.SelectCommand.CommandText = OooOOoOOo.OoO_0_OoO_._.(this.frd_Connection, SelectString, false);
				this.o0__o_.00_0000.(this._Adapter, null);
				return;
			}
			if (Operators.CompareString(this.DataServer, "", true) > 0)
			{
				SelectString = OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].Oo.o00., SelectString, false);
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				httpClient.FormData["Action"] = 2.ToString();
				httpClient.Select = SelectString;
				this.oo_o0__.O. = SelectString;
				httpClient.FormData.Add("IgnoreSchema", "True");
				this.o0__o_.00_0000.(null, httpClient);
			}
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000E4521 File Offset: 0x000E2721
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void LoadAsync(bool SaveData = true)
		{
			if (SaveData)
			{
				new Thread(new ThreadStart(this.o.0ooOO.)).Start();
				return;
			}
			new Thread(new ThreadStart(this.O0._O0OoO0____.)).Start();
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000E4553 File Offset: 0x000E2753
		private void <<EMPTY_NAME>>()
		{
			this.O0._O0OoO0____.(true, this.Apapter2);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000E4562 File Offset: 0x000E2762
		private void <<EMPTY_NAME>>()
		{
			this.O0._O0OoO0____.(false, this.Apapter2);
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000E4571 File Offset: 0x000E2771
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AppendLoadAsync(string Filter, bool SaveBefore = true)
		{
			this.oo.00OO_oO_. = Filter;
			this.O0_.oo. = SaveBefore;
			new Thread(new ThreadStart(this.O0O0._O0__0o.)).Start();
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x000E4597 File Offset: 0x000E2797
		private void <<EMPTY_NAME>>()
		{
			this.O0O0._O0__0o.(this.oo.00OO_oO_., this.O0_.oo., this.Apapter2);
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000E45B2 File Offset: 0x000E27B2
		[o_00__("1928")]
		public void Load(bool SaveData = true)
		{
			this.O0._O0OoO0____.(SaveData, null);
		}

		// Token: 0x0600223B RID: 8763 RVA: 0x000E45BC File Offset: 0x000E27BC
		internal void <<EMPTY_NAME>>(bool A_0 = true, OleDbDataAdapter A_1 = null)
		{
			object o0.oOO00. = Main.O0.oOO00.;
			lock (o0.oOO00.)
			{
				while (O00O0_oo_.Oo.__O. | this.O_.__o000.)
				{
					Thread.Sleep(1);
				}
				O00O0_oo_.Oo.__O. = true;
				this.O_.__o000. = true;
			}
			try
			{
				if (A_1 == null)
				{
					A_1 = this._Adapter;
				}
				this.o0__o_.00_0000.(A_0, A_1);
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				O00O0_oo_.Oo.__O. = false;
				this.O_.__o000. = false;
			}
			if (OO_00oOO.Tables != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this)
						{
							table.ResetCurrentItem();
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
			}
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x000E46BC File Offset: 0x000E28BC
		private void <<EMPTY_NAME>>(bool A_0, OleDbDataAdapter A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this._Adapter == null && Operators.CompareString(this.DataServer, "", true) == 0)
				{
					goto IL_DAE;
				}
				IL_27:
				num2 = 4;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_4B;
				}
				IL_3D:
				num2 = 5;
				bool flag = this.DataServerType == DataServerTypeEnum.Oracle;
				goto IL_59;
				IL_4B:
				num2 = 7;
				flag = O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection);
				IL_59:
				num2 = 8;
				if (!A_0 || (!this.frd_IsInnerTable && !this.frd_IsOuterTable))
				{
					goto IL_CA;
				}
				IL_6E:
				num2 = 9;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_BA;
				}
				IL_85:
				num2 = 10;
				if (Operators.CompareString(this.UpdateServer, "", true) <= 0)
				{
					goto IL_CA;
				}
				IL_9C:
				num2 = 11;
				if (!this.O00Oo_.OOOo_0_.())
				{
					goto IL_DAE;
				}
				IL_AA:
				num2 = 13;
				if (!this.O00.o_OO0o.())
				{
					goto IL_DAE;
				}
				goto IL_CA;
				IL_BA:
				num2 = 16;
				if (!this.o_o_0__.oO0O_.(false, true))
				{
					goto IL_DAE;
				}
				IL_CA:
				num2 = 18;
				LoadEventArgs loadEventArgs = new LoadEventArgs(this);
				IL_D5:
				num2 = 19;
				string a_ = "BeforeLoad";
				IL_DF:
				num2 = 20;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O.O00_O., a_, new object[]
				{
					loadEventArgs
				}, false, this.BaseTable.TableName, false);
				IL_108:
				num2 = 21;
				if (this._DataTable.DataSet != O00O0_oo_.o0._OO.() || loadEventArgs.Cancel)
				{
					goto IL_16C;
				}
				IL_126:
				num2 = 22;
				if (!OO_00oOO.DataTables[this.BaseTable.TableName].GlobalHandler.BeforeLoad)
				{
					goto IL_16C;
				}
				IL_14A:
				num2 = 23;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					loadEventArgs
				}, false, "全局表事件", false);
				IL_16C:
				num2 = 24;
				if (loadEventArgs.Cancel)
				{
					goto IL_DAE;
				}
				IL_17B:
				num2 = 26;
				if (this.O0_0oO.0o0_. || Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_1A9;
				}
				IL_199:
				num2 = 27;
				this.o0__o_.00_0000.(A_1, null);
				goto IL_DAE;
				IL_1A9:
				num2 = 29;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_1CD;
				}
				IL_1C0:
				num2 = 30;
				string text = this.HttpSelect;
				goto IL_1E2;
				IL_1CD:
				num2 = 32;
				text = this._Adapter.SelectCommand.CommandText;
				IL_1E2:
				num2 = 33;
				text = text.Trim();
				IL_1EE:
				num2 = 34;
				string text2 = OooOOoOOo.O__.o_OO0oOO0O.(text);
				IL_1FA:
				num2 = 35;
				string[] array = Regex.Split(text, "[\\s]+");
				IL_20B:
				num2 = 36;
				string text3 = "";
				IL_215:
				num2 = 37;
				string text4 = "";
				IL_21F:
				num2 = 38;
				if (Operators.CompareString(array[1], "Distinct", true) != 0)
				{
					goto IL_23F;
				}
				IL_233:
				num2 = 39;
				text3 = "Select Distinct";
				goto IL_249;
				IL_23F:
				num2 = 41;
				text3 = "Select";
				IL_249:
				num2 = 42;
				if (Operators.CompareString(array[1], "top", true) != 0)
				{
					goto IL_281;
				}
				IL_25D:
				num2 = 43;
				if (Operators.CompareString(array[3], "PERCENT", true) != 0)
				{
					goto IL_279;
				}
				IL_271:
				num2 = 44;
				int num3 = 4;
				goto IL_2DB;
				IL_279:
				num2 = 46;
				num3 = 3;
				goto IL_2DB;
				IL_281:
				num2 = 48;
				if (Operators.CompareString(array[2], "top", true) != 0)
				{
					goto IL_2B9;
				}
				IL_295:
				num2 = 49;
				if (Operators.CompareString(array[4], "PERCENT", true) != 0)
				{
					goto IL_2B1;
				}
				IL_2A9:
				num2 = 50;
				num3 = 5;
				goto IL_2DB;
				IL_2B1:
				num2 = 52;
				num3 = 4;
				goto IL_2DB;
				IL_2B9:
				num2 = 54;
				if (Operators.CompareString(array[1], "Distinct", true) != 0)
				{
					goto IL_2D5;
				}
				IL_2CD:
				num2 = 55;
				num3 = 2;
				goto IL_2DB;
				IL_2D5:
				num2 = 57;
				num3 = 1;
				IL_2DB:
				num2 = 58;
				string text5 = array[num3];
				IL_2E5:
				num2 = 59;
				foreach (char value in "\\$()*+.[]?^{}|")
				{
					IL_2FF:
					num2 = 60;
					text5 = text5.Replace(Conversions.ToString(value), "\\" + Conversions.ToString(value));
					IL_323:
					num2 = 61;
				}
				IL_337:
				num2 = 62;
				Regex regex = new Regex("[\\s]+" + text5 + "[\\s]+", RegexOptions.IgnoreCase);
				IL_353:
				num2 = 63;
				Match match = regex.Match(text);
				IL_361:
				num2 = 64;
				if (!match.Success)
				{
					goto IL_3EB;
				}
				IL_36D:
				num2 = 65;
				int startIndex = match.Index + 1;
				IL_37B:
				num2 = 66;
				if (Operators.CompareString(this.LoadTop2, "", true) <= 0 || flag)
				{
					goto IL_3D1;
				}
				IL_395:
				num2 = 67;
				text = string.Concat(new string[]
				{
					text3,
					" Top ",
					this.LoadTop2,
					" ",
					text.Substring(startIndex)
				});
				goto IL_3EB;
				IL_3D1:
				num2 = 69;
				text = text3 + " " + text.Substring(startIndex);
				IL_3EB:
				num2 = 70;
				int num4 = OooOOoOOo.oOooo_.OO_0o0.(text);
				IL_3F7:
				num2 = 71;
				regex = new Regex("[\\s]+join[\\s]+", RegexOptions.IgnoreCase);
				IL_407:
				num2 = 72;
				match = regex.Match(text, num4);
				IL_417:
				num2 = 73;
				if (!match.Success)
				{
					goto IL_469;
				}
				IL_423:
				num2 = 74;
				regex = new Regex("[\\s]+on[\\s]+", RegexOptions.IgnoreCase);
				IL_433:
				num2 = 75;
				match = regex.Match(text, match.Index + 1);
				IL_44A:
				num2 = 76;
				if (!match.Success)
				{
					goto IL_469;
				}
				IL_456:
				num2 = 77;
				num4 = Math.Max(match.Index, num4);
				IL_469:
				num2 = 78;
				regex = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase);
				IL_479:
				num2 = 79;
				match = regex.Match(text, num4);
				IL_489:
				num2 = 80;
				if (!match.Success)
				{
					goto IL_4A9;
				}
				IL_495:
				num2 = 81;
				text = text.Substring(0, match.Index);
				IL_4A9:
				num2 = 82;
				regex = new Regex("[\\s]+group[\\s]+by[\\s]+", RegexOptions.IgnoreCase);
				IL_4B9:
				num2 = 83;
				match = regex.Match(text, num4);
				IL_4C9:
				num2 = 84;
				if (!match.Success)
				{
					goto IL_4E9;
				}
				IL_4D5:
				num2 = 85;
				text = text.Substring(0, match.Index);
				IL_4E9:
				num2 = 86;
				regex = new Regex("[\\s]+order[\\s]+by[\\s]+", RegexOptions.IgnoreCase);
				IL_4F9:
				num2 = 87;
				match = regex.Match(text, num4);
				IL_509:
				num2 = 88;
				if (!match.Success)
				{
					goto IL_529;
				}
				IL_515:
				num2 = 89;
				text = text.Substring(0, match.Index);
				IL_529:
				num2 = 90;
				if (Operators.CompareString(this.LoadOver, "", true) <= 0)
				{
					goto IL_54D;
				}
				IL_540:
				num2 = 91;
				text4 = this.LoadOver;
				goto IL_5C3;
				IL_54D:
				num2 = 93;
				if (!this.BaseTable.Columns.Contains("_SortKey"))
				{
					goto IL_573;
				}
				IL_567:
				num2 = 94;
				text4 = "_SortKey";
				goto IL_5C3;
				IL_573:
				num2 = 96;
				if (!this.BaseTable.Columns.Contains("_Identify"))
				{
					goto IL_599;
				}
				IL_58D:
				num2 = 97;
				text4 = "_Identify";
				goto IL_5C3;
				IL_599:
				num2 = 99;
				if (this.BaseTable.PrimaryKey.Length != 1)
				{
					goto IL_5C3;
				}
				IL_5AC:
				num2 = 100;
				text4 = this.BaseTable.PrimaryKey[0].ColumnName;
				IL_5C3:
				num2 = 101;
				if (Operators.CompareString(text4, "", true) <= 0)
				{
					goto IL_61D;
				}
				IL_5D6:
				num2 = 102;
				if (!flag)
				{
					goto IL_5F4;
				}
				IL_5DC:
				num2 = 103;
				text4 = "\"" + text4 + "\"";
				goto IL_637;
				IL_5F4:
				num2 = 105;
				if (text4.EndsWith("]"))
				{
					goto IL_637;
				}
				IL_605:
				num2 = 106;
				text4 = "[" + text4 + "]";
				goto IL_637;
				IL_61D:
				num2 = 108;
				if (this.LoadPage <= 0)
				{
					goto IL_637;
				}
				IL_629:
				num2 = 109;
				MessageBox.Show("对于无主键的表，必须指定LoadOver属性才能分页加载!");
				IL_637:
				num2 = 110;
				string text7 = "";
				IL_641:
				num2 = 111;
				if (Operators.CompareString(this.o_oO._., "", true) <= 0)
				{
					goto IL_69C;
				}
				IL_658:
				num2 = 112;
				if (!flag)
				{
					goto IL_66B;
				}
				IL_65E:
				num2 = 113;
				text7 = this.o_oO._.;
				goto IL_6D5;
				IL_66B:
				num2 = 115;
				text7 = "[" + this.o_oO._..Trim(new char[]
				{
					'[',
					']'
				}) + "]";
				goto IL_6D5;
				IL_69C:
				num2 = 117;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_6C5;
				}
				IL_6B3:
				num2 = 118;
				text7 = OooOOoOOo.ooO_.Oo_.(this.HttpSelect);
				goto IL_6D5;
				IL_6C5:
				num2 = 120;
				text7 = OooOOoOOo.ooO_.Oo_.(this.frd_SelectCommandString);
				IL_6D5:
				num2 = 121;
				string text8 = text4;
				IL_6DC:
				num2 = 122;
				if (Operators.CompareString(text4, "", true) <= 0 || text4.IndexOf(".") >= 0)
				{
					goto IL_730;
				}
				IL_6FE:
				num2 = 123;
				if (text7.StartsWith("(") && text7.EndsWith(")"))
				{
					goto IL_730;
				}
				IL_71D:
				num2 = 124;
				text4 = text7 + "." + text4;
				IL_730:
				num2 = 125;
				if (!(this.LoadPage > 0 & Operators.CompareString(this.LoadTop, "", true) > 0) || !Versioned.IsNumeric(this.LoadTop) || Operators.CompareString(text4, "", true) <= 0)
				{
					goto IL_AA5;
				}
				IL_779:
				num2 = 126;
				int num5 = Convert.ToInt32(this.LoadTop);
				IL_789:
				num2 = 127;
				string text9 = "";
				IL_793:
				num2 = 128;
				if (!flag)
				{
					goto IL_845;
				}
				IL_79F:
				num2 = 129;
				if (!this.LoadReverse)
				{
					goto IL_7F9;
				}
				IL_7AD:
				num2 = 130;
				text9 = string.Concat(new string[]
				{
					"(",
					text4,
					" < (Select Min(",
					text8,
					") From (Select ",
					text4,
					" From ",
					text2
				});
				goto IL_919;
				IL_7F9:
				num2 = 132;
				text9 = string.Concat(new string[]
				{
					"(",
					text4,
					" > (Select Max(",
					text8,
					") From (Select ",
					text4,
					" From ",
					text2
				});
				goto IL_919;
				IL_845:
				num2 = 134;
				if (!this.LoadReverse)
				{
					goto IL_8B7;
				}
				IL_853:
				num2 = 135;
				text9 = string.Concat(new string[]
				{
					"(",
					text4,
					" < (Select Min(",
					text8,
					") From (Select Top ",
					Conversions.ToString(num5 * this.LoadPage),
					" ",
					text4,
					" From ",
					text2
				});
				goto IL_919;
				IL_8B7:
				num2 = 137;
				text9 = string.Concat(new string[]
				{
					"(",
					text4,
					" > (Select Max(",
					text8,
					") From (Select Top ",
					Conversions.ToString(num5 * this.LoadPage),
					" ",
					text4,
					" From ",
					text2
				});
				IL_919:
				num2 = 138;
				if (Operators.CompareString(this.LoadFilter, "", true) <= 0)
				{
					goto IL_952;
				}
				IL_933:
				num2 = 139;
				text9 = text9 + " Where (" + this.LoadFilter + ")";
				IL_952:
				num2 = 140;
				if (!flag)
				{
					goto IL_9BB;
				}
				IL_95B:
				num2 = 141;
				if (Operators.CompareString(this.LoadFilter, "", true) <= 0)
				{
					goto IL_999;
				}
				IL_975:
				num2 = 142;
				text9 = text9 + " And ROWNUM <= " + Conversions.ToString(num5 * this.LoadPage);
				goto IL_9BB;
				IL_999:
				num2 = 144;
				text9 = text9 + " Where ROWNUM <= " + Conversions.ToString(num5 * this.LoadPage);
				IL_9BB:
				num2 = 145;
				text9 = text9 + " Order By " + text4;
				IL_9D1:
				num2 = 146;
				if (!this.LoadReverse)
				{
					goto IL_9F3;
				}
				IL_9DF:
				num2 = 147;
				text9 += " DESC";
				IL_9F3:
				num2 = 148;
				if (!flag)
				{
					goto IL_A12;
				}
				IL_9FC:
				num2 = 149;
				text9 += ")))";
				goto IL_A26;
				IL_A12:
				num2 = 151;
				text9 += ") As [fox_tmp] ))";
				IL_A26:
				num2 = 152;
				text = text + " Where (" + text9 + ")";
				IL_A41:
				num2 = 153;
				if (Operators.CompareString(this.LoadFilter, "", true) <= 0)
				{
					goto IL_A7A;
				}
				IL_A5B:
				num2 = 154;
				text = text + " And (" + this.LoadFilter + ")";
				IL_A7A:
				num2 = 155;
				if (!flag)
				{
					goto IL_B86;
				}
				IL_A86:
				num2 = 156;
				text = text + " And ROWNUM <=" + this.LoadTop;
				goto IL_B86;
				IL_AA5:
				num2 = 158;
				string text10 = this.LoadFilter;
				IL_AB3:
				num2 = 159;
				if (!(this.LoadPage <= 0 & Operators.CompareString(this.LoadTop, "", true) > 0) || !Versioned.IsNumeric(this.LoadTop))
				{
					goto IL_B55;
				}
				IL_AE9:
				num2 = 160;
				if (Operators.CompareString(this.DataServer, "", true) != 0 || !flag)
				{
					goto IL_B55;
				}
				IL_B05:
				num2 = 161;
				string text11 = "ROWNUM <= " + this.LoadTop;
				IL_B1D:
				num2 = 162;
				if (Operators.CompareString(text10, "", true) <= 0)
				{
					goto IL_B4B;
				}
				IL_B33:
				num2 = 163;
				text10 = text10 + " AND " + text11;
				goto IL_B55;
				IL_B4B:
				num2 = 165;
				text10 = text11;
				IL_B55:
				num2 = 166;
				if (Operators.CompareString(text10, "", true) <= 0)
				{
					goto IL_B86;
				}
				IL_B6B:
				num2 = 167;
				text = text + " Where (" + text10 + ")";
				IL_B86:
				num2 = 168;
				if (Operators.CompareString(this.OO.O0O0o__., "", true) <= 0)
				{
					goto IL_BBA;
				}
				IL_BA0:
				num2 = 169;
				text = text + " Group By " + this.OO.O0O0o__.;
				IL_BBA:
				num2 = 170;
				if (Operators.CompareString(this.oo0O.0O., "", true) <= 0)
				{
					goto IL_BEE;
				}
				IL_BD4:
				num2 = 171;
				text = text + " having " + this.oo0O.0O.;
				IL_BEE:
				num2 = 172;
				if (!(Operators.CompareString(this.LoadTop, "", true) > 0 & this.LoadPage >= 0) || Operators.CompareString(text4, "", true) <= 0)
				{
					goto IL_C61;
				}
				IL_C27:
				num2 = 173;
				text = text + " Order By " + text4;
				IL_C3D:
				num2 = 174;
				if (!this.LoadReverse)
				{
					goto IL_C95;
				}
				IL_C4B:
				num2 = 175;
				text += " DESC";
				goto IL_C95;
				IL_C61:
				num2 = 177;
				if (Operators.CompareString(this.LoadOrder, "", true) <= 0)
				{
					goto IL_C95;
				}
				IL_C7B:
				num2 = 178;
				text = text + " Order By " + this.LoadOrder;
				IL_C95:
				num2 = 179;
				OO_00oOO.LockBaseMainForm();
				IL_CA0:
				num2 = 180;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_D45;
				}
				IL_CBD:
				num2 = 181;
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				IL_CDA:
				num2 = 182;
				httpClient.FormData.Add("IgnoreSchema", "True");
				IL_CF6:
				num2 = 183;
				httpClient.Select = text;
				IL_D05:
				num2 = 184;
				this.oo_o0__.O. = text;
				IL_D13:
				num2 = 185;
				httpClient.FormData["Action"] = 2.ToString();
				IL_D34:
				num2 = 186;
				this.o0__o_.00_0000.(null, httpClient);
				goto IL_DA3;
				IL_D45:
				num2 = 188;
				text = OooOOoOOo.OoO_0_OoO_._.(this.frd_Connection, text, false);
				IL_D5B:
				num2 = 189;
				A_1.SelectCommand.CommandText = text;
				IL_D6E:
				num2 = 190;
				if (A_1 == this._Adapter)
				{
					goto IL_D95;
				}
				IL_D7D:
				num2 = 191;
				this._Adapter.SelectCommand.CommandText = text;
				IL_D95:
				num2 = 192;
				this.o0__o_.00_0000.(A_1, null);
				IL_DA3:
				num2 = 193;
				OO_00oOO.UnlockBaseMainForm();
				IL_DAE:
				goto IL_1108;
				IL_DB3:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_10C9:
				goto IL_10FD;
				IL_10CB:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_10DB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_10CB;
			}
			IL_10FD:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1108:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x000E57F8 File Offset: 0x000E39F8
		private void <<EMPTY_NAME>>(OleDbDataAdapter A_0, HttpClient A_1 = null)
		{
			this.o._oo. = null;
			ConnectionState state;
			if (A_0 != null)
			{
				state = this.OO_o0._O0O0..State;
				if (A_0 == this._Adapter && this.OO_o0._O0O0..State != ConnectionState.Open)
				{
					this.OO_o0._O0O0..Open();
				}
			}
			bool a_ = OO_00oOO.SystemReady;
			try
			{
				OO_00oOO.SystemReady = false;
				this.oO0__.o0O0O. = false;
				this.OO0OoO.O0oO_O_. = false;
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.Name.StartsWith(this.Name + "."))
						{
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
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						if (table2.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table2.StopRedraw();
							string a_2 = table2._frdFilterString;
							table2.Filter = "False";
							table2._frdFilterString = a_2;
							table2.View.o0_000_O.OoOoo.(false);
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
				if (A_0 != null)
				{
					this.BaseTable.Rows.Clear();
					A_0.Fill(this._DataTable);
				}
				else if (A_1 != null)
				{
					DataTable baseDataTable = A_1.GetBaseDataTable();
					this.BaseTable.Rows.Clear();
					this.BaseTable.Merge(baseDataTable, false, MissingSchemaAction.Ignore);
					this.BaseTable.AcceptChanges();
				}
				if (this._DataTable.Columns.Contains("_SortKey"))
				{
					this.FillSortKeyValue();
				}
				this.O0_0oO.0o0_. = false;
				bool flag = true;
			}
			catch (Exception a_3)
			{
				O0_0_O__.o0OOo__._o.(a_3, "加载[" + this.Name + "]失败!");
			}
			finally
			{
				if (A_0 != null && A_0 == this._Adapter && state != ConnectionState.Open)
				{
					this.OO_o0._O0O0..Close();
				}
				try
				{
					foreach (Table table3 in OO_00oOO.Tables)
					{
						if (table3.View.oo_Oo_Oo._oo.() == this._DataTable)
						{
							table3.ClearEditInfos();
							table3.View.o0_000_O.OoOoo.(true);
							table3.ApplyFilter = false;
							table3.StateFilter = StateFilterEnum.Default;
							table3.ResumeRedraw();
						}
						else if (table3.Name.StartsWith(this.Name + "."))
						{
							table3.ResumeRedraw();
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
				OO_00oOO.SystemReady = a_;
				bool flag;
				if (flag && this._DataTable.DataSet == O00O0_oo_.o0._OO.())
				{
					this.oO0__.o0O0O. = true;
					this.OO0OoO.O0oO_O_. = true;
				}
			}
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000E5B20 File Offset: 0x000E3D20
		internal void <<EMPTY_NAME>>()
		{
			LoadEventArgs loadEventArgs = new LoadEventArgs(this);
			string a_ = "AfterLoad";
			O00O0_oo_.OOoo0_00.O0o_O.(this.O.O00_O., a_, new object[]
			{
				loadEventArgs
			}, false, this.BaseTable.TableName, false);
			if (!loadEventArgs.Cancel && OO_00oOO.DataTables[this.BaseTable.TableName].GlobalHandler.AfterLoad)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					loadEventArgs
				}, false, "全局表事件", false);
			}
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x000E5BA4 File Offset: 0x000E3DA4
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.View.oo_Oo_Oo._oo.() == this._DataTable || table.Name.StartsWith(this.Name + "."))
					{
						table.RaiseCurrentChanged();
						table.RaisePositionChanged();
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
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x000E5C28 File Offset: 0x000E3E28
		internal void <<EMPTY_NAME>>(string A_0, OleDbConnection A_1, OO00OOO A_2, bool A_3)
		{
			if (this._DataTable.ChildRelations.Count > 0 || this._DataTable.ParentRelations.Count > 0)
			{
				MessageBox.Show("当前表存在关联，不允许使用此方法加载数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			HttpClient httpClient = null;
			DataServerTypeEnum a_ = DataServerTypeEnum.Access;
			this.DataServer = "";
			this.UpdateServer = "";
			this.HttpSelect = "";
			this.UpdateColumns = null;
			this.OO_o0._O0O0. = null;
			this.oo_o0__.O. = null;
			if (A_2 != null)
			{
				httpClient = A_2.o_.O0O_O0o0.();
				a_ = A_2.Oo.o00.;
			}
			else if (O__OO0__O.OO_.0oo00Oo0O_.(A_1))
			{
				a_ = DataServerTypeEnum.Oracle;
			}
			else if (O__OO0__O.oO_OO0.OOoOO.(A_1))
			{
				a_ = DataServerTypeEnum.SqlServer;
			}
			this.oOo._..Clear();
			if (httpClient == null)
			{
				A_0 = OooOOoOOo.OoO_0_OoO_._.(A_1, A_0, false);
				this._Adapter = new OleDbDataAdapter(A_0, A_1);
				this.OO_o0._O0O0. = A_1;
				if (A_3)
				{
					this.o_oO._. = "";
				}
				else
				{
					O__OO0__O.oO_OO0.OOoOO.(this._Adapter);
					this.o_oO._. = OooOOoOOo.OoO___._O0.(this._Adapter);
				}
				this._Adapter.SelectCommand.CommandTimeout = this.FillLoadTimeOut;
			}
			else
			{
				A_0 = OooOOoOOo.OoO_0_OoO_._.(a_, A_0, false);
				this.DataServer = httpClient.O_.OO_00O0o.;
				this.HttpSelect = A_0;
				if (A_3)
				{
					this.o_oO._. = "";
				}
				else
				{
					this.o_oO._. = OooOOoOOo.Ooo.oo_OoO_O.(A_0);
					this.UpdateServer = httpClient.O_.OO_00O0o.;
				}
			}
			Form form = null;
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this && !table.IsRelation)
					{
						form = table.foxGrid.FindForm();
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
			bool a_2 = OO_00oOO.SystemReady;
			if (this.oOO0Oo0._O_OO0. != null)
			{
				this.oOO0Oo0._O_OO0..ExtendedProperties.Clear();
				this.oOO0Oo0._O_OO0. = null;
			}
			try
			{
				if (form != null)
				{
					ShareLibriay.LockWindowUpdate(form.Handle);
				}
				OO_00oOO.SystemReady = false;
				this.oOo_00.__.();
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						if (table2.DataTable == this)
						{
							table2.CloseRecordGrid();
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
				try
				{
					foreach (Table table3 in OO_00oOO.Tables)
					{
						if (table3.DataTable == this)
						{
							table3.StopRedraw();
							table3.Sort = "";
							table3.Filter = "";
							table3.OoOoo.0O_O..Clear();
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
				this.BaseTable.Reset();
				try
				{
					if (httpClient == null)
					{
						if (!A_3)
						{
							this._Adapter.FillSchema(this._DataTable, SchemaType.Source);
						}
						this._Adapter.Fill(this._DataTable);
					}
					else
					{
						if (!A_3)
						{
							httpClient.FormData["Action"] = 1.ToString();
						}
						else
						{
							httpClient.FormData["Action"] = 2.ToString();
						}
						httpClient.Select = A_0;
						DataTable baseDataTable = httpClient.GetBaseDataTable();
						if (baseDataTable != null && baseDataTable.Columns.Count > 0)
						{
							if (!A_3)
							{
								this.UpdateColumns = (List<string>)baseDataTable.ExtendedProperties["UpdateColumns"];
							}
							this._DataTable.Reset();
							this._DataTable.Merge(baseDataTable, false, MissingSchemaAction.AddWithKey);
							baseDataTable.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Select语句执行错误，请检查语法及数据源设置。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this._DataTable.Reset();
					string text = "一二三四五六七八九十";
					int num = 0;
					do
					{
						this._DataTable.Columns.Add("第" + Conversions.ToString(text[num]) + "列", typeof(string));
						num++;
					}
					while (num <= 9);
					this._DataTable.AcceptChanges();
					this.OO_o0._O0O0. = null;
				}
				if (!this._DataTable.Columns.Contains("_Locked"))
				{
					this._DataTable.Columns.Add("_Locked", typeof(bool));
					this.oOoOO.oO0O. = false;
				}
				else
				{
					this.oOoOO.oO0O. = true;
				}
				if (this._DataTable.PrimaryKey.Length == 1 && this._DataTable.PrimaryKey[0].AutoIncrement)
				{
					this._DataTable.PrimaryKey[0].ReadOnly = false;
					this.o_0._. = this._DataTable.PrimaryKey[0].ColumnName;
				}
				if (this._DataTable.Columns.Contains("_SortKey"))
				{
					this.FillSortKeyValue();
				}
				if (this.OO_o0._O0O0. == O00O0_oo_.O_._0o_Oo0.() && this._DataTable.PrimaryKey.Length == 1 && Operators.CompareString(this._DataTable.PrimaryKey[0].ColumnName, "_Identify", true) == 0)
				{
					this._DataTable.Columns["_Identify"].AutoIncrement = true;
					this._DataTable.Columns["_Identify"].AutoIncrementStep = 1L;
					this._DataTable.Columns["_Identify"].AutoIncrementSeed = 1L;
					if (this._DataTable.Rows.Count > 0 && this._DataTable.Rows.Count > 0)
					{
						this._DataTable.Columns["_Identify"].AutoIncrementSeed = (long)(Conversions.ToInteger(this._DataTable.Compute("Max([_Identify])", "")) + 1);
					}
				}
				this._DataTable.Columns.Add("System_Sort_Temporary", typeof(double));
				this._DataTable.Columns.Add("System_Filter_Temporary", typeof(int));
				this._DataTable.Columns.Add("System_Filter_Unique", typeof(int));
				this.o._oo. = null;
				this.Oo0O._.();
				try
				{
					foreach (Table table4 in OO_00oOO.Tables)
					{
						if (table4.View.oo_Oo_Oo._oo.() == this.BaseTable)
						{
							table4.View.O0o_0_0o.00oo.("");
							table4.View.set_Filter("True");
							table4.View.set_Filter("");
							table4.Cols.Reset();
							table4.o0000o0.00_.(true);
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator4;
					if (enumerator4 != null)
					{
						enumerator4.Dispose();
					}
				}
				OO_00oOO.SystemReady = a_2;
				try
				{
					foreach (Table table5 in OO_00oOO.Tables)
					{
						if (table5.DataTable == this)
						{
							table5.ResumeRedraw();
							table5.RaiseCurrentChanged();
							table5.RaisePositionChanged();
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator5;
					if (enumerator5 != null)
					{
						enumerator5.Dispose();
					}
				}
				if (A_3)
				{
					this.AllowEdit = false;
				}
				this.O0_0oO.0o0_. = false;
			}
			catch (Exception a_3)
			{
				O0_0_O__.o0OOo__._o.(a_3, "");
			}
			finally
			{
				if (form != null)
				{
					ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				}
				OO_00oOO.SystemReady = a_2;
			}
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x000E6424 File Offset: 0x000E4624
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Fill(params object[] args)
		{
			if (args.Length == 2)
			{
				this.Fill(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]));
				return;
			}
			if (args.Length == 3)
			{
				this.Fill(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2]));
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x000E6474 File Offset: 0x000E4674
		[o_00__("1929")]
		public void Fill(string selectString, string connName, bool isQuery)
		{
			if (Operators.CompareString(connName, "", true) == 0)
			{
				this.o._oo0oo0.(selectString, O00O0_oo_.O_._0o_Oo0.(), null, isQuery);
				return;
			}
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			if (Operators.CompareString(connName, "", true) == 0)
			{
				oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
			}
			else if (O00O0_oo_.O.o0o_.().ContainsKey(connName))
			{
				oleDbConnection = O00O0_oo_.O.o0o_.()[connName];
			}
			else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(connName))
			{
				oo00OOO = O00O0_oo_.oo___O0OO.0.()[connName];
			}
			if (oleDbConnection == null && oo00OOO == null)
			{
				MessageBox.Show("不存在名为\"" + connName + "\"的数据源！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			this.o._oo0oo0.(selectString, oleDbConnection, oo00OOO, isQuery);
			this.ConnectionName = connName;
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000E6522 File Offset: 0x000E4722
		[o_00__("1929")]
		public void Fill(string SelectString, bool isQuery)
		{
			this.o._oo0oo0.(SelectString, O00O0_oo_.O_._0o_Oo0.(), null, isQuery);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000E6534 File Offset: 0x000E4734
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataRow NewRow()
		{
			DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(this, null);
			string a_ = "BeforeAddDataRow";
			O00O0_oo_.OOoo0_00.O0o_O.(this.O.O00_O., a_, new object[]
			{
				dataRowEventArgs
			}, false, this.Name, false);
			if (!dataRowEventArgs.Cancel && this.GlobalHandler.BeforeAddDataRow)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					dataRowEventArgs
				}, false, "全局表事件", false);
			}
			DataRow result;
			if (dataRowEventArgs.Cancel)
			{
				result = null;
			}
			else
			{
				result = new DataRow(this._DataTable.NewRow());
			}
			return result;
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000E65BE File Offset: 0x000E47BE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddRow(DataRow Row)
		{
			this._DataTable.Rows.Add(Row.BaseRow);
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x000E65D8 File Offset: 0x000E47D8
		[o_00__("0421")]
		public DataRow AddNew(int Count = 1)
		{
			DataRow dataRow = null;
			List<Table> list = new List<Table>();
			if (Count > 5)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this)
						{
							table.foxGrid.BeginUpdate();
							list.Add(table);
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
			}
			for (int i = 1; i <= Count; i++)
			{
				DataRow dataRow2 = this.NewRow();
				if (dataRow2 == null)
				{
					break;
				}
				this._DataTable.Rows.Add(dataRow2.BaseRow);
				if (dataRow == null)
				{
					dataRow = dataRow2;
				}
			}
			try
			{
				foreach (Table table2 in OO_00oOO.Tables)
				{
					if (table2.View.oo_Oo_Oo._oo.() == this._DataTable)
					{
						oO0__0Oo0 oO0__0Oo = table2.foxGrid;
						if (oO0__0Oo.Row < oO0__0Oo.Rows.Fixed & oO0__0Oo.Rows.Count > oO0__0Oo.Rows.Fixed)
						{
							oO0__0Oo.Row = oO0__0Oo.Rows.Fixed;
							table2.View.o_._OO0_o__.();
							table2.View.oo0O.oo_O0__O.();
						}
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
			try
			{
				foreach (Table table3 in list)
				{
					table3.foxGrid.EndUpdate();
				}
			}
			finally
			{
				List<Table>.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
			return dataRow;
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000E6784 File Offset: 0x000E4984
		[o_00__("0396")]
		public DataRow Find(string Filter, string Sort = "", int Index = 0)
		{
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this._DataTable.Select(Filter, Sort);
			}
			DataRow result;
			if (array.Length > 0)
			{
				if (Index > array.Length - 1 || Index < 0)
				{
					result = null;
				}
				else
				{
					result = new DataRow(array[Index]);
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x000E67F0 File Offset: 0x000E49F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Select(params object[] args)
		{
			List<DataRow> list = null;
			switch (args.Length)
			{
			case 1:
				list = this.Select(Conversions.ToString(args[0]));
				break;
			case 2:
				list = this.Select(Conversions.ToString(args[0]), Conversions.ToString(args[1]));
				break;
			case 3:
				list = this.Select(Conversions.ToString(args[0]), Conversions.ToString(args[1]), (DataViewRowState)Conversions.ToInteger(args[2]));
				break;
			}
			object result;
			if (O0_0_O__.oO.oO_o__.())
			{
				result = ((list != null) ? list.ToArray() : new DataRow[0]);
			}
			else
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000E6880 File Offset: 0x000E4A80
		[o_00__("0400")]
		public List<DataRow> Select(string Filter)
		{
			return this.Select(Filter, "", DataViewRowState.CurrentRows);
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000E6890 File Offset: 0x000E4A90
		[o_00__("0400")]
		public List<DataRow> Select(string Filter, string Sort)
		{
			return this.Select(Filter, Sort, DataViewRowState.CurrentRows);
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x000E689C File Offset: 0x000E4A9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<DataRow> Select(string Filter, string Sort, DataViewRowState RowState)
		{
			List<DataRow> list = new List<DataRow>();
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this._DataTable.Select(Filter, Sort, RowState);
			}
			List<DataRow> result;
			if (array.Length == 0)
			{
				result = list;
			}
			else
			{
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					list.Add(new DataRow(array[i]));
				}
				result = list;
			}
			return result;
		}

		// Token: 0x0600224C RID: 8780 RVA: 0x000E6920 File Offset: 0x000E4B20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object Compute(params object[] Args)
		{
			object result;
			if (Args.Length == 1)
			{
				result = this.Compute(Conversions.ToString(Args[0]));
			}
			else if (Args.Length == 2)
			{
				result = this.Compute(Conversions.ToString(Args[0]), Conversions.ToString(Args[1]));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600224D RID: 8781 RVA: 0x000E6966 File Offset: 0x000E4B66
		[o_00__("0393")]
		public object Compute(string Expression)
		{
			return this.Compute(Expression, "");
		}

		// Token: 0x0600224E RID: 8782 RVA: 0x000E6974 File Offset: 0x000E4B74
		[o_00__("0393")]
		public object Compute(string Expression, string Filter)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this._DataTable.Compute(Expression, Filter));
			object result;
			if (objectValue == DBNull.Value)
			{
				result = null;
			}
			else
			{
				result = objectValue;
			}
			return result;
		}

		// Token: 0x0600224F RID: 8783 RVA: 0x000E69A4 File Offset: 0x000E4BA4
		[o_00__("0401")]
		public void StopRedraw()
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
					{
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
		}

		// Token: 0x06002250 RID: 8784 RVA: 0x000E6A04 File Offset: 0x000E4C04
		[o_00__("0402")]
		public void ResumeRedraw()
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.View.oo_Oo_Oo._oo.() == this._DataTable)
					{
						table.ResumeRedraw();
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
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000E6A64 File Offset: 0x000E4C64
		[o_00__("1435")]
		public string GetComboListString(string ColumnName, string Filter = "", string Sort = "")
		{
			string result;
			if (Operators.CompareString(Sort, "", true) == 0)
			{
				List<string> uniqueValues = this.GetUniqueValues(Filter, ColumnName);
				result = string.Join("|", uniqueValues.ToArray());
			}
			else
			{
				List<string> list = new List<string>();
				int num = this._DataTable.Columns.IndexOf(ColumnName);
				DataView dataView = new DataView(this._DataTable, Filter, Sort, DataViewRowState.CurrentRows);
				int num2 = dataView.Count - 1;
				for (int i = 0; i <= num2; i++)
				{
					if (!dataView[i].Row.IsNull(num))
					{
						string item = dataView[i][num].ToString();
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				result = string.Join("|", list.ToArray());
			}
			return result;
		}

		// Token: 0x06002252 RID: 8786 RVA: 0x000E6B33 File Offset: 0x000E4D33
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string GetStrings(string ColumnName, string Filter = "", string sort = "")
		{
			return this.GetComboListString(ColumnName, Filter, sort);
		}

		// Token: 0x06002253 RID: 8787 RVA: 0x000E6B40 File Offset: 0x000E4D40
		[o_00__("2747")]
		public object GetValues(string ColumnNames, string Filter = "", string Sort = "")
		{
			string[] array = ColumnNames.Split(new char[]
			{
				'|'
			});
			object result;
			if (array.Length == 1)
			{
				List<string> list = new List<string>();
				list = OooOOoOOo.o0oo.0O00_o.(this.BaseTable, Filter, Sort, array[0]);
				if (O0_0_O__.oO.oO_o__.())
				{
					result = list.ToArray();
				}
				else
				{
					result = list;
				}
			}
			else
			{
				List<string[]> list2 = new List<string[]>();
				list2 = OooOOoOOo.o0oo.0O00_o.(this.BaseTable, Filter, Sort, array);
				if (O0_0_O__.oO.oO_o__.())
				{
					ArrayList arrayList = new ArrayList();
					try
					{
						foreach (string[] value in list2)
						{
							arrayList.Add(value);
						}
					}
					finally
					{
						List<string[]>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					result = arrayList;
				}
				else
				{
					result = list2;
				}
			}
			return result;
		}

		// Token: 0x06002254 RID: 8788 RVA: 0x000E6C04 File Offset: 0x000E4E04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> GetUniqueValues(string Filter, string ColumnName)
		{
			return OooOOoOOo.o0oo.0O00_o.(this.BaseTable, Filter, "", ColumnName);
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x000E6C18 File Offset: 0x000E4E18
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string[]> GetUniqueValues(string Filter, params string[] ColumnNames)
		{
			return OooOOoOOo.o0oo.0O00_o.(this.BaseTable, Filter, "", ColumnNames);
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002256 RID: 8790 RVA: 0x000E6C2C File Offset: 0x000E4E2C
		// (set) Token: 0x06002257 RID: 8791 RVA: 0x000E6C34 File Offset: 0x000E4E34
		[o_00__("1992")]
		public bool MultiRowHeader
		{
			get
			{
				return this.O__.O0o.;
			}
			set
			{
				this.O__.O0o. = value;
			}
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000E6C40 File Offset: 0x000E4E40
		[o_00__("0394")]
		public void DeleteFor(string Filter)
		{
			if (this._DataTable.DataSet == null)
			{
				object obj = this._DataTable;
				DataRow[] array;
				lock (obj)
				{
					array = this._DataTable.Select(Filter, "", DataViewRowState.CurrentRows);
				}
				for (int i = array.Length - 1; i >= 0; i += -1)
				{
					array[i].Delete();
				}
				return;
			}
			List<oooo_> list = new List<oooo_>();
			DataRow[] array2 = this.BaseTable.Select(Filter, "", DataViewRowState.CurrentRows);
			try
			{
				this.StopRedraw();
				List<DataTable> list2 = new List<DataTable>();
				Foxtable.Syscmd.Row.Oo.o_0O_.(list2, this.BaseTable);
				if (array2.Length > 1)
				{
					try
					{
						foreach (DataTable dataTable in list2)
						{
							try
							{
								foreach (Table table in OO_00oOO.Tables)
								{
									if (table.View.oo_Oo_Oo._oo.() == dataTable)
									{
										list.Add(new oooo_(table));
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
						}
					}
					finally
					{
						List<DataTable>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				foreach (DataRow a_ in array2)
				{
					new DataRow(a_).Delete();
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				Foxtable.RibbonMenu.StatusBar.Message1 = "";
				try
				{
					foreach (oooo_ oooo_ in list)
					{
						oooo_.Oo_0_o__.o_oo_.(null);
					}
				}
				finally
				{
					List<oooo_>.Enumerator enumerator3;
					((IDisposable)enumerator3).Dispose();
				}
				this.ResumeRedraw();
			}
			try
			{
				foreach (Table table2 in OO_00oOO.Tables)
				{
					if (table2.DataTable == this)
					{
						table2.ClearEditInfos();
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator4;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
			}
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000E6E80 File Offset: 0x000E5080
		[o_00__("1532")]
		public void ReplaceFor(string ColumnName, object Value, string Filter = "")
		{
			object obj = this._DataTable;
			DataRow[] array;
			lock (obj)
			{
				array = this.BaseTable.Select(Filter, "");
			}
			DataRow[] array2 = array;
			checked
			{
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i][ColumnName] = RuntimeHelpers.GetObjectValue(Value);
				}
			}
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000E6EF0 File Offset: 0x000E50F0
		[o_00__("0408")]
		public void RemoveFor(string Filter)
		{
			if (this._DataTable.DataSet == null)
			{
				object obj = this._DataTable;
				DataRow[] array;
				lock (obj)
				{
					array = this._DataTable.Select(Filter, "", DataViewRowState.CurrentRows);
				}
				for (int i = array.Length - 1; i >= 0; i += -1)
				{
					array[i].RowError = "a";
					this._DataTable.Rows.Remove(array[i]);
				}
				return;
			}
			int num = -1;
			if (O00O0_oo_.o.0_o0.()[this.Name].Position > -1)
			{
				O__OO0__O.oO_OO0.OOoOO.(O00O0_oo_.o.0_o0.()[this.Name].oo_Oo_Oo._oo.().Row);
			}
			if (O00O0_oo_.o.0_o0.()[this.Name].Count > 0)
			{
				num = O00O0_oo_.o.0_o0.()[this.Name].Position;
			}
			if (OO_00oOO.Tables[this.Name].ApplySort)
			{
				OO_00oOO.Tables[this.Name].Sort;
			}
			try
			{
				OO_00oOO.Tables[this.Name].StopRedraw();
				object obj2 = this._DataTable;
				DataRow[] array2;
				lock (obj2)
				{
					array2 = this._DataTable.Select(Filter, OO_00oOO.Tables[this.Name].Sort, DataViewRowState.CurrentRows);
				}
				for (int j = array2.Length - 1; j >= 0; j += -1)
				{
					array2[j].RowError = "a";
					this._DataTable.Rows.Remove(array2[j]);
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				OO_00oOO.Tables[this.Name].ResumeRedraw();
			}
			if (num >= 0 && O00O0_oo_.o.0_o0.()[this.Name].Count > num)
			{
				O00O0_oo_.o.0_o0.()[this.Name].Position = num;
			}
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this)
					{
						table.ClearEditInfos();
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
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000E7184 File Offset: 0x000E5384
		[o_00__("1932")]
		public void ChangeConnection(string ConnectionName)
		{
			if (this.frd_IsOuterTable || this.frd_IsOuterQuery)
			{
				try
				{
					foreach (string text in O00O0_oo_.O.o0o_.().Keys)
					{
						if (Operators.CompareString(text, ConnectionName, true) == 0)
						{
							bool flag = this.frd_IsOuterTable;
							this.OO_o0._O0O0. = O00O0_oo_.O.o0o_.()[text];
							this._Adapter = new OleDbDataAdapter(this._Adapter.SelectCommand.CommandText, this.OO_o0._O0O0.);
							if (flag)
							{
								this.oO0._o.();
							}
							this.O.00. = null;
							this.O0._O0OoO0____.(true, null);
						}
					}
					return;
				}
				finally
				{
					Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			MessageBox.Show("只有外部数据表和外部查询表才能切换数据源！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000E7254 File Offset: 0x000E5454
		[o_00__("2365")]
		public void AcceptChanges()
		{
			this.BaseTable.AcceptChanges();
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000E7264 File Offset: 0x000E5464
		[o_00__("1538")]
		public void RejectChanges()
		{
			List<DataColumn> list = new List<DataColumn>();
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ParentTable == this.BaseTable)
					{
						foreach (DataColumn item in dataRelation.ParentColumns)
						{
							if (!list.Contains(item))
							{
								list.Add(item);
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			try
			{
				foreach (object obj2 in this.BaseTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					if (dataRow.RowState == DataRowState.Modified)
					{
						try
						{
							foreach (DataColumn column in list)
							{
								dataRow[column] = RuntimeHelpers.GetObjectValue(dataRow[column, DataRowVersion.Original]);
							}
						}
						finally
						{
							List<DataColumn>.Enumerator enumerator3;
							((IDisposable)enumerator3).Dispose();
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator2;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
			}
			this.BaseTable.RejectChanges();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this)
					{
						table.ClearEditInfos();
					}
					if (table.o0OO0_O.oo. != null && table.o0OO0_O.oo..FindForm() != null)
					{
						table.o0OO0_O.oo..oO0oo._O.();
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator4;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
			}
			if (O00O0_oo_.o0._OO.().Tables.Contains(this.BaseTable.TableName))
			{
				OO_00oOO.Tables[this.BaseTable.TableName].RefreshChildTables();
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000E7460 File Offset: 0x000E5660
		[o_00__("0671")]
		public GlobalEvents GlobalHandler
		{
			get
			{
				return this.O.O00_O.;
			}
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x000E7468 File Offset: 0x000E5668
		private string <<EMPTY_NAME>>()
		{
			string result;
			if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
			{
				result = this.o_oO._.;
			}
			else
			{
				result = "[" + this.o_oO._..Trim(new char[]
				{
					'[',
					']'
				}) + "]";
			}
			return result;
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x000E74B8 File Offset: 0x000E56B8
		internal void <<EMPTY_NAME>>()
		{
			if ((this.frd_IsInnerTable || this.frd_IsOuterTable) && !this.BaseTable.Columns.Contains("_SortKey"))
			{
				Type a_ = null;
				if (this.BaseTable.PrimaryKey.Length == 1)
				{
					a_ = this.BaseTable.PrimaryKey[0].DataType;
				}
				string text = this.o_o.0O_0OoOO__.();
				if (O__OO0__O.O_0.Oooo.(a_))
				{
					if (Operators.CompareString(this.UpdateServer, "", true) == 0)
					{
						OleDbCommand oleDbCommand = new OleDbCommand("", this.frd_Connection);
						oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
						if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
						{
							oleDbCommand.CommandText = "Alter Table " + text + " ADD \"_SortKey\" Number(28,14)";
						}
						else
						{
							oleDbCommand.CommandText = "Alter Table " + text + " ADD [_SortKey] Decimal(28,14)";
						}
						this.frd_Connection.Open();
						oleDbCommand.ExecuteNonQuery();
						oleDbCommand.CommandText = string.Concat(new string[]
						{
							"UPDATE ",
							text,
							" Set [_SortKey]  = [",
							this.BaseTable.PrimaryKey[0].ColumnName,
							"]"
						});
						if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
						{
							oleDbCommand.CommandText = oleDbCommand.CommandText.Replace("[", "\"").Replace("]", "\"");
						}
						oleDbCommand.ExecuteNonQuery();
						this.frd_Connection.Close();
						return;
					}
					HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.Select = "Alter Table " + text + " ADD [_SortKey] Decimal(28,14)";
					httpClient.FormData.Add("Action", 7.ToString());
					httpClient.GetData();
					httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.Select = string.Concat(new string[]
					{
						"UPDATE ",
						text,
						" Set [_SortKey]  = [",
						this.BaseTable.PrimaryKey[0].ColumnName,
						"]"
					});
					httpClient.FormData.Add("Action", 7.ToString());
					httpClient.GetData();
					return;
				}
				else
				{
					MessageBox.Show("主键列必须是数值型，才可以添加排序标志列。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x000E771C File Offset: 0x000E591C
		internal void <<EMPTY_NAME>>()
		{
			if ((this.frd_IsInnerTable || this.frd_IsOuterTable) && Operators.CompareString(this.o_0._., "", true) > 0 && this.BaseTable.Columns.Contains("_SortKey"))
			{
				string str = this.o_o.0O_0OoOO__.();
				string text = "Alter Table " + str + " Drop COLUMN [_SortKey]";
				if (Operators.CompareString(this.UpdateServer, "", true) == 0)
				{
					OleDbCommand oleDbCommand = new OleDbCommand("", this.frd_Connection);
					oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
					oleDbCommand.CommandText = text;
					if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
					{
						oleDbCommand.CommandText = oleDbCommand.CommandText.Replace("[", "\"").Replace("]", "\"");
					}
					this.frd_Connection.Open();
					oleDbCommand.ExecuteNonQuery();
					this.frd_Connection.Close();
					return;
				}
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				httpClient.Select = text;
				httpClient.FormData.Add("Action", 7.ToString());
				httpClient.GetData();
			}
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x000E785C File Offset: 0x000E5A5C
		internal void <<EMPTY_NAME>>()
		{
			if ((this.frd_IsInnerTable || this.frd_IsOuterTable) && !this.oOoOO.oO0O.)
			{
				string str = this.o_o.0O_0OoOO__.();
				string text;
				if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
				{
					text = "Alter Table " + str + " ADD \"_Locked\" NUMBER(1,0)";
				}
				else
				{
					text = "Alter Table " + str + " ADD [_Locked] bit";
				}
				if (Operators.CompareString(this.UpdateServer, "", true) == 0)
				{
					OleDbCommand oleDbCommand = new OleDbCommand(text, this.frd_Connection);
					oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
					this.frd_Connection.Open();
					oleDbCommand.ExecuteNonQuery();
					this.frd_Connection.Close();
					return;
				}
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				httpClient.Select = text;
				httpClient.FormData.Add("Action", 7.ToString());
				httpClient.GetData();
			}
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x000E7954 File Offset: 0x000E5B54
		internal void <<EMPTY_NAME>>()
		{
			if (this.frd_IsInnerTable || this.frd_IsOuterTable)
			{
				string str = this.o_o.0O_0OoOO__.();
				string text = "Alter Table " + str + " Drop COLUMN [_Locked]";
				if (this.oOoOO.oO0O.)
				{
					if (Operators.CompareString(this.UpdateServer, "", true) == 0)
					{
						OleDbCommand oleDbCommand = new OleDbCommand("", this.frd_Connection);
						oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
						oleDbCommand.CommandText = text;
						if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
						{
							oleDbCommand.CommandText = oleDbCommand.CommandText.Replace("[", "\"").Replace("]", "\"");
						}
						this.frd_Connection.Open();
						oleDbCommand.ExecuteNonQuery();
						this.frd_Connection.Close();
						return;
					}
					HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.Select = text;
					httpClient.FormData.Add("Action", 7.ToString());
					httpClient.GetData();
				}
			}
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x000E7A6B File Offset: 0x000E5C6B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void FillSortKeyValue()
		{
			this.o._oo0oo0.(null);
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x000E7A74 File Offset: 0x000E5C74
		private void <<EMPTY_NAME>>(HttpClient A_0)
		{
			if (this.BaseTable.PrimaryKey.Length == 1 && O__OO0__O.O_0.Oooo.(this.BaseTable.PrimaryKey[0].DataType))
			{
				string columnName = this.BaseTable.PrimaryKey[0].ColumnName;
				object obj = this._DataTable;
				DataRow[] array;
				lock (obj)
				{
					array = this._DataTable.Select("[_SortKey] Is Null");
				}
				if (array.Length > 0)
				{
					foreach (DataRow dataRow in array)
					{
						dataRow["_SortKey"] = RuntimeHelpers.GetObjectValue(dataRow[columnName]);
					}
					if (Operators.CompareString(this.UpdateServer, "", true) > 0 && A_0 == null)
					{
						A_0 = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					}
					string text = this.o_o.0O_0OoOO__.();
					string text2 = string.Concat(new string[]
					{
						"UPDATE ",
						text,
						" Set [_SortKey]  = [",
						columnName,
						"] Where [_SortKey] Is Null"
					});
					if (A_0 == null)
					{
						if (this._Adapter != null && this._Adapter.UpdateCommand != null)
						{
							OleDbCommand oleDbCommand = new OleDbCommand("", this.frd_Connection);
							oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
							oleDbCommand.CommandText = text2;
							if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
							{
								oleDbCommand.CommandText = oleDbCommand.CommandText.Replace("[", "\"").Replace("]", "\"");
							}
							ConnectionState state = this.frd_Connection.State;
							if (state != ConnectionState.Open)
							{
								this.frd_Connection.Open();
							}
							oleDbCommand.ExecuteNonQuery();
							if (state != ConnectionState.Open)
							{
								this.frd_Connection.Close();
							}
						}
					}
					else
					{
						HttpClient httpClient = A_0.o0o_O0o.0oO.();
						httpClient.Select = text2;
						httpClient.FormData["Action"] = 7.ToString();
						httpClient.GetData();
					}
					this._DataTable.AcceptChanges();
				}
				if (this._DataTable.Rows.Count > 0)
				{
					this.O.O00_O. = decimal.Add(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this._DataTable.Compute("Max([_SortKey])", ""))), 1m);
					return;
				}
				this.O.O00_O. = 1m;
			}
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x000E7CEC File Offset: 0x000E5EEC
		[o_00__("1275")]
		public void BuildHeader()
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this)
					{
						table.BuildHeader();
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
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x000E7D40 File Offset: 0x000E5F40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Refresh()
		{
			this.o._oo. = null;
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x000E7D49 File Offset: 0x000E5F49
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x000E7D51 File Offset: 0x000E5F51
		public int FillLoadTimeOut
		{
			get
			{
				return this.oo0o0_O0.o.;
			}
			set
			{
				this.oo0o0_O0.o. = value;
				this._Adapter.SelectCommand.CommandTimeout = value;
			}
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x000E7D6C File Offset: 0x000E5F6C
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.DataTable == this)
					{
						oO0__0Oo0 oO0__0Oo = table.foxGrid;
						int @fixed = oO0__0Oo.Cols.Fixed;
						int num = oO0__0Oo.Cols.Count - 1;
						for (int i = @fixed; i <= num; i++)
						{
							if (oO0__0Oo.Cols[i].Editor != null && oO0__0Oo.Cols[i].Editor is OoOO_O__oo)
							{
								OoOO_O__oo ooOO_O__oo = (OoOO_O__oo)oO0__0Oo.Cols[i].Editor;
								if (ooOO_O__oo.DropDownForm != null)
								{
									ooOO_O__oo.DropDownForm.Controls.Clear();
								}
							}
						}
						try
						{
							foreach (Col col in table.Cols)
							{
								col.CloseWindow();
							}
						}
						finally
						{
							IEnumerator<Col> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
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
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x000E7E98 File Offset: 0x000E6098
		[o_00__("2276")]
		public List<DataRow> AppendLoad(string Filter, bool SaveData = true)
		{
			return this.O0O0._O0__0o.(Filter, SaveData, null);
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x000E7EA4 File Offset: 0x000E60A4
		internal List<DataRow> <<EMPTY_NAME>>(string A_0, bool A_1 = true, OleDbDataAdapter A_2 = null)
		{
			object o0.oOO00. = Main.O0.oOO00.;
			lock (o0.oOO00.)
			{
				while (O00O0_oo_.Oo.__O.)
				{
					Thread.Sleep(1);
				}
				O00O0_oo_.Oo.__O. = true;
				this.O_.__o000. = true;
			}
			List<DataRow> result;
			try
			{
				string text;
				if (Operators.CompareString(this.DataServer, "", true) == 0)
				{
					if (A_2 == null)
					{
						A_2 = new OleDbDataAdapter(this._Adapter.SelectCommand.CommandText, this._Adapter.SelectCommand.Connection);
					}
					if (Operators.CompareString(A_0.Trim(), "", true) == 0)
					{
						MessageBox.Show("AppendLoad的条件不能为空!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return new List<DataRow>();
					}
					if (!this.frd_IsInnerTable && !this.frd_IsOuterTable)
					{
						MessageBox.Show("查询表或临时表不能执行AppendLoad!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return new List<DataRow>();
					}
					text = this._Adapter.SelectCommand.CommandText;
				}
				else
				{
					text = this.HttpSelect;
				}
				string[] array = text.Split(new char[]
				{
					' ',
					'\n',
					'\r',
					'\t'
				}, StringSplitOptions.RemoveEmptyEntries);
				text = "";
				foreach (string text2 in array)
				{
					if (Operators.CompareString(text2.ToLower(), "from", true) == 0)
					{
						break;
					}
					text = text + text2 + " ";
				}
				DataServerTypeEnum dataServerTypeEnum = DataServerTypeEnum.Access;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					dataServerTypeEnum = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].Oo.o00.;
				}
				else if (O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection))
				{
					dataServerTypeEnum = DataServerTypeEnum.Oracle;
				}
				else if (O__OO0__O.oO_OO0.OOoOO.(this.frd_Connection))
				{
					dataServerTypeEnum = DataServerTypeEnum.SqlServer;
				}
				string text3;
				if (Operators.CompareString(this.o_oO._., "", true) > 0)
				{
					if (dataServerTypeEnum == DataServerTypeEnum.Oracle)
					{
						text3 = this.o_oO._.;
					}
					else
					{
						text3 = "[" + this.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}) + "]";
					}
				}
				else if (Operators.CompareString(this.DataServer, "", true) == 0)
				{
					text3 = OooOOoOOo.Ooo.oo_OoO_O.(this.frd_SelectCommandString);
				}
				else
				{
					text3 = OooOOoOOo.Ooo.oo_OoO_O.(this.HttpSelect);
				}
				A_0 = OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., A_0, false);
				if (Operators.CompareString(this.DataServer, "", true) == 0)
				{
					if (A_2 == null)
					{
						new OleDbDataAdapter(string.Concat(new string[]
						{
							text,
							" From ",
							text3,
							" Where ",
							A_0
						}), this.frd_Connection);
					}
					else
					{
						A_2.SelectCommand.CommandText = string.Concat(new string[]
						{
							text,
							" From ",
							text3,
							" Where ",
							A_0
						});
					}
					result = this.O0O0._O0__0o.(A_1, A_2);
				}
				else
				{
					result = this.O0O0._O0__0o.(A_1, string.Concat(new string[]
					{
						text,
						" From ",
						text3,
						" Where ",
						A_0
					}));
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				result = new List<DataRow>();
			}
			finally
			{
				O00O0_oo_.Oo.__O. = false;
				this.O_.__o000. = false;
			}
			return result;
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x000E8220 File Offset: 0x000E6420
		private List<DataRow> <<EMPTY_NAME>>(bool A_0, string A_1)
		{
			List<DataRow> list = new List<DataRow>();
			if (A_0 && Operators.CompareString(this.UpdateServer, "", true) > 0)
			{
				if (!this.O00Oo_.OOOo_0_.())
				{
					return list;
				}
				if (!this.O00.o_OO0o.())
				{
					return list;
				}
			}
			bool a_ = OO_00oOO.SystemReady;
			try
			{
				int count = this.BaseTable.Rows.Count;
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				httpClient.FormData.Add("IgnoreSchema", "True");
				httpClient.Select = A_1;
				httpClient.FormData["Action"] = 2.ToString();
				DataTable baseDataTable = httpClient.GetBaseDataTable();
				this.StopRedraw();
				OO_00oOO.SystemReady = false;
				this.oO0__.o0O0O. = false;
				try
				{
					foreach (object obj in baseDataTable.Rows)
					{
						DataRow row = (DataRow)obj;
						this.BaseTable.ImportRow(row);
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				int num = count;
				int num2 = this.BaseTable.Rows.Count - 1;
				for (int i = num; i <= num2; i++)
				{
					list.Add(new DataRow(this.BaseTable.Rows[i]));
					this.BaseTable.Rows[i].AcceptChanges();
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o._oo. = null;
				OO_00oOO.SystemReady = a_;
				this.ResumeRedraw();
			}
			if (list.Count > 0)
			{
				if (this._DataTable.Columns.Contains("_SortKey"))
				{
					this.FillSortKeyValue();
				}
				this.oO0__.o0O0O. = true;
			}
			return list;
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x000E8438 File Offset: 0x000E6638
		private List<DataRow> <<EMPTY_NAME>>(bool A_0, OleDbDataAdapter A_1)
		{
			List<DataRow> list = new List<DataRow>();
			List<DataRow> result;
			if (A_0 && !this.o_o_0__.oO0O_.(false, true))
			{
				result = list;
			}
			else
			{
				bool a_ = OO_00oOO.SystemReady;
				try
				{
					DataTable dataTable = new DataTable();
					int count = this.BaseTable.Rows.Count;
					A_1.Fill(dataTable);
					this.StopRedraw();
					OO_00oOO.SystemReady = false;
					this.oO0__.o0O0O. = false;
					try
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow row = (DataRow)obj;
							this.BaseTable.ImportRow(row);
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					int num = count;
					int num2 = this.BaseTable.Rows.Count - 1;
					for (int i = num; i <= num2; i++)
					{
						list.Add(new DataRow(this.BaseTable.Rows[i]));
						this.BaseTable.Rows[i].AcceptChanges();
					}
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "");
				}
				finally
				{
					this.o._oo. = null;
					OO_00oOO.SystemReady = a_;
					this.ResumeRedraw();
				}
				if (list.Count > 0)
				{
					if (this._DataTable.Columns.Contains("_SortKey"))
					{
						this.FillSortKeyValue();
					}
					this.oO0__.o0O0O. = true;
				}
				result = list;
			}
			return result;
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x000E85C8 File Offset: 0x000E67C8
		// (set) Token: 0x06002270 RID: 8816 RVA: 0x000E85D0 File Offset: 0x000E67D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Developer
		{
			get
			{
				return this.o.0_O.;
			}
			set
			{
				this.o.0_O. = value;
			}
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000E85D9 File Offset: 0x000E67D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Dispose()
		{
			this._DataTable = null;
			this._Adapter = null;
			this.OO_o0._O0O0. = null;
			this.o._oo. = null;
			this.OO_o0._O0O0. = null;
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000E8600 File Offset: 0x000E6800
		private void a()
		{
			if (Operators.CompareString(this.a, O00O0_oo_.O.oO__o.(), true) != 0)
			{
				this.a = O00O0_oo_.O.oO__o.();
				if (!O00O0_oo_.O__o00o0.Ooo..PropertyIsValid)
				{
					DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
					string str = Guid.NewGuid().ToString().Substring(0, 6);
					if (dataTable.Rows.Count == 0)
					{
						OooOOoOOo.OOO._OO_.();
					}
					int num = dataTable.Rows.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						DataRow dataRow = dataTable.Rows[i];
						if (Conversions.ToInteger(dataRow["Type"]) == 4)
						{
							dataRow["Type"] = UserTypeEnum.User;
						}
						dataRow["Name"] = str + Conversions.ToString(i);
						UserProperty userProperty = new UserProperty();
						O__OO0__O.oO_OO0.OOoOO.(userProperty, Conversions.ToString(dataRow["Config"]), '\v');
						userProperty.PassWord = o__Oo__OOO0_.o__0__.o0o0O_.(userProperty.PassWord, o0oO0O0_0__.o0.oO_oo_o.(), o0oO0O0_0__.o0.oO_oo_o.());
						dataRow["Config"] = O__OO0__O.O.__.(userProperty, false, '\v', false);
					}
					DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
					{
						"User",
						oooOo.o0_0_o00._.
					});
					if (dataRow2 != null)
					{
						dataRow2.Delete();
					}
					O00O0_oo_.O__o00o0.Ooo..HasUsers = true;
					OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
					O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				}
			}
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000E87A4 File Offset: 0x000E69A4
		internal bool <<EMPTY_NAME>>()
		{
			bool result;
			if (OO_00oOO.User.Type == UserTypeEnum.Developer)
			{
				result = true;
			}
			else if (Operators.CompareString(this.Developer, "", true) > 0 && Operators.CompareString(this.Developer, OO_00oOO.User.Name, true) != 0)
			{
				MessageBox.Show("此表的责任设计者为\"" + this.Developer + "\", 请不要越权设计!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x000E8818 File Offset: 0x000E6A18
		// (set) Token: 0x06002275 RID: 8821 RVA: 0x000E889F File Offset: 0x000E6A9F
		internal bool CannBackEndFilter
		{
			get
			{
				return Operators.CompareString(this.LoadTop, "", true) > 0 && Versioned.IsNumeric(this.LoadTop) && (this.BaseTable.PrimaryKey.Length == 1 || Operators.CompareString(this.LoadOver, "", true) > 0 || this.BaseTable.Columns.Contains("_SortKey") || this.BaseTable.Columns.Contains("_Identify"));
			}
			set
			{
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002276 RID: 8822 RVA: 0x000E88A4 File Offset: 0x000E6AA4
		// (set) Token: 0x06002277 RID: 8823 RVA: 0x000E88C5 File Offset: 0x000E6AC5
		[o_00__("2892")]
		public bool AllowBackEndFilter
		{
			get
			{
				return this.CannBackEndFilter && this.OOooOo.o.;
			}
			set
			{
				this.OOooOo.o. = value;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002278 RID: 8824 RVA: 0x000E88CE File Offset: 0x000E6ACE
		[o_00__("2892")]
		public bool InBackEndFilterMode
		{
			get
			{
				return Operators.CompareString(this.O._0_., this.LoadFilter, true) != 0;
			}
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x000E88E8 File Offset: 0x000E6AE8
		internal void <<EMPTY_NAME>>()
		{
			if (this.InBackEndFilterMode)
			{
				this.oOo._..Clear();
				this.LoadFilter = this.O._0_.;
				this.LoadPage = 0;
				this.O0._O0OoO0____.(true, null);
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this && table.OO_OoOO.O0o_. != null && table.OO_OoOO.O0o_..FindForm() != null)
						{
							table.OO_OoOO.O0o_..oO_.o__o__0.();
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
			}
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x000E8984 File Offset: 0x000E6B84
		internal void <<EMPTY_NAME>>()
		{
			checked
			{
				if (Operators.CompareString(this.LoadFilter, this.O._0_., true) == 0)
				{
					if (this.oOo._..Count <= 0)
					{
						goto IL_20C;
					}
					string[] array = this.oOo._..ToArray();
					this.oOo._..Clear();
					try
					{
						OO_00oOO.LockBaseMainForm();
						string[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							string[] array3 = array2[i].Split(new char[]
							{
								'\v'
							});
							string left = array3[0];
							if (Operators.CompareString(left, "RelationFilter3", true) == 0)
							{
								if (OO_00oOO.DataTables.Contains(array3[2]))
								{
									string a_ = array3[1];
									DataTable a_2 = OO_00oOO.DataTables[array3[2]];
									string a_3 = array3[3];
									bool a_4 = Conversions.ToBoolean(array3[4]);
									OO_00oOO.Tables[this.Name].o_o__0_Oo.oO.(a_, a_2, a_3, a_4);
								}
							}
							else if (Operators.CompareString(left, "ShowBackSameValues", true) == 0)
							{
								string a_5 = array3[1];
								int a_6 = Conversions.ToInteger(array3[2]);
								OO_00oOO.Tables[this.Name].O__Ooo.oOoO.(a_5, a_6);
							}
							else if (Operators.CompareString(left, "BackSameValuesFilter", true) == 0)
							{
								string a_7 = array3[1];
								string a_8 = array3[2];
								OO_00oOO.Tables[this.Name].o00_.O__0.(a_7, a_8);
							}
							else if (Operators.CompareString(left, "FilterDateBetween", true) == 0)
							{
								Table a_9 = OO_00oOO.Tables[array3[1]];
								string a_10 = array3[2];
								DateTime a_11 = Conversions.ToDate(array3[3]);
								DateTime a_12 = Conversions.ToDate(array3[4]);
								bool a_13 = Conversions.ToBoolean(array3[5]);
								Filter.Ooo_.o_0.(a_9, a_10, a_11, a_12, a_13);
							}
							else if (Operators.CompareString(left, "FilterByExpression", true) == 0)
							{
								Table a_14 = OO_00oOO.Tables[array3[1]];
								string a_15 = array3[2];
								bool a_16 = Conversions.ToBoolean(array3[3]);
								Filter.OoO.ooo0Oo_00.(a_14, a_15, a_16);
							}
						}
						goto IL_20C;
					}
					catch (Exception a_17)
					{
						O0_0_O__.o0OOo__._o.(a_17, "");
						goto IL_20C;
					}
					finally
					{
						OO_00oOO.UnlockBaseMainForm();
					}
				}
				this.LoadFilter3 = this.O._0_.;
				this.LoadPage = 0;
				this.O0._O0OoO0____.(true, null);
				IL_20C:
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == this && table.OO_OoOO.O0o_. != null && table.OO_OoOO.O0o_..FindForm() != null)
						{
							table.OO_OoOO.O0o_..oO_.o__o__0.();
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
			}
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000E8C48 File Offset: 0x000E6E48
		[o_00__("2894")]
		public void LoadChildren(string ChildName)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ParentTable == this.BaseTable && Operators.CompareString(dataRelation.ChildTable.TableName, ChildName, true) == 0)
					{
						DataTable dataTable = OO_00oOO.DataTables[ChildName];
						if ((this.frd_Connection != null && dataTable.frd_Connection == this.frd_Connection) || (Operators.CompareString(this.DataServer, "", true) > 0 && Operators.CompareString(this.DataServer, OO_00oOO.DataTables[dataRelation.ChildTable.TableName].DataServer, true) == 0))
						{
							if (dataRelation.ParentColumns.Length == 1)
							{
								string text = dataRelation.ChildColumns[0].ColumnName;
								string text2 = dataRelation.ParentColumns[0].ColumnName;
								text = OooOOoOOo.O0Oo.o_0.(text, OO_00oOO.DataTables[dataRelation.ChildTable.TableName]);
								if (this.DataServerType == DataServerTypeEnum.Oracle)
								{
									text2 = "\"" + text2 + "\"";
								}
								else
								{
									text2 = "[" + text2 + "]";
								}
								string a_;
								if (Operators.CompareString(this.DataServer, "", true) > 0)
								{
									if (Operators.CompareString(this.oo_o0__.O., "", true) > 0)
									{
										a_ = string.Concat(new string[]
										{
											text,
											" in (Select ",
											text2,
											" From  (",
											OooOOoOOo.o._o__OOo___.(this.oo_o0__.O.),
											") FoxTempaX)"
										});
									}
									else
									{
										a_ = string.Concat(new string[]
										{
											text,
											" in (Select ",
											text2,
											" From  (",
											OooOOoOOo.o._o__OOo___.(this.HttpSelect),
											") FoxTempaX)"
										});
									}
								}
								else
								{
									a_ = string.Concat(new string[]
									{
										text,
										" in (Select ",
										text2,
										" From  (",
										OooOOoOOo.o._o__OOo___.(this._Adapter.SelectCommand.CommandText),
										") FoxTempaX)"
									});
								}
								OO_00oOO.DataTables[dataRelation.ChildTable.TableName].LoadFilter = a_;
								OO_00oOO.DataTables[dataRelation.ChildTable.TableName].O0._O0OoO0____.(true, null);
							}
							else
							{
								MessageBox.Show("多列关联的时候，不能使用LoadChildren方法同步加载子表数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
						else
						{
							MessageBox.Show("父表和子表必须来自同一个数据源，才能同步加载！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000E8F14 File Offset: 0x000E7114
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void LoadChildren(params object[] args)
		{
			if (args.Length == 1)
			{
				this.LoadChildren(Conversions.ToString(args[0]));
				return;
			}
			if (args.Length == 3)
			{
				this.LoadChildren(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToString(args[2]));
			}
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000E8F50 File Offset: 0x000E7150
		[o_00__("2894")]
		public void LoadChildren(string ChildName, string ParentCol, string ChildCol)
		{
			DataTable dataTable = OO_00oOO.DataTables[ChildName];
			if ((this.frd_Connection != null && dataTable.frd_Connection == this.frd_Connection) || (Operators.CompareString(this.DataServer, "", true) > 0 && Operators.CompareString(this.DataServer, dataTable.DataServer, true) == 0))
			{
				ChildCol = OooOOoOOo.O0Oo.o_0.(ChildCol, OO_00oOO.DataTables[ChildName]);
				if (this.DataServerType == DataServerTypeEnum.Oracle)
				{
					ParentCol = "\"" + ParentCol + "\"";
				}
				else
				{
					ParentCol = "[" + ParentCol + "]";
				}
				string a_;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					if (Operators.CompareString(this.oo_o0__.O., "", true) > 0)
					{
						a_ = string.Concat(new string[]
						{
							ChildCol,
							" in (Select DISTINCT ",
							ParentCol,
							" From  (",
							OooOOoOOo.o._o__OOo___.(this.oo_o0__.O.),
							") FoxTempaX)"
						});
					}
					else
					{
						a_ = string.Concat(new string[]
						{
							ChildCol,
							" in (Select DISTINCT ",
							ParentCol,
							" From  (",
							OooOOoOOo.o._o__OOo___.(this.HttpSelect),
							") FoxTempaX)"
						});
					}
				}
				else
				{
					a_ = string.Concat(new string[]
					{
						ChildCol,
						" in (Select DISTINCT ",
						ParentCol,
						" From  (",
						OooOOoOOo.o._o__OOo___.(this._Adapter.SelectCommand.CommandText),
						") FoxTempaX)"
					});
				}
				OO_00oOO.DataTables[ChildName].LoadFilter = a_;
				OO_00oOO.DataTables[ChildName].O0._O0OoO0____.(true, null);
			}
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x000E90FC File Offset: 0x000E72FC
		[o_00__("2899")]
		public int SQLDeleteFor(string Filter)
		{
			int result;
			if (!this.frd_IsInnerTable && !this.frd_IsOuterTable && Operators.CompareString(this.UpdateServer, "", true) <= 0)
			{
				MessageBox.Show("查询表或临时表不能使用SQLReplaceFor更新后台数据!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = 0;
			}
			else
			{
				bool flag;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					flag = (this.DataServerType == DataServerTypeEnum.Oracle);
				}
				else
				{
					flag = O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection);
				}
				string text;
				if (flag)
				{
					if (this.o_oO._..IndexOf("\"") < 0)
					{
						text = "Delete From \"" + this.o_oO._. + "\"";
					}
					else
					{
						text = "Delete From " + this.o_oO._.;
					}
				}
				else
				{
					text = "Delete From [" + this.o_oO._. + "]";
				}
				if (Operators.CompareString(Filter, "", true) > 0)
				{
					text = text + " where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				}
				if (Operators.CompareString(this.DataServer, "", true) == 0)
				{
					OleDbCommand oleDbCommand = new OleDbCommand(text, this.OO_o0._O0O0.);
					oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
					ConnectionState state = this.OO_o0._O0O0..State;
					if (state != ConnectionState.Open)
					{
						this.OO_o0._O0O0..Open();
					}
					try
					{
						return oleDbCommand.ExecuteNonQuery();
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Close();
						}
					}
					result = 0;
				}
				else
				{
					OooOOoOOo.Ooo.oo_OoO_O.(this.HttpSelect);
					HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.Select = text;
					httpClient.FormData.Add("Action", 7.ToString());
					object data = httpClient.GetData();
					if (data != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(data)))
					{
						result = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(data)));
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000E9314 File Offset: 0x000E7514
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object SQLCompute(params object[] args)
		{
			int num = args.Length;
			object result;
			if (num != 1)
			{
				if (num == 2)
				{
					result = this.SQLCompute(Conversions.ToString(args[0]), Conversions.ToString(args[1]));
				}
			}
			else
			{
				result = this.SQLCompute(Conversions.ToString(args[0]));
			}
			return result;
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000E9358 File Offset: 0x000E7558
		[o_00__("2897")]
		public object SQLCompute(string Expression)
		{
			return this.SQLCompute(Expression, "");
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000E9368 File Offset: 0x000E7568
		[o_00__("2897")]
		public object SQLCompute(string Expression, string Filter)
		{
			object result;
			if (this.OO_o0._O0O0. == null && Operators.CompareString(this.DataServer, "", true) == 0)
			{
				MessageBox.Show("临时表不能使用SQLCompute统计后台数据!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else
			{
				string text = "Select " + Expression;
				if (Operators.CompareString(this.DataServer, "", true) == 0)
				{
					text = text + " From " + OooOOoOOo.o0O00___o_.0O.(this._Adapter.SelectCommand.CommandText);
					if (Operators.CompareString(Filter, "", true) > 0)
					{
						text = text + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
					}
					OleDbCommand oleDbCommand = new OleDbCommand(text, this.OO_o0._O0O0.);
					oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
					ConnectionState state = this.OO_o0._O0O0..State;
					if (state != ConnectionState.Open)
					{
						this.OO_o0._O0O0..Open();
					}
					try
					{
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						if (objectValue == DBNull.Value)
						{
							return null;
						}
						return objectValue;
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Close();
						}
					}
					result = null;
				}
				else
				{
					text = text + " From " + OooOOoOOo.o._0_0o_.(this.HttpSelect);
					if (Operators.CompareString(Filter, "", true) > 0)
					{
						text = text + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.DataServerType, Filter, false);
					}
					HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.FormData.Add("Action", 6.ToString());
					httpClient.Select = text;
					object data = httpClient.GetData();
					if (data != null && (string.IsNullOrEmpty(data.ToString()) || string.IsNullOrWhiteSpace(data.ToString())))
					{
						result = null;
					}
					else
					{
						result = data;
					}
				}
			}
			return result;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000E956C File Offset: 0x000E776C
		[o_00__("2898")]
		public int SQLReplaceFor(string ColumnName, object Value, string Filter = "", bool IsExpression = false)
		{
			int result;
			if (!this.frd_IsInnerTable && !this.frd_IsOuterTable && Operators.CompareString(this.UpdateServer, "", true) <= 0)
			{
				MessageBox.Show("查询表或临时表不能使用SQLReplaceFor更新后台数据!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = 0;
			}
			else
			{
				string text = "";
				bool flag;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					flag = (this.DataServerType == DataServerTypeEnum.Oracle);
				}
				else
				{
					flag = O__OO0__O.OO_.0oo00Oo0O_.(this.frd_Connection);
				}
				bool flag2;
				if (Operators.CompareString(this.DataServer, "", true) > 0)
				{
					flag2 = (this.DataServerType == DataServerTypeEnum.SqlServer);
				}
				else
				{
					flag2 = O__OO0__O.oO_OO0.OOoOO.(this.frd_Connection);
				}
				if (!IsExpression)
				{
					if (this.DataCols.Contains(ColumnName))
					{
						if (this.DataCols[ColumnName].IsString)
						{
							text = "'";
						}
						else if (this.DataCols[ColumnName].IsDate)
						{
							if (flag || flag2)
							{
								text = "'";
							}
							else
							{
								text = "#";
							}
						}
					}
					else if (Value != null)
					{
						if (Value is string)
						{
							text = "'";
						}
						else if (Value is DateTime)
						{
							if (flag || flag2)
							{
								text = "'";
							}
							else
							{
								text = "#";
							}
						}
					}
				}
				ColumnName = ColumnName.Trim(new char[]
				{
					'['
				}).Trim(new char[]
				{
					']'
				});
				if (flag)
				{
					ColumnName = "\"" + ColumnName + "\"";
				}
				else
				{
					ColumnName = "[" + ColumnName + "]";
				}
				string text2;
				if (flag)
				{
					if (this.o_oO._..IndexOf("\"") < 0)
					{
						text2 = string.Concat(new string[]
						{
							"update \"",
							this.o_oO._.,
							"\" Set ",
							ColumnName,
							" = "
						});
					}
					else
					{
						text2 = string.Concat(new string[]
						{
							"update ",
							this.o_oO._.,
							" Set ",
							ColumnName,
							" = "
						});
					}
				}
				else
				{
					text2 = string.Concat(new string[]
					{
						"update [",
						this.o_oO._.,
						"] Set ",
						ColumnName,
						" = "
					});
				}
				if (Value == null)
				{
					text2 += "Null";
				}
				else
				{
					text2 = text2 + text + Value.ToString() + text;
				}
				if (Operators.CompareString(Filter, "", true) > 0)
				{
					text2 = text2 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				}
				if (Operators.CompareString(this.UpdateServer, "", true) == 0)
				{
					OleDbCommand oleDbCommand = new OleDbCommand(text2, this.OO_o0._O0O0.);
					oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
					ConnectionState state = this.OO_o0._O0O0..State;
					if (state != ConnectionState.Open)
					{
						this.OO_o0._O0O0..Open();
					}
					try
					{
						return oleDbCommand.ExecuteNonQuery();
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							this.OO_o0._O0O0..Close();
						}
					}
					result = 0;
				}
				else
				{
					OooOOoOOo.Ooo.oo_OoO_O.(this.HttpSelect);
					HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
					httpClient.Select = text2;
					httpClient.FormData["Action"] = 7.ToString();
					object data = httpClient.GetData();
					if (data != null && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(data)))
					{
						result = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(data)));
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000E9908 File Offset: 0x000E7B08
		[o_00__("2909")]
		public object SQLGetValues(string ColumnName, string Filter = "", string Sort = "")
		{
			int num;
			object result;
			int num8;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				List<string> list = new List<string>();
				IL_10:
				num2 = 3;
				List<string[]> list2 = new List<string[]>();
				IL_19:
				num2 = 4;
				string text = "";
				IL_22:
				num2 = 5;
				string text2 = "";
				IL_2B:
				num2 = 6;
				string[] array = ColumnName.Split(new char[]
				{
					'|'
				});
				IL_40:
				num2 = 7;
				foreach (string text3 in array)
				{
					IL_52:
					num2 = 8;
					text3 = OooOOoOOo.O0Oo.o_0.(text3, this);
					IL_5E:
					num2 = 9;
					if (Operators.CompareString(text, "", true) > 0)
					{
						IL_71:
						num2 = 10;
						text += ",";
					}
					IL_82:
					num2 = 11;
					text += text3;
					IL_90:
					num2 = 12;
				}
				IL_A1:
				num2 = 13;
				if (!text.StartsWith("(") || !text.EndsWith(")") || Operators.CompareString(Sort, "", true) <= 0)
				{
					goto IL_E4;
				}
				IL_CF:
				num2 = 14;
				text2 = " a_" + o00O_O.oo0.0o0_0.(7);
				IL_E4:
				num2 = 15;
				if (this.OO_o0._O0O0. != null || Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_123;
				}
				IL_102:
				num2 = 16;
				MessageBox.Show("临时表不能使用SQLSelect查询后台数据!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_118:
				num2 = 17;
				result = list;
				goto IL_6F1;
				IL_123:
				num2 = 18;
				if (Operators.CompareString(Filter, "", true) <= 0)
				{
					goto IL_172;
				}
				IL_135:
				num2 = 19;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_160;
				}
				IL_14C:
				num2 = 20;
				Filter = OooOOoOOo.OoO_0_OoO_._.(this.DataServerType, Filter, false);
				goto IL_172;
				IL_160:
				num2 = 22;
				Filter = OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				IL_172:
				num2 = 23;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_196;
				}
				IL_189:
				num2 = 24;
				string a_ = this.HttpSelect;
				goto IL_1AB;
				IL_196:
				num2 = 26;
				a_ = this._Adapter.SelectCommand.CommandText;
				IL_1AB:
				num2 = 27;
				if (Operators.CompareString(Sort, "", true) != 0)
				{
					goto IL_211;
				}
				IL_1BC:
				num2 = 28;
				string text4 = "Select Distinct " + text + " From " + OooOOoOOo.o._0_0o_.(a_);
				IL_1D9:
				num2 = 29;
				if (Operators.CompareString(Filter, "", true) <= 0)
				{
					goto IL_4E5;
				}
				IL_1EE:
				num2 = 30;
				text4 = text4 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				goto IL_4E5;
				IL_211:
				num2 = 32;
				string[] array3 = Sort.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_228:
				num2 = 33;
				string[] array4 = new string[array3.Length - 1 + 1];
				IL_23A:
				num2 = 34;
				Sort = "";
				IL_244:
				num2 = 35;
				int num3 = array3.Length - 1;
				for (int j = 0; j <= num3; j++)
				{
					IL_257:
					num2 = 36;
					string text5 = OooOOoOOo.O0Oo.o_0.(array3[j].Trim().Split(new char[]
					{
						' '
					})[0], this);
					IL_27E:
					num2 = 37;
					if (array3[j].EndsWith(" Desc", StringComparison.CurrentCultureIgnoreCase))
					{
						IL_293:
						num2 = 38;
						array4[j] = string.Concat(new string[]
						{
							"Max(",
							text5,
							") As [_temsortcol",
							Conversions.ToString(j),
							"]"
						});
						IL_2CD:
						num2 = 39;
						array3[j] = "d200ad3c.[_temsortcol" + Conversions.ToString(j) + "] Desc";
					}
					else
					{
						IL_2ED:
						num2 = 41;
						array4[j] = string.Concat(new string[]
						{
							"Min(",
							text5,
							") As [_temsortcol",
							Conversions.ToString(j),
							"]"
						});
						IL_327:
						num2 = 42;
						array3[j] = "d200ad3c.[_temsortcol" + Conversions.ToString(j) + "]";
					}
					IL_345:
					num2 = 43;
				}
				IL_357:
				num2 = 44;
				if (Operators.CompareString(text2, "", true) <= 0)
				{
					goto IL_3B9;
				}
				IL_36A:
				num2 = 45;
				text4 = "Select " + text2 + " From (";
				IL_380:
				num2 = 46;
				text4 = string.Concat(new string[]
				{
					text4,
					"Select  Top 100 PERCENT ",
					text,
					" As ",
					text2,
					","
				});
				goto IL_3E7;
				IL_3B9:
				num2 = 48;
				text4 = "Select " + text + " From (";
				IL_3CF:
				num2 = 49;
				text4 = text4 + "Select  Top 100 PERCENT " + text + ",";
				IL_3E7:
				num2 = 50;
				int num4 = array3.Length - 1;
				for (int k = 0; k <= num4; k++)
				{
					IL_3F7:
					num2 = 51;
					if (k > 0)
					{
						IL_3FF:
						num2 = 52;
						text4 += ",";
					}
					IL_410:
					num2 = 53;
					text4 += array4[k];
					IL_421:
					num2 = 54;
				}
				IL_430:
				num2 = 55;
				text4 = text4 + " From " + OooOOoOOo.o._0_0o_.(a_);
				IL_448:
				num2 = 56;
				if (Operators.CompareString(Filter, "", true) <= 0)
				{
					goto IL_478;
				}
				IL_45A:
				num2 = 57;
				text4 = text4 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				IL_478:
				num2 = 58;
				text4 = text4 + " Group By " + text;
				IL_48B:
				num2 = 59;
				text4 += ") d200ad3c Order By ";
				IL_49C:
				num2 = 60;
				int num5 = array3.Length - 1;
				for (int l = 0; l <= num5; l++)
				{
					IL_4AC:
					num2 = 61;
					if (l > 0)
					{
						IL_4B4:
						num2 = 62;
						text4 += ",";
					}
					IL_4C5:
					num2 = 63;
					text4 += array3[l];
					IL_4D6:
					num2 = 64;
				}
				IL_4E5:
				num2 = 65;
				DataTable dataTable = new DataTable();
				IL_4EF:
				num2 = 66;
				if (Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_54C;
				}
				IL_505:
				num2 = 67;
				OleDbCommand oleDbCommand = new OleDbCommand(text4, this.OO_o0._O0O0.);
				IL_517:
				num2 = 68;
				oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
				IL_531:
				num2 = 69;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
				IL_53D:
				num2 = 70;
				oleDbDataAdapter.Fill(dataTable);
				goto IL_5B5;
				IL_54C:
				num2 = 72;
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				IL_566:
				num2 = 73;
				httpClient.FormData.Add("IgnoreSchema", "True");
				IL_57F:
				num2 = 74;
				httpClient.Select = text4;
				IL_58B:
				num2 = 75;
				Dictionary<string, string> dictionary = httpClient.FormData;
				string key = "Action";
				int num6 = 2;
				dictionary[key] = num6.ToString();
				IL_5A9:
				num2 = 76;
				dataTable = httpClient.GetBaseDataTable();
				IL_5B5:
				num2 = 77;
				if (array.Length != 1)
				{
					goto IL_650;
				}
				IL_5C2:
				num2 = 78;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_5E3:
					num2 = 79;
					if (!dataRow.IsNull(0))
					{
						IL_5F0:
						num2 = 80;
						list.Add(dataRow[0].ToString());
					}
					IL_607:
					num2 = 81;
				}
				IL_613:
				num2 = 82;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_62B:
				num2 = 83;
				if (!O0_0_O__.oO.oO_o__.())
				{
					goto IL_645;
				}
				IL_635:
				num2 = 84;
				result = list.ToArray();
				goto IL_6F1;
				IL_645:
				num2 = 86;
				result = list;
				goto IL_6F1;
				IL_650:
				num2 = 88;
				IEnumerator enumerator2 = dataTable.Rows.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRow dataRow2 = (DataRow)obj2;
					IL_671:
					num2 = 89;
					string[] array5 = new string[array.Length - 1 + 1];
					IL_683:
					num2 = 90;
					num6 = array.Length - 1;
					for (int m = 0; m <= num6; m++)
					{
						IL_693:
						num2 = 91;
						array5[m] = dataRow2[array[m]].ToString();
						IL_6AC:
						num2 = 92;
					}
					IL_6BB:
					num2 = 93;
					list2.Add(array5);
					IL_6C7:
					num2 = 94;
				}
				IL_6D3:
				num2 = 95;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_6EB:
				num2 = 96;
				result = list2;
				IL_6F1:
				goto IL_8C7;
				IL_6F6:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_888:
				goto IL_8BC;
				IL_88A:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_89A:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_88A;
			}
			IL_8BC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_8C7:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000EA204 File Offset: 0x000E8404
		[o_00__("2910")]
		public string SQLGetComboListString(string ColumnName, string Filter = "", string Sort = "")
		{
			List<string> list = (List<string>)this.SQLGetValues(ColumnName, Filter, Sort);
			string result;
			if (list.Count == 0)
			{
				result = "";
			}
			else
			{
				string[] value = list.ToArray();
				result = string.Join("|", value);
			}
			return result;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000EA244 File Offset: 0x000E8444
		[o_00__("3228")]
		public DataRow SQLAddNew()
		{
			if (this.oOO0Oo0._O_OO0. == null)
			{
				this.oOO0Oo0._O_OO0. = this.O0O0._O0__0o.();
				this.oOO0Oo0._O_OO0..ExtendedProperties.Add("DataAdapter", this._Adapter);
				this.oOO0Oo0._O_OO0..ExtendedProperties.Add("Mirror", true);
				if (Operators.CompareString(this.UpdateServer, "", true) > 0)
				{
					this.oOO0Oo0._O_OO0..ExtendedProperties.Add("MirrorFromDataTable", this);
				}
			}
			DataRow dataRow = this.oOO0Oo0._O_OO0..NewRow();
			dataRow.RowError = "Mirror";
			return new DataRow(dataRow);
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000EA2E4 File Offset: 0x000E84E4
		private DataTable <<EMPTY_NAME>>()
		{
			DataTable dataTable = new DataTable();
			try
			{
				foreach (object obj in this._DataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					dataTable.Columns.Add(dataColumn.ColumnName, dataColumn.DataType);
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return dataTable;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000EA360 File Offset: 0x000E8560
		[o_00__("2911")]
		public DataRow SQLFind(string Filter, string Sort = "", int Index = 0)
		{
			string top = (Index + 1).ToString();
			List<DataRow> list = this.SQLSelect(Filter, top, Sort);
			DataRow result;
			if (list.Count > Index)
			{
				result = list[Index];
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000EA39C File Offset: 0x000E859C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object SQLSelect(params object[] args)
		{
			string filter = args[0].ToString();
			string top = "";
			string sort = "";
			if (args.Length > 1)
			{
				top = args[1].ToString();
			}
			if (args.Length > 2)
			{
				sort = args[2].ToString();
			}
			List<DataRow> list = this.SQLSelect(filter, top, sort);
			object result;
			if (O0_0_O__.oO.oO_o__.())
			{
				result = list.ToArray();
			}
			else
			{
				result = list;
			}
			return result;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000EA3FC File Offset: 0x000E85FC
		[o_00__("2900")]
		public List<DataRow> SQLSelect(string Filter, string Top = "", string Sort = "")
		{
			int num;
			List<DataRow> result;
			int num7;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				List<DataRow> list = new List<DataRow>();
				IL_10:
				num2 = 3;
				if (this.OO_o0._O0O0. != null || Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_4C;
				}
				IL_2D:
				num2 = 4;
				MessageBox.Show("临时表不能使用SQLSelect查询后台数据!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_42:
				num2 = 5;
				result = list;
				goto IL_47D;
				IL_4C:
				num2 = 6;
				if (Operators.CompareString(this.DataServer, "", true) <= 0)
				{
					goto IL_6E;
				}
				IL_62:
				num2 = 7;
				string text = this.HttpSelect;
				goto IL_83;
				IL_6E:
				num2 = 9;
				text = this._Adapter.SelectCommand.CommandText;
				IL_83:
				num2 = 10;
				string text2 = "Select";
				IL_8D:
				num2 = 11;
				string text3 = OooOOoOOo.o0O00___o_.0O.(text);
				IL_99:
				num2 = 12;
				text = text.Replace("\r", " ");
				IL_AF:
				num2 = 13;
				text = text.Replace("\n", " ");
				IL_C5:
				num2 = 14;
				text = text.Replace("  ", " ");
				IL_DB:
				num2 = 15;
				text = text.Replace("  ", " ");
				IL_F1:
				num2 = 16;
				string[] array = text.Split(new char[]
				{
					' '
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_109:
				num2 = 17;
				if (Operators.CompareString(array[1], "top", true) != 0)
				{
					goto IL_141;
				}
				IL_11D:
				num2 = 18;
				if (Operators.CompareString(array[3], "PERCENT", true) != 0)
				{
					goto IL_139;
				}
				IL_131:
				num2 = 19;
				int num3 = 4;
				goto IL_19B;
				IL_139:
				num2 = 21;
				num3 = 3;
				goto IL_19B;
				IL_141:
				num2 = 23;
				if (Operators.CompareString(array[2], "top", true) != 0)
				{
					goto IL_179;
				}
				IL_155:
				num2 = 24;
				if (Operators.CompareString(array[4], "PERCENT", true) != 0)
				{
					goto IL_171;
				}
				IL_169:
				num2 = 25;
				num3 = 5;
				goto IL_19B;
				IL_171:
				num2 = 27;
				num3 = 4;
				goto IL_19B;
				IL_179:
				num2 = 29;
				if (Operators.CompareString(array[1], "Distinct", true) != 0)
				{
					goto IL_195;
				}
				IL_18D:
				num2 = 30;
				num3 = 2;
				goto IL_19B;
				IL_195:
				num2 = 32;
				num3 = 1;
				IL_19B:
				num2 = 33;
				int num4 = text.IndexOf(" " + array[num3] + " ", StringComparison.CurrentCultureIgnoreCase);
				IL_1BC:
				num2 = 34;
				int num5 = text.IndexOf(" from ", StringComparison.CurrentCultureIgnoreCase);
				IL_1CE:
				num2 = 35;
				text = text.Substring(num4, num5 - num4);
				IL_1E1:
				num2 = 36;
				if (Operators.CompareString(Top, "", true) <= 0)
				{
					goto IL_207;
				}
				IL_1F3:
				num2 = 37;
				text2 = text2 + " Top " + Top;
				goto IL_22A;
				IL_207:
				num2 = 39;
				if (Operators.CompareString(Sort, "", true) <= 0)
				{
					goto IL_22A;
				}
				IL_219:
				num2 = 40;
				text2 += " Top 100 PERCENT ";
				IL_22A:
				num2 = 41;
				text2 = string.Concat(new string[]
				{
					text2,
					" ",
					text,
					" From ",
					text3
				});
				IL_259:
				num2 = 42;
				if (Operators.CompareString(Filter, "", true) <= 0)
				{
					goto IL_2BF;
				}
				IL_26B:
				num2 = 43;
				if (Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_2A1;
				}
				IL_281:
				num2 = 44;
				text2 = text2 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.OO_o0._O0O0., Filter, false);
				goto IL_2BF;
				IL_2A1:
				num2 = 46;
				text2 = text2 + " Where " + OooOOoOOo.OoO_0_OoO_._.(this.DataServerType, Filter, false);
				IL_2BF:
				num2 = 47;
				if (Operators.CompareString(Sort, "", true) <= 0)
				{
					goto IL_2E3;
				}
				IL_2D1:
				num2 = 48;
				text2 = text2 + " order by " + Sort;
				IL_2E3:
				num2 = 49;
				DataTable dataTable = new DataTable();
				IL_2ED:
				num2 = 50;
				if (Operators.CompareString(this.DataServer, "", true) != 0)
				{
					goto IL_364;
				}
				IL_303:
				num2 = 51;
				OleDbCommand oleDbCommand = new OleDbCommand(text2, this.OO_o0._O0O0.);
				IL_315:
				num2 = 52;
				oleDbCommand.Transaction = this._Adapter.SelectCommand.Transaction;
				IL_32F:
				num2 = 53;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
				IL_33B:
				num2 = 54;
				oleDbDataAdapter.Fill(dataTable);
				IL_348:
				num2 = 55;
				dataTable.ExtendedProperties.Add("DataAdapter", this._Adapter);
				goto IL_3E3;
				IL_364:
				num2 = 57;
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].o_.O0O_O0o0.();
				IL_37E:
				num2 = 58;
				if (Operators.CompareString(this.UpdateServer, "", true) != 0)
				{
					goto IL_3AD;
				}
				IL_394:
				num2 = 59;
				httpClient.FormData.Add("IgnoreSchema", "True");
				IL_3AD:
				num2 = 60;
				httpClient.Select = text2;
				IL_3B9:
				num2 = 61;
				httpClient.FormData["Action"] = 2.ToString();
				IL_3D7:
				num2 = 62;
				dataTable = httpClient.GetBaseDataTable();
				IL_3E3:
				num2 = 63;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow a_ = (DataRow)obj;
					IL_404:
					num2 = 64;
					list.Add(new DataRow(a_));
					IL_415:
					num2 = 65;
				}
				IL_421:
				num2 = 66;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_439:
				num2 = 67;
				List<DataRow>.Enumerator enumerator2 = list.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataRow dataRow = enumerator2.Current;
					IL_450:
					num2 = 68;
					dataRow.OO.0oo__o_o. = this;
					IL_45B:
					num2 = 69;
				}
				IL_467:
				num2 = 70;
				((IDisposable)enumerator2).Dispose();
				IL_477:
				num2 = 71;
				result = list;
				IL_47D:
				goto IL_5EF;
				IL_482:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_5B0:
				goto IL_5E4;
				IL_5B2:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5C2:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_5B2;
			}
			IL_5E4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5EF:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000EAA20 File Offset: 0x000E8C20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SQLUpdate(object[] args)
		{
			List<DataRow> list = new List<DataRow>();
			checked
			{
				for (int i = 0; i < args.Length; i++)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(args[i]);
					list.Add((DataRow)objectValue);
				}
				this.SQLUpdate(list);
			}
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000EAA60 File Offset: 0x000E8C60
		[o_00__("2901")]
		public void SQLUpdate(List<DataRow> lstRows)
		{
			if (Operators.CompareString(this.DataServer, "", true) > 0)
			{
				if (Operators.CompareString(this.UpdateServer, "", true) > 0)
				{
					List<DataRow> list = new List<DataRow>();
					List<DataRow> list2 = new List<DataRow>();
					try
					{
						foreach (DataRow dataRow in lstRows)
						{
							DataRowState rowState = dataRow.RowState;
							if (rowState != DataRowState.Deleted)
							{
								if (rowState == DataRowState.Modified)
								{
									list.Add(dataRow.BaseRow);
									if (list.Count >= this.BatchUpdateSize)
									{
										o0__O_O_.O0_0.0o__.(this, list.ToArray());
										list.Clear();
									}
								}
							}
							else
							{
								list2.Add(dataRow.BaseRow);
								if (list2.Count >= this.BatchUpdateSize)
								{
									o0__O_O_.Oo.o00.(this, list2.ToArray());
									list2.Clear();
								}
							}
						}
					}
					finally
					{
						List<DataRow>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					if (list.Count > 0)
					{
						o0__O_O_.O0_0.0o__.(this, list.ToArray());
					}
					if (list2.Count > 0)
					{
						o0__O_O_.Oo.o00.(this, list2.ToArray());
						return;
					}
				}
			}
			else
			{
				DataRow[] array = new DataRow[lstRows.Count - 1 + 1];
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					array[i] = lstRows[i].BaseRow;
				}
				if (array.Length > 0)
				{
					if (array[0].Table.ExtendedProperties.Contains("DataAdapter") && array[0].Table.ExtendedProperties["DataAdapter"] == this._Adapter)
					{
						this._Adapter.Update(array);
						return;
					}
					MessageBox.Show("SQLUpdate更新后台数据失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x0600228C RID: 8844 RVA: 0x000EAC20 File Offset: 0x000E8E20
		// (set) Token: 0x0600228D RID: 8845 RVA: 0x000EACE0 File Offset: 0x000E8EE0
		private OleDbDataAdapter Apapter2
		{
			get
			{
				OleDbDataAdapter o.00.;
				if (this.O.00. != null)
				{
					o.00. = this.O.00.;
				}
				else
				{
					OleDbConnection oleDbConnection = null;
					try
					{
						foreach (OleDbConnection oleDbConnection2 in DataTable.oOo._.)
						{
							if (Operators.CompareString(oleDbConnection2.ConnectionString, this.OO_o0._O0O0..ConnectionString, true) == 0)
							{
								oleDbConnection = oleDbConnection2;
							}
						}
					}
					finally
					{
						List<OleDbConnection>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					if (oleDbConnection == null)
					{
						oleDbConnection = new OleDbConnection(this.OO_o0._O0O0..ConnectionString);
						DataTable.oOo._..Add(oleDbConnection);
					}
					this.O.00. = new OleDbDataAdapter(this._Adapter.SelectCommand.CommandText, oleDbConnection);
					o.00. = this.O.00.;
				}
				return o.00.;
			}
			set
			{
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000EACE4 File Offset: 0x000E8EE4
		// (set) Token: 0x0600228F RID: 8847 RVA: 0x000EAD70 File Offset: 0x000E8F70
		public string ConnectionName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.o.O_00., "", true) > 0)
				{
					result = this.o.O_00.;
				}
				else
				{
					try
					{
						foreach (string text in O00O0_oo_.O.o0o_.().Keys)
						{
							if (O00O0_oo_.O.o0o_.()[text] == this.frd_Connection)
							{
								return text;
							}
						}
					}
					finally
					{
						Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					result = "";
				}
				return result;
			}
			internal set
			{
				this.o.O_00. = value;
			}
		}

		// Token: 0x06002290 RID: 8848 RVA: 0x000EAD7C File Offset: 0x000E8F7C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (this._Adapter != null)
			{
				this._Adapter.SelectCommand.CommandText = this._Adapter.SelectCommand.CommandText.Replace(this.o_oO._., A_0);
				this.o_oO._. = A_0;
				this.O.00. = null;
				this.oO0._o.();
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x000EADD1 File Offset: 0x000E8FD1
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x000EADD9 File Offset: 0x000E8FD9
		internal string DataServer
		{
			get
			{
				return this.oo__0_o_O.OO.;
			}
			set
			{
				this.oo__0_o_O.OO. = value;
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000EADE4 File Offset: 0x000E8FE4
		public DataServerTypeEnum DataServerType
		{
			get
			{
				if (Operators.CompareString(this.ConnectionName, "", true) > 0)
				{
					if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.ConnectionName))
					{
						return O00O0_oo_.oo___O0OO.0.()[this.ConnectionName].Oo.o00.;
					}
					OleDbConnection a_ = O00O0_oo_.O.o0o_.()[this.ConnectionName];
					if (O__OO0__O.OO_.0oo00Oo0O_.(a_))
					{
						return DataServerTypeEnum.Oracle;
					}
					if (O__OO0__O.oO_OO0.OOoOO.(a_))
					{
						return DataServerTypeEnum.SqlServer;
					}
				}
				return DataServerTypeEnum.Access;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000EAE5B File Offset: 0x000E905B
		// (set) Token: 0x06002295 RID: 8853 RVA: 0x000EAE63 File Offset: 0x000E9063
		internal string UpdateServer
		{
			get
			{
				return this.OOOo.O0Ooo.;
			}
			set
			{
				this.OOOo.O0Ooo. = value;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06002296 RID: 8854 RVA: 0x000EAE6C File Offset: 0x000E906C
		// (set) Token: 0x06002297 RID: 8855 RVA: 0x000EAE74 File Offset: 0x000E9074
		internal string HttpSelect
		{
			get
			{
				return this.OOo.OOOOo_O00o.;
			}
			set
			{
				this.OOo.OOOOo_O00o. = value;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06002298 RID: 8856 RVA: 0x000EAE7D File Offset: 0x000E907D
		// (set) Token: 0x06002299 RID: 8857 RVA: 0x000EAE85 File Offset: 0x000E9085
		internal List<string> UpdateColumns
		{
			get
			{
				return this.o._o0Oo_o.;
			}
			set
			{
				this.o._o0Oo_o. = value;
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x0600229A RID: 8858 RVA: 0x000EAE8E File Offset: 0x000E908E
		// (set) Token: 0x0600229B RID: 8859 RVA: 0x000EAE96 File Offset: 0x000E9096
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int BatchUpdateSize
		{
			get
			{
				return this.O0OO.oO0OOO.;
			}
			set
			{
				this.O0OO.oO0OOO. = value;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600229C RID: 8860 RVA: 0x000EAE9F File Offset: 0x000E909F
		public bool BuildinLock
		{
			get
			{
				return this.oOoOO.oO0O.;
			}
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x000EAEA8 File Offset: 0x000E90A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetQuikKey(params object[] args)
		{
			if (args.Length == 1)
			{
				this.SetQuikKey(Conversions.ToString(args[0]));
				return;
			}
			if (args.Length > 1)
			{
				string[] array = new string[args.Length - 1 + 1];
				int num = args.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					array[i] = Conversions.ToString(args[i]);
				}
				this.SetQuikKey(array);
			}
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x000EAF04 File Offset: 0x000E9104
		public void SetQuikKey(string key)
		{
			if (Operators.CompareString(key, "", true) == 0)
			{
				if (this.o._oo. != null)
				{
					this.o._oo..Dispose();
					this.o._oo. = null;
					return;
				}
			}
			else
			{
				this.o._oo. = new DataView(this._DataTable, "", key, DataViewRowState.CurrentRows);
			}
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x000EAF54 File Offset: 0x000E9154
		public void SetQuikKey(params string[] keys)
		{
			if (keys.Length == 0)
			{
				if (this.o._oo. != null)
				{
					this.o._oo..Dispose();
					this.o._oo. = null;
					return;
				}
			}
			else
			{
				this.o._oo. = new DataView(this._DataTable, "", string.Join(",", keys), DataViewRowState.CurrentRows);
			}
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x000EAFA4 File Offset: 0x000E91A4
		public DataRow QuikFind(params object[] Values)
		{
			DataRow result;
			if (Values.Length == 1)
			{
				result = this.QuikFind(RuntimeHelpers.GetObjectValue(Values[0]));
			}
			else
			{
				if (this.o._oo. != null)
				{
					int num = this.o._oo..Find(Values);
					if (num >= 0)
					{
						return new DataRow(this.o._oo.[num].Row);
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x000EB000 File Offset: 0x000E9200
		public DataRow QuikFind(object Value)
		{
			if (this.o._oo. != null)
			{
				int num = this.o._oo..Find(RuntimeHelpers.GetObjectValue(Value));
				if (num >= 0)
				{
					return new DataRow(this.o._oo.[num].Row);
				}
			}
			return null;
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x000EB048 File Offset: 0x000E9248
		public List<DataRow> QuikSelect(params object[] Values)
		{
			List<DataRow> result;
			if (Values.Length == 1)
			{
				result = this.QuikSelect(RuntimeHelpers.GetObjectValue(Values[1]));
			}
			else
			{
				List<DataRow> list = new List<DataRow>();
				if (this.o._oo. != null)
				{
					foreach (DataRowView dataRowView in this.o._oo..FindRows(Values))
					{
						list.Add(new DataRow(dataRowView.Row));
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x000EB0B0 File Offset: 0x000E92B0
		public List<DataRow> QuikSelect(object Value)
		{
			List<DataRow> list = new List<DataRow>();
			if (this.o._oo. != null)
			{
				foreach (DataRowView dataRowView in this.o._oo..FindRows(RuntimeHelpers.GetObjectValue(Value)))
				{
					list.Add(new DataRow(dataRowView.Row));
				}
			}
			return list;
		}

		// Token: 0x04000DD9 RID: 3545
		[CompilerGenerated]
		[AccessedThroughProperty("_DataTable")]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000DDA RID: 3546
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000DDB RID: 3547
		private static List<OleDbConnection> <<EMPTY_NAME>> = new List<OleDbConnection>();

		// Token: 0x04000DDC RID: 3548
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000DDD RID: 3549
		[CompilerGenerated]
		[AccessedThroughProperty("_Adapter")]
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x04000DDE RID: 3550
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x04000DDF RID: 3551
		private GlobalEvents <<EMPTY_NAME>>;

		// Token: 0x04000DE0 RID: 3552
		internal DataColCollection <<EMPTY_NAME>>;

		// Token: 0x04000DE1 RID: 3553
		internal DataRowCollection <<EMPTY_NAME>>;

		// Token: 0x04000DE2 RID: 3554
		internal OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000DE3 RID: 3555
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DE4 RID: 3556
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000DE5 RID: 3557
		private DataTableProperty <<EMPTY_NAME>>;

		// Token: 0x04000DE6 RID: 3558
		private LookAndFeelProperty <<EMPTY_NAME>>;

		// Token: 0x04000DE7 RID: 3559
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DE8 RID: 3560
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DE9 RID: 3561
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DEA RID: 3562
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DEB RID: 3563
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DEC RID: 3564
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DED RID: 3565
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DEE RID: 3566
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DEF RID: 3567
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF0 RID: 3568
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF1 RID: 3569
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF2 RID: 3570
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF3 RID: 3571
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF4 RID: 3572
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF5 RID: 3573
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF6 RID: 3574
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF7 RID: 3575
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF8 RID: 3576
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DF9 RID: 3577
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFA RID: 3578
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000DFB RID: 3579
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFC RID: 3580
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFD RID: 3581
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFE RID: 3582
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DFF RID: 3583
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E00 RID: 3584
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E01 RID: 3585
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E02 RID: 3586
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E03 RID: 3587
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E04 RID: 3588
		private DockArrageTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000E05 RID: 3589
		private DockArrageTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000E06 RID: 3590
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E07 RID: 3591
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E08 RID: 3592
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E09 RID: 3593
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E0A RID: 3594
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E0B RID: 3595
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E0C RID: 3596
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E0D RID: 3597
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E0E RID: 3598
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E0F RID: 3599
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E10 RID: 3600
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E11 RID: 3601
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E12 RID: 3602
		internal Assembly <<EMPTY_NAME>>;

		// Token: 0x04000E13 RID: 3603
		internal long <<EMPTY_NAME>>;

		// Token: 0x04000E14 RID: 3604
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E15 RID: 3605
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E16 RID: 3606
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E17 RID: 3607
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E18 RID: 3608
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E19 RID: 3609
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1A RID: 3610
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1B RID: 3611
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1C RID: 3612
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1D RID: 3613
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1E RID: 3614
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E1F RID: 3615
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E20 RID: 3616
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E21 RID: 3617
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E22 RID: 3618
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E23 RID: 3619
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E24 RID: 3620
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E25 RID: 3621
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E26 RID: 3622
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E27 RID: 3623
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E28 RID: 3624
		internal MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04000E29 RID: 3625
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E2A RID: 3626
		private OleDbCommand <<EMPTY_NAME>>;

		// Token: 0x04000E2B RID: 3627
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E2C RID: 3628
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E2D RID: 3629
		internal decimal <<EMPTY_NAME>>;

		// Token: 0x04000E2E RID: 3630
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E2F RID: 3631
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E30 RID: 3632
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E31 RID: 3633
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E32 RID: 3634
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04000E33 RID: 3635
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E34 RID: 3636
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E35 RID: 3637
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E36 RID: 3638
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E37 RID: 3639
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E38 RID: 3640
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E39 RID: 3641
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E3A RID: 3642
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E3B RID: 3643
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E3C RID: 3644
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E3D RID: 3645
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04000E3E RID: 3646
		internal int <<EMPTY_NAME>>;

		// Token: 0x04000E3F RID: 3647
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E40 RID: 3648
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000E41 RID: 3649
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E42 RID: 3650
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E43 RID: 3651
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E44 RID: 3652
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000E45 RID: 3653
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E46 RID: 3654
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E47 RID: 3655
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000E48 RID: 3656
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E49 RID: 3657
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E4A RID: 3658
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04000E4B RID: 3659
		private string a;
	}
}
