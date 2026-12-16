using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200027B RID: 635
	internal class OOoOO__0_O_0O
	{
		// Token: 0x06001E71 RID: 7793 RVA: 0x000C1E9C File Offset: 0x000C009C
		internal OOoOO__0_O_0O(OleDbConnection A_0, bool A_1, bool A_2)
		{
			this.O0._OO_0. = new CatalogClass();
			this.O0._OO_0. = new ConnectionClass();
			this.O0._OO_0. = A_1;
			this.O_O__O0o0.oO. = A_2;
			this.o.O0OoOOo. = A_0;
			this.O0._OO_0..ConnectionString = this.o.O0OoOOo..ConnectionString;
			this.O0._OO_0. = new OOO00_0(this);
			this.O0._OO_0. = new DataSet();
			this.o.O0OoOOo. = new DataTable();
			this.O_O__O0o0.oO. = new DataTable();
			this.o.O0OoOOo..TableName = "tblTables";
			this.O_O__O0o0.oO..TableName = "tblColumns";
			DataTable dataTable = this.o.O0OoOOo.;
			dataTable.Columns.Add("TableName", typeof(string));
			dataTable.Columns.Add("TableCaption", typeof(string));
			DataTable o_O__O0o0.oO. = this.O_O__O0o0.oO.;
			o_O__O0o0.oO..Columns.Add("TableName", typeof(string));
			o_O__O0o0.oO..Columns.Add("ColumnName", typeof(string));
			o_O__O0o0.oO..Columns.Add("DataType", typeof(ColumnDataTypeEnum));
			o_O__O0o0.oO..Columns.Add("MaxLength", typeof(int));
			o_O__O0o0.oO..Columns.Add("Caption", typeof(string));
			this.O0._OO_0..Tables.Add(this.O_O__O0o0.oO.);
			this.O0._OO_0..Tables.Add(this.o.O0OoOOo.);
			this.O0._OO_0..Relations.Add("Re1", this.o.O0OoOOo..Columns["TableName"], this.O_O__O0o0.oO..Columns["TableName"]);
			this.O_.0O0ooo_o.();
			if (A_2)
			{
				this.o.O0OoOOo. = "~TMPCLP";
			}
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000C2088 File Offset: 0x000C0288
		internal OOO00_0 <<EMPTY_NAME>>()
		{
			return this.O0._OO_0.;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000C2090 File Offset: 0x000C0290
		internal Catalog <<EMPTY_NAME>>()
		{
			return this.O0._OO_0.;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000C2098 File Offset: 0x000C0298
		internal Connection <<EMPTY_NAME>>()
		{
			return this.O0._OO_0.;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000C20A0 File Offset: 0x000C02A0
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				this.O0._OO_0..Open("", "", "", -1);
				this.O0._OO_0..ActiveConnection = this.O0._OO_0.;
				this.O_O__O0o0.oO..Clear();
				this.o.O0OoOOo..Rows.Clear();
				List<string> list = new List<string>();
				try
				{
					foreach (object obj in this.O0._OO_0..Tables)
					{
						Table table = (Table)obj;
						if (list.Contains(table.Name))
						{
							list.Remove(table.Name);
						}
						else
						{
							list.Add(table.Name);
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
					foreach (object obj2 in this.O0._OO_0..Tables)
					{
						Table table2 = (Table)obj2;
						if (list.Contains(table2.Name))
						{
							string text = table2.Name;
							if (Operators.CompareString(table2.Type, "TABLE", true) == 0)
							{
								if (this.O_O__O0o0.oO.)
								{
									if (O__OO0__O.O0O0.o_..Contains(text) || !text.StartsWith("~TMPCLP"))
									{
										continue;
									}
									text = text.Substring(7);
								}
								this.o.O0OoOOo..Rows.Add(new object[]
								{
									text
								});
								try
								{
									foreach (object obj3 in table2.Columns)
									{
										Column column = (Column)obj3;
										if (!O__OO0__O.oO0.o0O..Contains(column.Name))
										{
											this.O_O__O0o0.oO..Rows.Add(new object[]
											{
												text,
												column.Name,
												column.Type,
												column.DefinedSize
											});
										}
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
				this.o.O0OoOOo..AcceptChanges();
				this.O_O__O0o0.oO..AcceptChanges();
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.O0._OO_0..Close();
			}
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000C2378 File Offset: 0x000C0578
		internal int <<EMPTY_NAME>>(bool A_0 = true, bool A_1 = false)
		{
			if (A_0)
			{
				OO_00oOO.DataTables.Save();
			}
			this.O0._OO_0..Open("", "", "", -1);
			this.O0._OO_0..ActiveConnection = this.O0._OO_0.;
			int num2;
			foreach (DataRow dataRow in this.o.O0OoOOo..Select("", "", DataViewRowState.Added))
			{
				string text = Conversions.ToString(dataRow["TableName"]);
				string text2 = dataRow["TableCaption"].ToString();
				Table table = new TableClass();
				table.ParentCatalog = this.O0._OO_0.;
				Index index = new IndexClass();
				table.Name = this.o.O0OoOOo. + text;
				table.Columns.Append("_Identify", ADOX.DataTypeEnum.adInteger, 0);
				table.Columns.Append("_Locked", ADOX.DataTypeEnum.adBoolean, 0);
				table.Columns.Append("_SortKey", ADOX.DataTypeEnum.adNumeric, 0);
				Column column = table.Columns["_SortKey"];
				column.Precision = 28;
				column.NumericScale = 14;
				column.Attributes = ColumnAttributesEnum.adColNullable;
				if (!this.O_O__O0o0.oO.)
				{
					table.Columns["_Identify"].Properties["AutoIncrement"].Value = true;
				}
				if (this.O0._OO_0.)
				{
					table.Columns["_Locked"].Attributes = ColumnAttributesEnum.adColNullable;
				}
				if (this.O0._OO_0.)
				{
					index.Name = "PrimaryKey_" + text;
				}
				else
				{
					index.Name = "PrimaryKey";
				}
				index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				this.O0._OO_0..Tables.Append(table);
				int num = 1;
				do
				{
					if (this.O_O__O0o0.oO.)
					{
						_Connection o0._OO_0. = this.O0._OO_0.;
						string commandText = string.Concat(new string[]
						{
							"Insert into [",
							table.Name,
							"] ([_Identify],[_SortKey])  values(",
							Conversions.ToString(num),
							",",
							Conversions.ToString(num),
							")"
						});
						object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						o0._OO_0..Execute(commandText, out objectValue, -1);
					}
					else
					{
						_Connection o0._OO_0.2 = this.O0._OO_0.;
						string commandText2 = string.Concat(new string[]
						{
							"Insert into [",
							table.Name,
							"] ([_SortKey])  values(",
							Conversions.ToString(num),
							")"
						});
						object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						o0._OO_0.2.Execute(commandText2, out objectValue, -1);
					}
					num++;
				}
				while (num <= 10);
				if (this.O_O__O0o0.oO.)
				{
					_Connection o0._OO_0.3 = this.O0._OO_0.;
					string commandText3 = string.Concat(new string[]
					{
						"Delete * From [",
						o0oO0O0_0__.Oo_.O.(),
						"] Where [Table]  = '",
						table.Name,
						"'"
					});
					object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					o0._OO_0.3.Execute(commandText3, out objectValue, -1);
					_Connection o0._OO_0.4 = this.O0._OO_0.;
					string commandText4 = string.Concat(new string[]
					{
						"Insert into [",
						o0oO0O0_0__.Oo_.O.(),
						"] ([Table],[Identify]) values ('",
						table.Name,
						"', 11)"
					});
					objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					o0._OO_0.4.Execute(commandText4, out objectValue, -1);
				}
				if (Operators.CompareString(text2, "", true) > 0)
				{
					_Connection o0._OO_0.5 = this.O0._OO_0.;
					string commandText5 = string.Concat(new string[]
					{
						"Delete * From [",
						o0oO0O0_0__.O.__o__oOo.(),
						"] Where [Table]  = '",
						text,
						"'"
					});
					object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					o0._OO_0.5.Execute(commandText5, out objectValue, -1);
					_Connection o0._OO_0.6 = this.O0._OO_0.;
					string commandText6 = string.Concat(new string[]
					{
						"Insert into [",
						o0oO0O0_0__.O.__o__oOo.(),
						"] ([Table],[Column],[Code],[Config]) Values('",
						text,
						"','', '','Caption\v",
						text2,
						"')"
					});
					objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					o0._OO_0.6.Execute(commandText6, out objectValue, -1);
				}
				num2++;
			}
			if (!this.O0._OO_0.)
			{
				try
				{
					foreach (object obj in this.o.O0OoOOo..Rows)
					{
						DataRow dataRow2 = (DataRow)obj;
						if (!(dataRow2.RowState == DataRowState.Added | dataRow2.RowState == DataRowState.Deleted) && Operators.CompareString(Conversions.ToString(dataRow2["TableName", DataRowVersion.Original]), Conversions.ToString(dataRow2["TableName", DataRowVersion.Current]), true) != 0)
						{
							this.O0._OO_0..Tables[this.o.O0OoOOo. + Conversions.ToString(dataRow2["TableName", DataRowVersion.Original])].Name = this.o.O0OoOOo. + Conversions.ToString(dataRow2["TableName", DataRowVersion.Current]);
							num2++;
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
			foreach (DataRow dataRow3 in this.O_O__O0o0.oO..Select("", "", DataViewRowState.Added))
			{
				Column column2 = new ColumnClass();
				ADOX.DataTypeEnum dataTypeEnum = (ADOX.DataTypeEnum)Conversions.ToInteger(dataRow3["DataType"]);
				if (dataTypeEnum == ADOX.DataTypeEnum.adDate && this.O0._OO_0.)
				{
					dataTypeEnum = ADOX.DataTypeEnum.adDBTimeStamp;
				}
				if (dataTypeEnum == ADOX.DataTypeEnum.adBigInt && !this.O0._OO_0.)
				{
					dataTypeEnum = ADOX.DataTypeEnum.adInteger;
				}
				column2.Name = Conversions.ToString(dataRow3["ColumnName"]);
				column2.Type = dataTypeEnum;
				if (column2.Type == ADOX.DataTypeEnum.adVarWChar)
				{
					column2.DefinedSize = Conversions.ToInteger(dataRow3["MaxLength"]);
				}
				if (column2.Type == ADOX.DataTypeEnum.adNumeric)
				{
					column2.Precision = 28;
					column2.NumericScale = 4;
				}
				if (column2.Type != ADOX.DataTypeEnum.adBoolean || this.O0._OO_0.)
				{
					column2.Attributes = ColumnAttributesEnum.adColNullable;
				}
				this.O0._OO_0..Tables[this.o.O0OoOOo. + Conversions.ToString(dataRow3["TableName"])].Columns.Append(column2, ADOX.DataTypeEnum.adVarWChar, 0);
				if (dataTypeEnum == ADOX.DataTypeEnum.adBoolean)
				{
					if (this.O0._OO_0.)
					{
						_Connection o0._OO_0.7 = this.O0._OO_0.;
						string commandText7 = string.Concat(new string[]
						{
							"update [",
							this.o.O0OoOOo.,
							Conversions.ToString(dataRow3["TableName"]),
							"] Set [",
							column2.Name,
							"] = 0"
						});
						object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						o0._OO_0.7.Execute(commandText7, out objectValue, -1);
					}
					else
					{
						_Connection o0._OO_0.8 = this.O0._OO_0.;
						string commandText8 = string.Concat(new string[]
						{
							"update [",
							this.o.O0OoOOo.,
							Conversions.ToString(dataRow3["TableName"]),
							"] Set [",
							column2.Name,
							"] = False"
						});
						object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						o0._OO_0.8.Execute(commandText8, out objectValue, -1);
					}
				}
				num2++;
			}
			if (!this.O0._OO_0.)
			{
				try
				{
					foreach (object obj2 in this.O_O__O0o0.oO..Rows)
					{
						DataRow dataRow4 = (DataRow)obj2;
						if (dataRow4.RowState == DataRowState.Modified && Operators.CompareString(Conversions.ToString(dataRow4["ColumnName", DataRowVersion.Original]), Conversions.ToString(dataRow4["ColumnName", DataRowVersion.Current]), true) != 0)
						{
							this.O0._OO_0..Tables[this.o.O0OoOOo. + Conversions.ToString(dataRow4["TableName"])].Columns[Conversions.ToString(dataRow4["ColumnName", DataRowVersion.Original])].Name = Conversions.ToString(dataRow4["ColumnName", DataRowVersion.Current]);
							num2++;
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
			foreach (DataRow dataRow5 in this.O_O__O0o0.oO..Select("", "", DataViewRowState.Deleted))
			{
				this.O0._OO_0..Tables[this.o.O0OoOOo. + Conversions.ToString(dataRow5["TableName", DataRowVersion.Original])].Columns.Delete(Conversions.ToString(dataRow5["ColumnName", DataRowVersion.Original]));
				num2++;
			}
			foreach (DataRow dataRow6 in this.o.O0OoOOo..Select("", "", DataViewRowState.Deleted))
			{
				this.O0._OO_0..Tables.Delete(this.o.O0OoOOo. + Conversions.ToString(dataRow6["TableName", DataRowVersion.Original]));
				num2++;
			}
			this.O0._OO_0..Close();
			OleDbCommand oleDbCommand = new OleDbCommand();
			oleDbCommand.Connection = this.o.O0OoOOo.;
			this.o.O0OoOOo..Open();
			try
			{
				try
				{
					foreach (object obj3 in this.O_O__O0o0.oO..Rows)
					{
						DataRow dataRow7 = (DataRow)obj3;
						if (dataRow7.RowState == DataRowState.Modified)
						{
							if (Conversions.ToInteger(dataRow7["DataType", DataRowVersion.Original]) != Conversions.ToInteger(dataRow7["DataType", DataRowVersion.Current]))
							{
								oleDbCommand.CommandText = string.Concat(new string[]
								{
									"Alter Table [",
									this.o.O0OoOOo.,
									Conversions.ToString(dataRow7["TableName"]),
									"] ALTER COLUMN [",
									Conversions.ToString(dataRow7["ColumnName"]),
									"] "
								});
								if (this.O0._OO_0.)
								{
									ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow7["DataType", DataRowVersion.Current]);
									if (columnDataTypeEnum <= ColumnDataTypeEnum.Long)
									{
										switch (columnDataTypeEnum)
										{
										case ColumnDataTypeEnum.Short:
											oleDbCommand.CommandText += " smallint";
											break;
										case ColumnDataTypeEnum.Integer:
											oleDbCommand.CommandText += " int";
											break;
										case ColumnDataTypeEnum.Single:
											oleDbCommand.CommandText += " real";
											break;
										case ColumnDataTypeEnum.Double:
											oleDbCommand.CommandText += " float";
											break;
										case (ColumnDataTypeEnum)6:
										case (ColumnDataTypeEnum)8:
										case (ColumnDataTypeEnum)9:
										case (ColumnDataTypeEnum)10:
											break;
										case ColumnDataTypeEnum.DateTime:
											oleDbCommand.CommandText += " datetime";
											break;
										case ColumnDataTypeEnum.Boolean:
											oleDbCommand.CommandText += " bit";
											break;
										default:
											if (columnDataTypeEnum != ColumnDataTypeEnum.Byte)
											{
												if (columnDataTypeEnum == ColumnDataTypeEnum.Long)
												{
													oleDbCommand.CommandText += " bigint";
												}
											}
											else
											{
												oleDbCommand.CommandText += " tinyint";
											}
											break;
										}
									}
									else if (columnDataTypeEnum != ColumnDataTypeEnum.Decimal)
									{
										if (columnDataTypeEnum != ColumnDataTypeEnum.String)
										{
											if (columnDataTypeEnum == ColumnDataTypeEnum.Text)
											{
												oleDbCommand.CommandText += " ntext";
											}
										}
										else
										{
											oleDbCommand.CommandText = oleDbCommand.CommandText + " nvarchar(" + Conversions.ToString(Conversions.ToInteger(dataRow7["Maxlength"])) + ")";
										}
									}
									else
									{
										int value = 4;
										try
										{
											foreach (DataTable dataTable in OO_00oOO.DataTables)
											{
												if (dataTable.frd_Connection == this.o.O0OoOOo. && Operators.CompareString(dataTable.o_oO._., Conversions.ToString(dataRow7["TableName"]), true) == 0 && dataTable.DataCols.Contains(Conversions.ToString(dataRow7["ColumnName"])))
												{
													value = dataTable.DataCols[Conversions.ToString(dataRow7["ColumnName"])].Decimals;
													break;
												}
											}
										}
										finally
										{
											IEnumerator<DataTable> enumerator4;
											if (enumerator4 != null)
											{
												enumerator4.Dispose();
											}
										}
										oleDbCommand.CommandText = oleDbCommand.CommandText + " numeric(28," + Conversions.ToString(value) + ")";
									}
								}
								else
								{
									ColumnDataTypeEnum columnDataTypeEnum2 = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow7["DataType", DataRowVersion.Current]);
									if (columnDataTypeEnum2 <= ColumnDataTypeEnum.Long)
									{
										switch (columnDataTypeEnum2)
										{
										case ColumnDataTypeEnum.Short:
											oleDbCommand.CommandText += " SMALLINT";
											break;
										case ColumnDataTypeEnum.Integer:
											oleDbCommand.CommandText += " INTEGER";
											break;
										case ColumnDataTypeEnum.Single:
											oleDbCommand.CommandText += " SINGLE";
											break;
										case ColumnDataTypeEnum.Double:
											oleDbCommand.CommandText += " DOUBLE";
											break;
										case (ColumnDataTypeEnum)6:
										case (ColumnDataTypeEnum)8:
										case (ColumnDataTypeEnum)9:
										case (ColumnDataTypeEnum)10:
											break;
										case ColumnDataTypeEnum.DateTime:
											oleDbCommand.CommandText += " DATETIME";
											break;
										case ColumnDataTypeEnum.Boolean:
											oleDbCommand.CommandText += " BIT";
											break;
										default:
											if (columnDataTypeEnum2 != ColumnDataTypeEnum.Byte)
											{
												if (columnDataTypeEnum2 == ColumnDataTypeEnum.Long)
												{
													continue;
												}
											}
											else
											{
												oleDbCommand.CommandText += " TINYINT";
											}
											break;
										}
									}
									else if (columnDataTypeEnum2 != ColumnDataTypeEnum.Decimal)
									{
										if (columnDataTypeEnum2 != ColumnDataTypeEnum.String)
										{
											if (columnDataTypeEnum2 == ColumnDataTypeEnum.Text)
											{
												oleDbCommand.CommandText += " TEXT";
											}
										}
										else
										{
											oleDbCommand.CommandText = oleDbCommand.CommandText + " TEXT(" + Conversions.ToString(Conversions.ToInteger(dataRow7["Maxlength"])) + ")";
										}
									}
									else
									{
										int value2 = 4;
										try
										{
											foreach (DataTable dataTable2 in OO_00oOO.DataTables)
											{
												if (dataTable2.frd_Connection == this.o.O0OoOOo. && ((!this.O_O__O0o0.oO. && Operators.CompareString(dataTable2.o_oO._., Conversions.ToString(dataRow7["TableName"]), true) == 0) || (this.O_O__O0o0.oO. && Operators.CompareString(dataTable2.Name, Conversions.ToString(dataRow7["TableName"]), true) == 0)) && dataTable2.DataCols.Contains(Conversions.ToString(dataRow7["ColumnName"])))
												{
													value2 = dataTable2.DataCols[Conversions.ToString(dataRow7["ColumnName"])].Decimals;
													break;
												}
											}
										}
										finally
										{
											IEnumerator<DataTable> enumerator5;
											if (enumerator5 != null)
											{
												enumerator5.Dispose();
											}
										}
										oleDbCommand.CommandText = oleDbCommand.CommandText + " DECIMAL(28," + Conversions.ToString(value2) + ")";
									}
								}
								try
								{
									oleDbCommand.ExecuteNonQuery();
									num2++;
									continue;
								}
								catch (Exception a_)
								{
									O0_0_O__.o0OOo__._o.(a_, "");
									MessageBox.Show("修改[" + Conversions.ToString(dataRow7["ColumnName"]) + "]的列类型失败，现有数据可能无法转换为新的类型！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									continue;
								}
							}
							if (Conversions.ToInteger(dataRow7["Maxlength", DataRowVersion.Current]) != Conversions.ToInteger(dataRow7["Maxlength", DataRowVersion.Original]) && Conversions.ToInteger(dataRow7["DataType"]) == 202)
							{
								if (this.O0._OO_0.)
								{
									oleDbCommand.CommandText = string.Concat(new string[]
									{
										"Alter Table [",
										this.o.O0OoOOo.,
										Conversions.ToString(dataRow7["TableName"]),
										"] ALTER COLUMN [",
										Conversions.ToString(dataRow7["ColumnName"]),
										"] nvarchar(",
										Conversions.ToString(Conversions.ToInteger(dataRow7["Maxlength"])),
										")"
									});
								}
								else
								{
									oleDbCommand.CommandText = string.Concat(new string[]
									{
										"Alter Table [",
										this.o.O0OoOOo.,
										Conversions.ToString(dataRow7["TableName"]),
										"] ALTER COLUMN [",
										Conversions.ToString(dataRow7["ColumnName"]),
										"] Text(",
										Conversions.ToString(Conversions.ToInteger(dataRow7["Maxlength"])),
										")"
									});
								}
								try
								{
									oleDbCommand.ExecuteNonQuery();
									num2++;
								}
								catch (Exception a_2)
								{
									O0_0_O__.o0OOo__._o.(a_2, "");
									MessageBox.Show("修改[" + Conversions.ToString(dataRow7["ColumnName"]) + "]的长度失败，所设置的大小可能无法容纳现有数据！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								}
							}
						}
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
			}
			catch (Exception a_3)
			{
				O0_0_O__.o0OOo__._o.(a_3, "");
			}
			finally
			{
				if (this.o.O0OoOOo..State == ConnectionState.Open)
				{
					this.o.O0OoOOo..Close();
				}
			}
			this.O_.oO0_0oOOOOO.(A_1);
			this.O_O__O0o0.oO..Rows.Clear();
			this.o.O0OoOOo..Rows.Clear();
			this.O_.0O0ooo_o.();
			if (O00O0_oo_.O_._0o_Oo0.() != null && O00O0_oo_.O_._0o_Oo0.().Tables.Contains(o0oO0O0_0__.O.__o__oOo.()))
			{
				O__OO0__O.O.__.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()]);
			}
			return num2;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000C363C File Offset: 0x000C183C
		private void <<EMPTY_NAME>>(bool A_0)
		{
			OleDbConnection oleDbConnection;
			if (!A_0)
			{
				oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
			}
			else
			{
				oleDbConnection = this.o.O0OoOOo.;
			}
			if (O00O0_oo_.O_._0o_Oo0.() != null)
			{
				oleDbConnection.Open();
				try
				{
					foreach (object obj in this.O_O__O0o0.oO..Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow.RowState != DataRowState.Deleted && !dataRow.IsNull("Caption") && Operators.CompareString(Conversions.ToString(dataRow["Caption"]), "", true) > 0)
						{
							string text = "Caption\v" + Conversions.ToString(dataRow["Caption"]);
							new OleDbCommand
							{
								Connection = oleDbConnection,
								CommandText = string.Concat(new string[]
								{
									"Insert Into [",
									o0oO0O0_0__.O.__o__oOo.(),
									"] ([Table],[Column],[Config]) Values('",
									Conversions.ToString(dataRow["TableName"]),
									"','",
									Conversions.ToString(dataRow["ColumnName"]),
									"','",
									text,
									"')"
								})
							}.ExecuteNonQuery();
							dataRow["Caption"] = DBNull.Value;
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
				oleDbConnection.Close();
			}
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000C37BC File Offset: 0x000C19BC
		internal void <<EMPTY_NAME>>()
		{
			this.O_O__O0o0.oO..Rows.Clear();
			this.o.O0OoOOo..Rows.Clear();
			this.O_.0O0ooo_o.();
		}

		// Token: 0x04000CBF RID: 3263
		private OOO00_0 <<EMPTY_NAME>>;

		// Token: 0x04000CC0 RID: 3264
		private Catalog <<EMPTY_NAME>>;

		// Token: 0x04000CC1 RID: 3265
		private Connection <<EMPTY_NAME>>;

		// Token: 0x04000CC2 RID: 3266
		private DataSet <<EMPTY_NAME>>;

		// Token: 0x04000CC3 RID: 3267
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CC4 RID: 3268
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CC5 RID: 3269
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CC6 RID: 3270
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x04000CC7 RID: 3271
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x04000CC8 RID: 3272
		private OleDbConnection <<EMPTY_NAME>>;
	}
}
