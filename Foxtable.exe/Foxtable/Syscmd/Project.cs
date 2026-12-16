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
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using C1.C1Zip;
using C1.Win.C1Command;
using Foxtable.My;
using Foxtable.WinForm;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 和项目相关的系统命令
	/// </summary>
	// Token: 0x02000543 RID: 1347
	[StandardModule]
	public sealed class Project
	{
		/// <summary>
		/// 新建项目
		/// </summary>
		// Token: 0x06005A9C RID: 23196 RVA: 0x00267814 File Offset: 0x00265A14
		public static void Create()
		{
			if (OooOOoOOo.O0.0.())
			{
				O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u = new O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002();
				if (o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u.ShowDialog() == DialogResult.OK)
				{
					string text = string.Concat(new string[]
					{
						o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u.oo_O.00oo0__.().Text,
						o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u.o_._O_O_0o0.().Text,
						"\\",
						o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u.o_._O_O_0o0.().Text,
						o0oO0O0_0__.O_oOoOoo._O.()
					});
					if (!c.oo0o__o00O._.().FileSystem.DirectoryExists(c.oo0o__o00O._.().FileSystem.GetParentPath(text)))
					{
						c.oo0o__o00O._.().FileSystem.CreateDirectory(c.oo0o__o00O._.().FileSystem.GetParentPath(text));
					}
					if (OooOOo.Oo00o_.0.(text))
					{
						OleDbConnection a_ = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
						OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(a_, false, true);
						try
						{
							foreach (object obj in o_u3002_u3000_u3002_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u3002_u.o_._O_O_0o0.().TabPages)
							{
								C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj;
								O_Oo o_Oo = (O_Oo)c1DockingTabPage.Controls[0];
								if (o_Oo.Ooo.0_0oOo_..Rows.Count != 0)
								{
									OooOOoOOo.oooOoo.Oo.(oooOO__0_O_0O, o_Oo.Ooo.0_0oOo_., c1DockingTabPage.Text, o_Oo.Ooo.0_0oOo_.);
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
						oooOO__0_O_0O.O_.oO0_0oOOOOO.(false, true);
						OooOOo.O_Ooo0_.00_. = true;
						OooOOo.O_0_.0OoO0_. = true;
						Project.Open(text, new string[0]);
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
						OooOOo.O_0_.0OoO0_. = false;
					}
					O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				}
			}
		}

		/// <summary>
		/// 打开项目
		/// </summary>
		// Token: 0x06005A9D RID: 23197 RVA: 0x002679BC File Offset: 0x00265BBC
		public static void Open()
		{
			if (OooOOoOOo.O0.0.())
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog = new OpenFileDialog();
				string text = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Foxtable项目";
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				if (Project.o_O0._oo. != null)
				{
					openFileDialog.InitialDirectory = Project.o_O0._oo.;
				}
				else
				{
					openFileDialog.InitialDirectory = text;
				}
				openFileDialog.CheckFileExists = true;
				openFileDialog.Filter = "Table文件(*" + o0oO0O0_0__.O_oOoOoo._O.() + ")|*" + o0oO0O0_0__.O_oOoOoo._O.();
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					Project.o_O0._oo. = OO_00oOO.FileSys.GetParentPath(openFileDialog.FileName);
					Project.Open(openFileDialog.FileName, new string[0]);
				}
			}
		}

		/// <summary>
		/// 打开CaseStudy目录
		/// </summary>
		// Token: 0x06005A9E RID: 23198 RVA: 0x00267A7C File Offset: 0x00265C7C
		[o_00__("2236")]
		public static void OpenCaseStudy()
		{
			if (OooOOoOOo.O0.0.())
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.CheckFileExists = true;
				openFileDialog.InitialDirectory = O00O0_oo_.Ooo_Oo.O0ooO.() + "CaseStudy";
				openFileDialog.Filter = "Table文件(*" + o0oO0O0_0__.O_oOoOoo._O.() + ")|*" + o0oO0O0_0__.O_oOoOoo._O.();
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					Project.Open(openFileDialog.FileName, new string[0]);
				}
			}
		}

		/// <summary>
		/// 打开指定的项目文件，可以设置打开参数
		/// </summary>
		/// <param name="FileName">要打开的项目文件</param>
		/// <param name="args">参数</param>
		// Token: 0x06005A9F RID: 23199 RVA: 0x00267AEC File Offset: 0x00265CEC
		[o_00__("2495")]
		public static bool Open(string FileName, params string[] args)
		{
			bool result;
			if (Path.GetFileNameWithoutExtension(FileName).IndexOf(".") >= 0)
			{
				MessageBox.Show("项目文件名不能包括符号\".\"，请改名后再打开此文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				OO_00oOO.OpenFileArgs.Clear();
				OO_00oOO.OpenFileArgs.AddRange(args);
				if (Operators.CompareString(OO_00oOO.ProjectFile, "", true) > 0 && OO_00oOO.CurrentTable != null && !OooOOoOOo.O0.0.())
				{
					result = false;
				}
				else
				{
					try
					{
						OO_00oOO.FileWatcher.Enabled = false;
						if (Main.O0.oOO00..Visible)
						{
							Main.ProcessForm.O0O.O_O000o0O.("正在打开文件，请稍候...");
							Main.ProcessForm.Show();
						}
						System.Windows.Forms.Application.DoEvents();
						OO_00oOO.SystemReady = false;
						O00O0_oo_.OO_0.0o. = true;
						if (OooOOo.OO_.0O0_0.(FileName))
						{
							OO_00oOO.Vars.Clear();
							OO_00oOO.Functions.ThrowException = false;
							OO_00oOO.Functions.Clear();
							OO_00oOO.Functions.oOoo0oOOo_._Oo.(false, "");
							O0_0_O__.oO_0.o0o0o.();
							OO_00oOO.Ports.Clear();
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Initialize", null, true, "项目", true);
							OO_00oOO.FileWatcher.initialize();
							Main.O0.oOO00..OO._O0O00OO0_. = true;
							Main.O0.oOO00..Oo0.__.();
							Main.O0.oOO00..OO._O0O00OO0_. = false;
							Main.O0.oOO00. = SplashFormStateEnum.Hide;
							Main.ProcessForm.Close();
							OO_00oOO.SystemReady = true;
							O00O0_oo_.OO_0.0o. = false;
							Main.O0.oOO00..o_.o0.();
							List<OOOoO__0_o0> list = new List<OOOoO__0_o0>();
							list.AddRange(O00O0_oo_.o.0_o0.().Values);
							try
							{
								foreach (OOOoO__0_o0 ooooO__0_o in list)
								{
									if (ooooO__0_o.OO__oO.Oo0Oo_.())
									{
										ooooO__0_o.o_._OO0_o__.();
									}
								}
							}
							finally
							{
								List<OOOoO__0_o0>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							if (OO_00oOO.User.Type != UserTypeEnum.Developer || !O00O0_oo_.Ooo_Oo.O0ooO.(O00O0_oo_.O__o00o0.Ooo.))
							{
								try
								{
									foreach (Foxtable.WinForm.Form form in OO_00oOO.Forms)
									{
										if (form.AutoOpen && form.FormStyle != FormStyleEnum.模式 && ((form.FormStyle != FormStyleEnum.主窗口 && form.FormStyle != FormStyleEnum.停靠 && form.FormStyle != FormStyleEnum.并列) || (Operators.CompareString(form.TableName, "", true) != 0 && OO_00oOO.Tables.get_Contains(form.TableName))))
										{
											Main.O0.oOO00. = SplashFormStateEnum.Hide;
											form.Open(int.MaxValue, int.MaxValue);
										}
									}
								}
								finally
								{
									IEnumerator<Foxtable.WinForm.Form> enumerator2;
									if (enumerator2 != null)
									{
										enumerator2.Dispose();
									}
								}
							}
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "LoadUserSetting", null, true, "项目", true);
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterOpenProject", null, false, "项目", true);
							if (c.oo0o__o00O._.().FileSystem.FileExists(O00O0_oo_.O00O0O_0.0_oo.))
							{
								Operators.CompareString(O00O0_oo_.O00O0O_0.0_oo., FileName, true);
							}
							string[] array = new string[]
							{
								"RibbonMenu",
								"UserFunctions",
								"PublicCode",
								"Timers"
							};
							bool flag = false;
							foreach (string text in array)
							{
								if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
								{
									text,
									oooOo.Oo0___OO.0.
								}) == null)
								{
									flag = true;
									DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
									dataRow["Name"] = text;
									dataRow["Type"] = oooOo.Oo0___OO.0.;
									dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
									O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
								}
							}
							if (OooOOo.oO._o0__O0O_OO.)
							{
								OooOOo.oO._o0__O0O_OO. = false;
								flag = true;
								foreach (DataRow dataRow2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Select("[Type] = " + Conversions.ToString(233) + " Or [Type] = " + Conversions.ToString(229)))
								{
									if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
									{
										dataRow2["Key"],
										oooOo.Oo0___OO.0.
									}) == null)
									{
										DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
										dataRow["Name"] = RuntimeHelpers.GetObjectValue(dataRow2["Key"]);
										dataRow["Type"] = oooOo.Oo0___OO.0.;
										dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
										O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
									}
								}
							}
							if (flag)
							{
								OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], false);
							}
							if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) != 0)
							{
								System.Data.DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
								string text2 = O_0_O_00_.OO00o0O.O0.().Substring(12, 16);
								DataRow dataRow3 = dataTable.Rows.Find(new object[]
								{
									"Logons",
									oooOo.ooo_.O_.
								});
								string text3 = text2;
								if (dataRow3 == null)
								{
									dataRow3 = dataTable.NewRow();
									dataRow3["Name"] = "Logons";
									dataRow3["Type"] = oooOo.ooo_.O_.;
									dataRow3["Config"] = "";
									dataTable.Rows.Add(dataRow3);
								}
								else
								{
									text3 = o__Oo__OOO0_.oo00__O0_._oO.(dataRow3["Config"].ToString(), "log", "log");
									string[] array4 = text3.ToString().Split(new char[]
									{
										','
									});
									if (array4.Length > 14)
									{
										string str = array4[array4.Length - 14];
										int num = array4.Length - 13;
										int num2 = array4.Length - 1;
										for (int k = num; k <= num2; k++)
										{
											str = str + "," + array4[k];
										}
										text3 = str + "," + text2;
									}
									else
									{
										text3 = text3 + "," + text2;
									}
								}
								dataRow3["Config"] = o__Oo__OOO0_.o__0__.o0o0O_.(text3, "log", "log");
								OooOOoOOo.oO.Oo_OO.(dataRow3);
							}
							if (!Main.O0.oOO00..IsDisposed)
							{
								try
								{
									foreach (Foxtable.Table table in OO_00oOO.Tables)
									{
										if (table.Oo0oO.0O0Oo_o. && Operators.CompareString(table.o_oO.0o_O0__., "", true) > 0)
										{
											table.OpenLoadTree();
										}
										if (table.oO0_o.OOooo. && Operators.CompareString(table.o_OO_o0O0.00__., "", true) > 0)
										{
											table.OpenFilterTree();
										}
										if (table.O._o0O0O_0_O.)
										{
											int num3 = 0;
											if (Operators.CompareString(table.O0O.oO., "", true) > 0)
											{
												foreach (string text4 in table.O0O.oO..Split(new char[]
												{
													','
												}))
												{
													if (table.Cols.Contains(text4) && table.Cols[text4].IsNumeric())
													{
														table.Cols[text4].GrandTotal = true;
														num3++;
													}
												}
											}
											if (num3 > 0)
											{
												table.GrandTotal = true;
											}
										}
									}
								}
								finally
								{
									IEnumerator<Foxtable.Table> enumerator3;
									if (enumerator3 != null)
									{
										enumerator3.Dispose();
									}
								}
								Main.O0.oOO00..oO00_.O.().Refresh();
								try
								{
									foreach (Foxtable.Table table2 in OO_00oOO.Tables)
									{
										if (table2.foxGrid.CanFocus)
										{
											table2.foxGrid.Refresh();
										}
									}
								}
								finally
								{
									IEnumerator<Foxtable.Table> enumerator4;
									if (enumerator4 != null)
									{
										enumerator4.Dispose();
									}
								}
								try
								{
									foreach (object obj in System.Windows.Forms.Application.OpenForms)
									{
										System.Windows.Forms.Form form2 = (System.Windows.Forms.Form)obj;
										if (form2 is o\u3000_\u3000\u3000o)
										{
											((o\u3000_\u3000\u3000o)form2).O0ooOO._oo.().o_oO0O00O_._o.();
											((o\u3000_\u3000\u3000o)form2).O0ooOO._oo.().oo__0.OoO0_O.();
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
							}
							result = true;
						}
						else
						{
							OO_00oOO.FileWatcher.initialize();
							result = false;
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						System.Windows.Forms.Application.Exit();
					}
					finally
					{
						OO_00oOO.SystemReady = true;
						O00O0_oo_.OO_0.0o. = O00O0_oo_.OOoo0_00.O0o_O.();
						Main.ProcessForm.Close();
					}
				}
			}
			return result;
		}

		/// <summary>
		/// 设置项目属性
		/// </summary>
		// Token: 0x06005AA0 RID: 23200 RVA: 0x00268464 File Offset: 0x00266664
		[o_00__("0008")]
		public static void ModifyProperty()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.())
			{
				O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000 o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u = new O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000(o0O_O_0_.oo00oo0.0O__o.);
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().SelectedIndex = 0;
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 压缩项目
		/// </summary>
		/// <param name="ShowMessage">逻辑型，压缩完成后是否提示用户，默认为True</param>
		// Token: 0x06005AA1 RID: 23201 RVA: 0x0026848C File Offset: 0x0026668C
		[o_00__("0006")]
		public static void Compact(bool ShowMessage = true)
		{
			OooOOoOOo.O_.OOOo.();
			if (OO_00oOO.CompactAccessFile(OO_00oOO.ProjectFile, O00O0_oo_.o0_0.0., true) && ShowMessage)
			{
				MessageBox.Show("压缩完成，建议定期执行此命令！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		/// <summary>
		/// 备份项目
		/// </summary>
		/// <param name="Path">字符型，指定备份文件存储目录</param>
		/// <param name="Auto">逻辑型，是否自动备份</param>
		// Token: 0x06005AA2 RID: 23202 RVA: 0x002684BC File Offset: 0x002666BC
		[o_00__("0005")]
		public static void Backup(string Path = "", bool Auto = false)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			string text;
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				text = Strings.Format(DateTime.Now, "yyyyMMddHHmm") + ".zip";
			}
			else
			{
				text = Path.GetFileNameWithoutExtension(OO_00oOO.ProjectFile) + "_" + Strings.Format(DateTime.Now, "yyyyMMddHHmm") + ".zip";
			}
			if (Operators.CompareString(Path, "", true) == 0)
			{
				if (Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..BackupPath, "", true) == 0)
				{
					Path = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Foxtable_backup";
				}
				else
				{
					Path = O00O0_oo_.O__o00o0.Ooo..BackupPath;
				}
			}
			if (!OO_00oOO.FileSys.FileExists(Path))
			{
				OO_00oOO.FileSys.CreateDirectory(Path);
			}
			if (!Auto)
			{
				saveFileDialog.FileName = text;
				saveFileDialog.InitialDirectory = Path;
				saveFileDialog.Filter = "Zip 文件(*.Zip)|*.Zip";
				saveFileDialog.OverwritePrompt = true;
				saveFileDialog.CheckPathExists = true;
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				text = saveFileDialog.FileName;
			}
			else
			{
				text = Path.Trim(new char[]
				{
					'\\'
				}) + "\\" + text;
			}
			if (Operators.CompareString(OO_00oOO.FileSys.GetParentPath(text), OO_00oOO.FileSys.GetParentPath(OO_00oOO.ProjectFile), true) == 0)
			{
				MessageBox.Show("备份文件不能和管理项目处于同一文件夹下！", "备份失败", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			C1ZipFile c1ZipFile = new C1ZipFile(text, true);
			c1ZipFile.Entries.Add(OO_00oOO.ProjectFile);
			if (O00O0_oo_.O__o00o0.Ooo..IncludeAttatchMents)
			{
				if (c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ProjectPath + "Images\\"))
				{
					try
					{
						foreach (string text2 in OO_00oOO.FileSys.GetFiles(OO_00oOO.ProjectPath + "Images", Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[0]))
						{
							c1ZipFile.Entries.Add(text2, text2.Substring(OO_00oOO.ProjectPath.Length));
						}
					}
					finally
					{
						IEnumerator<string> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
				if (c.oo0o__o00O._.().FileSystem.DirectoryExists(OO_00oOO.ProjectPath + "Attachments\\"))
				{
					try
					{
						foreach (string text3 in OO_00oOO.FileSys.GetFiles(OO_00oOO.ProjectPath + "Attachments", Microsoft.VisualBasic.FileIO.SearchOption.SearchAllSubDirectories, new string[0]))
						{
							c1ZipFile.Entries.Add(text3, text3.Substring(OO_00oOO.ProjectPath.Length));
						}
					}
					finally
					{
						IEnumerator<string> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
			}
			c1ZipFile.Close();
			O00O0_oo_.O__o00o0.Ooo..LastBackUpdate = DateTime.Today;
			O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
		}

		/// <summary>
		/// 保存项目
		/// </summary>
		// Token: 0x06005AA3 RID: 23203 RVA: 0x0026878C File Offset: 0x0026698C
		public static void Save()
		{
			Main.O0.oOO00..oOo00.o.();
			O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				Project.SaveAs();
				return;
			}
			OO_00oOO.DataTables.Save();
		}

		/// <summary>
		/// 另存为
		/// </summary>
		// Token: 0x06005AA4 RID: 23204 RVA: 0x002687C7 File Offset: 0x002669C7
		public static void SaveAs()
		{
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, true);
			}
			new o\u3002\u3000\u3000\u3000_\u3000\u3002().ShowDialog();
			Main.O0_.O0__000_O.();
		}

		/// <summary>
		/// 关闭项目
		/// </summary>
		// Token: 0x06005AA5 RID: 23205 RVA: 0x002687F8 File Offset: 0x002669F8
		public static void Exit()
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
				Main.O0.oOO00..Close();
				IL_13:
				goto IL_6E;
				IL_15:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2F:
				goto IL_63;
				IL_31:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_41:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_31;
			}
			IL_63:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6E:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 关闭项目
		/// </summary>
		/// <param name="blnSave">逻辑型，关闭前是否先保存</param>
		// Token: 0x06005AA6 RID: 23206 RVA: 0x0026888C File Offset: 0x00266A8C
		public static void Exit(bool blnSave)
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
				if (!blnSave)
				{
					goto IL_28;
				}
				IL_0C:
				num2 = 3;
				if (!OO_00oOO.DataTables.Save())
				{
					goto IL_86;
				}
				IL_1A:
				num2 = 4;
				Main.O0.oOO00..Close();
				goto IL_86;
				IL_28:
				num2 = 6;
				O00O0_oo_.o0._OO.().RejectChanges();
				IL_34:
				num2 = 7;
				O00O0_oo_.O_._0o_Oo0.().RejectChanges();
				IL_40:
				num2 = 8;
				IEnumerator<Foxtable.Table> enumerator = OO_00oOO.Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Foxtable.Table table = enumerator.Current;
					IL_57:
					num2 = 9;
					table.NeedSaveSetting = false;
					IL_62:
					num2 = 10;
				}
				IL_6D:
				num2 = 11;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_79:
				num2 = 12;
				Main.O0.oOO00..Close();
				IL_86:
				goto IL_10C;
				IL_8B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_CD:
				goto IL_101;
				IL_CF:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_DF:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_CF;
			}
			IL_101:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_10C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 打开菜单设计器
		/// </summary>
		// Token: 0x06005AA7 RID: 23207 RVA: 0x002689C0 File Offset: 0x00266BC0
		public static void DesignRibbonMenu()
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
				if (O00O0_oo_.O00O0O_0.0_oo. == null)
				{
					goto IL_26;
				}
				IL_10:
				num2 = 3;
				O00O0_oo_.O00O0O_0.0_oo..o0o._oooO.().PerformClick();
				goto IL_542;
				IL_26:
				num2 = 5;
				if (!O0_0_O__.o_0O_0oo.oo0.())
				{
					goto IL_542;
				}
				IL_32:
				num2 = 7;
				Ribbon ribbon = new Ribbon(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()]);
				IL_4E:
				num2 = 8;
				if (Operators.CompareString(ribbon.Developer, "", true) <= 0 || OO_00oOO.User.Type == UserTypeEnum.Developer || Operators.CompareString(OO_00oOO.User.Name, ribbon.Developer, true) == 0)
				{
					goto IL_B3;
				}
				IL_88:
				num2 = 9;
				MessageBox.Show("菜单的责任设计者为\"" + ribbon.Developer + "\", 请不要越权设计!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_542;
				IL_B3:
				num2 = 11;
				string text = "";
				IL_BD:
				num2 = 12;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"RibbonMenu",
					oooOo.Oo0___OO.0.
				});
				IL_FB:
				num2 = 13;
				if (dataRow != null)
				{
					goto IL_1C3;
				}
				IL_105:
				num2 = 14;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_123:
				num2 = 15;
				dataRow["Name"] = "RibbonMenu";
				IL_137:
				num2 = 16;
				dataRow["Type"] = oooOo.Oo0___OO.0.;
				IL_150:
				num2 = 17;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_174:
				num2 = 18;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_197:
				num2 = 19;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_1B4:
				num2 = 20;
				text = "";
				goto IL_4B2;
				IL_1C3:
				num2 = 22;
				OleDbCommand oleDbCommand = new OleDbCommand("Select [Config] From [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Name] = 'RibbonMenu' And [Type] =" + Conversions.ToString(129), O00O0_oo_.O_._0o_Oo0.());
				IL_1F0:
				num2 = 23;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_1FD:
				num2 = 24;
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_20E:
				num2 = 25;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_21B:
				num2 = 26;
				text = dataRow["Config"].ToString();
				IL_231:
				num2 = 27;
				if (!text.StartsWith("(") || !text.EndsWith(")"))
				{
					goto IL_25A;
				}
				IL_250:
				num2 = 28;
				text = "";
				IL_25A:
				num2 = 29;
				if (objectValue == null)
				{
					goto IL_471;
				}
				IL_264:
				num2 = 30;
				string text2 = objectValue.ToString();
				IL_270:
				num2 = 31;
				if (!text2.StartsWith("(") || !text2.EndsWith(")"))
				{
					goto IL_2B3;
				}
				IL_28F:
				num2 = 32;
				o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u = new o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002("菜单");
				IL_29E:
				num2 = 33;
				if (o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u.ShowDialog() == DialogResult.OK)
				{
					goto IL_3AE;
				}
				goto IL_542;
				IL_2B3:
				num2 = 37;
				if (Operators.CompareString(text2, dataRow["Config"].ToString(), true) == 0)
				{
					goto IL_3AE;
				}
				IL_2D4:
				num2 = 38;
				if (MessageBox.Show("已经有其他用户设计了菜单，需要重新加载菜单数据，才能设计菜单！\r\n\r\n确定要重新加载菜单数据吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.No)
				{
					goto IL_542;
				}
				IL_2EF:
				num2 = 40;
				O00O0_oo_.O_._0o_Oo0.().EnforceConstraints = false;
				IL_2FD:
				num2 = 41;
				OleDbDataAdapter oleDbDataAdapter = (OleDbDataAdapter)O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].ExtendedProperties["DataAdapter"];
				IL_32A:
				num2 = 42;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()].Rows.Clear();
				IL_34B:
				num2 = 43;
				oleDbDataAdapter.Fill(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()]);
				IL_36A:
				num2 = 44;
				O00O0_oo_.O_._0o_Oo0.().EnforceConstraints = true;
				IL_378:
				num2 = 45;
				MessageBox.Show("菜单数据已经重新加载!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_38E:
				num2 = 46;
				dataRow["Config"] = text2;
				IL_39F:
				num2 = 47;
				dataRow.AcceptChanges();
				goto IL_542;
				IL_3AE:
				num2 = 49;
				string text3 = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_3C8:
				num2 = 50;
				OleDbCommand oleDbCommand2 = new OleDbCommand(string.Concat(new string[]
				{
					"Update [",
					o0oO0O0_0__.O_Ooo_0.OOooO.(),
					"] Set [Config] = '",
					text3,
					"' Where [Name] = 'RibbonMenu' And [Type] =",
					Conversions.ToString(129),
					" And [Config]  = '",
					text2,
					"'"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_42A:
				num2 = 51;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_437:
				num2 = 52;
				if (oleDbCommand2.ExecuteNonQuery() != 1)
				{
					goto IL_542;
				}
				IL_447:
				num2 = 53;
				dataRow["Config"] = text3;
				IL_458:
				num2 = 54;
				dataRow.AcceptChanges();
				IL_462:
				num2 = 57;
				O00O0_oo_.O_._0o_Oo0.().Close();
				goto IL_4B2;
				IL_471:
				num2 = 59;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_495:
				num2 = 60;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_4B2:
				num2 = 61;
				O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 o_u3002_u3002_u3002_u3002_u3002_u3000_u3000_u3000_u = new O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000();
				IL_4BC:
				num2 = 62;
				o_u3002_u3002_u3002_u3002_u3002_u3000_u3000_u3000_u.Owner = Main.O0.oOO00.;
				IL_4CB:
				num2 = 63;
				o_u3002_u3002_u3002_u3002_u3002_u3000_u3000_u3000_u.O_O0oOO0_OO.0.(ribbon);
				IL_4D6:
				num2 = 64;
				o_u3002_u3002_u3002_u3002_u3002_u3000_u3000_u3000_u.ShowDialog();
				IL_4E1:
				num2 = 65;
				if (o_u3002_u3002_u3002_u3002_u3002_u3000_u3000_u3000_u.oOo0O.OO. || Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_510;
				}
				IL_4FD:
				num2 = 66;
				dataRow["Config"] = text;
				goto IL_525;
				IL_510:
				num2 = 68;
				dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
				IL_525:
				num2 = 69;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_542:
				goto IL_6AC;
				IL_547:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_66D:
				goto IL_6A1;
				IL_66F:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_67F:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_66F;
			}
			IL_6A1:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_6AC:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 打开数据源管理窗口
		/// </summary>
		// Token: 0x06005AA8 RID: 23208 RVA: 0x002690A0 File Offset: 0x002672A0
		public static void ModifyOuterDataSource()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
				{
					MessageBox.Show("请先保存才能设置外部数据源!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				o\u3000\u3000\u3000\u3000\u3000\u3000O o_u3000_u3000_u3000_u3000_u3000_u3000O = new o\u3000\u3000\u3000\u3000\u3000\u3000O();
				o_u3000_u3000_u3000_u3000_u3000_u3000O.ShowDialog();
				if (o_u3000_u3000_u3000_u3000_u3000_u3000O.oO0_._0oo_.)
				{
					MessageBox.Show("必须重新打开项目，对现有数据源的设置才能生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Project.Open(OO_00oOO.ProjectFile, new string[0]);
				}
			}
		}

		/// <summary>
		/// 导入数据
		/// </summary>
		// Token: 0x06005AA9 RID: 23209 RVA: 0x00269114 File Offset: 0x00267314
		public static void Import()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				o\u3000\u3002\u3000O\u3000 o_u3000_u3002_u3000O_u = new o\u3000\u3002\u3000O\u3000("");
				if (o_u3000_u3002_u3000O_u.O.O_Oo_00_o.())
				{
					o_u3000_u3002_u3000O_u.o0o_0.O_oO00_o.();
					o_u3000_u3002_u3000O_u.ShowDialog();
				}
			}
		}

		/// <summary>
		/// 从XML文件导入数据
		/// </summary>
		// Token: 0x06005AAA RID: 23210 RVA: 0x0026914C File Offset: 0x0026734C
		public static void ImportFromXML()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002 o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u = new O\u3002\u3002\u3002\u3002\u3000\u3000\u3002\u3002();
				if (o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.o.0_O_.().ShowDialog() == DialogResult.OK)
				{
					o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.O.o_o_oOoOo_0. = o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.o.0_O_.().FileName;
					o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.Text = o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.Text + " - " + c.oo0o__o00O._.().FileSystem.GetName(o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.O.o_o_oOoOo_0.);
					o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.o.0_O_.();
					o_u3002_u3002_u3002_u3002_u3000_u3000_u3002_u.ShowDialog();
				}
			}
		}

		/// <summary>
		/// 从文本文件导入数据
		/// </summary>
		// Token: 0x06005AAB RID: 23211 RVA: 0x002691C0 File Offset: 0x002673C0
		public static void ImportFromText()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002 o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u = new o_\u3002\u3000\u3002\u3000\u3002\u3000\u3000\u3002();
				if (o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u.O00o.o0O0OO.().ShowDialog() == DialogResult.OK)
				{
					o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u.O_o_O0O0__Oo.O. = o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u.O00o.o0O0OO.().FileName;
					o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u.oO.oO0Oo0_.();
					o__u3002_u3000_u3002_u3000_u3002_u3000_u3000_u.ShowDialog();
				}
			}
		}

		/// <summary>
		/// 快速导入数据
		/// </summary>
		// Token: 0x06005AAC RID: 23212 RVA: 0x00269208 File Offset: 0x00267408
		[o_00__("0184")]
		public static void QuickImport()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Excel(*.xls,*.xlsx)|*.XLS;*.XLSX|Access(*.mdb,*.accdb)|*.MDB;*.ACCDB|dBASE(*.dbf)|*.DBF|Text(*.txt)|*.TXT";
				int count = OO_00oOO.Tables.Count;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					new o\u3000\u30000\u3000(openFileDialog.FileName).ShowDialog();
					if (OO_00oOO.Tables.Count > count)
					{
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
					}
				}
			}
		}

		// Token: 0x06005AAD RID: 23213 RVA: 0x00269284 File Offset: 0x00267484
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Export()
		{
		}

		// Token: 0x06005AAE RID: 23214 RVA: 0x00269286 File Offset: 0x00267486
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ExportToAccess()
		{
		}

		/// <summary>
		/// 导出为Excel
		/// </summary>
		// Token: 0x06005AAF RID: 23215 RVA: 0x00269288 File Offset: 0x00267488
		[o_00__("0179")]
		public static void ExportToExcel()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Excel 2003文件(*.xls)|*.xls|Excel 2007文件(*.xlsx)|*.xlsx";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				new O\u3000\u3000\u3002\u3000\u3002\u3002\u3002\u3000\u3000\u3002(saveFileDialog.FileName).ShowDialog();
			}
		}

		/// <summary>
		/// 快速导出
		/// </summary>
		// Token: 0x06005AB0 RID: 23216 RVA: 0x002692C0 File Offset: 0x002674C0
		[o_00__("0182")]
		public static void QuickExport()
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.OverwritePrompt = false;
			saveFileDialog.FileOk += Project.ooo.o000_0O00.;
			saveFileDialog.Filter = "Excel 文件(*.xls)|*.xls|Excel 2007文件(*.xlsx)|*.xlsx|Access 文件(*.mdb)|*.mdb|Access 2007文件(*.accdb)|*.accdb|dBASE文件(*.dbf)|*.dbf|Text(*.txt)|*.txt";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				new o\u3000\u3000\u3000o\u3000\u30000\u3002(saveFileDialog.FileName).ShowDialog();
			}
		}

		// Token: 0x06005AB1 RID: 23217 RVA: 0x00269314 File Offset: 0x00267514
		private static void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			SaveFileDialog saveFileDialog = (SaveFileDialog)A_0;
			string extension = Path.GetExtension(saveFileDialog.FileName);
			if ((Operators.CompareString(extension, ".dbf", true) == 0 || Operators.CompareString(extension, ".txt", true) == 0) && c.oo0o__o00O._.().FileSystem.FileExists(saveFileDialog.FileName) && MessageBox.Show(saveFileDialog.FileName + "已经存在，是否覆盖？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			{
				A_1.Cancel = true;
			}
		}

		/// <summary>
		/// 打开用户管理窗口
		/// </summary>
		// Token: 0x06005AB2 RID: 23218 RVA: 0x0026938E File Offset: 0x0026758E
		public static void Users()
		{
			new O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000().ShowDialog();
		}

		/// <summary>
		/// 打开用户登录窗口
		/// </summary>
		// Token: 0x06005AB3 RID: 23219 RVA: 0x0026939C File Offset: 0x0026759C
		[o_00__("0607")]
		public static void SwitchUser()
		{
			System.Data.DataTable a_ = O00O0_oo_.OOoo0_00.O0o_O.();
			O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000 o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u = new O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000(a_, O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], OO_00oOO.FileSys.GetParentPath(OO_00oOO.ProjectFile), O00O0_oo_.O__o00o0.Ooo..OOO0.0_.);
			if (o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.oo.O0oO_.().Tag == null)
			{
				o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.oo.O0oO_.().Text = O00O0_oo_.O__o00o0.Ooo..LogTip;
			}
			o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.Oo.o00O_O. = true;
			if (o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.ShowDialog() == DialogResult.OK)
			{
				OO_00oOO.OOo0oOoO.0. = o0_u3000_u3000_u3002_u3000_u3000_u3002_u3002_u3002_u.OO_0_O.O0Oo.;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "LoadUserSetting", null, false, "项目", true);
				string a_2 = "LoadUserSetting_" + Conversions.ToString(Main.O0.oOO00..oOo_Oo.0Oooo.().Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.OO_0.0o., a_2, null, false, "菜单", false);
			}
		}

		/// <summary>
		/// 打开命令窗口
		/// </summary>
		// Token: 0x06005AB4 RID: 23220 RVA: 0x0026946C File Offset: 0x0026766C
		public static void CommandWindow()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (Project.o_O0._oo. == null || Project.o_O0._oo..IsDisposed)
				{
					Project.o_O0._oo. = new o\u3000_\u3000\u3000o();
					Output.ooo_Ooo0.o. = Project.o_O0._oo.;
				}
				Project.o_O0._oo..Owner = Main.O0.oOO00.;
				Project.o_O0._oo..Show();
				Project.o_O0._oo..Activate();
			}
		}

		/// <summary>
		/// 打开执行SQL语句窗口
		/// </summary>
		// Token: 0x06005AB5 RID: 23221 RVA: 0x002694CA File Offset: 0x002676CA
		public static void ExecuteSQL()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new o\u3002\u3002\u3000\u3002\u3000\u3002
				{
					Owner = Main.O0.oOO00.
				}.Show();
			}
		}

		/// <summary>
		/// 打开自定义函数管理窗口
		/// </summary>
		// Token: 0x06005AB6 RID: 23222 RVA: 0x002694E8 File Offset: 0x002676E8
		[o_00__("1486")]
		public static void FunctionManager()
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!O0_0_O__.o_0O_0oo.oo0.())
				{
					goto IL_4C2;
				}
				IL_13:
				num2 = 4;
				string text = "";
				IL_1B:
				num2 = 5;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"UserFunctions",
					oooOo.Oo0___OO.0.
				});
				IL_58:
				num2 = 6;
				if (dataRow != null)
				{
					goto IL_11C;
				}
				IL_61:
				num2 = 7;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_7E:
				num2 = 8;
				dataRow["Name"] = "UserFunctions";
				IL_91:
				num2 = 9;
				dataRow["Type"] = oooOo.Oo0___OO.0.;
				IL_AA:
				num2 = 10;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_CE:
				num2 = 11;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_F1:
				num2 = 12;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_10E:
				num2 = 13;
				text = "";
				goto IL_44E;
				IL_11C:
				num2 = 15;
				OleDbCommand oleDbCommand = new OleDbCommand("Select [Config] From [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Name] = 'UserFunctions' And [Type] =" + Conversions.ToString(129), O00O0_oo_.O_._0o_Oo0.());
				IL_149:
				num2 = 16;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_156:
				num2 = 17;
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_167:
				num2 = 18;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_174:
				num2 = 19;
				text = dataRow["Config"].ToString();
				IL_189:
				num2 = 20;
				if (!text.StartsWith("(") || !text.EndsWith(")"))
				{
					goto IL_1AF;
				}
				IL_1A6:
				num2 = 21;
				text = "";
				IL_1AF:
				num2 = 22;
				if (objectValue == null)
				{
					goto IL_40D;
				}
				IL_1B9:
				num2 = 23;
				string text2 = objectValue.ToString();
				IL_1C5:
				num2 = 24;
				if (!text2.StartsWith("(") || !text2.EndsWith(")"))
				{
					goto IL_208;
				}
				IL_1E4:
				num2 = 25;
				o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u = new o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002("内部函数");
				IL_1F3:
				num2 = 26;
				if (o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u.ShowDialog() == DialogResult.OK)
				{
					goto IL_34A;
				}
				goto IL_4C2;
				IL_208:
				num2 = 30;
				if (Operators.CompareString(text2, dataRow["Config"].ToString(), true) == 0)
				{
					goto IL_34A;
				}
				IL_229:
				num2 = 31;
				DataRow[] array = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select("[Type] = " + Conversions.ToString(9), "", DataViewRowState.CurrentRows);
				IL_25F:
				num2 = 32;
				foreach (DataRow row in array)
				{
					IL_272:
					num2 = 33;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Remove(row);
					IL_295:
					num2 = 34;
				}
				IL_2A6:
				num2 = 35;
				System.Data.DataTable dataTable = new System.Data.DataTable();
				IL_2B0:
				num2 = 36;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * from [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Type]  = " + Conversions.ToString(9), O00O0_oo_.O_._0o_Oo0.());
				IL_2DA:
				num2 = 37;
				oleDbDataAdapter.Fill(dataTable);
				IL_2E7:
				num2 = 38;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow row2 = (DataRow)obj;
					IL_308:
					num2 = 39;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].ImportRow(row2);
					IL_326:
					num2 = 40;
				}
				IL_332:
				num2 = 41;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_34A:
				num2 = 42;
				string text3 = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_364:
				num2 = 43;
				OleDbCommand oleDbCommand2 = new OleDbCommand(string.Concat(new string[]
				{
					"Update [",
					o0oO0O0_0__.O_Ooo_0.OOooO.(),
					"] Set [Config] = '",
					text3,
					"' Where [Name] = 'UserFunctions' And [Type] =",
					Conversions.ToString(129),
					" And [Config]  = '",
					text2,
					"'"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_3C6:
				num2 = 44;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_3D3:
				num2 = 45;
				if (oleDbCommand2.ExecuteNonQuery() != 1)
				{
					goto IL_4C2;
				}
				IL_3E3:
				num2 = 46;
				dataRow["Config"] = text3;
				IL_3F4:
				num2 = 47;
				dataRow.AcceptChanges();
				IL_3FE:
				num2 = 50;
				O00O0_oo_.O_._0o_Oo0.().Close();
				goto IL_44E;
				IL_40D:
				num2 = 52;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_431:
				num2 = 53;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_44E:
				num2 = 54;
				O\u3002\u3000\u3000\u3002\u3000 o_u3002_u3000_u3000_u3002_u = new O\u3002\u3000\u3000\u3002\u3000();
				IL_458:
				num2 = 55;
				o_u3002_u3000_u3000_u3002_u.ShowDialog();
				IL_463:
				num2 = 56;
				if (o_u3002_u3000_u3000_u3002_u.O0._000OOOO_O. || Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_490;
				}
				IL_47E:
				num2 = 57;
				dataRow["Config"] = text;
				goto IL_4A5;
				IL_490:
				num2 = 59;
				dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
				IL_4A5:
				num2 = 60;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_4C2:
				goto IL_608;
				IL_4C7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_5C9:
				goto IL_5FD;
				IL_5CB:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5DB:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_5CB;
			}
			IL_5FD:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_608:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06005AB7 RID: 23223 RVA: 0x00269B24 File Offset: 0x00267D24
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Refresh()
		{
			Project.Load();
		}

		/// <summary>
		/// 同步数据
		/// </summary>
		// Token: 0x06005AB8 RID: 23224 RVA: 0x00269B2C File Offset: 0x00267D2C
		public static void Load()
		{
			try
			{
				Main.ProcessForm.O0O.O_O000o0O.("开始同步数据，请稍候...");
				Main.ProcessForm.Show();
				System.Windows.Forms.Application.DoEvents();
				O00O0_oo_.O_._0o_Oo0.().Open();
				try
				{
					foreach (OleDbConnection oleDbConnection in O00O0_oo_.O.o0o_.().Values)
					{
						oleDbConnection.Open();
					}
				}
				finally
				{
					Dictionary<string, OleDbConnection>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				OO_00oOO.SystemReady = false;
				ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
				try
				{
					foreach (Foxtable.DataTable dataTable in OO_00oOO.DataTables)
					{
						Main.ProcessForm.O0O.O_O000o0O.("正在同步" + dataTable.Name + "，请稍候...");
						System.Windows.Forms.Application.DoEvents();
						dataTable.O0._O0OoO0____.(true, null);
					}
				}
				finally
				{
					IEnumerator<Foxtable.DataTable> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				OO_00oOO.SystemReady = true;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				System.Windows.Forms.Application.Exit();
			}
			finally
			{
				O00O0_oo_.O_._0o_Oo0.().Close();
				try
				{
					foreach (OleDbConnection oleDbConnection2 in O00O0_oo_.O.o0o_.().Values)
					{
						oleDbConnection2.Close();
					}
				}
				finally
				{
					Dictionary<string, OleDbConnection>.ValueCollection.Enumerator enumerator3;
					((IDisposable)enumerator3).Dispose();
				}
				OO_00oOO.SystemReady = true;
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				Main.ProcessForm.Close();
			}
		}

		/// <summary>
		/// 打开计划管理窗口
		/// </summary>
		// Token: 0x06005AB9 RID: 23225 RVA: 0x00269CC8 File Offset: 0x00267EC8
		[o_00__("0657")]
		public static void EditMyTimers()
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!O0_0_O__.o_0O_0oo.oo0.())
				{
					goto IL_4CE;
				}
				IL_13:
				num2 = 4;
				if (!Project.o_0oOooo.OO.())
				{
					goto IL_4CE;
				}
				IL_1F:
				num2 = 6;
				string text = "";
				IL_27:
				num2 = 7;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"Timers",
					oooOo.Oo0___OO.0.
				});
				IL_64:
				num2 = 8;
				if (dataRow != null)
				{
					goto IL_12A;
				}
				IL_6D:
				num2 = 9;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_8B:
				num2 = 10;
				dataRow["Name"] = "Timers";
				IL_9F:
				num2 = 11;
				dataRow["Type"] = oooOo.Oo0___OO.0.;
				IL_B8:
				num2 = 12;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_DC:
				num2 = 13;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_FF:
				num2 = 14;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_11C:
				num2 = 15;
				text = "";
				goto IL_45A;
				IL_12A:
				num2 = 17;
				OleDbCommand oleDbCommand = new OleDbCommand("Select [Config] From [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Name] = 'Timers' And [Type] =" + Conversions.ToString(129), O00O0_oo_.O_._0o_Oo0.());
				IL_157:
				num2 = 18;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_164:
				num2 = 19;
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_175:
				num2 = 20;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_182:
				num2 = 21;
				text = dataRow["Config"].ToString();
				IL_197:
				num2 = 22;
				if (!text.StartsWith("(") || !text.EndsWith(")"))
				{
					goto IL_1BD;
				}
				IL_1B4:
				num2 = 23;
				text = "";
				IL_1BD:
				num2 = 24;
				if (objectValue == null)
				{
					goto IL_419;
				}
				IL_1C7:
				num2 = 25;
				string text2 = objectValue.ToString();
				IL_1D3:
				num2 = 26;
				if (!text2.StartsWith("(") || !text2.EndsWith(")"))
				{
					goto IL_216;
				}
				IL_1F2:
				num2 = 27;
				o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u = new o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002("计划");
				IL_201:
				num2 = 28;
				if (o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u.ShowDialog() == DialogResult.OK)
				{
					goto IL_356;
				}
				goto IL_4CE;
				IL_216:
				num2 = 32;
				if (Operators.CompareString(text2, dataRow["Config"].ToString(), true) == 0)
				{
					goto IL_356;
				}
				IL_237:
				num2 = 33;
				DataRow[] array = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select("[Type] = " + Conversions.ToString(3), "", DataViewRowState.CurrentRows);
				IL_26C:
				num2 = 34;
				foreach (DataRow row in array)
				{
					IL_27F:
					num2 = 35;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Remove(row);
					IL_2A2:
					num2 = 36;
				}
				IL_2B3:
				num2 = 37;
				System.Data.DataTable dataTable = new System.Data.DataTable();
				IL_2BD:
				num2 = 38;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * from [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Type]  = " + Conversions.ToString(3), O00O0_oo_.O_._0o_Oo0.());
				IL_2E6:
				num2 = 39;
				oleDbDataAdapter.Fill(dataTable);
				IL_2F3:
				num2 = 40;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow row2 = (DataRow)obj;
					IL_314:
					num2 = 41;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].ImportRow(row2);
					IL_332:
					num2 = 42;
				}
				IL_33E:
				num2 = 43;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_356:
				num2 = 44;
				string text3 = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_370:
				num2 = 45;
				OleDbCommand oleDbCommand2 = new OleDbCommand(string.Concat(new string[]
				{
					"Update [",
					o0oO0O0_0__.O_Ooo_0.OOooO.(),
					"] Set [Config] = '",
					text3,
					"' Where [Name] = 'Timers' And [Type] =",
					Conversions.ToString(129),
					" And [Config]  = '",
					text2,
					"'"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_3D2:
				num2 = 46;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_3DF:
				num2 = 47;
				if (oleDbCommand2.ExecuteNonQuery() != 1)
				{
					goto IL_4CE;
				}
				IL_3EF:
				num2 = 48;
				dataRow["Config"] = text3;
				IL_400:
				num2 = 49;
				dataRow.AcceptChanges();
				IL_40A:
				num2 = 52;
				O00O0_oo_.O_._0o_Oo0.().Close();
				goto IL_45A;
				IL_419:
				num2 = 54;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_43D:
				num2 = 55;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_45A:
				num2 = 56;
				o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O o_u3000_u3002_u30020_u3002O_u3000_u3000_u3002_u3000_u3000O = new o\u3000\u3002\u30020\u3002O\u3000\u3000\u3002\u3000\u3000O();
				IL_464:
				num2 = 57;
				o_u3000_u3002_u30020_u3002O_u3000_u3000_u3002_u3000_u3000O.ShowDialog();
				IL_46F:
				num2 = 58;
				if (o_u3000_u3002_u30020_u3002O_u3000_u3000_u3002_u3000_u3000O.o_.ooo__. || Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_49C;
				}
				IL_48A:
				num2 = 59;
				dataRow["Config"] = text;
				goto IL_4B1;
				IL_49C:
				num2 = 61;
				dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
				IL_4B1:
				num2 = 62;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_4CE:
				goto IL_61C;
				IL_4D3:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_5DD:
				goto IL_611;
				IL_5DF:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5EF:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_5DF;
			}
			IL_611:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_61C:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 打开项目初始化窗口
		/// </summary>
		// Token: 0x06005ABA RID: 23226 RVA: 0x0026A318 File Offset: 0x00268518
		[o_00__("0007")]
		public static void Initialize()
		{
			if (Operators.CompareString(O00O0_oo_.O00O0O_0.0_oo., OO_00oOO.ProjectFile, true) == 0)
			{
				MessageBox.Show("这是一个未保存的临时文件，无需初始化!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (OooOOoOOo.O0.0.() && new O\u3002\u3000\u3000\u3002\u3002\u3002\u3000\u3000\u3002().ShowDialog() == DialogResult.OK)
			{
				MessageBox.Show("初始化结束，将重新打开项目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				Project.Open(OO_00oOO.ProjectFile, new string[0]);
			}
		}

		/// <summary>
		/// 打开窗口管理器
		/// </summary>
		// Token: 0x06005ABB RID: 23227 RVA: 0x0026A384 File Offset: 0x00268584
		[o_00__("0698")]
		public static void FormDesigner()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (OO_00oOO.MainTable.DataTable.AddByCode)
				{
					MessageBox.Show("不能在临时表中设计窗口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				new g1
				{
					Owner = Main.O0.oOO00.
				}.ShowDialog(Main.O0.oOO00.);
			}
		}

		// Token: 0x06005ABC RID: 23228 RVA: 0x0026A3D8 File Offset: 0x002685D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void MainFormDesigner()
		{
			Project.FormDesigner();
		}

		/// <summary>
		/// 打开项目信息设置窗口
		/// </summary>
		// Token: 0x06005ABD RID: 23229 RVA: 0x0026A3E0 File Offset: 0x002685E0
		[o_00__("1510")]
		public static void ModiProjectInfo()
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
				if (!O0_0_O__.o_0O_0oo.oo0.())
				{
					goto IL_649;
				}
				IL_13:
				num2 = 4;
				ProjectInfo projectInfo = new ProjectInfo();
				IL_1B:
				num2 = 5;
				o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002 o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u = new o\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3002();
				IL_24:
				num2 = 6;
				DataRow dataRow = null;
				IL_29:
				num2 = 7;
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"ProjectInfo",
					oooOo.O.O__o_Oo.
				});
				IL_63:
				num2 = 8;
				if (dataRow2 == null)
				{
					goto IL_96;
				}
				IL_69:
				num2 = 9;
				if (dataRow2.IsNull("Config"))
				{
					goto IL_96;
				}
				IL_7A:
				num2 = 10;
				O__OO0__O.oO_OO0.OOoOO.(projectInfo, dataRow2["Config"].ToString(), '\v');
				IL_96:
				num2 = 11;
				DataRow dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()).Substring(0, 12),
					oooOo.O_o_.ooOoo0oo.
				});
				IL_DD:
				num2 = 12;
				if (dataRow3 == null)
				{
					goto IL_124;
				}
				IL_E4:
				num2 = 13;
				if (dataRow3.IsNull("Config"))
				{
					goto IL_124;
				}
				IL_F5:
				num2 = 14;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.oooO.O_Oo00o.().Value = o__Oo__OOO0_.oo00__O0_._oO.(dataRow3["Config"].ToString(), "fox", "fox");
				IL_124:
				num2 = 15;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.oooO.O_Oo00o.().SelectedObject = projectInfo;
				IL_134:
				num2 = 16;
				if (OO_00oOO.User.Type == UserTypeEnum.Developer)
				{
					goto IL_153;
				}
				IL_143:
				num2 = 17;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.oooO.O_Oo00o.().Enabled = false;
				IL_153:
				num2 = 18;
				string left = o_0_oOO__.o0.0oO0.(1925, 75, false).Trim();
				IL_16A:
				num2 = 19;
				string text = "";
				IL_174:
				num2 = 20;
				string text2 = "";
				IL_17E:
				num2 = 21;
				o_0_oOO__.o0.0oO0.(ref text, ref text2);
				IL_18A:
				num2 = 22;
				string text3 = text + text2;
				IL_198:
				num2 = 23;
				text3 = o__Oo__OOO0_.o__0__.o0o0O_.(text3, text2, text);
				IL_1A8:
				num2 = 24;
				text3 = Strings.Left(o__Oo__OOO0_.MD5Encrypt(text3), 75);
				IL_1BB:
				num2 = 25;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O._o__OOOo.().TabVisible = (Operators.CompareString(left, text3, true) == 0);
				IL_1D7:
				num2 = 26;
				if (Operators.CompareString(left, text3, true) != 0)
				{
					goto IL_2DA;
				}
				IL_1E9:
				num2 = 27;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"foxtable",
					oooOo.oO.ooO_O_Oooo.
				});
				IL_227:
				num2 = 28;
				if (dataRow == null)
				{
					goto IL_276;
				}
				IL_22E:
				num2 = 30;
				if (dataRow.IsNull("Config"))
				{
					goto IL_276;
				}
				IL_23F:
				num2 = 31;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O._o__OOOo.().TabVisible = (Operators.CompareString(dataRow["Config"].ToString(), o__Oo__OOO0_.MD5Encrypt(text + text2), true) == 0);
				IL_276:
				num2 = 32;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.Oo_.000O_o.().Checked = O00O0_oo_.O__o00o0.Ooo..o_.O_O.;
				IL_28F:
				num2 = 33;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.OO_0o0O__0.Oo0.().Checked = O00O0_oo_.O__o00o0.Ooo..o.oO_o0OoOo0.;
				IL_2A8:
				num2 = 34;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o0__00.0o.().Checked = O00O0_oo_.O__o00o0.Ooo..o0oo.oo.;
				IL_2C1:
				num2 = 35;
				o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O._o__OOOo.().Checked = O00O0_oo_.O__o00o0.Ooo..O.oOooO.;
				IL_2DA:
				num2 = 36;
				if (o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.ShowDialog() != DialogResult.OK)
				{
					goto IL_649;
				}
				IL_2EA:
				num2 = 37;
				if (!o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O._o__OOOo.().TabVisible)
				{
					goto IL_3A5;
				}
				IL_2FE:
				num2 = 38;
				if (dataRow != null || o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O.Oo0o000oOooo.)
				{
					goto IL_37C;
				}
				IL_30E:
				num2 = 39;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_32C:
				num2 = 40;
				dataRow["Name"] = "foxtable";
				IL_340:
				num2 = 41;
				dataRow["Type"] = oooOo.oO.ooO_O_Oooo.;
				IL_359:
				num2 = 42;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_37C:
				num2 = 43;
				if (o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O.Oo0o000oOooo.)
				{
					goto IL_3A5;
				}
				IL_388:
				num2 = 44;
				dataRow["Config"] = o__Oo__OOO0_.MD5Encrypt(text + text2);
				IL_3A5:
				num2 = 45;
				if (dataRow2 != null)
				{
					goto IL_417;
				}
				IL_3AC:
				num2 = 46;
				dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_3CA:
				num2 = 47;
				dataRow2["Name"] = "ProjectInfo";
				IL_3DE:
				num2 = 48;
				dataRow2["Type"] = oooOo.O.O__o_Oo.;
				IL_3F4:
				num2 = 49;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow2);
				IL_417:
				num2 = 50;
				dataRow2["Config"] = O__OO0__O.O.__.(projectInfo, false, '\v', false);
				IL_430:
				num2 = 51;
				if (dataRow3 != null || o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O.Oo0o000oOooo.)
				{
					goto IL_4BA;
				}
				IL_443:
				num2 = 52;
				dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_461:
				num2 = 53;
				dataRow3["Name"] = o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()).Substring(0, 12);
				IL_482:
				num2 = 54;
				dataRow3["Type"] = oooOo.O_o_.ooOoo0oo.;
				IL_497:
				num2 = 55;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow3);
				IL_4BA:
				num2 = 56;
				if (o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O.Oo0o000oOooo.)
				{
					goto IL_543;
				}
				IL_4C6:
				num2 = 57;
				if (Operators.CompareString(o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.oooO.O_Oo00o.().Text.Trim(), "", true) != 0)
				{
					goto IL_50B;
				}
				IL_4E7:
				num2 = 58;
				dataRow3["Config"] = DBNull.Value;
				IL_4FB:
				num2 = 59;
				O00O0_oo_.O__o00o0.Ooo..o0OOo0OOO.0O. = false;
				goto IL_543;
				IL_50B:
				num2 = 61;
				dataRow3["Config"] = o__Oo__OOO0_.o__0__.o0o0O_.(o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.oooO.O_Oo00o.().Text, "fox", "fox");
				IL_535:
				num2 = 62;
				O00O0_oo_.O__o00o0.Ooo..o0OOo0OOO.0O. = true;
				IL_543:
				num2 = 63;
				if (o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O.Oo0o000oOooo.)
				{
					goto IL_5B5;
				}
				IL_54F:
				num2 = 64;
				O00O0_oo_.O__o00o0.Ooo..o_.O_O. = o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.Oo_.000O_o.().Checked;
				IL_568:
				num2 = 65;
				O00O0_oo_.O__o00o0.Ooo..o.oO_o0OoOo0. = o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.OO_0o0O__0.Oo0.().Checked;
				IL_581:
				num2 = 66;
				O00O0_oo_.O__o00o0.Ooo..o0oo.oo. = o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.o0__00.0o.().Checked;
				IL_59A:
				num2 = 67;
				O00O0_oo_.O__o00o0.Ooo..O.oOooO. = o_u3000_u3000_u3000_u3000_u3000_u3000_u3000_u3002_u3000_u3002_u.O._o__OOOo.().Checked;
				goto IL_61D;
				IL_5B5:
				num2 = 69;
				O00O0_oo_.O__o00o0.Ooo..o_.O_O. = false;
				IL_5C3:
				num2 = 70;
				O00O0_oo_.O__o00o0.Ooo..o.oO_o0OoOo0. = false;
				IL_5D1:
				num2 = 71;
				O00O0_oo_.O__o00o0.Ooo..o0oo.oo. = false;
				IL_5DF:
				num2 = 72;
				O00O0_oo_.O__o00o0.Ooo..O.oOooO. = false;
				IL_5ED:
				num2 = 73;
				if (dataRow3 == null)
				{
					goto IL_5FE;
				}
				IL_5F4:
				num2 = 74;
				dataRow3.Delete();
				IL_5FE:
				num2 = 75;
				if (dataRow == null)
				{
					goto IL_60F;
				}
				IL_605:
				num2 = 76;
				dataRow.Delete();
				IL_60F:
				num2 = 77;
				O00O0_oo_.O__o00o0.Ooo..o0OOo0OOO.0O. = false;
				IL_61D:
				num2 = 78;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_62C:
				num2 = 79;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_649:
				goto IL_7DB;
				IL_64E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_79C:
				goto IL_7D0;
				IL_79E:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7AE:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_79E;
			}
			IL_7D0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7DB:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 显示表标题
		/// </summary>
		// Token: 0x06005ABE RID: 23230 RVA: 0x0026ABEC File Offset: 0x00268DEC
		public static void ShowTableCaption()
		{
			Main.O0.oOO00..oO00_.O.().Padding = new System.Drawing.Point(6, 3);
		}

		/// <summary>
		/// 隐藏表标题
		/// </summary>
		// Token: 0x06005ABF RID: 23231 RVA: 0x0026AC04 File Offset: 0x00268E04
		public static void HideTableCaption()
		{
			Main.O0.oOO00..oO00_.O.().Padding = new System.Drawing.Point(-5000, -100);
		}

		/// <summary>
		/// 将所有内部表导出到一个Access文件中
		/// </summary>
		// Token: 0x06005AC0 RID: 23232 RVA: 0x0026AC21 File Offset: 0x00268E21
		[o_00__("2297")]
		public static void ToAccess()
		{
			new oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000().ShowDialog();
		}

		/// <summary>
		/// 重定向
		/// </summary>
		// Token: 0x06005AC1 RID: 23233 RVA: 0x0026AC2E File Offset: 0x00268E2E
		[o_00__("2297")]
		public static void Redirect()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new o\u3002\u3002\u3000\u3000\u3002\u3000\u3002\u3000\u3002().ShowDialog();
			}
		}

		/// <summary>
		/// 停止绘制主窗口
		/// </summary>
		// Token: 0x06005AC2 RID: 23234 RVA: 0x0026AC42 File Offset: 0x00268E42
		public static void StopRedraw()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
		}

		/// <summary>
		/// 恢复绘制主窗口
		/// </summary>
		// Token: 0x06005AC3 RID: 23235 RVA: 0x0026AC54 File Offset: 0x00268E54
		public static void ResumeRedraw()
		{
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		/// <summary>
		/// 发布项目
		/// </summary>
		// Token: 0x06005AC4 RID: 23236 RVA: 0x0026AC64 File Offset: 0x00268E64
		[o_00__("1540")]
		public static void PublishProject()
		{
			if (O00O0_oo_.O__o00o0.Ooo..o.oO_o0OoOo0. && !Project.o_O0._oo.())
			{
				MessageBox.Show(O00O0_oo_.o.O000_0_.(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				MessageBox.Show("请先保存才能发布!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(false, true);
			}
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new Thread(new ThreadStart(Project.Ooo_.o_0.)).Start();
				new O\u3002O\u3002_\u3002\u3000\u30020().ShowDialog();
			}
		}

		// Token: 0x06005AC5 RID: 23237 RVA: 0x0026AD04 File Offset: 0x00268F04
		private static void <<EMPTY_NAME>>()
		{
			o_0_oOO__.o0.0oO0.(2);
		}

		/// <summary>
		/// 打开全局变量管理窗口
		/// </summary>
		// Token: 0x06005AC6 RID: 23238 RVA: 0x0026AD0D File Offset: 0x00268F0D
		[o_00__("0325")]
		public static void Variable()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.())
			{
				new gg().ShowDialog();
			}
		}

		/// <summary>
		/// 打开全局代码管理窗口
		/// </summary>
		// Token: 0x06005AC7 RID: 23239 RVA: 0x0026AD28 File Offset: 0x00268F28
		[o_00__("")]
		public static void VBCode()
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!O0_0_O__.o_0O_0oo.oo0.())
				{
					goto IL_582;
				}
				IL_13:
				num2 = 4;
				if (Operators.CompareString(O00O0_oo_.O00O0O_0.0_oo., OO_00oOO.ProjectFile, true) != 0)
				{
					goto IL_41;
				}
				IL_27:
				num2 = 5;
				MessageBox.Show("必须先保存项目，才能设置全局代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_582;
				IL_41:
				num2 = 7;
				if (!Project.o_0oOooo.OO.())
				{
					goto IL_582;
				}
				IL_4D:
				num2 = 9;
				string text = "";
				IL_56:
				num2 = 10;
				bool flag = false;
				IL_5C:
				num2 = 11;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"PublicCode",
					oooOo.Oo0___OO.0.
				});
				IL_9A:
				num2 = 12;
				if (dataRow != null)
				{
					goto IL_161;
				}
				IL_A4:
				num2 = 13;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_C2:
				num2 = 14;
				dataRow["Name"] = "PublicCode";
				IL_D6:
				num2 = 15;
				dataRow["Type"] = oooOo.Oo0___OO.0.;
				IL_EF:
				num2 = 16;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_113:
				num2 = 17;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow);
				IL_136:
				num2 = 18;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_153:
				num2 = 19;
				text = "";
				goto IL_499;
				IL_161:
				num2 = 21;
				OleDbCommand oleDbCommand = new OleDbCommand("Select [Config] From [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Name] = 'PublicCode' And [Type] =" + Conversions.ToString(129), O00O0_oo_.O_._0o_Oo0.());
				IL_18E:
				num2 = 22;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_19B:
				num2 = 23;
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_1AC:
				num2 = 24;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_1B9:
				num2 = 25;
				text = dataRow["Config"].ToString();
				IL_1CE:
				num2 = 26;
				if (!text.StartsWith("(") || !text.EndsWith(")"))
				{
					goto IL_1F4;
				}
				IL_1EB:
				num2 = 27;
				text = "";
				IL_1F4:
				num2 = 28;
				if (objectValue == null)
				{
					goto IL_458;
				}
				IL_1FE:
				num2 = 29;
				string text2 = objectValue.ToString();
				IL_20A:
				num2 = 30;
				if (!text2.StartsWith("(") || !text2.EndsWith(")"))
				{
					goto IL_24D;
				}
				IL_229:
				num2 = 31;
				o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u = new o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002("全局代码");
				IL_238:
				num2 = 32;
				if (o_u3002_u3002_u3002_u3000_u3000_u3000_u3002_u.ShowDialog() == DialogResult.OK)
				{
					goto IL_395;
				}
				goto IL_582;
				IL_24D:
				num2 = 36;
				if (Operators.CompareString(text2, dataRow["Config"].ToString(), true) == 0)
				{
					goto IL_395;
				}
				IL_26E:
				num2 = 37;
				DataRow[] array = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Select("[Type] = " + Conversions.ToString(19), "", DataViewRowState.CurrentRows);
				IL_2A4:
				num2 = 38;
				foreach (DataRow row in array)
				{
					IL_2B7:
					num2 = 39;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Remove(row);
					IL_2DA:
					num2 = 40;
				}
				IL_2EB:
				num2 = 41;
				System.Data.DataTable dataTable = new System.Data.DataTable();
				IL_2F5:
				num2 = 42;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("Select * from [" + o0oO0O0_0__.O_Ooo_0.OOooO.() + "] Where [Type]  = " + Conversions.ToString(19), O00O0_oo_.O_._0o_Oo0.());
				IL_31F:
				num2 = 43;
				oleDbDataAdapter.Fill(dataTable);
				IL_32C:
				num2 = 44;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow row2 = (DataRow)obj;
					IL_34D:
					num2 = 45;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].ImportRow(row2);
					IL_36B:
					num2 = 46;
				}
				IL_377:
				num2 = 47;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_38F:
				num2 = 48;
				flag = true;
				IL_395:
				num2 = 49;
				string text3 = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_3AF:
				num2 = 50;
				OleDbCommand oleDbCommand2 = new OleDbCommand(string.Concat(new string[]
				{
					"Update [",
					o0oO0O0_0__.O_Ooo_0.OOooO.(),
					"] Set [Config] = '",
					text3,
					"' Where [Name] = 'PublicCode' And [Type] =",
					Conversions.ToString(129),
					" And [Config]  = '",
					text2,
					"'"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_411:
				num2 = 51;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_41E:
				num2 = 52;
				if (oleDbCommand2.ExecuteNonQuery() != 1)
				{
					goto IL_582;
				}
				IL_42E:
				num2 = 53;
				dataRow["Config"] = text3;
				IL_43F:
				num2 = 54;
				dataRow.AcceptChanges();
				IL_449:
				num2 = 57;
				O00O0_oo_.O_._0o_Oo0.().Close();
				goto IL_499;
				IL_458:
				num2 = 59;
				dataRow["Config"] = "(" + o00O_O.oo0.0o0_0.(8) + ")";
				IL_47C:
				num2 = 60;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_499:
				num2 = 61;
				O\u3002\u3000\u3002\u3002 o_u3002_u3000_u3002_u = new O\u3002\u3000\u3002\u3002();
				IL_4A3:
				num2 = 62;
				o_u3002_u3000_u3002_u.ShowDialog();
				IL_4AE:
				num2 = 63;
				if (o_u3002_u3000_u3002_u.o0oO.O_OOO. || Operators.CompareString(text, "", true) <= 0)
				{
					goto IL_4DB;
				}
				IL_4C9:
				num2 = 64;
				dataRow["Config"] = text;
				goto IL_4F0;
				IL_4DB:
				num2 = 66;
				dataRow["Config"] = o00O_O.oo0.0o0_0.(8);
				IL_4F0:
				num2 = 67;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_50D:
				num2 = 68;
				if (!o_u3002_u3000_u3002_u.o0oO.O_OOO.)
				{
					goto IL_54A;
				}
				IL_519:
				num2 = 69;
				MessageBox.Show("全局代码编译成功，需要重新打开项目！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_52F:
				num2 = 70;
				Main.O0.oOO00. = true;
				IL_538:
				num2 = 71;
				Project.Save();
				IL_540:
				num2 = 72;
				Project.Exit();
				goto IL_582;
				IL_54A:
				num2 = 74;
				if (!flag)
				{
					goto IL_582;
				}
				IL_551:
				num2 = 75;
				if (MessageBox.Show("其他用户已经修改过全局代码，需要重新打开项目才能生效!\r\n\r\n是否重新打开项目!", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
				{
					goto IL_582;
				}
				IL_569:
				num2 = 76;
				Main.O0.oOO00. = true;
				IL_572:
				num2 = 77;
				Project.Save();
				IL_57A:
				num2 = 78;
				Project.Exit();
				IL_582:
				goto IL_710;
				IL_587:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_6D1:
				goto IL_705;
				IL_6D3:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_6E3:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_6D3;
			}
			IL_705:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_710:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 打开外部引用管理窗口
		/// </summary>
		// Token: 0x06005AC8 RID: 23240 RVA: 0x0026B46C File Offset: 0x0026966C
		[o_00__("1936")]
		public static void Refrence()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.() && new O\u3000\u3002_\u3002_\u3002\u3000\u3002\u3002(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()]).ShowDialog() == DialogResult.OK)
			{
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
			}
		}

		/// <summary>
		/// 打开报表事件窗口
		/// </summary>
		// Token: 0x06005AC9 RID: 23241 RVA: 0x0026B4C4 File Offset: 0x002696C4
		[o_00__("1953")]
		public static void ExcelVBCode()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.())
			{
				O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000 o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u = new O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000(o0O_O_0_.O0O00O.o0.);
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.Text = "报表事件";
				C1DockingTab c1DockingTab = o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.();
				c1DockingTab.TabPages[0].TabVisible = false;
				c1DockingTab.TabPages[1].TabVisible = false;
				c1DockingTab.TabPages[2].TabVisible = false;
				c1DockingTab.TabPages[3].TabVisible = true;
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 打开文件监视器窗口
		/// </summary>
		// Token: 0x06005ACA RID: 23242 RVA: 0x0026B548 File Offset: 0x00269748
		[o_00__("1963")]
		public static void SetFileWatcher()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.())
			{
				O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000 o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u = new O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000(o0O_O_0_.OOoo.o0.);
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.Text = "文件监视器";
				int num = o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages[i].TabVisible = (i == 4 || i == 5);
				}
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 打开设备监视器窗口
		/// </summary>
		// Token: 0x06005ACB RID: 23243 RVA: 0x0026B5BC File Offset: 0x002697BC
		public static void SetDeviceWatcher()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Project.o_0oOooo.OO.())
			{
				O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000 o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u = new O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000(o0O_O_0_.oo0o._O00_00o.);
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.Text = "设备监视器";
				int num = o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages[i].TabVisible = (i == 6);
				}
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.ShowDialog();
			}
		}

		// Token: 0x06005ACC RID: 23244 RVA: 0x0026B629 File Offset: 0x00269829
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetPortWatcher()
		{
			Project.SetDeviceWatcher();
		}

		// Token: 0x06005ACD RID: 23245 RVA: 0x0026B630 File Offset: 0x00269830
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetSMSWatcher()
		{
			Project.SetDeviceWatcher();
		}

		/// <summary>
		/// 打开网络监视器窗口
		/// </summary>
		// Token: 0x06005ACE RID: 23246 RVA: 0x0026B638 File Offset: 0x00269838
		public static void SetIMWatcher()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000 o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u = new O\u30000\u3000\u3002\u3002\u3000_\u3002\u3002\u3000(o0O_O_0_.oo_0.oOo0.);
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.Text = "网络监视器";
				int num = o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.O._OoO0O.().TabPages[i].TabVisible = (i == 7);
				}
				o_u30000_u3000_u3002_u3002_u3000__u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 输出代码
		/// </summary>
		// Token: 0x06005ACF RID: 23247 RVA: 0x0026B69E File Offset: 0x0026989E
		[o_00__("1987")]
		public static void ViewCode()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				OO_00oOO.o__.OO0o.(OO_00oOO.OOO0O__OOO.O_O0O._0o_O., "");
			}
		}

		/// <summary>
		/// 输出结构
		/// </summary>
		// Token: 0x06005AD0 RID: 23248 RVA: 0x0026B6B2 File Offset: 0x002698B2
		public static void ViewStructure()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (O00O0_oo_.O__o00o0.Ooo..O.oOooO. && !Project.o_O0._oo.())
				{
					MessageBox.Show(O00O0_oo_.o.O000_0_.(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				OO_00oOO.ExportStructure();
			}
		}

		/// <summary>
		/// 编辑目录树
		/// </summary>
		// Token: 0x06005AD1 RID: 23249 RVA: 0x0026B6E7 File Offset: 0x002698E7
		[o_00__("2024")]
		public static void EditTree()
		{
			new o\u3002\u30020\u3002\u3000\u3000\u3000().ShowDialog(Main.O0.oOO00.);
		}

		// Token: 0x06005AD2 RID: 23250 RVA: 0x0026B6F9 File Offset: 0x002698F9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void QRCode()
		{
		}

		/// <summary>
		/// 批量打印条形码
		/// </summary>
		// Token: 0x06005AD3 RID: 23251 RVA: 0x0026B6FB File Offset: 0x002698FB
		public static void BarCode()
		{
			new o\u3002\u3000().ShowDialog();
		}

		/// <summary>
		/// 升级
		/// </summary>
		// Token: 0x06005AD4 RID: 23252 RVA: 0x0026B708 File Offset: 0x00269908
		[o_00__("2245")]
		public static void Update()
		{
			Project.Update(true, true);
		}

		/// <summary>
		/// 升级
		/// </summary>
		/// <param name="Prom1"> 可选参数，逻辑型，没有发现新版本时，是否提示用户</param>
		/// <param name="Prom2"> 可选参数，逻辑型，发现新版本时，是否提示用户升级</param>
		// Token: 0x06005AD5 RID: 23253 RVA: 0x0026B712 File Offset: 0x00269912
		public static bool Update(bool Prom1, bool Prom2)
		{
			return Project.Update(Prom1, Prom2, true);
		}

		/// <summary>
		/// 升级
		/// </summary>
		/// <param name="Prom1"> 可选参数，逻辑型，没有发现新版本时，是否提示用户</param>
		/// <param name="Prom2"> 可选参数，逻辑型，发现新版本时，是否提示用户升级</param>
		/// <param name="ShowUI">可选参数，逻辑型型，在现在升级文件的过程中，是否显示进度</param>
		// Token: 0x06005AD6 RID: 23254 RVA: 0x0026B71C File Offset: 0x0026991C
		[o_00__("2245")]
		public static bool Update(bool Prom1, bool Prom2, bool ShowUI)
		{
			o00O_O.oo0.0o0_0.(5);
			bool result;
			if (Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..UpdatePath, "", true) == 0)
			{
				MessageBox.Show("未定义在线升级路径!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
				O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
				result = false;
			}
			else
			{
				if (O00O0_oo_.O__o00o0.Ooo..RemoteUpdate)
				{
					try
					{
						ShareLibriay.Network.Ping("www.baidu.com");
					}
					catch (Exception ex)
					{
						MessageBox.Show("必须连接互联网才能升级!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
						O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
						return false;
					}
				}
				try
				{
					string text = O00O0_oo_.O__o00o0.Ooo..UpdatePath.TrimEnd(new char[]
					{
						'/',
						'\\'
					}) + "/update.txt";
					string text2 = OO_00oOO.ProjectPath + o00O_O.oo0.0o0_0.(6) + ".txt";
					string text3 = O00O0_oo_.O__o00o0.Ooo..UpdatePath.TrimEnd(new char[]
					{
						'/',
						'\\'
					}) + "/update.zip";
					string text4 = OO_00oOO.ProjectPath + o00O_O.oo0.0o0_0.(6) + ".zip";
					System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
					if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
					{
						text = text + "?rndkey=" + o00O_O.oo0.0o0_0.(6);
						text3 = text3 + "?rndkey=" + o00O_O.oo0.0o0_0.(6);
					}
					if (!O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) & !O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						text = text.Replace("/", "\\");
						text2 = text;
						text3 = text3.Replace("/", "\\");
						text4 = text3;
					}
					else
					{
						ShareLibriay.Network.DownloadFile(text, text2);
					}
					textBox.Text = OO_00oOO.FileSys.ReadAllText(text2);
					DateTime value;
					if (!DateTime.TryParse(textBox.Lines[0], out value) || DateTime.Compare(value.Date.AddHours((double)value.Hour).AddMinutes((double)value.Minute), O00O0_oo_.O__o00o0.Ooo..PublishDate) <= 0)
					{
						if (Prom1)
						{
							MessageBox.Show("您目前已经是最新的版本！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
							O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
						}
						if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
						{
							OO_00oOO.FileSys.DeleteFile(text2);
						}
						return false;
					}
					if (Prom2)
					{
						value = value.Date.AddHours((double)value.Hour).AddMinutes((double)value.Minute);
						if (MessageBox.Show("检测到的最新版本为:" + Conversions.ToString(value) + "，是否现在升级？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification) == DialogResult.No)
						{
							if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
							{
								OO_00oOO.FileSys.DeleteFile(text2);
							}
							O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
							return false;
						}
					}
					if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						if (text3.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
						{
							if (!Project.Ooo_.o_0.(text3, text4, ShowUI))
							{
								MessageBox.Show("远程升级包下载失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
								return false;
							}
						}
						else
						{
							ShareLibriay.Network.DownloadFile(text3, text4, "", "", ShowUI, 300000, true);
						}
					}
					ZipFile zipFile = new ZipFile();
					zipFile.Open(text4);
					zipFile.ExtractAll(OO_00oOO.ProjectPath);
					zipFile.Close();
					if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						OO_00oOO.FileSys.DeleteFile(text2);
						OO_00oOO.FileSys.DeleteFile(text4);
					}
					MessageBox.Show("在线升级结束，将重新启动程序！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
					Main.O0.oOO00. = true;
					OO_00oOO.SystemReady = false;
					Project.Exit(false);
					return true;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "在线升级失败！");
					O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
				}
				result = false;
			}
			return result;
		}

		/// <summary>
		/// 打开用户菜单
		/// </summary>
		// Token: 0x06005AD7 RID: 23255 RVA: 0x0026BBFC File Offset: 0x00269DFC
		[o_00__("1466")]
		public static void OpenUserMenu()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
			Main.O0.oOO00..o0_O._oO00_0O.(false);
			Main.O0.oOO00..O00O.O.();
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		/// <summary>
		/// 打开系统菜单
		/// </summary>
		// Token: 0x06005AD8 RID: 23256 RVA: 0x0026BC2F File Offset: 0x00269E2F
		[o_00__("1466")]
		public static void OpenSystemMenu()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
			Main.O0.oOO00..o0_O._oO00_0O.(true);
			Main.O0.oOO00..O00O.O.();
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		/// <summary>
		/// 关于Foxtable
		/// </summary>
		// Token: 0x06005AD9 RID: 23257 RVA: 0x0026BC62 File Offset: 0x00269E62
		public static void Version()
		{
			new O\u30020\u3002\u3000\u3002\u3000().ShowDialog();
		}

		/// <summary>
		/// 检测新版本
		/// </summary>
		// Token: 0x06005ADA RID: 23258 RVA: 0x0026BC6F File Offset: 0x00269E6F
		public static void UpdateFoxTable()
		{
			o_0_oOO__.o0.0oO0.(1);
		}

		// Token: 0x06005ADB RID: 23259 RVA: 0x0026BC78 File Offset: 0x00269E78
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetUKey()
		{
			O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000 o_u3000_u3002_u3002_u3000_u3000_u3000_u3002_u3002_u3002_u3002_u = new O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3002\u3002\u3002\u3000();
			o_u3000_u3002_u3002_u3000_u3000_u3000_u3002_u3002_u3002_u3002_u.ShowDialog();
			o_u3000_u3002_u3002_u3000_u3000_u3000_u3002_u3002_u3002_u3002_u.Dispose();
		}

		// Token: 0x06005ADC RID: 23260 RVA: 0x0026BC8C File Offset: 0x00269E8C
		private static bool <<EMPTY_NAME>>()
		{
			bool result;
			if (OO_00oOO.User.Type == UserTypeEnum.Developer)
			{
				result = true;
			}
			else if (Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..Developer, "", true) > 0 && Operators.CompareString(O00O0_oo_.O__o00o0.Ooo..Developer, OO_00oOO.User.Name, true) != 0)
			{
				MessageBox.Show("此任务的责任设计者为\"" + O00O0_oo_.O__o00o0.Ooo..Developer + "\", 请不要越权设计!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		/// <summary>
		/// 新建Excel报表模板
		/// </summary>
		// Token: 0x06005ADD RID: 23261 RVA: 0x0026BD0C File Offset: 0x00269F0C
		public static void NewExcelTemplate()
		{
			if (Project.Oo_oo0Oo.00Oo.() && Project.oO_0o.Ooo00.())
			{
				string text = OO_00oOO.ProjectPath + "Attachments";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "Excel文件|*.xls";
				saveFileDialog.InitialDirectory = text;
				saveFileDialog.Title = "新建模版";
				saveFileDialog.FileOk += Project.Ooo_.o_0.;
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					if (OO_00oOO.FileSys.FileExists(saveFileDialog.FileName))
					{
						OO_00oOO.FileSys.DeleteFile(saveFileDialog.FileName);
					}
					OO_00oOO.FileSys.CopyFile(O00O0_oo_.Ooo_Oo.O0ooO.() + "blank.xls", saveFileDialog.FileName);
					new O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000(saveFileDialog.FileName).Show();
				}
			}
		}

		/// <summary>
		/// 打开一个Excel报表模板
		/// </summary>
		// Token: 0x06005ADE RID: 23262 RVA: 0x0026BDE4 File Offset: 0x00269FE4
		public static void OpenExcelTemplate()
		{
			if (Project.Oo_oo0Oo.00Oo.() && Project.oO_0o.Ooo00.())
			{
				string text = OO_00oOO.ProjectPath + "Attachments";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Excel文件|*.xls;*.xlsx";
				openFileDialog.InitialDirectory = text;
				openFileDialog.FileOk += Project.Ooo_.o_0.;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					if (OO_00oOO.FileSys.FileExists(openFileDialog.FileName) && OO_00oOO.FileIsOpened(openFileDialog.FileName))
					{
						MessageBox.Show("此报表模版已经被其它进程打开，请先关闭之！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					new O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000(openFileDialog.FileName).Show();
				}
			}
		}

		/// <summary>
		/// 新建Word报表模板
		/// </summary>
		// Token: 0x06005ADF RID: 23263 RVA: 0x0026BEA4 File Offset: 0x0026A0A4
		public static void NewWordTemplate()
		{
			if (Project.Oo_oo0Oo.00Oo.() && Project.ooo.o000_0O00.())
			{
				string text = OO_00oOO.ProjectPath + "Attachments";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "Word文件|*.doc";
				saveFileDialog.Title = "新建模版";
				saveFileDialog.InitialDirectory = text;
				saveFileDialog.FileOk += Project.Ooo_.o_0.;
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					if (OO_00oOO.FileSys.FileExists(saveFileDialog.FileName))
					{
						OO_00oOO.FileSys.DeleteFile(saveFileDialog.FileName);
					}
					OO_00oOO.FileSys.CopyFile(O00O0_oo_.Ooo_Oo.O0ooO.() + "blank.doc", saveFileDialog.FileName);
					new o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o(saveFileDialog.FileName).Show();
				}
			}
		}

		/// <summary>
		/// 打开一个Word报表模板
		/// </summary>
		// Token: 0x06005AE0 RID: 23264 RVA: 0x0026BF7C File Offset: 0x0026A17C
		public static void OpenWordTemplate()
		{
			if (Project.Oo_oo0Oo.00Oo.() && Project.ooo.o000_0O00.())
			{
				string text = OO_00oOO.ProjectPath + "Attachments";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "Word文件|*.doc;*.docx";
				openFileDialog.InitialDirectory = text;
				openFileDialog.FileOk += Project.Ooo_.o_0.;
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					if (OO_00oOO.FileSys.FileExists(openFileDialog.FileName) && OO_00oOO.FileIsOpened(openFileDialog.FileName))
					{
						MessageBox.Show("此报表模版已经被其它进程打开，请先关闭之！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					new o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o(openFileDialog.FileName).Show();
				}
			}
		}

		// Token: 0x06005AE1 RID: 23265 RVA: 0x0026C03C File Offset: 0x0026A23C
		internal static bool <<EMPTY_NAME>>()
		{
			try
			{
				foreach (object obj in System.Windows.Forms.Application.OpenForms)
				{
					System.Windows.Forms.Form form = (System.Windows.Forms.Form)obj;
					if (form is o\u3002\u3000\u3002\u3000\u3002\u30000\u3000o || form is O\u3000\u3002O_\u3002\u3002\u3000\u3000\u3002\u3000\u3000)
					{
						MessageBox.Show("请先关闭已经打开的报表设计器!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return false;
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
			bool result;
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				MessageBox.Show("必须先保存项目，才能设计报表模版！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (O__OO0__O.O.__.())
			{
				MessageBox.Show("本机的.NET Framework 2.0版本过低，无法启动报表设计器，建议升级到.NET Framework 2.0 SP2。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				string text = O00O0_oo_.Ooo_Oo.O0ooO.() + "downloadnetsp2.htm";
				if (OO_00oOO.FileSys.FileExists(text))
				{
					new Process
					{
						File = text
					}.Start();
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005AE2 RID: 23266 RVA: 0x0026C134 File Offset: 0x0026A334
		private static bool <<EMPTY_NAME>>()
		{
			if (!Project.o_O0._oo.)
			{
				Project.o_O0._oo. = true;
				try
				{
					((Microsoft.Office.Interop.Excel._Application)new Microsoft.Office.Interop.Excel.ApplicationClass()).Quit();
					Project.ooo.o000_0O00. = true;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
			bool result;
			if (!Project.ooo.o000_0O00.)
			{
				MessageBox.Show("本计算机没有安装Excel或安装不正确，无法启动Excel报表设计器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005AE3 RID: 23267 RVA: 0x0026C1AC File Offset: 0x0026A3AC
		private static bool <<EMPTY_NAME>>()
		{
			if (!Project.oo.0_Ooo0OO.)
			{
				Project.oo.0_Ooo0OO. = true;
				try
				{
					Microsoft.Office.Interop.Word._Application application = new Microsoft.Office.Interop.Word.ApplicationClass();
					object objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
					object objectValue2 = RuntimeHelpers.GetObjectValue(Missing.Value);
					object objectValue3 = RuntimeHelpers.GetObjectValue(Missing.Value);
					application.Quit(ref objectValue, ref objectValue2, ref objectValue3);
					Project.o_.O_OO. = true;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
			bool result;
			if (!Project.o_.O_OO.)
			{
				MessageBox.Show("本计算机没有安装Word或安装不正确，无法启动Word报表设计器！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005AE4 RID: 23268 RVA: 0x0026C24C File Offset: 0x0026A44C
		internal static void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			FileDialog fileDialog = (FileDialog)A_0;
			if (Operators.CompareString(OO_00oOO.FileSys.GetParentPath(fileDialog.FileName).Trim(new char[]
			{
				'\\'
			}), OO_00oOO.ProjectPath + "Attachments", true) != 0)
			{
				MessageBox.Show("报表模版必须位于Attachments文件夹中!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
			}
		}

		// Token: 0x06005AE5 RID: 23269 RVA: 0x0026C2B4 File Offset: 0x0026A4B4
		internal static bool <<EMPTY_NAME>>()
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
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					O00O0_oo_.O.oO__o.().Substring(0, 12),
					oooOo.O_o_.ooOoo0oo.
				});
				IL_48:
				num2 = 3;
				if ((dataRow == null || dataRow.IsNull("Config")) && !O00O0_oo_.O__o00o0.Ooo..o0OOo0OOO.0O.)
				{
					goto IL_147;
				}
				IL_6B:
				num2 = 4;
				o_0_oOO__.o0.0oO0.(1925, 75, false).Trim();
				IL_80:
				num2 = 5;
				string text = "";
				IL_89:
				num2 = 6;
				string text2 = "";
				IL_92:
				num2 = 7;
				o_0_oOO__.o0.0oO0.(ref text, ref text2);
				IL_9D:
				num2 = 8;
				string text3 = text + text2;
				IL_AA:
				num2 = 9;
				text3 = o__Oo__OOO0_.o__0__.o0o0O_.(text3, text2, text);
				IL_BA:
				num2 = 10;
				text3 = Strings.Left(o__Oo__OOO0_.MD5Encrypt(text3), 75);
				IL_CD:
				num2 = 11;
				DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"foxtable",
					oooOo.oO.ooO_O_Oooo.
				});
				IL_10B:
				num2 = 12;
				if (dataRow2 == null || Operators.CompareString(dataRow2["Config"].ToString(), o__Oo__OOO0_.MD5Encrypt(text + text2), true) != 0)
				{
					goto IL_140;
				}
				IL_139:
				num2 = 13;
				result = true;
				goto IL_14C;
				IL_140:
				num2 = 14;
				result = false;
				goto IL_14C;
				IL_147:
				num2 = 16;
				result = true;
				IL_14C:
				goto IL_1E2;
				IL_151:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1A3:
				goto IL_1D7;
				IL_1A5:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1B5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1A5;
			}
			IL_1D7:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1E2:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06005AE6 RID: 23270 RVA: 0x0026C4C8 File Offset: 0x0026A6C8
		private static bool <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			Match match = new Regex("^ftp://(.+?:.+?)@(.+?)(/.+)", RegexOptions.IgnoreCase).Match(A_0);
			bool result;
			if (match.Success && match.Groups[0].Success && match.Groups[1].Success && match.Groups[2].Success)
			{
				string[] array = match.Groups[1].Value.Split(new char[]
				{
					':'
				});
				if (array.Length == 2)
				{
					FTPClient ftpclient = new FTPClient();
					string[] array2 = match.Groups[2].Value.Split(new char[]
					{
						':'
					});
					if (array2.Length == 2)
					{
						ftpclient.Host = array2[0];
						ftpclient.Port = Conversions.ToInteger(array2[1]);
					}
					else
					{
						ftpclient.Host = match.Groups[2].Value;
					}
					ftpclient.Account = array[0];
					ftpclient.Password = array[1];
					result = ftpclient.Download(match.Groups[3].Value, A_1, A_2);
				}
				else
				{
					result = false;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		/// <summary>
		/// 打开样式设置窗口
		/// </summary>
		// Token: 0x06005AE7 RID: 23271 RVA: 0x0026C5F6 File Offset: 0x0026A7F6
		[o_00__("3307")]
		public static void Options()
		{
			new O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x04002342 RID: 9026
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002343 RID: 9027
		private static o\u3000_\u3000\u3000o <<EMPTY_NAME>>;

		// Token: 0x04002344 RID: 9028
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002345 RID: 9029
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002346 RID: 9030
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002347 RID: 9031
		private static bool <<EMPTY_NAME>>;
	}
}
