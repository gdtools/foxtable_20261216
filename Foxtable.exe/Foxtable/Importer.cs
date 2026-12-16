using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 数据导入工具
	/// </summary>
	// Token: 0x0200034B RID: 843
	[o_00__("0684")]
	[ComVisible(true)]
	public class Importer
	{
		// Token: 0x060033BB RID: 13243 RVA: 0x0016167C File Offset: 0x0015F87C
		public Importer()
		{
			this.OoO_oOo.00o00o. = true;
		}

		/// <summary>
		/// 指定要导入的数据文件，含路径
		/// </summary>
		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x060033BC RID: 13244 RVA: 0x0016168B File Offset: 0x0015F88B
		// (set) Token: 0x060033BD RID: 13245 RVA: 0x00161693 File Offset: 0x0015F893
		public string SourcePath
		{
			get
			{
				return this.OOoO.0_OO0_.;
			}
			set
			{
				this.OOoO.0_OO0_. = value;
			}
		}

		/// <summary>
		/// 指定要导入的表的名称
		/// </summary>
		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x060033BE RID: 13246 RVA: 0x0016169C File Offset: 0x0015F89C
		// (set) Token: 0x060033BF RID: 13247 RVA: 0x001616A4 File Offset: 0x0015F8A4
		public string SourceTableName
		{
			get
			{
				return this.O_oo_._0O_O0.;
			}
			set
			{
				this.O_oo_._0O_O0. = value;
			}
		}

		/// <summary>
		/// 指定导入格
		/// </summary>
		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x060033C0 RID: 13248 RVA: 0x001616AD File Offset: 0x0015F8AD
		// (set) Token: 0x060033C1 RID: 13249 RVA: 0x001616B5 File Offset: 0x0015F8B5
		public string Format
		{
			get
			{
				return this.o__0_OOo.o.;
			}
			set
			{
				this.o__0_OOo.o. = value;
			}
		}

		/// <summary>
		/// 指定要导入的字段(列)，不同的字段，用逗号给开，如果不指定，则导入所有字段
		/// </summary>
		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x001616BE File Offset: 0x0015F8BE
		// (set) Token: 0x060033C3 RID: 13251 RVA: 0x001616C6 File Offset: 0x0015F8C6
		public string Fields
		{
			get
			{
				return this.o0O.oO.;
			}
			set
			{
				this.o0O.oO. = value;
			}
		}

		/// <summary>
		/// 如果要导入有密码的Access文件，可以通过此属性指定密码。
		/// </summary>
		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060033C4 RID: 13252 RVA: 0x001616CF File Offset: 0x0015F8CF
		// (set) Token: 0x060033C5 RID: 13253 RVA: 0x001616D7 File Offset: 0x0015F8D7
		public string PassWord
		{
			get
			{
				return this.o0.O0o0OO0_.;
			}
			set
			{
				this.o0.O0o0OO0_. = value;
			}
		}

		/// <summary>
		/// 指定导入条件
		/// </summary>
		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x001616E0 File Offset: 0x0015F8E0
		// (set) Token: 0x060033C7 RID: 13255 RVA: 0x001616E8 File Offset: 0x0015F8E8
		public string Filter
		{
			get
			{
				return this.O_ooO0o_.0oOo.;
			}
			set
			{
				this.O_ooO0o_.0oOo. = value;
			}
		}

		/// <summary>
		/// 指定导入后的表名
		/// </summary>
		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060033C8 RID: 13256 RVA: 0x001616F1 File Offset: 0x0015F8F1
		// (set) Token: 0x060033C9 RID: 13257 RVA: 0x001616F9 File Offset: 0x0015F8F9
		public string NewTableName
		{
			get
			{
				return this.O__Oo.o_oO_.;
			}
			set
			{
				this.O__Oo.o_oO_. = value;
			}
		}

		/// <summary>
		/// 指定导入后的表标题
		/// </summary>
		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060033CA RID: 13258 RVA: 0x00161702 File Offset: 0x0015F902
		// (set) Token: 0x060033CB RID: 13259 RVA: 0x0016170A File Offset: 0x0015F90A
		public string NewTableCaption
		{
			get
			{
				return this.OO.O0O0oooOo.;
			}
			set
			{
				this.OO.O0O0oooOo. = value;
			}
		}

		/// <summary>
		/// 如果导入的是文本文件，用此属性指定第一行是否是列名称
		/// </summary>
		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x00161713 File Offset: 0x0015F913
		// (set) Token: 0x060033CD RID: 13261 RVA: 0x0016171B File Offset: 0x0015F91B
		public bool Header
		{
			get
			{
				return this.OoO_oOo.00o00o.;
			}
			set
			{
				this.OoO_oOo.00o00o. = value;
			}
		}

		/// <summary>
		/// 导入
		/// </summary>
		// Token: 0x060033CE RID: 13262 RVA: 0x00161724 File Offset: 0x0015F924
		public bool Import()
		{
			int num;
			bool result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				OleDbCommand oleDbCommand = new OleDbCommand();
				IL_10:
				num2 = 3;
				string text = OO_00oOO.ProjectFile + ".bak";
				IL_23:
				num2 = 4;
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					goto IL_41;
				}
				IL_33:
				num2 = 5;
				OO_00oOO.FileSys.DeleteFile(text);
				IL_41:
				num2 = 6;
				OO_00oOO.FileSys.CopyFile(OO_00oOO.ProjectFile, text);
				IL_54:
				num2 = 7;
				if (!this.SourcePath.ToLower().EndsWith(".accdb") && !this.SourcePath.ToLower().EndsWith(".xlsx"))
				{
					goto IL_9E;
				}
				IL_84:
				num2 = 8;
				oleDbCommand.Connection = new OleDbConnection(OooOOoOOo.o_0_._Oo_0_.(OO_00oOO.ProjectFile));
				goto IL_AD;
				IL_9E:
				num2 = 10;
				oleDbCommand.Connection = O00O0_oo_.O_._0o_Oo0.();
				IL_AD:
				num2 = 11;
				if (Operators.CompareString(this.Fields, "", true) != 0)
				{
					goto IL_D1;
				}
				IL_C3:
				num2 = 12;
				this.Fields = "*";
				IL_D1:
				num2 = 13;
				if (Operators.CompareString(this.NewTableName, "", true) != 0)
				{
					goto IL_107;
				}
				IL_E7:
				num2 = 14;
				MessageBox.Show("请指定表名!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_FD:
				num2 = 15;
				result = true;
				goto IL_575;
				IL_107:
				num2 = 16;
				if (!O00O0_oo_.o0._OO.().Tables.Contains(this.NewTableName))
				{
					goto IL_151;
				}
				IL_121:
				num2 = 17;
				MessageBox.Show("已经存在同名表\"" + this.NewTableName + "\"！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_147:
				num2 = 18;
				result = false;
				goto IL_575;
				IL_151:
				num2 = 19;
				string format = this.Format;
				IL_15C:
				num2 = 21;
				if (Operators.CompareString(format, "", true) != 0 && Operators.CompareString(format, "access", true) != 0 && Operators.CompareString(format, "access2007", true) != 0 && Operators.CompareString(format, "access 2007", true) != 0)
				{
					goto IL_243;
				}
				IL_19E:
				num2 = 22;
				if (Operators.CompareString(this.PassWord, "", true) != 0)
				{
					goto IL_1F3;
				}
				IL_1B4:
				num2 = 23;
				string text2 = string.Concat(new string[]
				{
					"[;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_1F3:
				num2 = 25;
				text2 = string.Concat(new string[]
				{
					"[;DATABASE=",
					this.SourcePath,
					";PWD=",
					this.PassWord,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_243:
				num2 = 27;
				if (Operators.CompareString(format, "excel", true) != 0 && Operators.CompareString(format, "excel2007", true) != 0 && Operators.CompareString(format, "excel 2007", true) != 0)
				{
					goto IL_339;
				}
				IL_276:
				num2 = 28;
				if (this.SourceTableName.EndsWith("$", StringComparison.CurrentCultureIgnoreCase))
				{
					goto IL_2A5;
				}
				IL_28C:
				num2 = 29;
				this.SourceTableName += "$";
				IL_2A5:
				num2 = 30;
				if (this.Format.IndexOf("2007") <= 0)
				{
					goto IL_2FA;
				}
				IL_2BB:
				num2 = 31;
				text2 = string.Concat(new string[]
				{
					"[EXCEL 12.0;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_2FA:
				num2 = 33;
				text2 = string.Concat(new string[]
				{
					"[EXCEL 8.0;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_339:
				num2 = 35;
				if (Operators.CompareString(format, "dbase", true) != 0)
				{
					goto IL_38A;
				}
				IL_34B:
				num2 = 36;
				text2 = string.Concat(new string[]
				{
					"[dBASE IV;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_38A:
				num2 = 38;
				if (Operators.CompareString(format, "Fixed", true) != 0)
				{
					goto IL_457;
				}
				IL_39F:
				num2 = 39;
				if (this.SourceTableName.EndsWith("#txt", StringComparison.CurrentCultureIgnoreCase))
				{
					goto IL_3CE;
				}
				IL_3B5:
				num2 = 40;
				this.SourceTableName += "#txt";
				IL_3CE:
				num2 = 41;
				if (!this.Header)
				{
					goto IL_418;
				}
				IL_3D9:
				num2 = 42;
				text2 = string.Concat(new string[]
				{
					"[text;HDR=Yes;FMT=Fixed;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_418:
				num2 = 44;
				text2 = string.Concat(new string[]
				{
					"[text;HDR=No;FMT=Fixed;DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_457:
				num2 = 46;
				if (this.Format.IndexOf("Delimited", StringComparison.CurrentCultureIgnoreCase) < 0)
				{
					goto IL_545;
				}
				IL_471:
				num2 = 47;
				if (this.SourceTableName.EndsWith("#txt", StringComparison.CurrentCultureIgnoreCase))
				{
					goto IL_4A0;
				}
				IL_487:
				num2 = 48;
				this.SourceTableName += "#txt";
				IL_4A0:
				num2 = 49;
				if (!this.Header)
				{
					goto IL_4F8;
				}
				IL_4AB:
				num2 = 50;
				text2 = string.Concat(new string[]
				{
					"[text;HDR=Yes;FMT=",
					this.Format,
					";DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_4F8:
				num2 = 52;
				text2 = string.Concat(new string[]
				{
					"[text;HDR=No;FMT=",
					this.Format,
					";DATABASE=",
					this.SourcePath,
					"].[",
					this.SourceTableName,
					"]"
				});
				goto IL_54C;
				IL_545:
				num2 = 54;
				result = false;
				goto IL_575;
				IL_54C:
				num2 = 55;
				if (Operators.CompareString(text2, "", true) != 0)
				{
					goto IL_565;
				}
				IL_55E:
				num2 = 56;
				result = false;
				goto IL_575;
				IL_565:
				num2 = 57;
				result = this.OoO_oOo.00o00o.(oleDbCommand, text2, text);
				IL_575:
				goto IL_6AF;
				IL_57A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_670:
				goto IL_6A4;
				IL_672:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_682:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_672;
			}
			IL_6A4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6AF:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x060033CF RID: 13263 RVA: 0x00161E08 File Offset: 0x00160008
		private bool <<EMPTY_NAME>>(OleDbCommand A_0, string A_1, string A_2)
		{
			bool result;
			try
			{
				DataTable dataTable = new DataTable();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("", A_0.Connection);
				List<string> list = new List<string>();
				oleDbDataAdapter.SelectCommand.CommandText = "Select " + this.Fields + " From " + A_1;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				try
				{
					foreach (object obj in dataTable.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if (O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName) || dataColumn.AutoIncrement)
						{
							list.Add(dataColumn.ColumnName);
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
					foreach (string name in list)
					{
						dataTable.Columns.Remove(name);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				if (dataTable.Columns.Count > 253)
				{
					MessageBox.Show("不能导入超过253列的表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else
				{
					this.Fields = "";
					try
					{
						foreach (object obj2 in dataTable.Columns)
						{
							DataColumn dataColumn2 = (DataColumn)obj2;
							if (Operators.CompareString(this.Fields, "", true) > 0)
							{
								this.Fields += ",";
							}
							this.Fields = this.Fields + "[" + dataColumn2.ColumnName + "]";
						}
					}
					finally
					{
						IEnumerator enumerator3;
						if (enumerator3 is IDisposable)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
					A_0.CommandText = string.Concat(new string[]
					{
						"Select ",
						this.Fields,
						" Into [~TMPCLP",
						this.NewTableName,
						"] From ",
						A_1
					});
					if (Operators.CompareString(this.Filter, "", true) > 0)
					{
						A_0.CommandText = A_0.CommandText + " Where " + this.Filter;
					}
					A_0.Connection.Close();
					A_0.Connection.Open();
					A_0.ExecuteNonQuery();
					A_0.Connection.Close();
					if (!this.CreatePrimaryKey())
					{
						OO_00oOO.FileSys.DeleteFile(OO_00oOO.ProjectFile);
						OO_00oOO.FileSys.RenameFile(A_2, OO_00oOO.FileSys.GetName(OO_00oOO.ProjectFile));
						result = false;
					}
					else
					{
						this.OoO_oOo.00o00o.();
						Application.DoEvents();
						result = true;
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				A_0.Connection.Close();
				result = false;
			}
			return result;
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x00162120 File Offset: 0x00160320
		private bool CreatePrimaryKey()
		{
			Catalog catalog = new CatalogClass();
			Connection connection = new ConnectionClass();
			string text = "~TMPCLP" + this.NewTableName;
			string text2 = "__Identify";
			connection.ConnectionString = O00O0_oo_.O_._0o_Oo0.().ConnectionString;
			connection.Open("", "", "", -1);
			catalog.ActiveConnection = connection;
			Table table = catalog.Tables[text];
			try
			{
				table.Columns.Append("_Locked", ADOX.DataTypeEnum.adBoolean, 0);
				table.Columns.Append("_Identify", ADOX.DataTypeEnum.adInteger, 0);
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				connection.Close();
				catalog = null;
				return false;
			}
			ColumnClass columnClass = new ColumnClass();
			columnClass.ParentCatalog = catalog;
			columnClass.Type = ADOX.DataTypeEnum.adInteger;
			columnClass.Name = text2;
			columnClass.Properties["AutoIncrement"].Value = true;
			table.Columns.Append(columnClass, ADOX.DataTypeEnum.adInteger, 0);
			_Connection connection2 = connection;
			string commandText = string.Concat(new string[]
			{
				"update [",
				text,
				"] Set [_Identify] = [",
				text2,
				"]"
			});
			object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			connection2.Execute(commandText, out objectValue, -1);
			catalog.Tables[text].Columns.Delete(text2);
			Index index = new IndexClass();
			index.Name = "PrimaryKey";
			index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			_Connection connection3 = connection;
			string commandText2 = string.Concat(new string[]
			{
				"Delete * From [",
				o0oO0O0_0__.Oo_.O.(),
				"] Where [Table]  = '",
				text,
				"'"
			});
			objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
			connection3.Execute(commandText2, out objectValue, -1);
			connection.Close();
			catalog = null;
			O00O0_oo_.O_._0o_Oo0.().Open();
			OleDbCommand oleDbCommand = new OleDbCommand("Select Max([_Identify]) From [" + text + "]", O00O0_oo_.O_._0o_Oo0.());
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			int value;
			if (objectValue2 == DBNull.Value)
			{
				value = 1;
			}
			else
			{
				value = Conversions.ToInteger(objectValue2) + 1;
			}
			oleDbCommand.CommandText = string.Concat(new string[]
			{
				"Insert into [",
				o0oO0O0_0__.Oo_.O.(),
				"] ([Table],[Identify]) values ('",
				text,
				"',",
				Conversions.ToString(value),
				")"
			});
			oleDbCommand.ExecuteNonQuery();
			O00O0_oo_.O_._0o_Oo0.().Close();
			return true;
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x001623E0 File Offset: 0x001605E0
		private void <<EMPTY_NAME>>()
		{
			O00O0_oo_.O_._0o_Oo0.().Open();
			OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.DataTables, O00O0_oo_.o0._OO.(), "~TMPCLP" + this.NewTableName, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
			OO_00oOO.DataTables[this.NewTableName].Oo0O._.();
			if (Operators.CompareString(this.NewTableCaption, "", true) > 0)
			{
				OO_00oOO.DataTables[this.NewTableName].Caption = this.NewTableCaption;
			}
			O00O0_oo_.O_._0o_Oo0.().Close();
			OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[this.NewTableName]);
			Main.O0.oOO00..O.0o_Oo0__.(this.NewTableName, true, false);
			if (Operators.CompareString(this.NewTableCaption, "", true) > 0)
			{
				OO_00oOO.DataTables[this.NewTableName].o0O_oO0._.(false);
			}
		}

		// Token: 0x040014C2 RID: 5314
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C3 RID: 5315
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C4 RID: 5316
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C5 RID: 5317
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C6 RID: 5318
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C7 RID: 5319
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C8 RID: 5320
		private string <<EMPTY_NAME>>;

		// Token: 0x040014C9 RID: 5321
		private string <<EMPTY_NAME>>;

		// Token: 0x040014CA RID: 5322
		private bool <<EMPTY_NAME>>;
	}
}
