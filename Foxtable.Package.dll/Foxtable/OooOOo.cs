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
	// Token: 0x02000445 RID: 1093
	[StandardModule]
	internal sealed class OooOOo
	{
		// Token: 0x060047F2 RID: 18418 RVA: 0x001DF7EC File Offset: 0x001DD9EC
		static OooOOo()
		{
			// Note: this type is marked as 'beforefieldinit'.
			int a_ = 4;
			OooOOo.O_o0._0_00. = "";
			OooOOo.OOo0Ooo__o_.oO. = oo0_0OO00O.b("튒ﺜﺞ햠쪢쪤즦", a_);
			OooOOo.O_oOO.0. = "";
			OooOOo.oO_0oo.oo_. = oo0_0OO00O.b("솒\ud994햜좞鶤骨ﲪ\udbac螲얶ﲾ돂臄뷆돈释賌鳎裐诒ꓔ껖믘臚뇜귞鋠\udae2커郦퓨", a_);
			OooOOo.oOOO.__oOOo__o. = "";
		}

		// Token: 0x060047F3 RID: 18419 RVA: 0x001DF848 File Offset: 0x001DDA48
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 17;
			if (Operators.CompareString(OooOOo.O_oOO.0., "", true) == 0)
			{
				OooOOo.O_oOO.0. = oo0_0OO00O.b("얟첡閣슥얧즩ﶫﲭ풱ﲳ킵\ud8bb놿ꇁ釃菅뫇诉", a_);
			}
			return OooOOo.O_oOO.0.;
		}

		// Token: 0x060047F4 RID: 18420 RVA: 0x001DF888 File Offset: 0x001DDA88
		private static string <<EMPTY_NAME>>()
		{
			int a_ = 7;
			return oo0_0OO00O.b("\udd97톙첛\uda9d쎟펡첧잩삯쒱躵\udcb7풻躽떿菃軅ꃇꛉ꫋量ꏓ韗동뇛鳝닟诡胣뗥ꓧ鿩\udceb駭쟯뻱鯳쏵臷ꋹ꯻쯽䇿㼁㤃", a_);
		}

		// Token: 0x060047F5 RID: 18421 RVA: 0x001DF8AC File Offset: 0x001DDAAC
		private static void <<EMPTY_NAME>>(OleDbConnection A_0, DataSet A_1, DataTableCollection A_2, UserInfo A_3, Assembly A_4, DataSet A_5)
		{
			int a_ = 13;
			A_0.Open();
			DataRow[] array = A_0.GetSchema(oo0_0OO00O.b("좛ﾝ슟캡솣향", a_)).Select(oo0_0OO00O.b("잛쪝ﺩﺭ観醵﮹ﺻ薿", a_));
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					string text = Conversions.ToString(array[i][oo0_0OO00O.b("좛\udf9d殮", a_)]);
					if (!O__OO0__O.O0O0.o_..Contains(text))
					{
						OooOOo.o_o_.O_.(A_0, A_2, A_1, text, false, A_3, A_4, A_5, true);
					}
				}
				A_0.Close();
			}
		}

		// Token: 0x060047F6 RID: 18422 RVA: 0x001DF940 File Offset: 0x001DDB40
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0, DataTableCollection A_1, DataSet A_2, string A_3, bool A_4, UserInfo A_5, Assembly A_6, DataSet A_7, bool A_8 = true)
		{
			int a_ = 10;
			BeforeLoadInnerTableEventArgs beforeLoadInnerTableEventArgs = new BeforeLoadInnerTableEventArgs(A_3, oo0_0OO00O.b("릘놚붜", a_), "", A_5);
			O00O0_oo_.OOoo0_00.O0o_O.(A_6, oo0_0OO00O.b("\udb98ﺚﮜ펠욢좦좨쾪솮\udfb0횲잴\ud8b8\ud9ba톼\udabe", a_), new object[]
			{
				beforeLoadInnerTableEventArgs
			}, true, oo0_0OO00O.b("痬", a_), true);
			if (!beforeLoadInnerTableEventArgs.Cancel || !A_8)
			{
				string text;
				if (Operators.CompareString(beforeLoadInnerTableEventArgs.SelectString, "", true) > 0)
				{
					text = beforeLoadInnerTableEventArgs.SelectString;
				}
				else
				{
					if (Operators.CompareString(beforeLoadInnerTableEventArgs.Fields.Trim(), oo0_0OO00O.b("릘놚붜", a_), true) != 0)
					{
						beforeLoadInnerTableEventArgs.Fields = ShareLibriay.ReplaceIgnoreCase(beforeLoadInnerTableEventArgs.Fields, oo0_0OO00O.b("욘튚列爵쾠힢첤솦킨", a_), "");
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("슘욚", a_), "");
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("떘랚", a_), oo0_0OO00O.b("떘", a_));
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Replace(oo0_0OO00O.b("떘랚", a_), oo0_0OO00O.b("떘", a_));
						beforeLoadInnerTableEventArgs.Fields = beforeLoadInnerTableEventArgs.Fields.Trim(new char[]
						{
							','
						});
						beforeLoadInnerTableEventArgs.Fields = oo0_0OO00O.b("슘쒚풜ﮞ쒠춢톤캦쾨튪莮", a_) + beforeLoadInnerTableEventArgs.Fields;
					}
					text = string.Concat(new string[]
					{
						oo0_0OO00O.b("쪘ﺚ爵슠힢薤", a_),
						beforeLoadInnerTableEventArgs.Fields,
						oo0_0OO00O.b("릘\udd9a철莢ﺤ", a_),
						A_3,
						oo0_0OO00O.b("쒘", a_)
					});
					if (Operators.CompareString(beforeLoadInnerTableEventArgs.Filter, "", true) > 0)
					{
						text = text + oo0_0OO00O.b("릘첚爵펠욢薤", a_) + beforeLoadInnerTableEventArgs.Filter;
					}
				}
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, A_0);
				DataTable dataTable = new DataTable();
				if (A_3.StartsWith(oo0_0OO00O.b("쾚킜쾞", a_)))
				{
					dataTable.TableName = A_3.Substring(7);
				}
				else
				{
					dataTable.TableName = A_3;
				}
				if (!dataTable.TableName.StartsWith(oo0_0OO00O.b("삞", a_), StringComparison.CurrentCultureIgnoreCase) && !dataTable.TableName.StartsWith(oo0_0OO00O.b("욘", a_)) && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
				{
					Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace(oo0_0OO00O.b("ꮚ", a_), dataTable.TableName));
					Application.DoEvents();
				}
				oleDbDataAdapter.FillLoadOption = LoadOption.PreserveChanges;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				oleDbDataAdapter.Fill(dataTable);
				dataTable.Columns[oo0_0OO00O.b("욘튚列爵쾠힢첤솦킨", a_)].AutoIncrement = true;
				dataTable.Columns[oo0_0OO00O.b("욘튚列爵쾠힢첤솦킨", a_)].AutoIncrementStep = 1L;
				dataTable.Columns[oo0_0OO00O.b("욘튚列爵쾠힢첤솦킨", a_)].AutoIncrementSeed = 1L;
				if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 0)
				{
					dataTable.Columns[oo0_0OO00O.b("욘튚列爵쾠힢첤솦킨", a_)].AutoIncrementSeed = (long)(Conversions.ToInteger(dataTable.Compute(oo0_0OO00O.b("풘漢랞猪ﲢ쎦첨얪\ud9ac욮ힰ쪲麶", a_), "")) + 1);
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

		// Token: 0x060047F7 RID: 18423 RVA: 0x001DFD04 File Offset: 0x001DDF04
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 1;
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
			Main.oooO.0o_o0o0O0.(OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("첏킑ﶓ쒗", a_));
			bool result;
			if (!A_0.EndsWith(oo0_0OO00O.b("뺏풑ﮓ\udd97", a_), StringComparison.CurrentCultureIgnoreCase))
			{
				MessageBox.Show(oo0_0OO00O.b("鷁漑쟱볲䧄駇ᣭ仩◄勭Ꝛ", a_), oo0_0OO00O.b("䃬꣨", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
								OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("쎏ﮗ벛뒝肟횣즥얧誩", a_) + text + oo0_0OO00O.b("춏", a_), oleDbConnection);
								DataTable dataTable = new DataTable();
								dataTable.TableName = text;
								dataTable.ExtendedProperties.Add(oo0_0OO00O.b("풏\ud997ﺙﶛ풟잡횣", a_), oleDbDataAdapter);
								dataSet2.Tables.Add(dataTable);
								oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
								oleDbDataAdapter.Fill(dataTable);
								O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
								if (Operators.CompareString(text, o0oO0O0_0__.o0oooO.Oo.(), true) == 0)
								{
									dataTable.Columns[oo0_0OO00O.b("憐", a_)].AutoIncrement = true;
									dataTable.Columns[oo0_0OO00O.b("憐", a_)].AutoIncrementStep = 1L;
									if (dataTable.Rows.Count > 0)
									{
										dataTable.Columns[oo0_0OO00O.b("憐", a_)].AutoIncrementSeed = Conversions.ToLong(dataTable.Compute(oo0_0OO00O.b("\udd8f뺕ﺙ떛", a_), "")) + 1L;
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
											oo0_0OO00O.b("얏", a_),
											oooOo.o0_0_o00._.
										});
										if (dataRow != null && Operators.CompareString(dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString(), oo0_0OO00O.b("ꆏ", a_), true) == 0)
										{
											flag2 = true;
										}
									}
									dataRow = dataTable.Rows.Find(new object[]
									{
										oo0_0OO00O.b("횏ﮑ캗ﾙ즟춡쪣", a_),
										oooOo.oOo__.oOo.
									});
									if (dataRow != null)
									{
										num = Conversions.ToDouble(dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
										if (Conversions.ToDouble(dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)]) > 81.0)
										{
											MessageBox.Show(OooOOo.o0._0o.(), oo0_0OO00O.b("䃬꣨", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
											return false;
										}
									}
									if (dataRow != null)
									{
										num2 = Conversions.ToDouble(dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
										if (num2 < 55.0)
										{
											OO_00oOO.FileSys.CopyFile(A_0, A_0 + oo0_0OO00O.b("뺏﶑", a_), true);
											OooOOo.Oo00o_.0.(A_0);
											dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = 81.0;
											OooOOoOOo.oO.Oo_OO.(dataRow);
											oleDbConnection.Close();
											oleDbConnection.Open();
										}
									}
									if (dataRow != null && num2 < 6.0)
									{
										OleDbCommand oleDbCommand = new OleDbCommand();
										oleDbCommand.Connection = oleDbConnection;
										oleDbCommand.CommandText = oo0_0OO00O.b("톏ﺑ몙좛ﾝ슟캡솣蚥", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("춏늑햓ﲗ몙\udf9b첟힡즣좥袧\udcab\udaad\ud8af钳\uddb7승좻", a_);
										oleDbCommand.ExecuteNonQuery();
										oleDbCommand.CommandText = oo0_0OO00O.b("얏ﾙ벛얝", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("춏늑잓몙잛풟쪡念蚥閧誩節톯킱\ud8b3펵骹", a_);
										oleDbCommand.ExecuteNonQuery();
										oleDbCommand.CommandText = oo0_0OO00O.b("톏ﺑ몙좛ﾝ슟캡솣蚥", a_) + o0oO0O0_0__.oO_o_0oo_.O.() + oo0_0OO00O.b("춏늑햓ﲗ몙\udf9b첟힡즣좥袧\udfab\udcad쒯钳ﾵ僚尿薿郁", a_);
										oleDbCommand.ExecuteNonQuery();
										dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = 81.0;
										OooOOoOOo.oO.Oo_OO.(dataRow);
									}
									OooOOo.oO._o0__O0O_OO. = false;
									if (dataRow != null && num2 < 13.0)
									{
										OooOOo.oO._o0__O0O_OO. = true;
										dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = 81.0;
										OooOOoOOo.oO.Oo_OO.(dataRow);
									}
									string text2 = OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("첏킑ﶓ쒗", a_) + OooOOo.ooo_O.0.(A_0) + oo0_0OO00O.b("뺏슑ﾛ낝쒟캡좣", a_);
									dataRow = dataTable.Rows.Find(new object[]
									{
										oo0_0OO00O.b("삏ﮓﲕﶗ蓮캝튟춡풣쎥\udaa7\udea9햫", a_),
										oooOo.oO_.O000o_o.
									});
									if ((dataRow == null && Operators.CompareString(A_0, O00O0_oo_.O00O0O_0.0_oo., true) != 0) & !OooOOo.O_0_.0OoO0_.)
									{
										return false;
									}
									if (dataRow != null && !dataRow.IsNull(oo0_0OO00O.b("펏﶑望ﶙ", a_)))
									{
										string text3 = Conversions.ToString(dataRow[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
										if (!text3.StartsWith(oo0_0OO00O.b("", a_)))
										{
											num = 9.0;
										}
										text3 = O00O0_oo_.OOoo0_00.O0o_O.(text3, dataSet2);
										O__OO0__O.oO_OO0.OOoOO.(projectProperty, text3, '\v');
										if (O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
										{
											flag2 = false;
										}
										if (projectProperty.ProtectBins)
										{
											string a_3 = OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("첏킑ﶓ", a_);
											if (!OooOOo.a(dataTable, a_3))
											{
												Main.O0.oOO00. = SplashFormStateEnum.Close;
												MessageBox.Show(OooOOo.a(), oo0_0OO00O.b("䃬꣨", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
												return false;
											}
										}
										OooOOo.O_o0._0_00. = projectProperty.LoadMessage;
										if (!OO_00oOO.FileSys.FileExists(text2) || Operators.CompareString(projectProperty.AsmAPICrcString, o__Oo__OOO0_.CRCCheckFile(text2), true) != 0 || num2 < 33.0)
										{
											string a_4 = Ooo_.O._00o.(dataTable, "");
											if (OO_00oOO.FileSys.FileExists(text2))
											{
												OO_00oOO.FileSys.DeleteFile(text2);
											}
											Ooo_.O._00o.(a_4, text2, dataTable, true, "", true);
											projectProperty.AsmAPICrcString = o__Oo__OOO0_.CRCCheckFile(text2);
											projectProperty.O0_.O0OO0. = true;
										}
										string text4 = OO_00oOO.FileSys.GetParentPath(A_0) + oo0_0OO00O.b("첏킑ﶓ쒗", a_) + OooOOo.ooo_O.0.(A_0) + oo0_0OO00O.b("뺏슑秊ﾙﾛ躟욡좣쪥", a_);
										if (OO_00oOO.FileSys.FileExists(text4))
										{
											assembly = Assembly.Load(File.ReadAllBytes(text4));
										}
										OooOOo.o00O_0.o. = A_0;
										OooOOo.Oo.O_OO. = O00O0_oo_.oO_0_O.0OoOo.(dataSet2);
										BeforeOpenProjectEventArgs beforeOpenProjectEventArgs = new BeforeOpenProjectEventArgs(A_0);
										if (!O00O0_oo_.Ooo_Oo.O0ooO.(projectProperty))
										{
											O00O0_oo_.OOoo0_00.O0o_O.(assembly, oo0_0OO00O.b("튏秊ﾙ펛얟첡풥잧삩즫춭쒯", a_), new object[]
											{
												beforeOpenProjectEventArgs
											}, true, oo0_0OO00O.b("糧", a_), true);
										}
										if (beforeOpenProjectEventArgs.Cancel)
										{
											OooOOo.o00O_0.o. = "";
											OooOOo.Oo.O_OO. = "";
											return false;
										}
										OO_00oOO.MyTimers.Clear();
										foreach (DataRow dataRow2 in dataTable.Select(oo0_0OO00O.b("쮏욑ﶗ잙벛ꎝ肟", a_) + Conversions.ToString(3)))
										{
											TimerProperty timerProperty = new TimerProperty();
											Timer timer = new Timer();
											if (!dataRow2.IsNull(oo0_0OO00O.b("펏﶑望ﶙ", a_)))
											{
												O__OO0__O.oO_OO0.OOoOO.(timerProperty, o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(dataRow2[oo0_0OO00O.b("펏﶑望ﶙ", a_)]), oo0_0OO00O.b("쒏ﮑ煉", a_), O00O0_oo_.oO_0_O.0OoOo.(dataSet2)), '\v');
											}
											timer.Name = Conversions.ToString(dataRow2[oo0_0OO00O.b("\ude8f煉", a_)]);
											string a_5 = oo0_0OO00O.b("쒏ﮑ煉얙", a_) + timer.Name;
											timer.Tag = a_5;
											timer.Interval = timerProperty.Interval;
											timer.Enabled = timerProperty.Enabled;
											timer.CanPause = timerProperty.CanPause;
											OO_00oOO.MyTimers.Add(Conversions.ToString(dataRow2[oo0_0OO00O.b("\ude8f煉", a_)]), timer);
										}
										O00O0_oo_.O00oO_.0. = true;
									}
								}
								if (Operators.CompareString(text, o0oO0O0_0__.o0oooO.Oo.(), true) == 0 && num2 < 55.0)
								{
									DataTable dataTable2 = dataSet2.Tables[o0oO0O0_0__.o0oooO.Oo.()];
									HashSet<string> hashSet = new HashSet<string>();
									int num3 = 0;
									foreach (DataRow dataRow3 in dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select(oo0_0OO00O.b("쮏욑ﶗ잙벛ꎝ肟", a_) + Conversions.ToString(9), "", DataViewRowState.CurrentRows))
									{
										DataRow dataRow4 = dataTable2.NewRow();
										string[] array3 = dataRow3[oo0_0OO00O.b("\ude8f煉", a_)].ToString().Split(new char[]
										{
											'\t'
										});
										if (array3.Length == 2)
										{
											if (Operators.CompareString(array3[0], "", true) > 0)
											{
												dataRow4[oo0_0OO00O.b("삏ﺕ", a_)] = array3[0];
											}
											dataRow4[oo0_0OO00O.b("\ude8f煉", a_)] = array3[1];
										}
										else
										{
											dataRow4[oo0_0OO00O.b("\ude8f煉", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("\ude8f煉", a_)]);
										}
										dataRow4[oo0_0OO00O.b("쒏", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("쒏", a_)]);
										dataRow4[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = RuntimeHelpers.GetObjectValue(dataRow3[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
										dataRow4[oo0_0OO00O.b("", a_)] = num3;
										num3++;
										dataRow3.Delete();
										dataTable2.Rows.Add(dataRow4);
										if (array3.Length == 2 && !hashSet.Contains(array3[0]))
										{
											hashSet.Add(array3[0]);
											dataRow4 = dataTable2.NewRow();
											dataRow4[oo0_0OO00O.b("\ude8f煉", a_)] = array3[0];
											dataRow4[oo0_0OO00O.b("쒏", a_)] = oooOo.O0_00oOo_0.O.;
											dataRow4[oo0_0OO00O.b("", a_)] = num3;
											num3++;
											dataTable2.Rows.Add(dataRow4);
										}
									}
									OooOOoOOo.OoO_0_OoO_._.(dataTable2, true);
									OooOOoOOo.OoO_0_OoO_._.(dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
								}
								Operators.CompareString(text, o0oO0O0_0__.O.__o__oOo.(), true);
								if (Operators.CompareString(text, o0oO0O0_0__.O0o.oOooOO___O.(), true) == 0)
								{
									if ((dataTable.Rows.Count > 0 || projectProperty.HasUsers || flag2) && dataTable.Rows.Count == 0)
									{
										DataRow dataRow5 = dataTable.NewRow();
										UserProperty userProperty = new UserProperty();
										userProperty.Type = UserTypeEnum.Developer;
										userProperty.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8)));
										dataRow5[oo0_0OO00O.b("\ude8f煉", a_)] = oo0_0OO00O.b("郐䏂鄓", a_);
										dataRow5[oo0_0OO00O.b("쒏", a_)] = UserTypeEnum.Developer;
										dataRow5[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = O__OO0__O.O.__.(userProperty, false, '\v', false);
										dataTable.Rows.Add(dataRow5);
										dataRow5 = dataTable.NewRow();
										userProperty.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8), ShareLibriay.GetRandString(8)));
										userProperty.Type = UserTypeEnum.Administrator;
										dataRow5[oo0_0OO00O.b("\ude8f煉", a_)] = oo0_0OO00O.b("ㇴ铥쳇", a_);
										dataRow5[oo0_0OO00O.b("쒏", a_)] = UserTypeEnum.Administrator;
										dataRow5[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = O__OO0__O.O.__.(userProperty, false, '\v', false);
										dataTable.Rows.Add(dataRow5);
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
										string text5 = "";
										string text6 = "";
										DataRow dataRow6 = dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
										{
											oo0_0OO00O.b("얏", a_),
											oooOo.Oo_o_0_._.
										});
										if (dataRow6 != null)
										{
											text5 = dataRow6[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString();
										}
										dataRow6 = dataSet2.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
										{
											oo0_0OO00O.b("얏", a_),
											oooOo.o__0._0o_00.
										});
										if (dataRow6 != null)
										{
											text6 = dataRow6[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString();
										}
										if (Operators.CompareString(text5, "", true) > 0 && Operators.CompareString(text6, "", true) > 0 && (dictionary.ContainsKey(text5) || dictionary2.ContainsKey(text5)))
										{
											dataTable3 = new DataTable();
											if (dictionary.ContainsKey(text5))
											{
												OleDbDataAdapter oleDbDataAdapter2;
												if (O__OO0__O.OO_.0oo00Oo0O_.(dictionary[text5]))
												{
													oleDbDataAdapter2 = new OleDbDataAdapter(oo0_0OO00O.b("쎏ﮗ벛뒝肟횣즥얧誩", a_) + text6, dictionary[text5]);
												}
												else
												{
													if (!text6.StartsWith(oo0_0OO00O.b("쮏", a_)))
													{
														text6 = oo0_0OO00O.b("쮏", a_) + text6 + oo0_0OO00O.b("춏", a_);
													}
													oleDbDataAdapter2 = new OleDbDataAdapter(oo0_0OO00O.b("쎏ﮗ벛뒝肟횣즥얧誩", a_) + text6, dictionary[text5]);
												}
												oleDbDataAdapter2.Fill(dataTable3);
												O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter2);
												dataTable3.ExtendedProperties.Add(oo0_0OO00O.b("풏\ud997ﺙﶛ풟잡횣", a_), oleDbDataAdapter2);
											}
											else
											{
												OO00OOO oo00OOO = dictionary2[text5];
												HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
												httpClient.FormData[oo0_0OO00O.b("톏ﾕ", a_)] = 1.ToString();
												if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
												{
													httpClient.Select = oo0_0OO00O.b("쎏ﮗ벛뒝肟횣즥얧誩", a_) + text6;
												}
												else
												{
													if (!text6.StartsWith(oo0_0OO00O.b("쮏", a_)))
													{
														text6 = oo0_0OO00O.b("쮏", a_) + text6 + oo0_0OO00O.b("춏", a_);
													}
													httpClient.Select = oo0_0OO00O.b("쎏ﮗ벛뒝肟횣즥얧誩", a_) + text6;
												}
												dataTable3 = httpClient.GetBaseDataTable();
												DataTable dataTable4 = new DataTable(dataTable3, null, null, text6, null);
												dataTable4.ConnectionName = text5;
												dataTable4.DataServer = httpClient.O_.OO_00O0o.;
												dataTable4.UpdateServer = httpClient.O_.OO_00O0o.;
												dataTable4.UpdateColumns = (List<string>)dataTable3.ExtendedProperties[oo0_0OO00O.b("얏ﾙ\udf9b첟힡즣좥\udba7", a_)];
												dataTable3.ExtendedProperties.Clear();
												dataTable3.ExtendedProperties.Add(oo0_0OO00O.b("잏쎕ﺙﶛ얟킡", a_), dataTable4);
											}
											foreach (DataRow dataRow7 in dataTable.Select(oo0_0OO00O.b("쮏욑ﶗ잙벛ꎝ肟", a_) + Conversions.ToString(0) + oo0_0OO00O.b("낏\udd91뚕쎗캙얟ﾡ蒣鮥袧", a_) + Conversions.ToString(1)))
											{
												DataRow dataRow8 = dataTable3.NewRow();
												dataRow8[oo0_0OO00O.b("\ude8f煉", a_)] = RuntimeHelpers.GetObjectValue(dataRow7[oo0_0OO00O.b("\ude8f煉", a_)]);
												dataRow8[oo0_0OO00O.b("쒏", a_)] = RuntimeHelpers.GetObjectValue(dataRow7[oo0_0OO00O.b("쒏", a_)]);
												dataRow8[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = RuntimeHelpers.GetObjectValue(dataRow7[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
												dataTable3.Rows.Add(dataRow8);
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
													DataRow dataRow9 = (DataRow)obj2;
													if (Conversions.ToInteger(dataRow9[oo0_0OO00O.b("쒏", a_)]) == 4)
													{
														userInfo = new UserInfo();
														userInfo.Type = UserTypeEnum.User;
														userInfo.Default = true;
														userInfo.Name = dataRow9[oo0_0OO00O.b("\ude8f煉", a_)].ToString();
														if (!dataRow9.IsNull(oo0_0OO00O.b("펏﶑望ﶙ", a_)))
														{
															UserProperty userProperty2 = new UserProperty();
															O__OO0__O.oO_OO0.OOoOO.(userProperty2, dataRow9[oo0_0OO00O.b("펏﶑望ﶙ", a_)].ToString(), '\v');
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
										userInfo.Name = oo0_0OO00O.b("郐䏂鄓", a_);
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
					dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns.Add(oo0_0OO00O.b("풏ﾙ", a_), typeof(bool));
					dataSet2.Relations.Add(oo0_0OO00O.b("\udf8f\ude99ﶛ솟쮣펥\udaa7즩즫", a_), dataSet2.Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Columns[oo0_0OO00O.b("\ude8f煉", a_)], dataSet2.Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Columns[oo0_0OO00O.b("풏쮗쎟잡", a_)]);
					dataSet2.Relations.Add(oo0_0OO00O.b("슏ﮑ", a_), dataSet2.Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Columns[oo0_0OO00O.b("\udb8f", a_)], dataSet2.Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Columns[oo0_0OO00O.b("삏힛ﮝ\ud99f", a_)]);
					dataSet2.Relations.Add(oo0_0OO00O.b("펏﶑煉鍊풟", a_), dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns[oo0_0OO00O.b("\udb8f", a_)], dataSet2.Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Columns[oo0_0OO00O.b("삏힛ﮝ\ud99f", a_)]);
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
							Ooo_.o0.0_OO.(dataSet2.Tables[o0oO0O0_0__.O.__o__oOo.()]);
							flag3 = true;
						}
						if (flag3)
						{
							O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, true);
						}
						O00O0_oo_.Oo.O_. = Foxtable.My.c.oo0o__o00O._.().FileSystem.GetParentPath(A_0) + oo0_0OO00O.b("첏\udb91煉ﾗﾙ슝", a_);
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
					catch (Exception a_6)
					{
						O0_0_O__.o0OOo__._o.(a_6, "");
						Application.Exit();
					}
					if (num > 0.0 && num < 10.0)
					{
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, true);
						DataTable dataTable5 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
						DataRow dataRow10 = null;
						if (num == 9.0)
						{
							O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
						}
						DataRow dataRow11 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("얏\udf97킟톡", a_),
							oooOo.O.__0_0oo.
						});
						if (dataRow11 != null)
						{
							try
							{
								foreach (object obj3 in dataTable5.Rows)
								{
									DataRow dataRow12 = (DataRow)obj3;
									if (Conversions.ToInteger(dataRow12[oo0_0OO00O.b("쒏", a_)]) == 5)
									{
										dataRow10 = dataRow12;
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
							if (dataRow10 == null)
							{
								dataRow10 = dataTable5.NewRow();
								dataRow10[oo0_0OO00O.b("\ude8f煉", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.Groups);
								dataRow10[oo0_0OO00O.b("쒏", a_)] = UserTypeEnum.Groups;
								dataTable5.Rows.Add(dataRow10);
							}
							dataRow10[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = RuntimeHelpers.GetObjectValue(dataRow11[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
							dataRow11.Delete();
							OooOOoOOo.OoO_0_OoO_._.(dataTable5, true);
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
						}
						dataRow11 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("얏쪗ﮝ펟", a_),
							oooOo.O.__0_0oo.
						});
						dataRow10 = null;
						if (dataRow11 != null)
						{
							try
							{
								foreach (object obj4 in dataTable5.Rows)
								{
									DataRow dataRow13 = (DataRow)obj4;
									if (Conversions.ToInteger(dataRow13[oo0_0OO00O.b("쒏", a_)]) == 6)
									{
										dataRow10 = dataRow13;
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
							if (dataRow10 == null)
							{
								dataRow10 = dataTable5.NewRow();
								dataRow10[oo0_0OO00O.b("\ude8f煉", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.Roles);
								dataRow10[oo0_0OO00O.b("쒏", a_)] = UserTypeEnum.Roles;
								dataTable5.Rows.Add(dataRow10);
							}
							dataRow10[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = RuntimeHelpers.GetObjectValue(dataRow11[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
							dataRow11.Delete();
							OooOOoOOo.OoO_0_OoO_._.(dataTable5, true);
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
						}
						dataRow11 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							oo0_0OO00O.b("톏蓮힝캟쒡쮣", a_),
							oooOo.oO.o0OoOoo.
						});
						dataRow10 = null;
						if (dataRow11 != null)
						{
							try
							{
								foreach (object obj5 in dataTable5.Rows)
								{
									DataRow dataRow14 = (DataRow)obj5;
									if (Conversions.ToInteger(dataRow14[oo0_0OO00O.b("쒏", a_)]) == 7)
									{
										dataRow10 = dataRow14;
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
							if (dataRow10 == null)
							{
								dataRow10 = dataTable5.NewRow();
								dataRow10[oo0_0OO00O.b("\ude8f煉", a_)] = Enum.GetName(typeof(UserTypeEnum), UserTypeEnum.AttatchInfo);
								dataRow10[oo0_0OO00O.b("쒏", a_)] = UserTypeEnum.AttatchInfo;
								dataTable5.Rows.Add(dataRow10);
							}
							dataRow10[oo0_0OO00O.b("펏﶑望ﶙ", a_)] = RuntimeHelpers.GetObjectValue(dataRow11[oo0_0OO00O.b("펏﶑望ﶙ", a_)]);
							dataRow11.Delete();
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
				catch (Exception a_7)
				{
					O0_0_O__.o0OOo__._o.(a_7, "");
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

		// Token: 0x060047F8 RID: 18424 RVA: 0x001E1B20 File Offset: 0x001DFD20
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

		// Token: 0x060047F9 RID: 18425 RVA: 0x001E1BA4 File Offset: 0x001DFDA4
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

		// Token: 0x060047FA RID: 18426 RVA: 0x001E1C1C File Offset: 0x001DFE1C
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static void <<EMPTY_NAME>>(Dictionary<string, OleDbConnection> A_0, Dictionary<string, OO00OOO> A_1, Dictionary<string, OoOO00> A_2, DataSet A_3, DataRow A_4, Assembly A_5, string A_6, UserInfo A_7, ProjectProperty A_8)
		{
			int a_ = 3;
			OoOO00 ooOO = new OoOO00();
			string text = o__Oo__OOO0_.oo00__O0_._oO.(Conversions.ToString(A_4[oo0_0OO00O.b("톑ﮓﾙﾛ즟춡쪣\udca7\ud8a9얫삭힯", a_)]), O00O0_oo_.oO_0_O.0OoOo.(A_3), o0oO0O0_0__.o_o_oOo_O_._.());
			BeforeConnectOuterDataSourceEventArgs beforeConnectOuterDataSourceEventArgs = new BeforeConnectOuterDataSourceEventArgs(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), text, A_6, A_7);
			O00O0_oo_.OOoo0_00.O0o_O.(A_5, oo0_0OO00O.b("킑鍊\udd9d쾟첡쪣쎥쮧\udea9\udbad쒯ힱ욳\ud9b7캹\uddbb꾿럁뛃ꗅ귇", a_), new object[]
			{
				beforeConnectOuterDataSourceEventArgs
			}, true, oo0_0OO00O.b("童", a_), true);
			text = beforeConnectOuterDataSourceEventArgs.ConnectionString;
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			if (!text.StartsWith(oo0_0OO00O.b("晴ꂙ뎛놝", a_), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(oo0_0OO00O.b("晴ꚛ놝辟", a_), StringComparison.OrdinalIgnoreCase))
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
					A_0.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), oleDbConnection);
					A_2.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), ooOO);
				}
				else if (oo00OOO.o_oo0O.0.())
				{
					A_1.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), oo00OOO);
				}
			}
			catch (Exception ex)
			{
				Main.O0.oOO00. = SplashFormStateEnum.Hide;
				MessageBox.Show(oo0_0OO00O.b("觃滍背瀇䐖㧸벝", a_) + Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]) + oo0_0OO00O.b("낑ꗊ댘鑨洒젛旡Ǥꓕﳷ냇꣸篺꤫ꉒ紾˔ਸ\ud8ca죒퓚䈯ᯞ韤윺", a_), oo0_0OO00O.b("謄笘", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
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
						if (!text.StartsWith(oo0_0OO00O.b("晴ꂙ뎛놝", a_), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(oo0_0OO00O.b("晴ꚛ놝辟", a_), StringComparison.OrdinalIgnoreCase))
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
							A_0.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), oleDbConnection);
							A_2.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), ooOO);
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
							A_1.Add(Conversions.ToString(A_4[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]), oo00OOO);
						}
						if (o_u3000_u3002_u3002_u3000_u3000_u.OoO_.__0oo.().Checked)
						{
							A_4[oo0_0OO00O.b("톑ﮓﾙﾛ즟춡쪣\udca7\ud8a9얫삭힯", a_)] = o__Oo__OOO0_.o__0__.o0o0O_.(text, O00O0_oo_.oO_0_O.0OoOo.(A_3), o0oO0O0_0__.o_o_oOo_O_._.());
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

		// Token: 0x060047FB RID: 18427 RVA: 0x001E1FBC File Offset: 0x001E01BC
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

		// Token: 0x060047FC RID: 18428 RVA: 0x001E2048 File Offset: 0x001E0248
		internal static void <<EMPTY_NAME>>(DataRow A_0, Dictionary<string, OleDbConnection> A_1, Dictionary<string, OO00OOO> A_2, Dictionary<string, OoOO00> A_3, DataSet A_4, DataSet A_5, DataTableCollection A_6, UserInfo A_7, Assembly A_8, OleDbConnection A_9, bool A_10, bool A_11 = true, ProjectProperty A_12 = null)
		{
			int a_ = 11;
			if (A_12 == null)
			{
				A_12 = O00O0_oo_.O__o00o0.Ooo.;
			}
			OtherTableTypeEnum otherTableTypeEnum = (OtherTableTypeEnum)Conversions.ToInteger(A_0[oo0_0OO00O.b("캙얟", a_)]);
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			string a_2 = "";
			string a_3 = Conversions.ToString(A_0[oo0_0OO00O.b("풙ﶛ얟", a_)]);
			if (A_0.IsNull(oo0_0OO00O.b("\ude99ﶛ솟쮣펥\udaa7즩즫", a_)) || Operators.CompareString(A_0[oo0_0OO00O.b("\ude99ﶛ솟쮣펥\udaa7즩즫", a_)].ToString(), "", true) == 0)
			{
				oleDbConnection = A_9;
			}
			else
			{
				string key = Conversions.ToString(A_0[oo0_0OO00O.b("\ude99ﶛ솟쮣펥\udaa7즩즫", a_)]);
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
				O__OO0__O.oO_OO0.OOoOO.(outerTableSetting, Conversions.ToString(A_0[oo0_0OO00O.b("쪙킟잡횣튥톧", a_)]), '\v');
				text = O__OO0__O.o_o__0._Oo.(outerTableSetting, a_4);
				a_2 = outerTableSetting.SourceTable;
			}
			else
			{
				text = Conversions.ToString(A_0[oo0_0OO00O.b("쪙킟잡횣튥톧", a_)]);
				if (text.StartsWith(oo0_0OO00O.b("", a_)) && text.EndsWith(oo0_0OO00O.b("", a_)))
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
			BeforeLoadOuterTableEventArgs beforeLoadOuterTableEventArgs = new BeforeLoadOuterTableEventArgs(Conversions.ToString(A_0[oo0_0OO00O.b("풙ﶛ얟", a_)]), text, A_7);
			O00O0_oo_.OOoo0_00.O0o_O.(A_8, oo0_0OO00O.b("\ud899鍊쾟킡솣잧쮩좫얯욱톳쒵\udbb9\udebb튽ꖿ", a_), new object[]
			{
				beforeLoadOuterTableEventArgs
			}, true, oo0_0OO00O.b("狭", a_), true);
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
						httpClient.FormData[oo0_0OO00O.b("\udb99ﾛ즟춡쪣", a_)] = 1.ToString();
					}
					else
					{
						httpClient.FormData[oo0_0OO00O.b("\udb99ﾛ즟춡쪣", a_)] = 2.ToString();
					}
				}
				OooOOo.O0o_ooo.o.(oleDbConnection, text, a_3, A_5, A_6, a_2, A_10, A_9, A_7, A_4, 30, A_12, A_0[oo0_0OO00O.b("\ude99ﶛ솟쮣펥\udaa7즩즫", a_)].ToString(), httpClient);
			}
		}

		// Token: 0x060047FD RID: 18429 RVA: 0x001E2398 File Offset: 0x001E0598
		internal static void <<EMPTY_NAME>>(OleDbConnection A_0, string A_1, string A_2, DataSet A_3, DataTableCollection A_4, string A_5, bool A_6, OleDbConnection A_7, UserInfo A_8, DataSet A_9, int A_10 = 30, ProjectProperty A_11 = null, string A_12 = "", HttpClient A_13 = null)
		{
			int a_ = 3;
			if (A_11 == null)
			{
				A_11 = O00O0_oo_.O__o00o0.Ooo.;
			}
			DataTable dataTable = null;
			OleDbDataAdapter oleDbDataAdapter = null;
			if (Operators.CompareString(A_2, "", true) > 0 && !A_2.StartsWith(oo0_0OO00O.b("잗", a_), StringComparison.CurrentCultureIgnoreCase) && !A_2.StartsWith(oo0_0OO00O.b("춑", a_)) && Operators.CompareString(OooOOo.O_o0._0_00., "", true) > 0)
			{
				Main.ProcessForm.O0O.O_O000o0O.(OooOOo.O_o0._0_00..Replace(oo0_0OO00O.b("꒓", a_), A_2));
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
						if (Operators.CompareString(A_5, oo0_0OO00O.b("궑", a_), true) == 0)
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
					if (Operators.CompareString(A_5, oo0_0OO00O.b("궑", a_), true) == 0)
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
							if (Operators.CompareString(dataColumn.ColumnName, oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_), true) == 0)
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
				if (dataTable.PrimaryKey.Length == 1 && Operators.CompareString(dataTable.PrimaryKey[0].ColumnName, oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_), true) == 0 && !dataTable.PrimaryKey[0].AutoIncrement)
				{
					dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrement = true;
					dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrementStep = 1L;
					dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrementSeed = 1L;
					if (dataTable.Rows.Count > 0 && dataTable.Rows.Count > 0)
					{
						dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrementSeed = (long)(Conversions.ToInteger(dataTable.Compute(oo0_0OO00O.b("\udf91낗솙쎛힝쒟잡쪣튥솧첩햫馯", a_), "")) + 1);
					}
				}
				try
				{
					foreach (object obj2 in dataTable.Columns)
					{
						DataColumn dataColumn2 = (DataColumn)obj2;
						if (dataColumn2.ColumnName.StartsWith(oo0_0OO00O.b("삓\udb95좗\ud999킛캝", a_)))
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
						dataTable2.UpdateColumns = (List<string>)dataTable2.BaseTable.ExtendedProperties[oo0_0OO00O.b("작聯鍊\udd9d쾟캡톣쮥욧\ud9a9", a_)];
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
				MessageBox.Show(oo0_0OO00O.b("㋃︝몗", a_) + A_2 + oo0_0OO00O.b("낑ꗊ댘鑨簒嫥蜈伔䏮쯃鲥ꖧꂩ", a_) + ex.ToString(), oo0_0OO00O.b("謄笘", a_), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x060047FE RID: 18430 RVA: 0x001E291C File Offset: 0x001E0B1C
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

		// Token: 0x060047FF RID: 18431 RVA: 0x001E2988 File Offset: 0x001E0B88
		internal static string <<EMPTY_NAME>>(string A_0 = "")
		{
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				A_0 = OO_00oOO.ProjectFile;
			}
			return Path.GetFileNameWithoutExtension(A_0);
		}

		// Token: 0x06004800 RID: 18432 RVA: 0x001E29A8 File Offset: 0x001E0BA8
		internal static void <<EMPTY_NAME>>(DataRow A_0, DataSet A_1, DataSet A_2, DataTableCollection A_3, bool A_4)
		{
			int a_ = 3;
			DataTable dataTable = new DataTable();
			dataTable.TableName = Conversions.ToString(A_0[oo0_0OO00O.b("\udc91ﮕﶗ", a_)]);
			dataTable.Columns.Add(oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_), typeof(int), "");
			dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrement = true;
			dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)].AutoIncrementStep = 1L;
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns[oo0_0OO00O.b("춑\udd93ﶗ욟\udba1", a_)]
			};
			A_2.Tables.Add(dataTable);
			try
			{
				foreach (object obj in A_1.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Operators.CompareString(dataTable.TableName, Conversions.ToString(dataRow[oo0_0OO00O.b("욑ﾙ", a_)]), true) == 0)
					{
						string text = Conversions.ToString(dataRow[oo0_0OO00O.b("톑ﮓ歹", a_)]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow[oo0_0OO00O.b("횑聯캙얟", a_)]);
						int a_2;
						if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow.IsNull(oo0_0OO00O.b("\udf91ﾙ劣풟쪡", a_)))
						{
							a_2 = Conversions.ToInteger(dataRow[oo0_0OO00O.b("\udf91ﾙ劣풟쪡", a_)]);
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

		// Token: 0x06004801 RID: 18433 RVA: 0x001E2BFC File Offset: 0x001E0DFC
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

		// Token: 0x06004802 RID: 18434 RVA: 0x001E2C9C File Offset: 0x001E0E9C
		private static void <<EMPTY_NAME>>(DataSet A_0, DataTableCollection A_1, DataSet A_2)
		{
			int a_ = 19;
			try
			{
				foreach (object obj in A_0.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = Conversions.ToString(dataRow[oo0_0OO00O.b("얣쒥쒧쾩", a_)]);
					if (A_1.Contains(text) && !A_1[text].frd_IsTemporary)
					{
						string text2 = Conversions.ToString(dataRow[oo0_0OO00O.b("쮣쪥\udda7잩슫", a_)]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow[oo0_0OO00O.b("얣튥즧ﺩ햫\udead햯", a_)]);
						int a_2;
						if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow.IsNull(oo0_0OO00O.b("얣\udea5쒧쾩슫즭쒯\udab1", a_)))
						{
							a_2 = Conversions.ToInteger(dataRow[oo0_0OO00O.b("얣\udea5쒧쾩슫즭쒯\udab1", a_)]);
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

		// Token: 0x06004803 RID: 18435 RVA: 0x001E2E18 File Offset: 0x001E1018
		private static void <<EMPTY_NAME>>(DataSet A_0, DataTableCollection A_1, DataSet A_2)
		{
			int a_ = 13;
			foreach (DataRow dataRow in A_0.Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Select("", "", DataViewRowState.CurrentRows))
			{
				string text = Conversions.ToString(dataRow[oo0_0OO00O.b("좛ﾝ슟캡솣", a_)]);
				if (A_1.Contains(text))
				{
					string text2 = Conversions.ToString(dataRow[oo0_0OO00O.b("\udf9b첟힡즣좥", a_)]);
					string text3 = Conversions.ToString(dataRow[oo0_0OO00O.b("\ud99b킟킡솣향\udba7쎩쎫삭", a_)]);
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
								oo0_0OO00O.b("糾䯱ꛃ說", a_),
								text,
								oo0_0OO00O.b("솛ⓩ說", a_),
								text2,
								oo0_0OO00O.b("솛觏ⓩ쨩ᨬꧺᘬ쓖雥钭붯뢱", a_),
								text3,
								oo0_0OO00O.b("醛钝⋆㻆쫛㳾쀯ᐦꏴ仈崤柝괦夾둈껷绨냳ူ喺䂵슑\udf95亿솟㺴᚞벩㒶㥞퐨祉钕⥖₷ކ沑验芈閑箸\udd97튧閞随瞴粤୦瑦㩕ὕ䝫챞ṁ뉃ᔣ\ud944ᤧ䉗ᴫ窋楤剄䉸뽜⯖", a_)
							}), oo0_0OO00O.b("䳸ꓤ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
							O0_0_O__.o0OOo__._o.(a_2, "");
						}
					}
				}
			}
		}

		// Token: 0x06004804 RID: 18436 RVA: 0x001E2FAC File Offset: 0x001E11AC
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

		// Token: 0x06004805 RID: 18437 RVA: 0x001E3018 File Offset: 0x001E1218
		internal static void <<EMPTY_NAME>>(DataRow A_0, DataSet A_1)
		{
			int a_ = 12;
			string text = "";
			fxDataRelationProperty fxDataRelationProperty = new fxDataRelationProperty();
			if (A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("쮚ﲜ쒠춢톤좨즪솬쪮", a_)])) && A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("\ud89a춠잢욦쮨잪좬", a_)])))
			{
				try
				{
					if (A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("쮚ﲜ쒠춢톤좨즪솬쪮", a_)])) && A_1.Tables.Contains(Conversions.ToString(A_0[oo0_0OO00O.b("\ud89a춠잢욦쮨잪좬", a_)])))
					{
						O__OO0__O.oO_OO0.OOoOO.(fxDataRelationProperty, Conversions.ToString(A_0[oo0_0OO00O.b("쮚토욢힤펦킨", a_)]), '\v');
						text = Conversions.ToString(A_0[oo0_0OO00O.b("햚ﲜ쒠", a_)]);
						DataTable dataTable = A_1.Tables[Conversions.ToString(A_0[oo0_0OO00O.b("쮚ﲜ쒠춢톤좨즪솬쪮", a_)])];
						DataTable dataTable2 = A_1.Tables[Conversions.ToString(A_0[oo0_0OO00O.b("\ud89a춠잢욦쮨잪좬", a_)])];
						string[] array = Conversions.ToString(A_0[oo0_0OO00O.b("쮚ﲜ쒠춢톤욨잪\udeac", a_)]).Split(oo0_0OO00O.b("銚", a_).ToCharArray());
						string[] array2 = Conversions.ToString(A_0[oo0_0OO00O.b("\ud89a춠잢좦얨\ud8aa", a_)]).Split(oo0_0OO00O.b("銚", a_).ToCharArray());
						DataColumn[] array3 = new DataColumn[array.Length - 1 + 1];
						DataColumn[] array4 = new DataColumn[array2.Length - 1 + 1];
						int num = array.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (!dataTable.Columns.Contains(array[i]) || !dataTable2.Columns.Contains(array2[i]))
							{
								MessageBox.Show(oo0_0OO00O.b("뮚蛎旀틱铽舫讨", a_) + text + oo0_0OO00O.b("靥髿ׅ◖탳냴ꓦ藻만됰䇯Ḽ韤\udd2e멅", a_), oo0_0OO00O.b("䯹꟥", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
					MessageBox.Show(oo0_0OO00O.b("뮚蛎旀틱铽舫讨", a_) + text + oo0_0OO00O.b("릚酣Í䇶륝", a_) + ex.Message, oo0_0OO00O.b("䯹꟥", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06004806 RID: 18438 RVA: 0x001E3340 File Offset: 0x001E1540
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

		// Token: 0x06004807 RID: 18439 RVA: 0x001E3428 File Offset: 0x001E1628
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

		// Token: 0x06004808 RID: 18440 RVA: 0x001E34F4 File Offset: 0x001E16F4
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

		// Token: 0x06004809 RID: 18441 RVA: 0x001E35AC File Offset: 0x001E17AC
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			return false;
		}

		// Token: 0x0600480A RID: 18442 RVA: 0x001E35B0 File Offset: 0x001E17B0
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 13;
			OO_00oOO.FileSys.CopyFile(A_0, A_0 + oo0_0OO00O.b("늛첟욡", a_), true);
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
			table.Columns.Append(oo0_0OO00O.b("瞧", a_), ADOX.DataTypeEnum.adInteger, 0);
			table.Columns.Append(oo0_0OO00O.b("튛ﾝ춟잡", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("첛ﾝ풟쪡", a_), ADOX.DataTypeEnum.adVarWChar, 64);
			table.Columns.Append(oo0_0OO00O.b("좛킟잡", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
			table.Columns.Append(oo0_0OO00O.b("\udf9b캟쒡춣솥", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
			table.Columns.Append(oo0_0OO00O.b("풟", a_), ADOX.DataTypeEnum.adInteger, 0);
			table.Columns[oo0_0OO00O.b("\udf9b캟쒡춣솥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			table.Columns[oo0_0OO00O.b("풟", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			table.Columns[oo0_0OO00O.b("첛ﾝ풟쪡", a_)].Attributes = ColumnAttributesEnum.adColNullable;
			index.Name = oo0_0OO00O.b("첛즟쾡얣풥톧즫힭", a_);
			index.Columns.Append(oo0_0OO00O.b("瞧", a_), ADOX.DataTypeEnum.adVarWChar, 0);
			index.PrimaryKey = true;
			index.Unique = true;
			table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
			((_Catalog)catalogClass).Tables.Append(table);
			connection.Close();
		}

		// Token: 0x0600480B RID: 18443 RVA: 0x001E37B4 File Offset: 0x001E19B4
		internal static void <<EMPTY_NAME>>(DataSet A_0)
		{
			int a_ = 2;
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
					oo0_0OO00O.b("손杖ﶖﲘ횞얠욢쮤펦삨춪풬", a_),
					oooOo.o__OO_oOO.o0_0.
				});
				IL_63:
				num = 4;
				dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)] = text;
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
				dataRow[oo0_0OO00O.b("\udf90", a_)] = oo0_0OO00O.b("손杖ﶖﲘ횞얠욢쮤펦삨춪풬", a_);
				IL_D1:
				num = 11;
				dataRow[oo0_0OO00O.b("얐", a_)] = oooOo.OO.O_0o0O0.;
				IL_F0:
				num = 12;
				dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)] = o__Oo__OOO0_.o__0__.o0o0O_.(text, text2, text3);
				IL_113:
				num = 13;
				dataTable.Rows.Add(dataRow);
				IL_123:
				num = 14;
				dataRow = A_0.Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_13D:
				num = 15;
				dataRow[oo0_0OO00O.b("\udf90", a_)] = oo0_0OO00O.b("햐ﲒ杖ﺚ", a_);
				IL_163:
				num = 16;
				dataRow[oo0_0OO00O.b("얐", a_)] = oooOo.o_OO0000_0.0.;
				IL_182:
				num = 17;
				dataRow[oo0_0OO00O.b("튐ﲒﮔﲚ", a_)] = text2 + text3;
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

		// Token: 0x0600480C RID: 18444 RVA: 0x001E3A44 File Offset: 0x001E1C44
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

		// Token: 0x0600480D RID: 18445 RVA: 0x001E3B28 File Offset: 0x001E1D28
		internal static string <<EMPTY_NAME>>(string A_0, string A_1)
		{
			int a_ = 11;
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
				string text = oo0_0OO00O.b("ꮙ겛겝钟", a_);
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
				string text7 = oo0_0OO00O.b("춙\ud99b\udc9d", a_);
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
				left = oo0_0OO00O.b("ꮙ", a_);
				IL_A9:
				num2 = 14;
				if (Conversion.Val(text) != 0.0)
				{
					goto IL_D1;
				}
				IL_BE:
				num2 = 15;
				left = oo0_0OO00O.b("", a_);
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
				if (text.IndexOf(oo0_0OO00O.b("뒙", a_)) < 0)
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
				left = oo0_0OO00O.b("", a_);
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
							if (num3 == 0L || text4.Length < 4 || text3.EndsWith(oo0_0OO00O.b("ꪙ", a_)))
							{
								IL_200:
								num2 = 36;
								text6 = text5 + oo0_0OO00O.b("", a_) + text6;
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
				text6 = text6.Replace(oo0_0OO00O.b("", a_), "");
				IL_28F:
				num2 = 48;
				text6 = text6.Replace(oo0_0OO00O.b("", a_), oo0_0OO00O.b("", a_));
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
				text6 = oo0_0OO00O.b("늛", a_);
				goto IL_30E;
				IL_2F4:
				num2 = 53;
				text6 += oo0_0OO00O.b("", a_);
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
				text6 += oo0_0OO00O.b("", a_).PadLeft(num5, 'z');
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

		// Token: 0x0600480E RID: 18446 RVA: 0x001E408C File Offset: 0x001E228C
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

		// Token: 0x0600480F RID: 18447 RVA: 0x001E40CC File Offset: 0x001E22CC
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

		// Token: 0x06004810 RID: 18448 RVA: 0x001E4150 File Offset: 0x001E2350
		internal static bool <<EMPTY_NAME>>()
		{
			short a_ = 0;
			string text = "";
			return Oo0OO_oo.Oo0_o_.0_o.(a_, ref text) == 0;
		}

		// Token: 0x06004811 RID: 18449 RVA: 0x001E4174 File Offset: 0x001E2374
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

		// Token: 0x06004812 RID: 18450 RVA: 0x001E42D0 File Offset: 0x001E24D0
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

		// Token: 0x06004813 RID: 18451 RVA: 0x001E4534 File Offset: 0x001E2734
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

		// Token: 0x06004814 RID: 18452 RVA: 0x001E46B4 File Offset: 0x001E28B4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int a_ = 0;
			string text = "";
			A_0 = o__Oo__OOO0_.MD5Encrypt(A_0.ToUpper());
			foreach (char c in A_0)
			{
				if (char.IsLetter(c) || char.IsDigit(c))
				{
					text += Conversions.ToString(c);
				}
			}
			return oo0_0OO00O.b("캎", a_) + Strings.Left(text, 16);
		}

		// Token: 0x06004815 RID: 18453 RVA: 0x001E4730 File Offset: 0x001E2930
		internal static bool a(DataTable A_0, string A_1)
		{
			int a_ = 7;
			DataRow dataRow = A_0.Rows.Find(new object[]
			{
				oo0_0OO00O.b("튕쾟톡", a_),
				oooOo.O0._o0.
			});
			bool result;
			if (dataRow == null || dataRow.IsNull(oo0_0OO00O.b("햕瀞잟", a_)))
			{
				result = false;
			}
			else
			{
				string[] array = dataRow[oo0_0OO00O.b("햕瀞잟", a_)].ToString().Split(new char[]
				{
					'\t'
				});
				int num = array.Length - 2;
				for (int i = 0; i <= num; i += 2)
				{
					string text = A_1 + oo0_0OO00O.b("쪕", a_) + array[i];
					if (!OO_00oOO.FileSys.FileExists(text))
					{
						return false;
					}
					if (Operators.CompareString(o__Oo__OOO0_.CRCCheckFile(text), array[i + 1], true) != 0)
					{
						return false;
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06004816 RID: 18454 RVA: 0x001E481C File Offset: 0x001E2A1C
		private static string a()
		{
			byte[] array = new byte[48];
			array[0] = 230;
			array[1] = 137;
			array[2] = 190;
			array[3] = 228;
			array[4] = 184;
			array[5] = 141;
			array[6] = 229;
			array[7] = 136;
			array[8] = 176;
			array[9] = 229;
			array[10] = 191;
			array[11] = 133;
			array[12] = 232;
			array[13] = 166;
			array[14] = 129;
			array[15] = 231;
			array[16] = 154;
			array[17] = 132;
			array[18] = 68;
			array[19] = 76;
			array[20] = 76;
			array[21] = 230;
			array[22] = 150;
			array[23] = 135;
			array[24] = 228;
			array[25] = 187;
			array[26] = 182;
			array[27] = 44;
			array[28] = 230;
			array[29] = 151;
			array[30] = 160;
			array[31] = 230;
			array[32] = 179;
			array[33] = 149;
			array[34] = 230;
			array[35] = 137;
			array[36] = 147;
			array[37] = 229;
			array[38] = 188;
			array[39] = 128;
			array[40] = 233;
			array[41] = 161;
			array[42] = 185;
			array[43] = 231;
			array[44] = 155;
			array[45] = 174;
			array[46] = 33;
			return Encoding.UTF8.GetString(array);
		}

		// Token: 0x06004817 RID: 18455 RVA: 0x001E49CC File Offset: 0x001E2BCC
		internal static string <<EMPTY_NAME>>()
		{
			int a_ = 19;
			return o__Oo__OOO0_.oo00__O0_._oO.(O00O0_oo_.O__o00o0.Ooo..Rows.Find(oo0_0OO00O.b("쮣\udea5\udca7쮩캫슭햯톳습첷펹튻\ud9bd뎿", a_))[oo0_0OO00O.b("쮣좥캧쎩쮫", a_)].ToString(), oo0_0OO00O.b("쒡쮣\udea5\udca7쮩캫슭햯", a_), oo0_0OO00O.b("솣튥\udca7쎩슫즭쎯", a_)).Replace(oo0_0OO00O.b("톣튥춧\ud8a9쾭쒯펱ힵ\udab7횹\ud9bbꆿ꿁ꇃ", a_), oo0_0OO00O.b("股", a_) + o0oO0O0_0__.OoOoooO.oooO0o.() + oo0_0OO00O.b("股", a_));
		}

		// Token: 0x06004818 RID: 18456 RVA: 0x001E4A74 File Offset: 0x001E2C74
		private static bool <<EMPTY_NAME>>(object A_0, string A_1)
		{
			int a_ = 7;
			if (A_0 == null)
			{
				throw new ArgumentNullException(oo0_0OO00O.b("秊流", a_));
			}
			if (string.IsNullOrEmpty(A_1))
			{
				throw new ArgumentNullException(oo0_0OO00O.b("ﾙ쎡즣쎥", a_));
			}
			Type type = A_0.GetType();
			if (type.GetEvent(A_1, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) == null)
			{
				throw new Exception();
			}
			FieldInfo fieldInfo = type.GetField(A_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
			if (fieldInfo == null)
			{
				fieldInfo = type.GetField(string.Format(oo0_0OO00O.b("ꪕꪙꂝ", a_), A_1), BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic);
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

		// Token: 0x06004819 RID: 18457 RVA: 0x001E4B94 File Offset: 0x001E2D94
		internal static void <<EMPTY_NAME>>()
		{
			int a_ = 19;
			if (OooOOo.O_Ooo0_.00_. != null)
			{
				if (OooOOo.O__o.OO0OO_o.(RuntimeHelpers.GetObjectValue(OooOOo.O_Ooo0_.00_.), o__Oo__OOO0_.oo00__O0_._oO.(OooOOo.oO_0oo.oo_., oo0_0OO00O.b("횣즥슧쾩쾫\udaad", a_), oo0_0OO00O.b("힣쎥\udaa7쎫쪭햯", a_))))
				{
					SQLCommand sqlcommand = new SQLCommand();
					sqlcommand.CommandText = string.Concat(new string[]
					{
						oo0_0OO00O.b("쪣향춧\ud8a9\ud8ab躭羚\udcb1삳\ud9b5颷", a_),
						o0oO0O0_0__.oO_o_0oo_.O.(),
						oo0_0OO00O.b("ﾡ蒣躥춫쎭햯颳쎹첻\udbbd鶿鿃跅귇돉釋诏苑뗓ꓕ뷗듙꣛闝藟鯡맣쿥죧볩跫苭藯韱蟳\udef5\udff7럹鷻韽滿䐁欃琅攇ⴉ​", a_),
						Conversions.ToString(228),
						oo0_0OO00O.b("躡莣", a_),
						o00O_O.oo0.0o0_0.(8),
						oo0_0OO00O.b("薡袣膥", a_),
						o00O_O.oo0.0o0_0.(8),
						oo0_0OO00O.b("薡趣", a_)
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

		// Token: 0x04001D5F RID: 7519
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D60 RID: 7520
		internal const double <<EMPTY_NAME>> = 81.0;

		// Token: 0x04001D61 RID: 7521
		internal const string <<EMPTY_NAME>> = "_SortKey";

		// Token: 0x04001D62 RID: 7522
		internal const string <<EMPTY_NAME>> = "System_Sort_Temporary";

		// Token: 0x04001D63 RID: 7523
		internal const string <<EMPTY_NAME>> = "_Identify";

		// Token: 0x04001D64 RID: 7524
		internal const string <<EMPTY_NAME>> = "System_Filter_Unique";

		// Token: 0x04001D65 RID: 7525
		internal const string <<EMPTY_NAME>> = "_Locked";

		// Token: 0x04001D66 RID: 7526
		internal const string <<EMPTY_NAME>> = "System_Filter_Temporary";

		// Token: 0x04001D67 RID: 7527
		internal const string <<EMPTY_NAME>> = "sys_Hierarchy_Level";

		// Token: 0x04001D68 RID: 7528
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D69 RID: 7529
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D6A RID: 7530
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D6B RID: 7531
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D6C RID: 7532
		internal static string[] <<EMPTY_NAME>>;

		// Token: 0x04001D6D RID: 7533
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D6E RID: 7534
		internal static object[] <<EMPTY_NAME>>;

		// Token: 0x04001D6F RID: 7535
		private static Assembly <<EMPTY_NAME>>;

		// Token: 0x04001D70 RID: 7536
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D71 RID: 7537
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D72 RID: 7538
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D73 RID: 7539
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D74 RID: 7540
		internal static string <<EMPTY_NAME>>;

		// Token: 0x04001D75 RID: 7541
		internal static object <<EMPTY_NAME>>;
	}
}
