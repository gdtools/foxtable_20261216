using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using ADODB;
using ADOX;
using Foxtable.My;
using Foxtable.Word;
using Foxtable.XLS;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000456 RID: 1110
	[StandardModule]
	internal sealed class OooOOo
	{
		// Token: 0x06004AA9 RID: 19113 RVA: 0x002146DC File Offset: 0x002128DC
		static OooOOo()
		{
			// Note: this type is marked as 'beforefieldinit'.
			int a_ = 3;
			OooOOo.O_o0._0_00. = "";
			OooOOo.OOo0Ooo__o_.oO. = oo0_0OO00O.b("\ude9e토펢즤캦쪨쪪\ud9ac욮\udeb0\uddb2", a_);
			OooOOo.O_oOO.0. = "";
			OooOOo.oO_0oo.oo_. = oo0_0OO00O.b("춞\udba2\udda4캦ﲪ窱覰ﾲ蚴쾸设菀뇂裄鋆蓈裊琉뿎闐꧒꿔跖飘裚蓜蟞郠髢蟤뷦藨駪黬훮\udaf0蓲죴", a_);
			OooOOo.oOOO.__oOOo__o. = "";
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x00214738 File Offset: 0x00212938
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 4;
			if (Operators.CompareString(OooOOo.O_oOO.0., "", true) == 0)
			{
				OooOOo.O_oOO.0. = oo0_0OO00O.b("얟첡閣슥얧즩ﶫﲭ풱ﲳ킵\ud8bb놿ꇁ釃菅뫇诉", a_);
			}
			return OooOOo.O_oOO.0.;
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x00214778 File Offset: 0x00212978
		private static string <<EMPTY_NAME>>()
		{
			int a_ = 10;
			return oo0_0OO00O.b("쒥ﲫ펯쎱ﺵ\udcb7ힹﾽ낿듁苃ﻅ곇鏉꓋ﻍꗏ鏓黕냗뛙뫛ꇟ훡鏣퓥꟧菩臫곭ꋯ鯱郳ꗵ듷迹쳻觽㟿丁欃㌅焇刉嬋㬍儏⼑⤓", a_);
		}

		// Token: 0x06004AAC RID: 19116 RVA: 0x0021479C File Offset: 0x0021299C
		private static void <<EMPTY_NAME>>(OleDbConnection A_0, DataSet A_1, DataTableCollection A_2, UserInfo A_3, Assembly A_4, DataSet A_5)
		{
			int a_ = 2;
			A_0.Open();
			DataRow[] array = A_0.GetSchema(oo0_0OO00O.b("쪝솟삡좣쎥\udba7", a_)).Select(oo0_0OO00O.b("얝讵龷ﶻﲽ貿蟁", a_));
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					string text = Conversions.ToString(array[i][oo0_0OO00O.b("쪝", a_)]);
					if (!O__OO0__O.O0O0.o_..Contains(text))
					{
						OooOOo.o_o_.O_.(A_0, A_2, A_1, text, false, A_3, A_4, A_5, true);
					}
				}
				A_0.Close();
			}
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x00214830 File Offset: 0x00212A30
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0, DataTableCollection A_1, DataSet A_2, string A_3, bool A_4, UserInfo A_5, Assembly A_6, DataSet A_7, bool A_8 = true)
		{
			int a_ = 0;
			BeforeLoadInnerTableEventArgs beforeLoadInnerTableEventArgs = new BeforeLoadInnerTableEventArgs(A_3, oo0_0OO00O.b("벛뒝肟", a_), "", A_5);
			O00O0_oo_.OOoo0_00.O0o_O.(A_6, oo0_0OO00O.b("\ude9bﮝ욟춡횣쎥얩춫쪭羚\udcb1\udab3펵쪷\uddbb\udcbd겿ꟁ", a_), new object[]
			{
				beforeLoadInnerTableEventArgs
			}, true, oo0_0OO00O.b("烫", a_), true);
			if (!beforeLoadInnerTableEventArgs.Cancel || !A_8)
			{
				string text;
				if (Operators.CompareString(beforeLoadInnerTableEventArgs.SelectString, "", true) > 0)
				{
					text = beforeLoadInnerTableEventArgs.SelectString;
				}
				else
				{
					if (Operators.CompareString(beforeLoadInnerTableEventArgs.Fields.Trim(), oo0_0OO00O.b("벛뒝肟", a_), true) != 0)
					{
						beforeLoadInnerTableEventArgs.Fields = ShareLibriay.ReplaceIgnoreCase(beforeLoadInnerTableEventArgs.Fields, oo0_0OO00O.b("쎛힝쒟잡쪣튥솧첩햫", a_), "");
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("잛쎝", a_), "");
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("낛늝", a_), oo0_0OO00O.b("낛", a_));
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("낛늝", a_), oo0_0OO00O.b("낛", a_));
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Trim(new char[]
						{
							','
						});
						beforeLoadInnerTableEventArgs.Fields = oo0_0OO00O.b("잛솝욡솣좥\udca7쎩쪫힭麱", a_) + beforeLoadInnerTableEventArgs.Fields;
					}
					text = string.Concat(new string[]
					{
						oo0_0OO00O.b("쾛ﮝ첟잡잣튥袧", a_),
						beforeLoadInnerTableEventArgs.Fields,
						oo0_0OO00O.b("벛\ud89d튟춡즣蚥", a_),
						A_3,
						oo0_0OO00O.b("솛", a_)
					});
					if (Operators.CompareString(beforeLoadInnerTableEventArgs.Filter, "", true) > 0)
					{
						text = text + oo0_0OO00O.b("벛증좟잡횣쎥袧", a_) + beforeLoadInnerTableEventArgs.Filter;
					}
				}
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, A_0);
				DataTable dataTable = new DataTable();
				if (A_3.StartsWith(oo0_0OO00O.b("쪝", a_)))
				{
					dataTable.TableName = A_3.Substring(7);
				}
				else
				{
					dataTable.TableName = A_3;
				}
				if (!dataTable.TableName.StartsWith(oo0_0OO00O.b("펟ﶡ", a_), StringComparison.CurrentCultureIgnoreCase) && !dataTable.TableName.StartsWith(oo0_0OO00O.b("쎛", a_)) && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
				{
					Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace(oo0_0OO00O.b("꺝\udd9f", a_), dataTable.TableName));
					Application.DoEvents();
				}
				oleDbDataAdapter.FillLoadOption = LoadOption.PreserveChanges;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				oleDbDataAdapter.Fill(dataTable);
				dataTable.Columns[oo0_0OO00O.b("쎛힝쒟잡쪣튥솧첩햫", a_)].AutoIncrement = true;
				dataTable.Columns[oo0_0OO00O.b("쎛힝쒟잡쪣튥솧첩햫", a_)].AutoIncrementStep = 1L;
				dataTable.Columns[oo0_0OO00O.b("쎛힝쒟잡쪣튥솧첩햫", a_)].AutoIncrementSeed = 1L;
				if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 0)
				{
					dataTable.Columns[oo0_0OO00O.b("쎛힝쒟잡쪣튥솧첩햫", a_)].AutoIncrementSeed = (long)(Conversions.ToInteger(dataTable.Compute(oo0_0OO00O.b("톛ﾝ\ud89f誡ﾣ殮캩즫삭쒯\udbb1튳쾵鎹", a_), "")) + 1);
				}
				A_2.Tables.Add(dataTable);
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				A_1.oO._Oo.(new DataTable(dataTable, oleDbDataAdapter, A_0, A_3, A_7));
				if (A_4)
				{
					new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), dataTable);
				}
			}
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x00214BF4 File Offset: 0x00212DF4
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 7;
			bool flag;
			do
			{
				flag = false;
				try
				{
					foreach (object obj in Application.OpenForms)
					{
						Form form = (Form)obj;
						if (form is ef)
						{
							flag = true;
							form.Close();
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
			}
			while (flag);
			Application.DoEvents();
			OleDbConnection oleDbConnection = new OleDbConnection();
			DataSet dataSet = new DataSet();
			DataSet dataSet2 = new DataSet();
			Dictionary<string, OOOoO__0_o0> a_2 = new Dictionary<string, OOOoO__0_o0>();
			DataTableCollection dataTableCollection = new DataTableCollection();
			Dictionary<string, OleDbConnection> dictionary = new Dictionary<string, OleDbConnection>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, OO00OOO> dictionary2 = new Dictionary<string, OO00OOO>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, OoOO00> dictionary3 = new Dictionary<string, OoOO00>(StringComparer.OrdinalIgnoreCase);
			ProjectProperty projectProperty = new ProjectProperty();
			Assembly assembly = null;
			UserInfo userInfo = null;
			bool flag2 = false;
			bool flag3 = false;
			OO_00oOO.FileSys.GetParentPath(A_0);
			Main.oooO.0o_o0o0O0.(OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("ﾢ캦잨", a_));
			bool result;
			if (!A_0.EndsWith(oo0_0OO00O.b("趢좦톨쾪쾬", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				MessageBox.Show(oo0_0OO00O.b("껬堤꧷귳绽蓼迚뫫㏀쀠嗌㫙䧰쀿", a_), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				try
				{
					oleDbConnection.ConnectionString = OooOOoOOo.o00OOO0.o_.(A_0);
					oleDbConnection.Open();
					double num;
					double num2;
					try
					{
						foreach (string text in O__OO0__O.O0O0.o_.)
						{
							if (Operators.CompareString(text, o0oO0O0_0__.Oo_.O.(), true) != 0)
							{
								OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("삤쮦첨좪\ud9ac辮鮰鎲얶횸횺鶼", a_) + text + oo0_0OO00O.b("ﺢ", a_), oleDbConnection);
								DataTable dataTable = new DataTable();
								dataTable.TableName = text;
								dataTable.ExtendedProperties.Add(oo0_0OO00O.b("쒤펦좨즬캮솰잲킴얶", a_), oleDbDataAdapter);
								dataSet2.Tables.Add(dataTable);
								oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
								oleDbDataAdapter.Fill(dataTable);
								O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
								if (Operators.CompareString(text, o0oO0O0_0__.o0oooO.Oo.(), true) == 0)
								{
									dataTable.Columns[oo0_0OO00O.b("쪢솤", a_)].AutoIncrement = true;
									dataTable.Columns[oo0_0OO00O.b("쪢솤", a_)].AutoIncrementStep = 1L;
									if (dataTable.Rows.Count > 0)
									{
										dataTable.Columns[oo0_0OO00O.b("쪢솤", a_)].AutoIncrementSeed = Conversions.ToLong(dataTable.Compute(oo0_0OO00O.b("쒤\udfa6膨슪즬蚮", a_), "")) + 1L;
									}
								}
								if (Operators.CompareString(text, o0oO0O0_0__.O_Ooo_0.OOooO.(), true) == 0)
								{
									if (Operators.CompareString(O00O0_oo_.O00O0O_0.0_oo., A_0, true) == 0 || OooOOo.O_Ooo0_.00_.)
									{
										OooOOo.O__o.OO0OO_o.(dataSet2);
										OooOOo.O_Ooo0_.00_. = false;
									}
									DataRow dataRow;
									if (Control.ModifierKeys != System.Windows.Forms.Keys.Control)
									{
										dataRow = dataTable.Rows.Find(new object[]
										{
											oo0_0OO00O.b("횤슦\udba8", a_),
											oooOo.o0_0_o00._.
										});
										if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString(), oo0_0OO00O.b("銢", a_), true) == 0)
										{
											flag2 = true;
										}
									}
									dataRow = dataTable.Rows.Find(new object[]
									{
										oo0_0OO00O.b("첤쮦첨ﶪ첬쎮\ud8b0ힲ", a_),
										oooOo.OO__.o0_OO.
									});
									if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)) && Operators.CompareString(o_0_oOO__.oO._0o_O0oOo.(O00O0_oo_.oO_0_O.0OoOo.(dataSet2).Substring(0, 4)), dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString(), true) != 0)
									{
										MessageBox.Show(OooOOo.O0.o_O.(), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
										return false;
									}
									dataRow = dataTable.Rows.Find(new object[]
									{
										oo0_0OO00O.b("첤쮦첨ﶪ좬\uddae얰\udab2\udab4\ud9b6", a_),
										oooOo.oOo__.oOo.
									});
									if (dataRow != null)
									{
										num = Conversions.ToDouble(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
										if (Conversions.ToDouble(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]) > 81.0)
										{
											MessageBox.Show(OooOOo.o0._0o.(), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
											return false;
										}
									}
									if (dataRow != null)
									{
										num2 = Conversions.ToDouble(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
										if (num2 < 55.0)
										{
											OO_00oOO.FileSys.CopyFile(A_0, A_0 + oo0_0OO00O.b("趢쪤쮦춨", a_), true);
											OooOOo.Oo00o_.0.(A_0);
											dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = 81.0;
											OooOOoOOo.oO.Oo_OO.(dataRow);
											oleDbConnection.Close();
											oleDbConnection.Open();
										}
									}
									if (dataRow != null && num2 < 6.0)
									{
										OleDbCommand oleDbCommand = new OleDbCommand();
										oleDbCommand.Connection = oleDbConnection;
										oleDbCommand.CommandText = oo0_0OO00O.b("즤펦첨\ud9aa趬ﮮ킰톲\ud9b4튶馸", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("ﺢ薤춨쾪趬\udeb0\udfb2살\udab6ힸ鮺쾾뗀ꯂ飄鷈껊뗌믎", a_);
										oleDbCommand.ExecuteNonQuery();
										oleDbCommand.CommandText = oo0_0OO00O.b("햤쎦좨\udfaa좬辮", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("ﺢ薤첨\udfaa趬솰잲\uddb4馸蚺鶼闀ꋂꟄꯆ곈雊", a_);
										oleDbCommand.ExecuteNonQuery();
										oleDbCommand.CommandText = oo0_0OO00O.b("즤펦첨\ud9aa趬ﮮ킰톲\ud9b4튶馸", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("ﺢ薤춨쾪趬\udeb0\udfb2살\udab6ힸ鮺첾돀럂飄胈藊駌諎雐雒蟔", a_);
										oleDbCommand.ExecuteNonQuery();
										dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = 81.0;
										OooOOoOOo.oO.Oo_OO.(dataRow);
									}
									OooOOo.oO._o0__O0O_OO. = false;
									if (dataRow != null && num2 < 13.0)
									{
										OooOOo.oO._o0__O0O_OO. = true;
										dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = 81.0;
										OooOOoOOo.oO.Oo_OO.(dataRow);
									}
									string text2 = OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("ﾢ캦잨", a_) + OooOOo.ooo_O.0.(A_0) + oo0_0OO00O.b("趢튦쮨잪쒬첮龰ힲ\ud9b4\udbb6", a_);
									dataRow = dataTable.Rows.Find(new object[]
									{
										oo0_0OO00O.b("힤좦쎨캪캬\udbae솲\udab4잶\udcb8즺즼욾", a_),
										oooOo.oO_.O000o_o.
									});
									if ((dataRow == null && Operators.CompareString(A_0, O00O0_oo_.O00O0O_0.0_oo., true) != 0) & !OooOOo.O_0_.0OoO0_.)
									{
										return false;
									}
									if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)))
									{
										string text3 = Conversions.ToString(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
										if (!text3.StartsWith(oo0_0OO00O.b("\ud8a2", a_)))
										{
											num = 9.0;
										}
										text3 = O00O0_oo_.OOoo0_00.O0o_O.(text3, dataSet2);
										O__OO0__O.oO_OO0.OOoOO.(projectProperty, text3, '\v');
										if (O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
										{
											flag2 = false;
										}
										dataRow = dataTable.Rows.Find(new object[]
										{
											o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.oO_0_O.0OoOo.(dataSet2)).Substring(0, 12),
											oooOo.O_o_.ooOoo0oo.
										});
										if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)))
										{
											string left = o_0_oOO__.o0.0oO0.(1925, 75, false).Trim();
											string text4 = "";
											string text5 = "";
											o_0_oOO__.o0.0oO0.(ref text4, ref text5);
											string text6 = text4 + text5;
											text6 = o__Oo__OOO0_.o__0__.o0o0O_.(text6, text5, text4);
											text6 = Strings.Left(o__Oo__OOO0_.MD5Encrypt(text6), 75);
											DataRow dataRow2 = dataTable.Rows.Find(new object[]
											{
												oo0_0OO00O.b("얢쪤\udfa6\udda8쪪쾬쎮풰", a_),
												oooOo.oO.ooO_O_Oooo.
											});
											bool flag4;
											if (dataRow2 != null && Operators.CompareString(dataRow2[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString(), o__Oo__OOO0_.MD5Encrypt(text4 + text5), true) == 0)
											{
												flag4 = true;
											}
											if (Operators.CompareString(left, text6, true) != 0 || !flag4)
											{
												string left2 = text4 + text5;
												string[] array = o__Oo__OOO0_.oo00__O0_._oO.(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString(), oo0_0OO00O.b("얢쪤\udfa6", a_), oo0_0OO00O.b("얢쪤\udfa6", a_)).ToString().Split(new char[]
												{
													'\r',
													'\n'
												}, StringSplitOptions.RemoveEmptyEntries);
												int num3 = array.Length - 1;
												for (int i = 0; i <= num3; i++)
												{
													if (Operators.CompareString(left2, array[i].Replace(oo0_0OO00O.b("躢", a_), ""), true) == 0)
													{
														left2 = "";
														break;
													}
												}
												if (Operators.CompareString(left2, "", true) > 0)
												{
													MessageBox.Show(o__Oo__OOO0_.DecryptText(OooOOo.OO0o___o000.0_.(), oo0_0OO00O.b("銢", a_), oo0_0OO00O.b("醢", a_)), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
													return false;
												}
											}
										}
										else if (projectProperty.o0OOo0OOO.0O.)
										{
											MessageBox.Show(o__Oo__OOO0_.DecryptText(OooOOo.OO0o___o000.0_.(), oo0_0OO00O.b("銢", a_), oo0_0OO00O.b("醢", a_)), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
											return false;
										}
										OooOOo.O_o0._0_00. = projectProperty.LoadMessage;
										if (!OO_00oOO.FileSys.FileExists(text2) || Operators.CompareString(projectProperty.AsmAPICrcString, o__Oo__OOO0_.CRCCheckFile(text2), true) != 0 || num2 < 33.0)
										{
											string a_3 = Ooo_.O._00o.(dataTable, "");
											if (OO_00oOO.FileSys.FileExists(text2))
											{
												OO_00oOO.FileSys.DeleteFile(text2);
											}
											Ooo_.O._00o.(a_3, text2, dataTable, true, "", true);
											projectProperty.AsmAPICrcString = o__Oo__OOO0_.CRCCheckFile(text2);
											projectProperty.O0_.O0OO0. = true;
										}
										dataRow = dataTable.Rows.Find(new object[]
										{
											oo0_0OO00O.b("키즦쪨\udfaa쒬삮\udfb0삲螴", a_),
											oooOo.o_0._0oo__o.
										});
										if (dataRow == null)
										{
											dataRow = dataTable.NewRow();
											dataRow[oo0_0OO00O.b("쒤쪦첨", a_)] = oo0_0OO00O.b("키즦쪨\udfaa쒬삮\udfb0삲螴", a_);
											dataRow[oo0_0OO00O.b("\udca4힦첨", a_)] = oooOo.o_0._0oo__o.;
											dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = o00O_O.oo0.0o0_0.(8);
											dataTable.Rows.Add(dataRow);
										}
										if (!dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString().StartsWith(oo0_0OO00O.b("订", a_) + OO_00oOO.ApplicationVertion() + oo0_0OO00O.b("誢", a_)))
										{
											DataRow dataRow3 = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("키얦얨슪\udeac잮", a_));
											string text7 = o_0_oOO__.oO._0o_O0oOo.(OO_00oOO.ApplicationVertion()).Substring(0, 8);
											string text8 = dataRow3[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString();
											text8 = o__Oo__OOO0_.oo00__O0_._oO.(text8, text7, text7);
											text7 = o_0_oOO__.oO._0o_O0oOo.(O00O0_oo_.oO_0_O.0OoOo.(dataSet2).Substring(0, 8)).Substring(0, 5);
											text8 = o__Oo__OOO0_.o__0__.o0o0O_.(text8, text7, text7);
											dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = oo0_0OO00O.b("订", a_) + OO_00oOO.ApplicationVertion() + oo0_0OO00O.b("誢", a_) + text8;
											OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
										}
										dataRow = dataTable.Rows.Find(new object[]
										{
											oo0_0OO00O.b("키즦쪨\udfaa쒬삮\udfb0삲螴", a_),
											oooOo.O___._000_O.
										});
										if (dataRow == null)
										{
											dataRow = dataTable.NewRow();
											dataRow[oo0_0OO00O.b("쒤쪦첨", a_)] = oo0_0OO00O.b("키즦쪨\udfaa쒬삮\udfb0삲螴", a_);
											dataRow[oo0_0OO00O.b("\udca4힦첨", a_)] = oooOo.O___._000_O.;
											dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = o00O_O.oo0.0o0_0.(8);
											dataTable.Rows.Add(dataRow);
										}
										if (!dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString().StartsWith(oo0_0OO00O.b("订", a_) + OO_00oOO.ApplicationVertion() + oo0_0OO00O.b("誢", a_)))
										{
											DataRow dataRow4 = O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("키얦얨슪\udeac잮莰", a_));
											string text9 = o_0_oOO__.oO._0o_O0oOo.(OO_00oOO.ApplicationVertion()).Substring(0, 8);
											string text10 = dataRow4[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString();
											text10 = o__Oo__OOO0_.oo00__O0_._oO.(text10, text9, text9);
											text9 = o_0_oOO__.oO._0o_O0oOo.(O00O0_oo_.oO_0_O.0OoOo.(dataSet2).Substring(0, 8)).Substring(0, 5);
											text10 = o__Oo__OOO0_.o__0__.o0o0O_.(text10, text9, text9);
											dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = oo0_0OO00O.b("订", a_) + OO_00oOO.ApplicationVertion() + oo0_0OO00O.b("誢", a_) + text10;
											OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
										}
										string text11 = OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("ﾢ캦잨", a_) + OooOOo.ooo_O.0.(A_0) + oo0_0OO00O.b("趢햦욨솪좬첮얰鶲톴\udbb6햸", a_);
										if (OO_00oOO.FileSys.FileExists(text11) && (num <= 0.0 || num >= 10.0) && num2 >= 33.0)
										{
											assembly = Assembly.Load(File.ReadAllBytes(text11));
										}
										else
										{
											dataRow = dataTable.Rows.Find(new object[]
											{
												oo0_0OO00O.b("힤좦쎨캪캬\udbae\udcb2톴튶", a_),
												oooOo.oO_.O000o_o.
											});
											if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)))
											{
												string text12 = Conversions.ToString(dataRow[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
												if (!text12.StartsWith(oo0_0OO00O.b("\ud8a2", a_)))
												{
													num = 9.0;
												}
												text12 = O00O0_oo_.OOoo0_00.O0o_O.(text12, dataSet2);
												if (num2 > 0.0 && num2 < 33.0 && !string.IsNullOrEmpty(text12))
												{
													text12 = new Regex(oo0_0OO00O.b("订捻얦肨莪銬鎮邰체쒶춸\udeba킼醾鋄껆ꟈ꿊ꋌ룎ꋐ迒ﯔ釖뛘꧚냜곞뷠췢쳤", a_), RegexOptions.IgnoreCase).Replace(text12, oo0_0OO00O.b("螢钤킨\ud8aa\ud9ac쪮\udcb0鶲醴薶", a_));
													flag3 = true;
												}
												O__OO0__O.oO_OO0.OOoOO.(projectProperty, text12, '\v');
											}
											assembly = Ooo_.O._00o.(projectProperty, dataTable, O00O0_oo_.oO_0_O.0OoOo.(dataSet2), text11, dataTable);
											OO_00oOO.FileSys.FileExists(text11);
										}
										OooOOo.o00O_0.o. = A_0;
										OooOOo.Oo.O_OO. = O00O0_oo_.oO_0_O.0OoOo.(dataSet2);
										BeforeOpenProjectEventArgs beforeOpenProjectEventArgs = new BeforeOpenProjectEventArgs(A_0);
										if (!O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
										{
											O00O0_oo_.OOoo0_00.O0o_O.(assembly, oo0_0OO00O.b("삤솦욨\ud9aa좬솰횲\udbb4쮸풺ힼ\udabeꋀ럂", a_), new object[]
											{
												beforeOpenProjectEventArgs
											}, true, oo0_0OO00O.b("\uda3a䯒", a_), true);
										}
										if (beforeOpenProjectEventArgs.Cancel)
										{
											OooOOo.o00O_0.o. = "";
											OooOOo.Oo.O_OO. = "";
											return false;
										}
										OO_00oOO.MyTimers.Clear();
										foreach (DataRow dataRow5 in dataTable.Select(oo0_0OO00O.b("\udea6\ud9a8캪辮貰鎲", a_) + Conversions.ToString(3)))
										{
											TimerProperty timerProperty = new TimerProperty();
											Timer timer = new Timer();
											if (!dataRow5.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)))
											{
												O__OO0__O.oO_OO0.OOoOO.(timerProperty, o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow5[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]), oo0_0OO00O.b("첤쪦첨\ud9aa", a_), O00O0_oo_.oO_0_O.0OoOo.(dataSet2)), '\v');
											}
											timer.Name = Conversions.ToString(dataRow5[oo0_0OO00O.b("쒤쪦첨", a_)]);
											string a_4 = oo0_0OO00O.b("첤쪦첨\ud9aa", a_) + timer.Name;
											timer.Tag = a_4;
											timer.Interval = timerProperty.Interval;
											timer.Enabled = timerProperty.Enabled;
											timer.CanPause = timerProperty.CanPause;
											OO_00oOO.MyTimers.Add(Conversions.ToString(dataRow5[oo0_0OO00O.b("쒤쪦첨", a_)]), timer);
										}
										O00O0_oo_.O00oO_.0. = true;
									}
								}
								if (Operators.CompareString(text, o0oO0O0_0__.o0oooO.Oo.(), true) == 0 && num2 < 55.0)
								{
									DataTable dataTable2 = dataSet2.Tables[o0oO0O0_0__.o0oooO.Oo.()];
									HashSet<string> hashSet = new HashSet<string>();
									int num4 = 0;
									foreach (DataRow dataRow6 in dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select(oo0_0OO00O.b("\udea6\ud9a8캪辮貰鎲", a_) + Conversions.ToString(9), "", DataViewRowState.CurrentRows))
									{
										DataRow dataRow7 = dataTable2.NewRow();
										string[] array4 = dataRow6[oo0_0OO00O.b("쒤쪦첨", a_)].ToString().Split(new char[]
										{
											'\t'
										});
										if (array4.Length == 2)
										{
											if (Operators.CompareString(array4[0], "", true) > 0)
											{
												dataRow7[oo0_0OO00O.b("쒤펦솨", a_)] = array4[0];
											}
											dataRow7[oo0_0OO00O.b("쒤쪦첨", a_)] = array4[1];
										}
										else
										{
											dataRow7[oo0_0OO00O.b("쒤쪦첨", a_)] = RuntimeHelpers.GetObjectValue(dataRow6[oo0_0OO00O.b("쒤쪦첨", a_)]);
										}
										dataRow7[oo0_0OO00O.b("\udca4힦첨", a_)] = RuntimeHelpers.GetObjectValue(dataRow6[oo0_0OO00O.b("\udca4힦첨", a_)]);
										dataRow7[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = RuntimeHelpers.GetObjectValue(dataRow6[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
										dataRow7[oo0_0OO00O.b("킢힤펦", a_)] = num4;
										num4++;
										dataRow6.Delete();
										dataTable2.Rows.Add(dataRow7);
										if (array4.Length == 2 && !hashSet.Contains(array4[0]))
										{
											hashSet.Add(array4[0]);
											dataRow7 = dataTable2.NewRow();
											dataRow7[oo0_0OO00O.b("쒤쪦첨", a_)] = array4[0];
											dataRow7[oo0_0OO00O.b("\udca4힦첨", a_)] = oooOo.O0_00oOo_0.O.;
											dataRow7[oo0_0OO00O.b("킢힤펦", a_)] = num4;
											num4++;
											dataTable2.Rows.Add(dataRow7);
										}
									}
									OooOOoOOo.OoO_0_OoO_._.(dataTable2, true);
									OooOOoOOo.OoO_0_OoO_._.(dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
								}
								if (Operators.CompareString(text, o0oO0O0_0__.O.__o__oOo.(), true) == 0 && dataTable.Rows.Find(new object[]
								{
									oo0_0OO00O.b("订햦욨솪좬첮얰者톴튶ힸ쾺풼\ud9be룀", a_),
									oo0_0OO00O.b("订햦욨솪좬첮얰者톴튶ힸ쾺풼\ud9be룀", a_)
								}) != null)
								{
									MessageBox.Show(oo0_0OO00O.b("껬堤꧷姷拒绽닮㟄㋑䇸롇", a_), oo0_0OO00O.b("珁鿝", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									OooOOo.o00O_0.o. = "";
									OooOOo.Oo.O_OO. = "";
									return false;
								}
								if (Operators.CompareString(text, o0oO0O0_0__.O0o.oOooOO___O.(), true) == 0)
								{
									if ((dataTable.Rows.Count > 0 || projectProperty.HasUsers || flag2) && dataTable.Rows.Count == 0)
									{
										DataRow dataRow8 = dataTable.NewRow();
										UserProperty userProperty = new UserProperty();
										userProperty.Type = UserTypeEnum.Developer;
										userProperty.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8)));
										dataRow8[oo0_0OO00O.b("쒤쪦첨", a_)] = oo0_0OO00O.b("ꏽ瓷ꈦ", a_);
										dataRow8[oo0_0OO00O.b("\udca4힦첨", a_)] = UserTypeEnum.Developer;
										dataRow8[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = O__OO0__O.O.__.(userProperty, false, '\v', false);
										dataTable.Rows.Add(dataRow8);
										dataRow8 = dataTable.NewRow();
										userProperty.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8)));
										userProperty.Type = UserTypeEnum.Administrator;
										dataRow8[oo0_0OO00O.b("쒤쪦첨", a_)] = oo0_0OO00O.b("˙ꏐ￲", a_);
										dataRow8[oo0_0OO00O.b("\udca4힦첨", a_)] = UserTypeEnum.Administrator;
										dataRow8[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = O__OO0__O.O.__.(userProperty, false, '\v', false);
										dataTable.Rows.Add(dataRow8);
									}
									if (O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
									{
										flag2 = false;
									}
									if (flag2)
									{
										OooOOo.O0o_ooo.o.(dataSet2, dictionary, dictionary2, dictionary3, assembly, A_0, userInfo, projectProperty);
									}
									DataTable dataTable3;
									if (flag2 && !O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
									{
										string text13 = "";
										string text14 = "";
										DataRow dataRow9 = dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
										{
											oo0_0OO00O.b("횤슦\udba8", a_),
											oooOo.Oo_o_0_._.
										});
										if (dataRow9 != null)
										{
											text13 = dataRow9[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString();
										}
										dataRow9 = dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
										{
											oo0_0OO00O.b("횤슦\udba8", a_),
											oooOo.o__0._0o_00.
										});
										if (dataRow9 != null)
										{
											text14 = dataRow9[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString();
										}
										if (Operators.CompareString(text13, "", true) > 0 && Operators.CompareString(text14, "", true) > 0 && (dictionary.ContainsKey(text13) || dictionary2.ContainsKey(text13)))
										{
											dataTable3 = new DataTable();
											if (dictionary.ContainsKey(text13))
											{
												OleDbDataAdapter oleDbDataAdapter2;
												if (O__OO0__O.OO_.0oo00Oo0O_.(dictionary[text13]))
												{
													oleDbDataAdapter2 = new OleDbDataAdapter(oo0_0OO00O.b("삤쮦첨좪\ud9ac辮鮰鎲얶횸횺鶼", a_) + text14, dictionary[text13]);
												}
												else
												{
													if (!text14.StartsWith(oo0_0OO00O.b("", a_)))
													{
														text14 = oo0_0OO00O.b("", a_) + text14 + oo0_0OO00O.b("ﺢ", a_);
													}
													oleDbDataAdapter2 = new OleDbDataAdapter(oo0_0OO00O.b("삤쮦첨좪\ud9ac辮鮰鎲얶횸횺鶼", a_) + text14, dictionary[text13]);
												}
												oleDbDataAdapter2.Fill(dataTable3);
												O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter2);
												dataTable3.ExtendedProperties.Add(oo0_0OO00O.b("쒤펦좨즬캮솰잲킴얶", a_), oleDbDataAdapter2);
											}
											else
											{
												OO00OOO oo00OOO = dictionary2[text13];
												HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
												httpClient.FormData[oo0_0OO00O.b("욤펦삨쒪쎬", a_)] = 1.ToString();
												if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
												{
													httpClient.Select = oo0_0OO00O.b("삤쮦첨좪\ud9ac辮鮰鎲얶횸횺鶼", a_) + text14;
												}
												else
												{
													if (!text14.StartsWith(oo0_0OO00O.b("", a_)))
													{
														text14 = oo0_0OO00O.b("", a_) + text14 + oo0_0OO00O.b("ﺢ", a_);
													}
													httpClient.Select = oo0_0OO00O.b("삤쮦첨좪\ud9ac辮鮰鎲얶횸횺鶼", a_) + text14;
												}
												dataTable3 = httpClient.GetBaseDataTable();
												DataTable dataTable4 = new DataTable(dataTable3, null, null, text14, null);
												dataTable4.ConnectionName = text13;
												dataTable4.DataServer = httpClient.O_.OO_00O0o.;
												dataTable4.UpdateServer = httpClient.O_.OO_00O0o.;
												dataTable4.UpdateColumns = (List<string>)dataTable3.ExtendedProperties[oo0_0OO00O.b("햤쎦좨\udfaa좬\udeb0\udfb2살\udab6ힸ좺", a_)];
												dataTable3.ExtendedProperties.Clear();
												dataTable3.ExtendedProperties.Add(oo0_0OO00O.b("삤얦ﲨ\udbaa즬캮얰횲잴", a_), dataTable4);
											}
											foreach (DataRow dataRow10 in dataTable.Select(oo0_0OO00O.b("\udea6\ud9a8캪辮貰鎲", a_) + Conversions.ToString(0) + oo0_0OO00O.b("莢햦覨怜횮솰횲鞶蒸鮺", a_) + Conversions.ToString(1)))
											{
												DataRow dataRow11 = dataTable3.NewRow();
												dataRow11[oo0_0OO00O.b("쒤쪦첨", a_)] = RuntimeHelpers.GetObjectValue(dataRow10[oo0_0OO00O.b("쒤쪦첨", a_)]);
												dataRow11[oo0_0OO00O.b("\udca4힦첨", a_)] = RuntimeHelpers.GetObjectValue(dataRow10[oo0_0OO00O.b("\udca4힦첨", a_)]);
												dataRow11[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = RuntimeHelpers.GetObjectValue(dataRow10[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
												dataTable3.Rows.Add(dataRow11);
											}
											dataTable3.AcceptChanges();
										}
										else
										{
											dataTable3 = dataTable;
										}
									}
									else
									{
										dataTable3 = dataTable;
									}
									if (dataTable3.Rows.Count > 0)
									{
										if (!O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty) && !flag2)
										{
											try
											{
												foreach (object obj2 in dataTable3.Rows)
												{
													DataRow dataRow12 = (DataRow)obj2;
													if (Conversions.ToInteger(dataRow12[oo0_0OO00O.b("\udca4힦첨", a_)]) == 4)
													{
														userInfo = new UserInfo();
														userInfo.Type = UserTypeEnum.User;
														userInfo.Default = true;
														userInfo.Name = dataRow12[oo0_0OO00O.b("쒤쪦첨", a_)].ToString();
														if (!dataRow12.IsNull(oo0_0OO00O.b("쪤즦쾨슪쪬", a_)))
														{
															UserProperty userProperty2 = new UserProperty();
															O__OO0__O.oO_OO0.OOoOO.(userProperty2, dataRow12[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)].ToString(), '\v');
															userInfo.Group = userProperty2.Group;
															userInfo.Roles = userProperty2.Role;
															userInfo.Password = userProperty2.PassWord;
															userInfo.Tag = userProperty2.Tag;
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
										if (userInfo == null)
										{
											O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000 o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u = new O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000(dataTable3, dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], OO_00oOO.FileSys.GetParentPath(A_0), projectProperty.OOO0.0_.);
											if (o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.oo.O0oO_.().Tag == null)
											{
												o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.oo.O0oO_.().Text = projectProperty.LogTip;
											}
											if (o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.ShowDialog() != DialogResult.OK)
											{
												OooOOo.o00O_0.o. = "";
												OooOOo.Oo.O_OO. = "";
												return false;
											}
											userInfo = o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.OO_0_O.O0Oo.;
										}
									}
									else
									{
										userInfo = new UserInfo();
										userInfo.Type = UserTypeEnum.Developer;
										userInfo.Name = oo0_0OO00O.b("ꏽ瓷ꈦ", a_);
									}
									if (userInfo.Type == UserTypeEnum.Developer && O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
									{
										assembly = Ooo_.O._00o.("", "", dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
									}
								}
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns.Add(oo0_0OO00O.b("삤쮦첨\udfaa좬", a_), typeof(bool));
					dataSet2.Relations.Add(oo0_0OO00O.b("키펦첨\ud9aa캮얰튲\ud8b6첸즺\udebc\udabe", a_), dataSet2.Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Columns[oo0_0OO00O.b("쒤쪦첨", a_)], dataSet2.Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Columns[oo0_0OO00O.b("쒤펦좨슬\udaae쎰킲킴", a_)]);
					dataSet2.Relations.Add(oo0_0OO00O.b("첤얦쮨쒪쎬", a_), dataSet2.Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Columns[oo0_0OO00O.b("삤\udea6", a_)], dataSet2.Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Columns[oo0_0OO00O.b("쒤햦첨얪\ud9ac풰쪲", a_)]);
					dataSet2.Relations.Add(oo0_0OO00O.b("쪤쪦\ud9a8쒪쎬쪮\udfb0잲", a_), dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns[oo0_0OO00O.b("삤\udea6", a_)], dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns[oo0_0OO00O.b("쒤햦첨얪\ud9ac풰쪲", a_)]);
					oleDbConnection.Close();
					if (!flag2)
					{
						OooOOo.O0o_ooo.o.(dataSet2, dictionary, dictionary2, dictionary3, assembly, A_0, userInfo, projectProperty);
					}
					OooOOo.o_o_.O_.(oleDbConnection, dataSet, dataTableCollection, userInfo, assembly, O00O0_oo_.O_._0o_Oo0.());
					OooOOo.O0o_ooo.o.(dictionary, dictionary2, dictionary3, dataSet2, dataSet, dataTableCollection, userInfo, assembly, oleDbConnection, projectProperty);
					OooOOo.O0o_ooo.o.(dataSet2, dataSet, dataTableCollection);
					OooOOo.o_o_.O_.(dataSet2, dataSet);
					OooOOo.OO_.0O0_0.(dataSet2, dataTableCollection, dataSet);
					typeof(ProjectProperty).GetProperty(oo0_0OO00O.b("첤쮦첨즬쪮\udfb0잲\udcb4톶삸", a_), BindingFlags.Instance | BindingFlags.Public).SetValue(projectProperty, ShareLibriay.FileIdentify(), null);
					if (userInfo == null || userInfo.Type != UserTypeEnum.Developer || !O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
					{
						OooOOo.O0o_ooo.o.(dataSet2, dataTableCollection, dataSet);
					}
					OooOOo.Oo00o_.0.(a_2, dataSet);
					OooOOo.o00O_0.o. = "";
					OooOOo.Oo.O_OO. = "";
					try
					{
						Main.O0.oOO00..OOo0.o..O._ooo0__.();
						if (O00O0_oo_.O.o0o_.() != null)
						{
							O00O0_oo_.O.o0o_.().Clear();
						}
						if (O00O0_oo_.oo___O0OO.0.() != null)
						{
							O00O0_oo_.oo___O0OO.0.().Clear();
						}
						OO_00oOO.User = userInfo;
						O00O0_oo_.oo.oo.(oleDbConnection);
						O00O0_oo_.oo.oo.(dataSet2);
						O00O0_oo_.o__OooOO00.O.(dataSet);
						O00O0_oo_.oo.oo.(dictionary);
						O00O0_oo_.O0_.O_00.(dictionary2);
						O00O0_oo_.oo.oo.(dictionary3);
						O00O0_oo_.Ooo_Oo.O0ooO.().Clear();
						if (assembly != null)
						{
							O00O0_oo_.O___.O_0OoO. = assembly;
						}
						else
						{
							O00O0_oo_.O___.O_0OoO. = Ooo_.O._00o.("", "", O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false, "", true);
						}
						O00O0_oo_.O__o00o0.Ooo. = projectProperty;
						O00O0_oo_.O__o00o0.Ooo..Oo.0oOoO.();
						if (num2 > 0.0 && num2 < 33.0)
						{
							Ooo_.O.oO.(dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]);
							Ooo_.o0.0_OO.(dataSet2.Tables[o0oO0O0_0__.O.__o__oOo.()]);
							flag3 = true;
						}
						if (flag3)
						{
							O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, true);
						}
						O00O0_oo_.Oo.O_. = Foxtable.My.c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + oo0_0OO00O.b("ﾢ쪦좨첪좬\udcae", a_);
						OO_00oOO.DataTables = dataTableCollection;
						OO_00oOO.ProjectFile = A_0;
						O00O0_oo_.O0_.O_00.(a_2);
						OooOOo.o0._0o.();
						OO_00oOO.Tables = new TableCollection(O00O0_oo_.o.0_o0.());
						OO_00oOO.Forms.O.___.();
						XLSFunctions.Reports.OoO._0_O.();
						WordFunctions.Reports.Load();
						OO_00oOO.Reports.O___.O0o_OO0.();
						Main.O0.oOO00..o.0_OO0OO. = false;
						if (O00O0_oo_.O__o00o0.Ooo..O0_.O0OO0.)
						{
							O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
						}
						if (num2 > 0.0 && num2 < 33.0)
						{
							Ooo_.o.00.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()]);
							Ooo_.o.00.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()]);
						}
					}
					catch (Exception a_5)
					{
						O0_0_O__.o0OOo__._o.(a_5, "");
						Application.Exit();
					}
					if (num > 0.0 && num < 10.0)
					{
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, true);
						DataTable dataTable5 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
						DataRow dataRow13 = null;
						if (num == 9.0)
						{
							O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
						}
						DataRow dataRow14 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("횤슦\udba8\udfac삮쒰쎲운", a_),
							oooOo.O.__0_0oo.
						});
						if (dataRow14 != null)
						{
							try
							{
								foreach (object obj3 in dataTable5.Rows)
								{
									DataRow dataRow15 = (DataRow)obj3;
									if (Conversions.ToInteger(dataRow15[oo0_0OO00O.b("\udca4힦첨", a_)]) == 5)
									{
										dataRow13 = dataRow15;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator4;
								if (enumerator4 is IDisposable)
								{
									(enumerator4 as IDisposable).Dispose();
								}
							}
							if (dataRow13 == null)
							{
								dataRow13 = dataTable5.NewRow();
								dataRow13[oo0_0OO00O.b("쒤쪦첨", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.Groups);
								dataRow13[oo0_0OO00O.b("\udca4힦첨", a_)] = UserTypeEnum.Groups;
								dataTable5.Rows.Add(dataRow13);
							}
							dataRow13[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = RuntimeHelpers.GetObjectValue(dataRow14[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
							dataRow14.Delete();
							OooOOoOOo.OoO_0_OoO_._.(dataTable5, true);
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
						}
						dataRow14 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("횤슦\udba8寧슬쎮풰삲", a_),
							oooOo.O.__0_0oo.
						});
						dataRow13 = null;
						if (dataRow14 != null)
						{
							try
							{
								foreach (object obj4 in dataTable5.Rows)
								{
									DataRow dataRow16 = (DataRow)obj4;
									if (Conversions.ToInteger(dataRow16[oo0_0OO00O.b("\udca4힦첨", a_)]) == 6)
									{
										dataRow13 = dataRow16;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator5;
								if (enumerator5 is IDisposable)
								{
									(enumerator5 as IDisposable).Dispose();
								}
							}
							if (dataRow13 == null)
							{
								dataRow13 = dataTable5.NewRow();
								dataRow13[oo0_0OO00O.b("쒤쪦첨", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.Roles);
								dataRow13[oo0_0OO00O.b("\udca4힦첨", a_)] = UserTypeEnum.Roles;
								dataTable5.Rows.Add(dataRow13);
							}
							dataRow13[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = RuntimeHelpers.GetObjectValue(dataRow14[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
							dataRow14.Delete();
							OooOOoOOo.OoO_0_OoO_._.(dataTable5, true);
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
						}
						dataRow14 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("톤펦좨\udfaa캬잮\uddb2펴\ud8b6", a_),
							oooOo.oO.o0OoOoo.
						});
						dataRow13 = null;
						if (dataRow14 != null)
						{
							try
							{
								foreach (object obj5 in dataTable5.Rows)
								{
									DataRow dataRow17 = (DataRow)obj5;
									if (Conversions.ToInteger(dataRow17[oo0_0OO00O.b("\udca4힦첨", a_)]) == 7)
									{
										dataRow13 = dataRow17;
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator6;
								if (enumerator6 is IDisposable)
								{
									(enumerator6 as IDisposable).Dispose();
								}
							}
							if (dataRow13 == null)
							{
								dataRow13 = dataTable5.NewRow();
								dataRow13[oo0_0OO00O.b("쒤쪦첨", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.AttatchInfo);
								dataRow13[oo0_0OO00O.b("\udca4힦첨", a_)] = UserTypeEnum.AttatchInfo;
								dataTable5.Rows.Add(dataRow13);
							}
							dataRow13[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)] = RuntimeHelpers.GetObjectValue(dataRow14[oo0_0OO00O.b("쪤즦쾨슪쪬", a_)]);
							dataRow14.Delete();
							OooOOoOOo.OoO_0_OoO_._.(dataTable5, true);
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
						}
					}
					if (O00O0_oo_.O_._0o_Oo0.().HasChanges())
					{
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
					}
					result = true;
				}
				catch (Exception a_6)
				{
					O0_0_O__.o0OOo__._o.(a_6, "");
					result = false;
				}
				finally
				{
					if (oleDbConnection.State == ConnectionState.Open)
					{
						oleDbConnection.Close();
					}
				}
			}
			return result;
		}

		// Token: 0x06004AAF RID: 19119 RVA: 0x0021722C File Offset: 0x0021542C
		private static void <<EMPTY_NAME>>()
		{
			try
			{
				foreach (DataTable dataTable in OO_00oOO.DataTables)
				{
					dataTable.oO0O0._.();
					try
					{
						foreach (DataCol dataCol in dataTable.DataCols)
						{
							dataCol.O0_o.0__o0O_.();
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
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06004AB0 RID: 19120 RVA: 0x002172B0 File Offset: 0x002154B0
		private static void <<EMPTY_NAME>>(DataSet A_0, Dictionary<string, OleDbConnection> A_1, Dictionary<string, OO00OOO> A_2, Dictionary<string, OoOO00> A_3, Assembly A_4, string A_5, UserInfo A_6, ProjectProperty A_7)
		{
			try
			{
				foreach (object obj in A_0.Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows)
				{
					DataRow a_ = (DataRow)obj;
					OooOOo.O0o_ooo.o.(A_1, A_2, A_3, A_0, a_, A_4, A_5, A_6, A_7);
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

		// Token: 0x06004AB1 RID: 19121 RVA: 0x00217328 File Offset: 0x00215528
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void <<EMPTY_NAME>>(Dictionary<string, OleDbConnection> A_0, Dictionary<string, OO00OOO> A_1, Dictionary<string, OoOO00> A_2, DataSet A_3, DataRow A_4, Assembly A_5, string A_6, UserInfo A_7, ProjectProperty A_8)
		{
			int a_ = 3;
			OoOO00 ooOO = new OoOO00();
			string text = o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(A_4[oo0_0OO00O.b("\udc9e캠춢쮤슦쪨\udfaa쒬삮\udfb0솴얶킸햺\udabc", a_)]), O00O0_oo_.oO_0_O.0OoOo.(A_3), o0oO0O0_0__.o_o_oOo_O_._.());
			BeforeConnectOuterDataSourceEventArgs beforeConnectOuterDataSourceEventArgs = new BeforeConnectOuterDataSourceEventArgs(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), text, A_6, A_7);
			O00O0_oo_.OOoo0_00.O0o_O.(A_5, oo0_0OO00O.b("\udd9e쒠얢쪤햦첨슬솮\udfb0횲횴쎶캺즼\udabe돀蟂꓄돆꣈飊ꋌ뫎ꏐ냒냔", a_), new object[]
			{
				beforeConnectOuterDataSourceEventArgs
			}, true, oo0_0OO00O.b("俖", a_), true);
			text = beforeConnectOuterDataSourceEventArgs.ConnectionString;
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			if (!text.StartsWith(oo0_0OO00O.b("햠힢햤鶦蚨蒪", a_), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(oo0_0OO00O.b("햠힢햤풦鎨蒪芬", a_), StringComparison.OrdinalIgnoreCase))
			{
				oleDbConnection = new OleDbConnection(text);
			}
			else
			{
				oo00OOO = new OO00OOO(text);
			}
			try
			{
				if (oleDbConnection != null)
				{
					oleDbConnection.Open();
					ooOO.oo0O.OooOO0.(true);
					oleDbConnection.Close();
					A_0.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), oleDbConnection);
					A_2.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), ooOO);
				}
				else if (oo00OOO.o_oo0O.0.())
				{
					A_1.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), oo00OOO);
				}
			}
			catch (Exception ex)
			{
				Main.O0.oOO00. = SplashFormStateEnum.Hide;
				MessageBox.Show(oo0_0OO00O.b("蓌対뗻䴴礩ೋ親", a_) + Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]) + oo0_0OO00O.b("붞郹蘯꥛倭ﴨ僖೗꧚ꗐ뗫曥밸띅瀭࿛罋궽떡ꦥ㝜溩骗툭", a_), oo0_0OO00O.b("蘋丫", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			if (((oleDbConnection != null && !ooOO.oo0O.OooOO0.()) || (oo00OOO != null && !oo00OOO.Oo.o00.)) && A_7 != null)
			{
				if (A_7.Type == UserTypeEnum.Developer || (A_7.Type == UserTypeEnum.Administrator & A_8.AllowEditConnection))
				{
					bool visible = Main.ProcessForm.Visible;
					o\u3000\u3002\u3002\u3000\u3000\u3000 o_u3000_u3002_u3002_u3000_u3000_u = new o\u3000\u3002\u3002\u3000\u3000\u3000();
					o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Visible = true;
					o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text = text;
					Main.ProcessForm.Hide();
					Main.O0.oOO00. = SplashFormStateEnum.Hide;
					if (o_u3000_u3002_u3002_u3000_u3000_u.ShowDialog() == DialogResult.OK)
					{
						text = o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Text.Trim();
						if (!text.StartsWith(oo0_0OO00O.b("햠힢햤鶦蚨蒪", a_), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(oo0_0OO00O.b("햠힢햤풦鎨蒪芬", a_), StringComparison.OrdinalIgnoreCase))
						{
							if (oleDbConnection == null)
							{
								oleDbConnection = new OleDbConnection(text);
							}
							else
							{
								oleDbConnection.ConnectionString = text;
							}
							ooOO.oo0O.OooOO0.(true);
							A_0.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), oleDbConnection);
							A_2.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), ooOO);
						}
						else
						{
							if (oo00OOO == null)
							{
								oo00OOO = new OO00OOO(text);
							}
							else
							{
								oo00OOO.o_oo0O.0.(text);
							}
							oo00OOO.Oo.o00. = true;
							A_1.Add(Conversions.ToString(A_4[oo0_0OO00O.b("톞삠캢삤", a_)]), oo00OOO);
						}
						if (o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Checked)
						{
							A_4[oo0_0OO00O.b("\udc9e캠춢쮤슦쪨\udfaa쒬삮\udfb0솴얶킸햺\udabc", a_)] = o__Oo__OOO0_.o__0__.o0o0O_.(text, O00O0_oo_.oO_0_O.0OoOo.(A_3), o0oO0O0_0__.o_o_oOo_O_._.());
							OooOOoOOo.oO.Oo_OO.(A_4);
						}
					}
					if (visible)
					{
						Main.ProcessForm.Show();
						return;
					}
				}
				else
				{
					ProjectData.EndApp();
				}
			}
		}

		// Token: 0x06004AB2 RID: 19122 RVA: 0x002176C8 File Offset: 0x002158C8
		private static void <<EMPTY_NAME>>(Dictionary<string, OleDbConnection> A_0, Dictionary<string, OO00OOO> A_1, Dictionary<string, OoOO00> A_2, DataSet A_3, DataSet A_4, DataTableCollection A_5, UserInfo A_6, Assembly A_7, OleDbConnection A_8, ProjectProperty A_9)
		{
			if (A_9 == null)
			{
				A_9 = O00O0_oo_.O__o00o0.Ooo.;
			}
			DataTable dataTable = A_3.Tables[o0oO0O0_0__.OoOoooO.oooO0o.()];
			try
			{
				foreach (object obj in dataTable.Rows)
				{
					OooOOo.O0o_ooo.o.((DataRow)obj, A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, false, true, A_9);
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

		// Token: 0x06004AB3 RID: 19123 RVA: 0x00217754 File Offset: 0x00215954
		internal static void <<EMPTY_NAME>>(DataRow A_0, Dictionary<string, OleDbConnection> A_1, Dictionary<string, OO00OOO> A_2, Dictionary<string, OoOO00> A_3, DataSet A_4, DataSet A_5, DataTableCollection A_6, UserInfo A_7, Assembly A_8, OleDbConnection A_9, bool A_10, bool A_11 = true, ProjectProperty A_12 = null)
		{
			int a_ = 17;
			if (A_12 == null)
			{
				A_12 = O00O0_oo_.O__o00o0.Ooo.;
			}
			OtherTableTypeEnum otherTableTypeEnum = (OtherTableTypeEnum)Conversions.ToInteger(A_0[oo0_0OO00O.b("怜횮솰횲", a_)]);
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			string a_2 = "";
			string a_3 = Conversions.ToString(A_0[oo0_0OO00O.b("캮\udcb0횲", a_)]);
			if (A_0.IsNull(oo0_0OO00O.b("캮얰튲\ud8b6첸즺\udebc\udabe", a_)) || Operators.CompareString(A_0[oo0_0OO00O.b("캮얰튲\ud8b6첸즺\udebc\udabe", a_)].ToString(), "", true) == 0)
			{
				oleDbConnection = A_9;
			}
			else
			{
				string key = Conversions.ToString(A_0[oo0_0OO00O.b("캮얰튲\ud8b6첸즺\udebc\udabe", a_)]);
				if (A_3.ContainsKey(key) && A_3[key].oo0O.OooOO0.())
				{
					oleDbConnection = A_1[key];
				}
				else
				{
					if (!A_2.ContainsKey(key) || !A_2[key].Oo.o00.)
					{
						return;
					}
					oo00OOO = A_2[key];
				}
			}
			DataServerTypeEnum a_4 = DataServerTypeEnum.Access;
			if (oo00OOO != null)
			{
				a_4 = oo00OOO.Oo.o00.;
			}
			else if (O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection))
			{
				a_4 = DataServerTypeEnum.Oracle;
			}
			else if (O__OO0__O.oO_OO0.OOoOO.(oleDbConnection))
			{
				a_4 = DataServerTypeEnum.SqlServer;
			}
			string text;
			if (otherTableTypeEnum == OtherTableTypeEnum.Table)
			{
				OuterTableSetting outerTableSetting = new OuterTableSetting();
				O__OO0__O.oO_OO0.OOoOO.(outerTableSetting, Conversions.ToString(A_0[oo0_0OO00O.b("ﶬ\uddae\udeb0쎲킴얶춸슺", a_)]), '\v');
				text = O__OO0__O.o_o__0._Oo.(outerTableSetting, a_4);
				a_2 = outerTableSetting.SourceTable;
			}
			else
			{
				text = Conversions.ToString(A_0[oo0_0OO00O.b("ﶬ\uddae\udeb0쎲킴얶춸슺", a_)]);
				if (text.StartsWith(oo0_0OO00O.b("횬", a_)) && text.EndsWith(oo0_0OO00O.b("킬", a_)))
				{
					text = text.Trim(new char[]
					{
						'{',
						'}'
					});
					JoinTableProperty a_5 = new JoinTableProperty();
					O__OO0__O.oO_OO0.OOoOO.(a_5, text, '\v');
					text = OooOOoOOo.oooOoo.Oo.(a_5);
				}
			}
			BeforeLoadOuterTableEventArgs beforeLoadOuterTableEventArgs = new BeforeLoadOuterTableEventArgs(Conversions.ToString(A_0[oo0_0OO00O.b("캮\udcb0횲", a_)]), text, A_7);
			O00O0_oo_.OOoo0_00.O0o_O.(A_8, oo0_0OO00O.b("쪮ힰ\udcb2잴튶풺\udcbc\udbbe軀뛂뇄ꋆ믈鿊곌귎뷐뛒", a_), new object[]
			{
				beforeLoadOuterTableEventArgs
			}, true, oo0_0OO00O.b("퐴䇘", a_), true);
			if (!beforeLoadOuterTableEventArgs.Cancel || !A_11)
			{
				text = beforeLoadOuterTableEventArgs.SelectString;
				if (oleDbConnection != null)
				{
					text = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, text, Convert.ToBoolean(RuntimeHelpers.GetObjectValue(Interaction.IIf(oleDbConnection == A_9, true, false))));
				}
				else if (oo00OOO != null)
				{
					text = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., text, Convert.ToBoolean(RuntimeHelpers.GetObjectValue(Interaction.IIf(oleDbConnection == A_9, true, false))));
				}
				HttpClient httpClient = null;
				if (oo00OOO != null)
				{
					httpClient = oo00OOO.o_.O0O_O0o0.();
					httpClient.Select = text;
					if (otherTableTypeEnum == OtherTableTypeEnum.Table)
					{
						httpClient.FormData[oo0_0OO00O.b("첮얰\udab2\udab4\ud9b6", a_)] = 1.ToString();
					}
					else
					{
						httpClient.FormData[oo0_0OO00O.b("첮얰\udab2\udab4\ud9b6", a_)] = 2.ToString();
					}
				}
				OooOOo.O0o_ooo.o.(oleDbConnection, text, a_3, A_5, A_6, a_2, A_10, A_9, A_7, A_4, 30, A_12, A_0[oo0_0OO00O.b("캮얰튲\ud8b6첸즺\udebc\udabe", a_)].ToString(), httpClient);
			}
		}

		// Token: 0x06004AB4 RID: 19124 RVA: 0x00217AA4 File Offset: 0x00215CA4
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0, string A_1, string A_2, DataSet A_3, DataTableCollection A_4, string A_5, bool A_6, OleDbConnection A_7, UserInfo A_8, DataSet A_9, int A_10 = 30, ProjectProperty A_11 = null, string A_12 = "", HttpClient A_13 = null)
		{
			int a_ = 4;
			if (A_11 == null)
			{
				A_11 = O00O0_oo_.O__o00o0.Ooo.;
			}
			DataTable dataTable = null;
			OleDbDataAdapter oleDbDataAdapter = null;
			if (Operators.CompareString(A_2, "", true) > 0 && !A_2.StartsWith(oo0_0OO00O.b("펟\udba1힣殮", a_), StringComparison.CurrentCultureIgnoreCase) && !A_2.StartsWith(oo0_0OO00O.b("ﾟ", a_)) && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
			{
				Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace(oo0_0OO00O.b("\udb9f銡\ud9a3", a_), A_2));
				Application.DoEvents();
			}
			try
			{
				if (A_13 == null)
				{
					dataTable = new DataTable();
					A_1 = OooOOoOOo.OoO_0_OoO_._.(A_0, A_1, false);
					oleDbDataAdapter = new OleDbDataAdapter(A_1, A_0);
					oleDbDataAdapter.SelectCommand.CommandTimeout = A_10;
					oleDbDataAdapter.FillLoadOption = LoadOption.PreserveChanges;
					dataTable.TableName = A_2;
					oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
					if (A_8 != null && A_8.Type == UserTypeEnum.Developer && O00O0_oo_.Ooo_Oo.O0ooO.(A_11))
					{
						if (Operators.CompareString(A_5, "", true) == 0)
						{
						}
					}
					else
					{
						oleDbDataAdapter.Fill(dataTable);
					}
					if (Operators.CompareString(A_5, "", true) > 0)
					{
						O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
						if (Operators.CompareString(A_5, oo0_0OO00O.b("龟", a_), true) == 0)
						{
							A_5 = oleDbDataAdapter.UpdateCommand.CommandText.Split(new char[]
							{
								' '
							}, StringSplitOptions.RemoveEmptyEntries)[1].Trim(new char[]
							{
								'[',
								']',
								'"'
							});
						}
					}
				}
				else
				{
					dataTable = A_13.GetBaseDataTable();
					dataTable.TableName = A_2;
					if (Operators.CompareString(A_5, oo0_0OO00O.b("龟", a_), true) == 0)
					{
						A_5 = OooOOoOOo.o_.0_ooo0OO0.(A_1);
					}
				}
				if (dataTable.PrimaryKey.Length == 0 & Operators.CompareString(A_5, "", true) > 0)
				{
					try
					{
						foreach (object obj in dataTable.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							if (Operators.CompareString(dataColumn.ColumnName, oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_), true) == 0)
							{
								dataTable.PrimaryKey = new DataColumn[]
								{
									dataColumn
								};
								dataColumn.AutoIncrement = true;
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
				}
				if (dataTable.PrimaryKey.Length == 1 && dataTable.PrimaryKey[0].AutoIncrement)
				{
					dataTable.PrimaryKey[0].ReadOnly = false;
				}
				if (dataTable.PrimaryKey.Length == 1 && Operators.CompareString(dataTable.PrimaryKey[0].ColumnName, oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_), true) == 0 && !dataTable.PrimaryKey[0].AutoIncrement)
				{
					dataTable.Columns[oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_)].AutoIncrement = true;
					dataTable.Columns[oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_)].AutoIncrementStep = 1L;
					dataTable.Columns[oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_)].AutoIncrementSeed = 1L;
					if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 0)
					{
						dataTable.Columns[oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_)].AutoIncrementSeed = (long)(Conversions.ToInteger(dataTable.Compute(oo0_0OO00O.b("쎡\udca3躥쪭햯\udcb1삳\udfb5\udeb7쎹鞽", a_), "")) + 1);
					}
				}
				try
				{
					foreach (object obj2 in dataTable.Columns)
					{
						DataColumn dataColumn2 = (DataColumn)obj2;
						if (dataColumn2.ColumnName.StartsWith(oo0_0OO00O.b("\ude9fﲫ", a_)))
						{
							dataColumn2.Caption = dataColumn2.ColumnName.Substring(7);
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
				A_3.Tables.Add(dataTable);
				A_4.oO._Oo.(new DataTable(dataTable, oleDbDataAdapter, A_0, A_5, A_9, A_13));
				A_4[A_2].ConnectionName = A_12;
				if (A_13 != null)
				{
					DataTable dataTable2 = A_4[A_2];
					dataTable2.DataServer = A_13.O_.OO_00O0o.;
					dataTable2.HttpSelect = A_1;
					if (Operators.CompareString(A_5, "", true) > 0)
					{
						dataTable2.UpdateServer = A_13.O_.OO_00O0o.;
						dataTable2.UpdateColumns = (List<string>)dataTable2.BaseTable.ExtendedProperties[oo0_0OO00O.b("튡삣장\udca7쾩솭\udcaf잱\ud9b3\ud8b5쮷", a_)];
					}
					else
					{
						dataTable2.AllowEdit = false;
					}
					string a_2 = A_1;
					DataTable dataTable3;
					string a_3 = (dataTable3 = dataTable2).LoadFilter;
					DataTable dataTable4;
					string a_4 = (dataTable4 = dataTable2).LoadTop;
					DataTable dataTable5 = dataTable2;
					DataTable dataTable6 = dataTable2;
					DataTable dataTable7;
					string a_5 = (dataTable7 = dataTable2).LoadOrder;
					OooOOoOOo.O.o__.(a_2, ref a_3, ref a_4, ref dataTable5.OO.O0O0o__., ref dataTable6.oo0O.0O., ref a_5);
					dataTable7.LoadOrder = a_5;
					dataTable4.LoadTop = a_4;
					dataTable3.LoadFilter = a_3;
					dataTable2.O0_0oO.0o0_. = false;
				}
				if (A_6)
				{
					new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), dataTable);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(oo0_0OO00O.b("Í\udf2e찫蒥", a_) + A_2 + oo0_0OO00O.b("芟鏸脮꩚丬泗딾䄦几\uddd1躳뮵늷", a_) + ex.ToString(), oo0_0OO00O.b("뤊䴪", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x06004AB5 RID: 19125 RVA: 0x00218028 File Offset: 0x00216228
		private static void <<EMPTY_NAME>>(DataSet A_0, DataSet A_1, DataTableCollection A_2)
		{
			try
			{
				foreach (object obj in A_0.Tables[o0oO0O0_0__.O_.O_oo.()].Rows)
				{
					OooOOo.O0o_ooo.o.((DataRow)obj, A_0, A_1, A_2, false);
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

		// Token: 0x06004AB6 RID: 19126 RVA: 0x00218094 File Offset: 0x00216294
		internal static string <<EMPTY_NAME>>(string A_0 = "")
		{
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				A_0 = OO_00oOO.ProjectFile;
			}
			return Path.GetFileNameWithoutExtension(A_0);
		}

		// Token: 0x06004AB7 RID: 19127 RVA: 0x002180B4 File Offset: 0x002162B4
		internal static void <<EMPTY_NAME>>(DataRow A_0, DataSet A_1, DataSet A_2, DataTableCollection A_3, bool A_4)
		{
			int a_ = 18;
			DataTable dataTable = new DataTable();
			dataTable.TableName = Conversions.ToString(A_0[oo0_0OO00O.b("톯\udfb1톳", a_)]);
			dataTable.Columns.Add(oo0_0OO00O.b("羚횱톳\ud8b5첷펹\udabb잽", a_), typeof(int), "");
			dataTable.Columns[oo0_0OO00O.b("羚횱톳\ud8b5첷펹\udabb잽", a_)].AutoIncrement = true;
			dataTable.Columns[oo0_0OO00O.b("羚횱톳\ud8b5첷펹\udabb잽", a_)].AutoIncrementStep = 1L;
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns[oo0_0OO00O.b("羚횱톳\ud8b5첷펹\udabb잽", a_)]
			};
			A_2.Tables.Add(dataTable);
			try
			{
				foreach (object obj in A_1.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Operators.CompareString(dataTable.TableName, Conversions.ToString(dataRow[oo0_0OO00O.b("節톯킱\ud8b3펵", a_)]), true) == 0)
					{
						string text = Conversions.ToString(dataRow[oo0_0OO00O.b("\udfaf\udeb1솳\udbb5횷", a_)]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow[oo0_0OO00O.b("톯욱햳솷쪹\ud9bb", a_)]);
						int a_2;
						if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow.IsNull(oo0_0OO00O.b("톯쪱\ud8b3펵횷\uddb9좻횽", a_)))
						{
							a_2 = Conversions.ToInteger(dataRow[oo0_0OO00O.b("톯쪱\ud8b3펵횷\uddb9좻횽", a_)]);
						}
						else
						{
							a_2 = -1;
						}
						if (dataTable.Columns.Contains(text))
						{
							dataRow.Delete();
						}
						else
						{
							OooOOo.O__o.OO0OO_o.(dataTable, text, columnDataTypeEnum, string.Empty, a_2);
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
			int num = 0;
			do
			{
				DataRow row = dataTable.NewRow();
				dataTable.Rows.Add(row);
				num++;
			}
			while (num <= 9);
			A_3.oO._Oo.(new DataTable(dataTable, null, null, "", A_1));
			if (A_4)
			{
				new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), dataTable);
			}
		}

		// Token: 0x06004AB8 RID: 19128 RVA: 0x00218308 File Offset: 0x00216508
		internal static void <<EMPTY_NAME>>(DataTable A_0, string A_1, ColumnDataTypeEnum A_2, string A_3, int A_4)
		{
			Type type = OooOOoOOo.oooOoo.Oo.(A_2);
			try
			{
				DataColumn dataColumn = new DataColumn(A_1, type);
				if (type == typeof(bool))
				{
					dataColumn.DefaultValue = false;
				}
				A_0.Columns.Add(dataColumn);
				if (Operators.CompareString(A_3, "", true) > 0)
				{
					dataColumn.Expression = A_3;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			if (A_2 == ColumnDataTypeEnum.String)
			{
				A_0.Columns[A_1].MaxLength = A_4;
			}
		}

		// Token: 0x06004AB9 RID: 19129 RVA: 0x002183A8 File Offset: 0x002165A8
		private static void <<EMPTY_NAME>>(DataSet A_0, DataTableCollection A_1, DataSet A_2)
		{
			int a_ = 3;
			try
			{
				foreach (object obj in A_0.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = Conversions.ToString(dataRow[oo0_0OO00O.b("쮞삠솢즤슦", a_)]);
					if (A_1.Contains(text) && !A_1[text].frd_IsTemporary)
					{
						string text2 = Conversions.ToString(dataRow[oo0_0OO00O.b("\udc9e캠쾢키쪦잨", a_)]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow[oo0_0OO00O.b("\udb9e삠힢쒤킨\udbaa좬", a_)]);
						int a_2;
						if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow.IsNull(oo0_0OO00O.b("튞삠\udba2즤슦잨첪\ud9ac잮", a_)))
						{
							a_2 = Conversions.ToInteger(dataRow[oo0_0OO00O.b("튞삠\udba2즤슦잨첪\ud9ac잮", a_)]);
						}
						else
						{
							a_2 = -1;
						}
						if (A_2.Tables[text].Columns.Contains(text2))
						{
							dataRow.Delete();
						}
						else if (A_2.Tables.Contains(text))
						{
							OooOOo.O__o.OO0OO_o.(A_2.Tables[text], text2, columnDataTypeEnum, string.Empty, a_2);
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

		// Token: 0x06004ABA RID: 19130 RVA: 0x00218524 File Offset: 0x00216724
		private static void <<EMPTY_NAME>>(DataSet A_0, DataTableCollection A_1, DataSet A_2)
		{
			int a_ = 2;
			foreach (DataRow dataRow in A_0.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Select("", "", DataViewRowState.CurrentRows))
			{
				string text = Conversions.ToString(dataRow[oo0_0OO00O.b("쪝솟삡좣쎥", a_)]);
				if (A_1.Contains(text))
				{
					string text2 = Conversions.ToString(dataRow[oo0_0OO00O.b("\udd9d쾟캡톣쮥욧", a_)]);
					string text3 = Conversions.ToString(dataRow[oo0_0OO00O.b("\udb9d\ud89f튡횣쎥\udba7\ud9a9얫솭\udeaf", a_)]);
					if (Operators.CompareString(text3, "", true) == 0)
					{
						text3 = string.Empty;
					}
					if (A_1.Contains(text))
					{
						try
						{
							A_1[text].BaseTable.Columns[text2].Expression = text3;
						}
						catch (Exception a_2)
						{
							MessageBox.Show(string.Concat(new string[]
							{
								oo0_0OO00O.b("绸痳ꓽﾣ", a_),
								text,
								oo0_0OO00O.b("쎝젗⛗ﾣ", a_),
								text2,
								oo0_0OO00O.b("쎝럍⛗찫ᠪꟸᐢ싔铣誯뾱뺳", a_),
								text3,
								oo0_0OO00O.b("鎝ꪟ⃸㣄죝㋼숡ሤꇲ僊强懟꼠圼뙆ꣵ糮컱቎厸䊳첓\udd9b䢽쎙₶ᒀ몫㚰㝜혦罋隓᝔⊉Ƅﾵ溟鲎肎讓禦\udb95킡鮜钁疲芦൤癠㑗ᵛ䅩퉜ᱟ둁ᜥ흆ᬩ䑕Ἥ䒉歚呆䁾뵒ⷔ", a_)
							}), oo0_0OO00O.b("仾髦", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
							O0_0_O__.o0OOo__._o.(a_2, "");
						}
					}
				}
			}
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x002186B8 File Offset: 0x002168B8
		private static void <<EMPTY_NAME>>(DataSet A_0, DataSet A_1)
		{
			try
			{
				foreach (object obj in A_0.Tables[o0oO0O0_0__.oO.00o00O.()].Rows)
				{
					OooOOo.o_o_.O_.((DataRow)obj, A_1);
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

		// Token: 0x06004ABC RID: 19132 RVA: 0x00218724 File Offset: 0x00216924
		internal static void <<EMPTY_NAME>>(DataRow A_0, DataSet A_1)
		{
			int a_ = 5;
			string text = "";
			fxDataRelationProperty fxDataRelationProperty = new fxDataRelationProperty();
			if (A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("슢힤슦잨\udfaa怜캮펰\udfb2킴", a_)])) && A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("쮢첤쮦춨ﾪ첬춮\uddb0횲", a_)])))
			{
				try
				{
					if (A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("슢힤슦잨\udfaa怜캮펰\udfb2킴", a_)])) && A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("쮢첤쮦춨ﾪ첬춮\uddb0횲", a_)])))
					{
						O__OO0__O.oO_OO0.OOoOO.(fxDataRelationProperty, Conversions.ToString(A_0[oo0_0OO00O.b("톢쪤힦첨\ud9aa\ud9ac횮", a_)]), '\v');
						text = Conversions.ToString(A_0[oo0_0OO00O.b("슢좤슦", a_)]);
						DataTable dataTable = A_1.Tables[Conversions.ToString(A_0[oo0_0OO00O.b("슢힤슦잨\udfaa怜캮펰\udfb2킴", a_)])];
						DataTable dataTable2 = A_1.Tables[Conversions.ToString(A_0[oo0_0OO00O.b("쮢첤쮦춨ﾪ첬춮\uddb0횲", a_)])];
						string[] array = Conversions.ToString(A_0[oo0_0OO00O.b("슢힤슦잨\udfaa삮\uddb0삲", a_)]).Split(oo0_0OO00O.b("ꢠ", a_).ToCharArray());
						string[] array2 = Conversions.ToString(A_0[oo0_0OO00O.b("쮢첤쮦춨슬쎮슰", a_)]).Split(oo0_0OO00O.b("ꢠ", a_).ToCharArray());
						DataColumn[] array3 = new DataColumn[array.Length - 1 + 1];
						DataColumn[] array4 = new DataColumn[array2.Length - 1 + 1];
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (!dataTable.Columns.Contains(array[i]) || !dataTable2.Columns.Contains(array2[i]))
							{
								MessageBox.Show(oo0_0OO00O.b("膠룰忺퓷ﴨ髳蠡趮", a_) + text + oo0_0OO00O.b("굟꓁㿿⏐\udaf9Ｊ뫾ꋠ鯥ꏖ눶䯥ဲ鷮\udb28쀿", a_), oo0_0OO00O.b("燃駛", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return;
							}
							array3[i] = dataTable.Columns[array[i]];
							array4[i] = dataTable2.Columns[array2[i]];
						}
						Oo0_0_OOO oo0_0_OOO = new Oo0_0_OOO(text, array3, array4, A_0);
						A_1.Relations.Add(oo0_0_OOO);
						oo0_0_OOO.o_oO000___O.o0.(fxDataRelationProperty.CascadeDelete);
						oo0_0_OOO.O0o___0O.O.(fxDataRelationProperty.CascadeUpdate);
						oo0_0_OOO.O0o___0O.O.(fxDataRelationProperty.RelationTable);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(oo0_0OO00O.b("膠룰忺퓷ﴨ髳蠡趮", a_) + text + oo0_0OO00O.b("莠꽝㫷䟰덗", a_) + ex.Message, oo0_0OO00O.b("燃駛", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x00218A4C File Offset: 0x00216C4C
		internal static void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0, DataSet A_1)
		{
			try
			{
				foreach (object obj in A_1.Tables)
				{
					DataTable dataTable = (DataTable)obj;
					OOOoO__0_o0 a_ = new OOOoO__0_o0(A_0, dataTable);
					try
					{
						foreach (object obj2 in A_1.Relations)
						{
							Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)obj2;
							if (oo0_0_OOO.O0o___0O.O.() != RelationPathEnum.None)
							{
								if (oo0_0_OOO.ParentTable == dataTable)
								{
									OooOOo.O0Ooo_.0O_oo0.(A_0, a_, A_1, oo0_0_OOO, false);
								}
								else if (oo0_0_OOO.O0o___0O.O.() == RelationPathEnum.Both && oo0_0_OOO.ChildTable == dataTable)
								{
									OooOOo.Oo00o_.0.(A_0, a_, A_1, oo0_0_OOO, false);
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
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x00218B34 File Offset: 0x00216D34
		internal static void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0, OOOoO__0_o0 A_1, DataSet A_2, DataRelation A_3, bool A_4)
		{
			OOOoO__0_o0 a_ = new OOOoO__0_o0(A_0, A_1, A_3);
			if (A_3.ParentTable != A_3.ChildTable)
			{
				try
				{
					foreach (object obj in A_2.Relations)
					{
						Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)obj;
						if (oo0_0_OOO != A_3 && oo0_0_OOO.ParentTable != oo0_0_OOO.ChildTable && oo0_0_OOO.O0o___0O.O.() != RelationPathEnum.None)
						{
							if (oo0_0_OOO.ParentTable == A_3.ChildTable)
							{
								OooOOo.O0Ooo_.0O_oo0.(A_0, a_, A_2, oo0_0_OOO, true);
							}
							else if (oo0_0_OOO.ChildTable == A_3.ChildTable && !A_4 && oo0_0_OOO.O0o___0O.O.() == RelationPathEnum.Both)
							{
								OooOOo.Oo00o_.0.(A_0, a_, A_2, oo0_0_OOO, true);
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

		// Token: 0x06004ABF RID: 19135 RVA: 0x00218C00 File Offset: 0x00216E00
		internal static void <<EMPTY_NAME>>(Dictionary<string, OOOoO__0_o0> A_0, OOOoO__0_o0 A_1, DataSet A_2, DataRelation A_3, bool A_4)
		{
			OOOoO__0_o0 a_ = new OOOoO__0_o0(A_0, A_1, A_3);
			try
			{
				foreach (object obj in A_2.Relations)
				{
					Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)obj;
					if (oo0_0_OOO != A_3 && oo0_0_OOO.ParentTable != oo0_0_OOO.ChildTable && oo0_0_OOO.O0o___0O.O.() != RelationPathEnum.None)
					{
						if (oo0_0_OOO.ChildTable == A_3.ParentTable && oo0_0_OOO.O0o___0O.O.() == RelationPathEnum.Both)
						{
							OooOOo.Oo00o_.0.(A_0, a_, A_2, oo0_0_OOO, true);
						}
						else if (oo0_0_OOO.ParentTable == A_3.ParentTable && !A_4)
						{
							OooOOo.O0Ooo_.0O_oo0.(A_0, a_, A_2, oo0_0_OOO, true);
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

		// Token: 0x06004AC0 RID: 19136 RVA: 0x00218CB8 File Offset: 0x00216EB8
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 6;
			try
			{
				Catalog catalog = new CatalogClass();
				string text = Guid.NewGuid().ToString();
				if (Foxtable.My.c.oo0o__o00O._.().FileSystem.FileExists(A_0))
				{
					Foxtable.My.c.oo0o__o00O._.().FileSystem.DeleteFile(A_0);
				}
				catalog.Create(OooOOoOOo.oo0OOooO0_o0._.(A_0));
				Table table = new TableClass();
				Index index = new IndexClass();
				table.Name = o0oO0O0_0__.oO.00o00O.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("얣풥춧쒩\ud8ab節톯킱\ud8b3펵", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("첣쾥쒧캩쾭튯\udeb1톳", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("얣풥춧쒩\ud8ab\udfaf\udeb1잳", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("첣쾥쒧캩솭\udcaf솱", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("얣풥춧쒩\ud8ab節톯킱\ud8b3펵", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("첣쾥쒧캩쾭튯\udeb1톳", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣풥춧쒩\ud8ab\udfaf\udeb1잳", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("첣쾥쒧캩솭\udcaf솱", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.Oo.oOO_0_O0.();
				table.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("쮣쪥\udda7잩슫", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("얣튥즧ﺩ햫\udead햯", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns.Append(oo0_0OO00O.b("얣\udea5쒧쾩슫즭쒯\udab1", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns.Append(oo0_0OO00O.b("\udca3횥\udaa7쾩\udfab\uddad\ud9af\uddb1\udab3", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("얣\udea5쒧쾩슫즭쒯\udab1", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("\udca3횥\udaa7쾩\udfab\uddad\ud9af\uddb1\udab3", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.Columns.Append(oo0_0OO00O.b("쮣쪥\udda7잩슫", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.O_Ooo_0.OOooO.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.o0oooO.Oo.();
				table.Columns.Append(oo0_0OO00O.b("쮡삣", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("얣튥삧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("톡횣튥", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("톡횣튥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣튥삧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("쮡삣", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.O.__o__oOo.();
				table.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("쮣쪥\udda7잩슫", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣슥춧", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("쮣슥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.Columns.Append(oo0_0OO00O.b("쮣쪥\udda7잩슫", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.oO_00_0_0o_.o0.();
				table.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.O0o.oOooOO___O.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.O_.0oO0oOOo00.();
				table.Columns.Append(oo0_0OO00O.b("솣\udfa5", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				table.Columns.Append(oo0_0OO00O.b("얣풥춧쒩\ud8ab햯쮱", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 32);
				table.Columns.Append(oo0_0OO00O.b("쪣슥춧튩", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("얣좥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣슥춧", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("얣풥춧쒩\ud8ab햯쮱", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣쮥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("쪣슥춧튩", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣좥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("쮣슥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("솣\udfa5", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.Oo_.O.();
				table.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("삣쎥욧\udea9얫좭즯", a_), ADOX.DataTypeEnum.adInteger, 0);
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.o_o_oOo_O_._.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("쮣좥욧쾩쾫\udaad\ud9af\uddb1\udab3첷좹햻킽ꞿ", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("쮣좥욧쾩쾫\udaad\ud9af\uddb1\udab3첷좹햻킽ꞿ", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.OoOoooO.oooO0o.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("얣튥즧囹쎫\udbad슯톱톳", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns[oo0_0OO00O.b("얣튥즧囹쎫\udbad슯톱톳", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.O_.O_oo.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				table = new TableClass();
				index = new IndexClass();
				table.Name = o0oO0O0_0__.oO_o_0oo_.O.();
				table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 32);
				table.Columns.Append(oo0_0OO00O.b("얣쒥쒧쾩", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				table.Columns.Append(oo0_0OO00O.b("톣튥잧\udcab쮭\udeaf", a_), ADOX.DataTypeEnum.adBoolean, 0);
				table.Columns.Append(oo0_0OO00O.b("솣\udfa5", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				table.Columns.Append(oo0_0OO00O.b("얣풥춧쒩\ud8ab햯쮱", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				table.Columns.Append(oo0_0OO00O.b("얣솥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				table.Columns.Append(oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("쮣슥춧", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("튡킣캥", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				table.Columns.Append(oo0_0OO00O.b("톡횣튥", a_), ADOX.DataTypeEnum.adInteger, 0);
				table.Columns[oo0_0OO00O.b("얣쒥쒧쾩", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("횣즥\ud8a7쾩\udeab\udaad즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("쮣슥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣풥춧쒩\ud8ab햯쮱", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("얣솥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("튡킣캥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				table.Columns[oo0_0OO00O.b("톡횣튥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
				index.Columns.Append(oo0_0OO00O.b("솣\udfa5", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				catalog.Tables.Append(table);
				_Connection connection = (Connection)catalog.ActiveConnection;
				string commandText = string.Concat(new string[]
				{
					oo0_0OO00O.b("쪣향춧\ud8a9\ud8ab躭\ud9af\udcb1삳\ud9b5颷", a_),
					o0oO0O0_0__.O_Ooo_0.OOooO.(),
					oo0_0OO00O.b("ﾡ蒣躥춫쎭햯颳쎹첻\udbbd鶿鿃藅Ꟈ꓉꫋ꟍ럏近﷓껗믙냛ꯝ藟釡쳣쇥룧飩菫蓭闯釱胳뿵鳷鿹鋻諽槿搁紃℅␇", a_),
					Conversions.ToString(0),
					oo0_0OO00O.b("躡莣", a_),
					text,
					oo0_0OO00O.b("薡趣", a_)
				});
				object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
				connection.Execute(commandText, out objectValue, -1);
				((Connection)catalog.ActiveConnection).Close();
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
				return false;
			}
			return true;
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x00219FB0 File Offset: 0x002181B0
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 6;
			OO_00oOO.FileSys.CopyFile(A_0, A_0 + oo0_0OO00O.b("財쮣쪥첧", a_), true);
			Table table = new TableClass();
			Index index = new IndexClass();
			CatalogClass catalogClass = new CatalogClass();
			Connection connection = new ConnectionClass();
			connection.ConnectionString = OooOOoOOo.o00OOO0.o_.(A_0);
			connection.Open("", "", "", -1);
			((_Catalog)catalogClass).ActiveConnection = connection;
			table = new TableClass();
			index = new IndexClass();
			table.Name = o0oO0O0_0__.o0oooO.Oo.();
			table.Columns.Append(oo0_0OO00O.b("쮡삣", a_), ADOX.DataTypeEnum.adInteger, 0);
			table.Columns.Append(oo0_0OO00O.b("얣쮥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("얣튥삧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("\udda3횥춧", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
			table.Columns.Append(oo0_0OO00O.b("쮣좥캧쎩쮫", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
			table.Columns.Append(oo0_0OO00O.b("톡횣튥", a_), ADOX.DataTypeEnum.adInteger, 0);
			table.Columns[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			table.Columns[oo0_0OO00O.b("톡횣튥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			table.Columns[oo0_0OO00O.b("얣튥삧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			index.Name = oo0_0OO00O.b("횣쾥얧쮩\udeab힭ﮯힱ춳", a_);
			index.Columns.Append(oo0_0OO00O.b("쮡삣", a_), ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Catalog)catalogClass).Tables.Append(table);
			connection.Close();
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x0021A1B4 File Offset: 0x002183B4
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			int a_ = 0;
			int num2;
			int num4;
			object obj;
			try
			{
				IL_09:
				int num = 1;
				DataTable dataTable = A_0.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
				IL_1C:
				num = 2;
				string text = Guid.NewGuid().ToString();
				IL_34:
				num = 3;
				DataRow dataRow = dataTable.Rows.Find(new object[]
				{
					oo0_0OO00O.b("첛쾟좡솣얥\udca7좫쮭\udeaf욱\uddb3킵솷", a_),
					oooOo.o__OO_oOO.o0_0.
				});
				IL_63:
				num = 4;
				dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)] = text;
				IL_7C:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_83:
				num = 6;
				string text2 = "";
				IL_8C:
				num = 7;
				string text3 = "";
				IL_95:
				num = 8;
				o_0_oOO__.o0.0oO0.(ref text2, ref text3);
				IL_A0:
				num = 9;
				dataRow = dataTable.NewRow();
				IL_AB:
				num = 10;
				dataRow[oo0_0OO00O.b("튛ﾝ춟잡", a_)] = oo0_0OO00O.b("첛쾟좡솣얥\udca7좫쮭\udeaf욱\uddb3킵솷", a_);
				IL_D1:
				num = 11;
				dataRow[oo0_0OO00O.b("좛킟잡", a_)] = oooOo.OO.O_0o0O0.;
				IL_F0:
				num = 12;
				dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)] = o__Oo__OOO0_.o__0__.o0o0O_.(text, text2, text3);
				IL_113:
				num = 13;
				dataTable.Rows.Add(dataRow);
				IL_123:
				num = 14;
				dataRow = A_0.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_13D:
				num = 15;
				dataRow[oo0_0OO00O.b("튛ﾝ춟잡", a_)] = oo0_0OO00O.b("\ud89b쾟얡좣쎥", a_);
				IL_163:
				num = 16;
				dataRow[oo0_0OO00O.b("좛킟잡", a_)] = oooOo.o_OO0000_0.0.;
				IL_182:
				num = 17;
				dataRow[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)] = text2 + text3;
				IL_1A3:
				num = 18;
				dataTable.Rows.Add(dataRow);
				IL_1B3:
				num = 19;
				OooOOoOOo.OoO_0_OoO_._.(dataTable, false);
				IL_1BD:
				goto IL_25F;
				IL_1C2:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_220:
				goto IL_254;
				IL_222:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_232:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_222;
			}
			IL_254:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_25F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x0021A444 File Offset: 0x00218644
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int num;
			string result;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string text = o__Oo__OOO0_.MD5Encrypt(A_0);
				IL_11:
				num2 = 3;
				string text2 = "";
				IL_1A:
				num2 = 4;
				int num3 = 0;
				do
				{
					IL_1F:
					num2 = 5;
					text2 += Conversions.ToString((int)(text[num3] % '\t' + '\u0001'));
					IL_3D:
					num2 = 6;
					num3++;
				}
				while (num3 <= 3);
				IL_4A:
				num2 = 7;
				result = text2;
				IL_4F:
				goto IL_BE;
				IL_51:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_7F:
				goto IL_B3;
				IL_81:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_91:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_81;
			}
			IL_B3:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_BE:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x0021A528 File Offset: 0x00218728
		internal static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			int a_ = 4;
			int num;
			string result;
			int num8;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				ProjectData.ClearProjectError();
				num = 1;
				IL_17:
				int num2 = 3;
				string text = oo0_0OO00O.b("醟銡隣銥", a_);
				IL_29:
				num2 = 4;
				string text2 = "";
				IL_32:
				num2 = 5;
				string text3 = "";
				IL_3B:
				num2 = 6;
				string text4 = "";
				IL_44:
				num2 = 7;
				string text5 = "";
				IL_4D:
				num2 = 8;
				string text6 = "";
				IL_56:
				num2 = 9;
				string left = "";
				IL_60:
				num2 = 10;
				string text7 = oo0_0OO00O.b("", a_);
				IL_73:
				num2 = 11;
				text = text.TrimEnd(new char[]
				{
					'.'
				});
				IL_8A:
				num2 = 12;
				if (Versioned.IsNumeric(text))
				{
					goto IL_A9;
				}
				IL_96:
				num2 = 13;
				left = oo0_0OO00O.b("醟", a_);
				IL_A9:
				num2 = 14;
				if (Conversion.Val(text) != 0.0)
				{
					goto IL_D1;
				}
				IL_BE:
				num2 = 15;
				left = oo0_0OO00O.b("\uda9f", a_);
				IL_D1:
				num2 = 16;
				if (Operators.CompareString(left, "", true) != 0)
				{
					goto IL_37C;
				}
				IL_E6:
				num2 = 17;
				long num3 = (long)Math.Floor(Conversion.Val(text));
				IL_F8:
				num2 = 18;
				if (text.IndexOf(oo0_0OO00O.b("躟", a_)) < 0)
				{
					goto IL_12A;
				}
				IL_113:
				num2 = 19;
				text2 = text.Substring(text.IndexOf('.') + 1);
				IL_12A:
				num2 = 20;
				if (num3 <= 0L)
				{
					goto IL_2B7;
				}
				IL_136:
				num2 = 21;
				if (num3 != 0L)
				{
					goto IL_155;
				}
				IL_13D:
				num2 = 22;
				left = oo0_0OO00O.b("\uda9f", a_);
				goto IL_2B7;
				IL_155:
				num2 = 24;
				text = num3.ToString();
				IL_161:
				num2 = 25;
				int num4 = 1;
				do
				{
					IL_167:
					num2 = 26;
					text3 = Strings.Right(text, 4);
					IL_174:
					num2 = 27;
					num3 = long.Parse(text3);
					IL_180:
					num2 = 28;
					text3 = num3.ToString();
					IL_18C:
					num2 = 29;
					if (num4 == 1)
					{
						IL_194:
						num2 = 30;
						text6 = text3;
					}
					else
					{
						IL_1A0:
						num2 = 32;
						if (num3 > 0L)
						{
							IL_1A9:
							num2 = 33;
							text5 = text3 + Conversions.ToString(text7[num4 - 2]);
						}
						IL_1C5:
						num2 = 34;
						if (Operators.CompareString(text6, "", true) > 0)
						{
							IL_1D8:
							num2 = 35;
							if (num3 == 0L || text4.Length < 4 || text3.EndsWith(oo0_0OO00O.b("邟", a_)))
							{
								IL_200:
								num2 = 36;
								text6 = text5 + oo0_0OO00O.b("\uda9f", a_) + text6;
							}
							else
							{
								IL_21E:
								num2 = 38;
								text6 = text5 + text6;
							}
						}
						else
						{
							IL_22E:
							num2 = 40;
							text6 = text5;
						}
					}
					IL_235:
					num2 = 41;
					text4 = text3;
					IL_23C:
					num2 = 42;
					if (text.Length <= 4)
					{
						break;
					}
					IL_249:
					num2 = 45;
					text = text.Substring(0, text.Length - 4);
					IL_25F:
					num2 = 46;
					num4++;
				}
				while (num4 <= 4);
				IL_270:
				num2 = 47;
				text6 = text6.Replace(oo0_0OO00O.b("\uda9f\ud8a1", a_), "");
				IL_28F:
				num2 = 48;
				text6 = text6.Replace(oo0_0OO00O.b("\uda9f\ud8a1", a_), oo0_0OO00O.b("\uda9f", a_));
				IL_2B7:
				num2 = 49;
				if (Operators.CompareString(text2, "", true) <= 0)
				{
					goto IL_375;
				}
				IL_2CD:
				num2 = 50;
				if (Operators.CompareString(text6, "", true) != 0)
				{
					goto IL_2F4;
				}
				IL_2DF:
				num2 = 51;
				text6 = oo0_0OO00O.b("\uda9f財", a_);
				goto IL_30E;
				IL_2F4:
				num2 = 53;
				text6 += oo0_0OO00O.b("킟", a_);
				IL_30E:
				num2 = 54;
				int num5 = text2.Length - text2.TrimStart(new char[]
				{
					'0'
				}).Length;
				IL_332:
				num2 = 55;
				if (num5 <= 0)
				{
					goto IL_35D;
				}
				IL_33A:
				num2 = 56;
				text6 += oo0_0OO00O.b("\uda9f", a_).PadLeft(num5, 'z');
				IL_35D:
				num2 = 57;
				text6 += Conversions.ToString(Conversions.ToInteger(text2));
				IL_375:
				num2 = 58;
				left = text6;
				IL_37C:
				num2 = 59;
				string text8 = o__Oo__OOO0_.o__0__.o0o0O_.(A_0, A_1, A_1);
				IL_389:
				num2 = 60;
				text8 = O_0_O_00_.oO0o._oo0oO.(text8);
				IL_395:
				num2 = 61;
				string text9 = "";
				IL_39F:
				num2 = 62;
				int num6 = 5;
				do
				{
					IL_3A5:
					num2 = 63;
					text9 += Conversions.ToString((int)(text8[num6] % '\t' + '\u0001'));
					IL_3C4:
					num2 = 64;
					num6++;
				}
				while (num6 <= 8);
				IL_3D2:
				num2 = 65;
				result = text9;
				IL_3D8:
				goto IL_532;
				IL_3DD:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_4F3:
				goto IL_527;
				IL_4F5:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_505:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4F5;
			}
			IL_527:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_532:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004AC5 RID: 19141 RVA: 0x0021AA8C File Offset: 0x00218C8C
		internal static bool <<EMPTY_NAME>>()
		{
			bool result;
			try
			{
				int count = PrinterSettings.InstalledPrinters.Count;
				result = true;
			}
			catch (Exception ex)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06004AC6 RID: 19142 RVA: 0x0021AACC File Offset: 0x00218CCC
		internal static void <<EMPTY_NAME>>()
		{
			int num;
			int num3;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				goto IL_5E;
				IL_09:
				int num2 = num3 + 1;
				num3 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_1F:
				goto IL_53;
				IL_21:
				int num4;
				num3 = num4;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_31:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num3 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_21;
			}
			IL_53:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5E:
			if (num3 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004AC7 RID: 19143 RVA: 0x0021AB50 File Offset: 0x00218D50
		internal static bool <<EMPTY_NAME>>()
		{
			short a_ = 0;
			string text = "";
			return Oo0OO_oo.Oo0_o_.0_o.(a_, ref text) == 0;
		}

		// Token: 0x06004AC8 RID: 19144 RVA: 0x0021AB74 File Offset: 0x00218D74
		private static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[37];
			array[0] = 230;
			array[1] = 150;
			array[2] = 135;
			array[3] = 228;
			array[4] = 187;
			array[5] = 182;
			array[6] = 230;
			array[7] = 160;
			array[8] = 188;
			array[9] = 229;
			array[10] = 188;
			array[11] = 143;
			array[12] = 228;
			array[13] = 184;
			array[14] = 141;
			array[15] = 231;
			array[16] = 172;
			array[17] = 166;
			array[18] = 239;
			array[19] = 188;
			array[20] = 140;
			array[21] = 230;
			array[22] = 151;
			array[23] = 160;
			array[24] = 230;
			array[25] = 179;
			array[26] = 149;
			array[27] = 230;
			array[28] = 137;
			array[29] = 147;
			array[30] = 229;
			array[31] = 188;
			array[32] = 128;
			array[33] = 239;
			array[34] = 188;
			array[35] = 129;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004AC9 RID: 19145 RVA: 0x0021ACD0 File Offset: 0x00218ED0
		private static string <<EMPTY_NAME>>()
		{
			byte[] array = new byte[69];
			array[0] = 230;
			array[1] = 150;
			array[2] = 135;
			array[3] = 228;
			array[4] = 187;
			array[5] = 182;
			array[6] = 231;
			array[7] = 137;
			array[8] = 136;
			array[9] = 230;
			array[10] = 156;
			array[11] = 172;
			array[12] = 232;
			array[13] = 191;
			array[14] = 135;
			array[15] = 233;
			array[16] = 171;
			array[17] = 152;
			array[18] = 239;
			array[19] = 188;
			array[20] = 140;
			array[21] = 230;
			array[22] = 151;
			array[23] = 160;
			array[24] = 230;
			array[25] = 179;
			array[26] = 149;
			array[27] = 230;
			array[28] = 173;
			array[29] = 163;
			array[30] = 229;
			array[31] = 184;
			array[32] = 184;
			array[33] = 230;
			array[34] = 137;
			array[35] = 147;
			array[36] = 229;
			array[37] = 188;
			array[38] = 128;
			array[39] = 239;
			array[40] = 188;
			array[41] = 140;
			array[42] = 232;
			array[43] = 175;
			array[44] = 183;
			array[45] = 229;
			array[46] = 141;
			array[47] = 135;
			array[48] = 231;
			array[49] = 186;
			array[50] = 167;
			array[51] = 230;
			array[52] = 130;
			array[53] = 168;
			array[54] = 231;
			array[55] = 154;
			array[56] = 132;
			array[57] = 70;
			array[58] = 111;
			array[59] = 120;
			array[60] = 116;
			array[61] = 97;
			array[62] = 98;
			array[63] = 108;
			array[64] = 101;
			array[65] = 239;
			array[66] = 188;
			array[67] = 129;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004ACA RID: 19146 RVA: 0x0021AF34 File Offset: 0x00219134
		internal static string <<EMPTY_NAME>>()
		{
			int num;
			string result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				byte[] array = new byte[15];
				IL_12:
				num2 = 3;
				array[0] = 69;
				IL_1A:
				num2 = 4;
				array[1] = 120;
				IL_22:
				num2 = 5;
				array[2] = 101;
				IL_2A:
				num2 = 6;
				array[3] = 99;
				IL_32:
				num2 = 7;
				array[4] = 117;
				IL_3A:
				num2 = 8;
				array[5] = 116;
				IL_42:
				num2 = 9;
				array[6] = 97;
				IL_4B:
				num2 = 10;
				array[7] = 98;
				IL_54:
				num2 = 11;
				array[8] = 108;
				IL_5D:
				num2 = 12;
				array[9] = 101;
				IL_67:
				num2 = 13;
				array[10] = 80;
				IL_71:
				num2 = 14;
				array[11] = 97;
				IL_7B:
				num2 = 15;
				array[12] = 116;
				IL_85:
				num2 = 16;
				array[13] = 104;
				IL_8F:
				num2 = 17;
				string @string = Encoding.ASCII.GetString(array);
				IL_A0:
				num2 = 18;
				result = @string.Substring(0, 14);
				IL_AE:
				goto IL_14C;
				IL_B3:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_10D:
				goto IL_141;
				IL_10F:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_11F:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_10F;
			}
			IL_141:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_14C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004ACB RID: 19147 RVA: 0x0021B0B4 File Offset: 0x002192B4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 17;
			string text = "";
			A_0 = o__Oo__OOO0_.MD5Encrypt(A_0.ToUpper());
			foreach (char c in A_0)
			{
				if (char.IsLetter(c) || char.IsDigit(c))
				{
					text += Conversions.ToString(c);
				}
			}
			return oo0_0OO00O.b("", a_) + Strings.Left(text, 16);
		}

		// Token: 0x06004ACC RID: 19148 RVA: 0x0021B130 File Offset: 0x00219330
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 8;
			return o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("즥킧\udea9춫청\udcafힱ펵첷캹햻킽ꞿ뇁", a_))[oo0_0OO00O.b("즥욧첩얫즭", a_)].ToString(), oo0_0OO00O.b("슣즥킧\udea9춫청\udcafힱ", a_), oo0_0OO00O.b("쎥\udca7\udea9얫삭힯솱", a_)).Replace(oo0_0OO00O.b("펥\udca7쾩\udeab톯욱햳\ud9b7\ud8b9킻\udbbd躿ꏁ꧃ꏅ", a_), oo0_0OO00O.b("蚣", a_) + o0oO0O0_0__.OoOoooO.oooO0o.() + oo0_0OO00O.b("蚣", a_));
		}

		// Token: 0x06004ACD RID: 19149 RVA: 0x0021B1D8 File Offset: 0x002193D8
		private static bool <<EMPTY_NAME>>(object A_0, string A_1)
		{
			int a_ = 5;
			if (A_0 == null)
			{
				throw new ArgumentNullException(oo0_0OO00O.b("캠솢쾤", a_));
			}
			if (string.IsNullOrEmpty(A_1))
			{
				throw new ArgumentNullException(oo0_0OO00O.b("쒠햢삤즦\udda8첬슮풰", a_));
			}
			Type type = A_0.GetType();
			if (type.GetEvent(A_1, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) == null)
			{
				throw new Exception();
			}
			FieldInfo fieldInfo = type.GetField(A_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
			if (fieldInfo == null)
			{
				fieldInfo = type.GetField(string.Format(oo0_0OO00O.b("鶠\ud8a2閤\udaa6鞨", a_), A_1), BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
				if (fieldInfo == null)
				{
					foreach (FieldInfo fieldInfo2 in type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic))
					{
						if (fieldInfo2.Name.Contains(A_1) && fieldInfo2.FieldType.IsSubclassOf(typeof(MulticastDelegate)))
						{
							fieldInfo = fieldInfo2;
							break;
						}
					}
					if (fieldInfo == null)
					{
						throw new Exception();
					}
				}
			}
			Delegate @delegate = fieldInfo.GetValue(RuntimeHelpers.GetObjectValue(A_0)) as Delegate;
			if (@delegate != null)
			{
				foreach (Delegate delegate2 in @delegate.GetInvocationList())
				{
				}
			}
			return @delegate != null;
		}

		// Token: 0x06004ACE RID: 19150 RVA: 0x0021B2F8 File Offset: 0x002194F8
		internal static void <<EMPTY_NAME>>()
		{
			int a_ = 18;
			if (OooOOo.O_Ooo0_.00_. != null)
			{
				if (OooOOo.O__o.OO0OO_o.(RuntimeHelpers.GetObjectValue(OooOOo.O_Ooo0_.00_.), o__Oo__OOO0_.oo00__O0_._oO.(OooOOo.oO_0oo.oo_., oo0_0OO00O.b("ﺭ슯\uddb1\udeb3펵\udbb7캹", a_), oo0_0OO00O.b("ﮭ쎯ힱ욳ힷ\udeb9\ud9bb", a_))))
				{
					SQLCommand sqlcommand = new SQLCommand();
					sqlcommand.CommandText = string.Concat(new string[]
					{
						oo0_0OO00O.b("\udeaf솱톳쒵첷骹킽뒿귁鷅", a_),
						o0oO0O0_0__.oO_o_0oo_.O.(),
						oo0_0OO00O.b("邯骱\ud9b7ힹ\ud9bb駁郃뿅룇꿉釋诏駑뇓꿕藗蟛軝臟郡臣裥鳧ꇩ觫韭귯\udbf1퓳ꃵ駷雹觻鯽珿⨁⌃䬅椇按戋䠍缏怑礓ㄕ㐗", a_),
						Conversions.ToString(228),
						oo0_0OO00O.b("芭鞯", a_),
						o00O_O.oo0.0o0_0.(8),
						oo0_0OO00O.b("覭鲯閱", a_),
						o00O_O.oo0.0o0_0.(8),
						oo0_0OO00O.b("覭馯", a_)
					});
					try
					{
						sqlcommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
					}
				}
				OooOOo.O_Ooo0_.00_. = null;
			}
		}

		// Token: 0x04001E44 RID: 7748
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001E45 RID: 7749
		internal const double <<EMPTY_NAME>> = 81.0;

		// Token: 0x04001E46 RID: 7750
		internal const string <<EMPTY_NAME>> = "_SortKey";

		// Token: 0x04001E47 RID: 7751
		internal const string <<EMPTY_NAME>> = "System_Sort_Temporary";

		// Token: 0x04001E48 RID: 7752
		internal const string <<EMPTY_NAME>> = "_Identify";

		// Token: 0x04001E49 RID: 7753
		internal const string <<EMPTY_NAME>> = "System_Filter_Unique";

		// Token: 0x04001E4A RID: 7754
		internal const string <<EMPTY_NAME>> = "_Locked";

		// Token: 0x04001E4B RID: 7755
		internal const string <<EMPTY_NAME>> = "System_Filter_Temporary";

		// Token: 0x04001E4C RID: 7756
		internal const string <<EMPTY_NAME>> = "sys_Hierarchy_Level";

		// Token: 0x04001E4D RID: 7757
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E4E RID: 7758
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E4F RID: 7759
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E50 RID: 7760
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E51 RID: 7761
		internal static string[] <<EMPTY_NAME>>;

		// Token: 0x04001E52 RID: 7762
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E53 RID: 7763
		internal static object[] <<EMPTY_NAME>>;

		// Token: 0x04001E54 RID: 7764
		private static Assembly <<EMPTY_NAME>>;

		// Token: 0x04001E55 RID: 7765
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001E56 RID: 7766
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001E57 RID: 7767
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001E58 RID: 7768
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001E59 RID: 7769
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001E5A RID: 7770
		internal static object <<EMPTY_NAME>>;

		// Token: 0x02000457 RID: 1111
		internal class O0o0O00
		{
			// Token: 0x06004ACF RID: 19151 RVA: 0x0021B414 File Offset: 0x00219614
			public O0o0O00()
			{
				this.O.O__o_0O. = OooOOoOOo.O0_0Oo_0oo_._O.();
				this.OoOoo_o.o. = this.O.O__o_0O..Substring(12, 8);
				this.o_oO0_0o_0.0. = this.O.O__o_0O..Substring(8, 4);
				this.o0o.0oo_0. = OooOOoOOo.o00.o0.();
				this.oo0_OoOO0OOO.0. = "";
			}

			// Token: 0x06004AD0 RID: 19152 RVA: 0x0021B470 File Offset: 0x00219670
			internal bool <<EMPTY_NAME>>()
			{
				int num;
				bool result;
				int num6;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					if (Operators.CompareString(this.o0o.0oo_0., "", true) != 0)
					{
						goto IL_25;
					}
					IL_1C:
					num2 = 3;
					result = false;
					goto IL_26C;
					IL_25:
					num2 = 4;
					string text = this.o0o.0oo_0.;
					IL_2F:
					num2 = 5;
					this.o0o.0oo_0. = this.o0o.0oo_0..Substring(12, 8);
					IL_45:
					num2 = 6;
					int.TryParse(this.OoOoo_o.o., out this.O.O__o_0O.);
					IL_59:
					num2 = 7;
					int.TryParse(this.o_oO0_0o_0.0., out this.o_oO0_0o_0.0.);
					IL_6D:
					num2 = 8;
					if (this.o_oO0_0o_0.0. != 0)
					{
						goto IL_82;
					}
					IL_77:
					num2 = 9;
					this.o_oO0_0o_0.0. = 17;
					IL_82:
					num2 = 10;
					this.oo_0_0_o._00. = this.O.O__o_0O.(this.O.O__o_0O., this.o_oO0_0o_0.0.);
					IL_9D:
					num2 = 11;
					this.OoOoo_o.o. = o__Oo__OOO0_.EncryptText(this.oo_0_0_o._00., "my", "home");
					IL_BB:
					num2 = 12;
					this.OooOO._O_. = o_0_oOO__.oO._0o_O0oOo.(this.OoOoo_o.o.);
					IL_CF:
					num2 = 13;
					this.OoOoo_o.o. = O__OO0__O.O.__.(o__Oo__OOO0_.MD5Encrypt(this.OooOO._O_.).Trim(new char[]
					{
						'='
					}));
					IL_F8:
					num2 = 14;
					this.oo0_OoOO0OOO.0. = "";
					IL_106:
					num2 = 15;
					int num3 = 0;
					do
					{
						IL_10C:
						num2 = 16;
						this.oo0_OoOO0OOO.0. += Conversions.ToString((int)(this.OoOoo_o.o.[num3] % '\t' + '\u0001'));
						IL_137:
						num2 = 17;
						num3++;
					}
					while (num3 <= 7);
					IL_145:
					num2 = 18;
					this.Oo_0OOO_.o. = this.O.O__o_0O.(Conversions.ToInteger(this.oo0_OoOO0OOO.0.));
					IL_15F:
					num2 = 19;
					string a_ = o__Oo__OOO0_.o__0__.o0o0O_.(this.Oo_0OOO_.o., text.Substring(4, 4), text.Substring(8, 4));
					IL_181:
					num2 = 20;
					this.OoOoo_o.o. = O_0_O_00_.oO0o._oo0oO.(a_);
					IL_191:
					num2 = 21;
					this.oo0_OoOO0OOO.0. = "";
					IL_19F:
					num2 = 22;
					int num4 = 0;
					do
					{
						IL_1A5:
						num2 = 23;
						this.oo0_OoOO0OOO.0. += Conversions.ToString((int)(this.OoOoo_o.o.[num4] % '\t' + '\u0001'));
						IL_1D0:
						num2 = 24;
						num4++;
					}
					while (num4 <= 7);
					IL_1DE:
					num2 = 25;
					int.TryParse(this.oo0_OoOO0OOO.0., out this.O.O__o_0O.);
					IL_1F3:
					num2 = 26;
					int.TryParse(this.o0o.0oo_0., out this.O0o0_O.Oo.);
					IL_208:
					num2 = 27;
					if (Operators.CompareString(o__Oo__OOO0_.MD5Encrypt((this.O.O__o_0O. + this.O0o0_O.Oo.).ToString()), OooOOo.oOO0o__OOO.O__.(), true) != 0 && Operators.CompareString(o__Oo__OOO0_.MD5Encrypt(Math.Abs(this.O.O__o_0O. - this.O0o0_O.Oo.).ToString()), OooOOo.oOO0o__OOO.O__.(), true) != 0)
					{
						goto IL_267;
					}
					IL_260:
					num2 = 28;
					result = true;
					goto IL_26C;
					IL_267:
					num2 = 30;
					result = false;
					IL_26C:
					goto IL_33A;
					IL_271:
					int num5 = num6 + 1;
					num6 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
					IL_2FB:
					goto IL_32F;
					IL_2FD:
					num6 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_30D:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_2FD;
				}
				IL_32F:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_33A:
				if (num6 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x06004AD1 RID: 19153 RVA: 0x0021B7DC File Offset: 0x002199DC
			private string <<EMPTY_NAME>>(int A_0, int A_1)
			{
				int num;
				string result;
				int num6;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					string text = "";
					IL_10:
					num2 = 3;
					A_0 += 1111;
					IL_1B:
					num2 = 4;
					if (A_0 % A_1 != 0)
					{
						goto IL_29;
					}
					IL_22:
					num2 = 5;
					A_0 += 7;
					IL_29:
					num2 = 6;
					int num3 = 1;
					do
					{
						IL_2E:
						num2 = 7;
						int num4 = A_0 / A_1;
						IL_35:
						num2 = 8;
						text += Conversions.ToString(num4);
						IL_47:
						num2 = 9;
						A_0 = (A_0 - A_1 * num4) * 10;
						IL_55:
						num2 = 10;
						num3++;
					}
					while (num3 <= 1000);
					IL_67:
					num2 = 11;
					text = text.Trim(new char[]
					{
						'0'
					});
					IL_7E:
					num2 = 12;
					if (text.Length > 8)
					{
						goto IL_94;
					}
					IL_8B:
					num2 = 13;
					string text2 = text;
					goto IL_AA;
					IL_94:
					num2 = 15;
					text2 = text.Substring(text.Length - 8, 8);
					IL_AA:
					num2 = 16;
					result = text2;
					IL_B0:
					goto IL_146;
					IL_B5:
					int num5 = num6 + 1;
					num6 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
					IL_107:
					goto IL_13B;
					IL_109:
					num6 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_119:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_109;
				}
				IL_13B:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_146:
				if (num6 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x06004AD2 RID: 19154 RVA: 0x0021B954 File Offset: 0x00219B54
			private string <<EMPTY_NAME>>(int A_0)
			{
				int num;
				string result;
				int num5;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					string text = "";
					IL_10:
					num2 = 3;
					string text2 = "lyeshwiqbjs";
					IL_19:
					num2 = 4;
					DateTime dateTime = new DateTime(598950720000000000L).AddDays((double)(A_0 % 9999));
					IL_3C:
					num2 = 5;
					int year = dateTime.Year;
					IL_47:
					num2 = 6;
					int month = dateTime.Month;
					IL_52:
					num2 = 7;
					int day = dateTime.Day;
					IL_5D:
					num2 = 8;
					string text3 = year.ToString();
					IL_68:
					num2 = 9;
					string text4 = "";
					IL_72:
					num2 = 10;
					string str = "";
					IL_7C:
					num2 = 11;
					string str2 = "";
					IL_86:
					num2 = 12;
					int num3 = text3.Length - 1;
					for (int i = 0; i <= num3; i++)
					{
						IL_99:
						num2 = 13;
						text4 += Conversions.ToString(text2[int.Parse(Conversions.ToString(text3[i]))]);
						IL_C4:
						num2 = 14;
					}
					IL_D3:
					num2 = 15;
					if (month >= 10)
					{
						goto IL_FB;
					}
					IL_DC:
					num2 = 16;
					str = "ling" + Conversions.ToString(text2[month]);
					goto IL_130;
					IL_FB:
					num2 = 18;
					if (month != 10)
					{
						goto IL_110;
					}
					IL_104:
					num2 = 19;
					str = "yishi";
					goto IL_130;
					IL_110:
					num2 = 21;
					str = "yishi" + Conversions.ToString(text2[month % 10]);
					IL_130:
					num2 = 22;
					if (day >= 10)
					{
						goto IL_158;
					}
					IL_139:
					num2 = 23;
					str2 = "ling" + Conversions.ToString(text2[day]);
					goto IL_1C4;
					IL_158:
					num2 = 25;
					if (day >= 10)
					{
						goto IL_180;
					}
					IL_161:
					num2 = 26;
					str2 = "ling" + Conversions.ToString(text2[10]);
					goto IL_1C4;
					IL_180:
					num2 = 28;
					str2 = Strings.Mid(text2, day / 10 + 1, 1) + "shi";
					IL_19E:
					num2 = 29;
					if (day % 10 <= 0)
					{
						goto IL_1C4;
					}
					IL_1A9:
					num2 = 30;
					str2 += Strings.Mid(text2, day % 10 + 1, 1);
					IL_1C4:
					num2 = 31;
					foreach (byte b in Encoding.Unicode.GetBytes(str2 + text4 + str))
					{
						IL_1EA:
						num2 = 32;
						text += b.ToString();
						IL_1FD:
						num2 = 33;
					}
					IL_20E:
					num2 = 34;
					result = text;
					IL_214:
					goto IL_2F2;
					IL_219:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_2B3:
					goto IL_2E7;
					IL_2B5:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_2C5:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_2B5;
				}
				IL_2E7:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_2F2:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x04001E5B RID: 7771
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E5C RID: 7772
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E5D RID: 7773
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E5E RID: 7774
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E5F RID: 7775
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E60 RID: 7776
			private int <<EMPTY_NAME>>;

			// Token: 0x04001E61 RID: 7777
			private int <<EMPTY_NAME>>;

			// Token: 0x04001E62 RID: 7778
			private int <<EMPTY_NAME>>;

			// Token: 0x04001E63 RID: 7779
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E64 RID: 7780
			private string <<EMPTY_NAME>>;

			// Token: 0x04001E65 RID: 7781
			private string <<EMPTY_NAME>>;
		}
	}
}
