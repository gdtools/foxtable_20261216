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
using System.Windows.Forms;
using C1.C1Zip;
using Foxtable.My;
using Foxtable.WinForm;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable.Syscmd
{
	// Token: 0x02000530 RID: 1328
	[StandardModule]
	public sealed class Project
	{
		// Token: 0x060057B2 RID: 22450 RVA: 0x00229D6A File Offset: 0x00227F6A
		public static void Create()
		{
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x00229D6C File Offset: 0x00227F6C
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

		// Token: 0x060057B4 RID: 22452 RVA: 0x00229E2C File Offset: 0x0022802C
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

		// Token: 0x060057B5 RID: 22453 RVA: 0x00229E9C File Offset: 0x0022809C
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
											int num = 0;
											if (Operators.CompareString(table.O0O.oO., "", true) > 0)
											{
												foreach (string text2 in table.O0O.oO..Split(new char[]
												{
													','
												}))
												{
													if (table.Cols.Contains(text2) && table.Cols[text2].IsNumeric())
													{
														table.Cols[text2].GrandTotal = true;
														num++;
													}
												}
											}
											if (num > 0)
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

		// Token: 0x060057B6 RID: 22454 RVA: 0x0022A614 File Offset: 0x00228814
		[o_00__("0008")]
		public static void ModifyProperty()
		{
		}

		// Token: 0x060057B7 RID: 22455 RVA: 0x0022A616 File Offset: 0x00228816
		[o_00__("0006")]
		public static void Compact(bool ShowMessage = true)
		{
			OooOOoOOo.O_.OOOo.();
			if (OO_00oOO.CompactAccessFile(OO_00oOO.ProjectFile, O00O0_oo_.o0_0.0., true) && ShowMessage)
			{
				MessageBox.Show("压缩完成，建议定期执行此命令！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x060057B8 RID: 22456 RVA: 0x0022A648 File Offset: 0x00228848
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

		// Token: 0x060057B9 RID: 22457 RVA: 0x0022A918 File Offset: 0x00228B18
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

		// Token: 0x060057BA RID: 22458 RVA: 0x0022A953 File Offset: 0x00228B53
		public static void SaveAs()
		{
		}

		// Token: 0x060057BB RID: 22459 RVA: 0x0022A958 File Offset: 0x00228B58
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

		// Token: 0x060057BC RID: 22460 RVA: 0x0022A9EC File Offset: 0x00228BEC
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

		// Token: 0x060057BD RID: 22461 RVA: 0x0022AB20 File Offset: 0x00228D20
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
					goto IL_23;
				}
				IL_10:
				num2 = 3;
				O00O0_oo_.O00O0O_0.0_oo..o0o._oooO.().PerformClick();
				goto IL_2B;
				IL_23:
				num2 = 5;
				O0_0_O__.o_0O_0oo.oo0.();
				IL_2B:
				goto IL_96;
				IL_2D:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_57:
				goto IL_8B;
				IL_59:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_69:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_59;
			}
			IL_8B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_96:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060057BE RID: 22462 RVA: 0x0022ABDC File Offset: 0x00228DDC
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

		// Token: 0x060057BF RID: 22463 RVA: 0x0022AC4D File Offset: 0x00228E4D
		public static void Import()
		{
		}

		// Token: 0x060057C0 RID: 22464 RVA: 0x0022AC4F File Offset: 0x00228E4F
		public static void ImportFromXML()
		{
		}

		// Token: 0x060057C1 RID: 22465 RVA: 0x0022AC51 File Offset: 0x00228E51
		public static void ImportFromText()
		{
		}

		// Token: 0x060057C2 RID: 22466 RVA: 0x0022AC53 File Offset: 0x00228E53
		[o_00__("0184")]
		public static void QuickImport()
		{
		}

		// Token: 0x060057C3 RID: 22467 RVA: 0x0022AC55 File Offset: 0x00228E55
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Export()
		{
		}

		// Token: 0x060057C4 RID: 22468 RVA: 0x0022AC57 File Offset: 0x00228E57
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ExportToAccess()
		{
		}

		// Token: 0x060057C5 RID: 22469 RVA: 0x0022AC5C File Offset: 0x00228E5C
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

		// Token: 0x060057C6 RID: 22470 RVA: 0x0022AC94 File Offset: 0x00228E94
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

		// Token: 0x060057C7 RID: 22471 RVA: 0x0022ACE8 File Offset: 0x00228EE8
		private static void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			SaveFileDialog saveFileDialog = (SaveFileDialog)A_0;
			string extension = Path.GetExtension(saveFileDialog.FileName);
			if ((Operators.CompareString(extension, ".dbf", true) == 0 || Operators.CompareString(extension, ".txt", true) == 0) && c.oo0o__o00O._.().FileSystem.FileExists(saveFileDialog.FileName) && MessageBox.Show(saveFileDialog.FileName + "已经存在，是否覆盖？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x060057C8 RID: 22472 RVA: 0x0022AD62 File Offset: 0x00228F62
		public static void Users()
		{
			new O\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3000().ShowDialog();
		}

		// Token: 0x060057C9 RID: 22473 RVA: 0x0022AD70 File Offset: 0x00228F70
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

		// Token: 0x060057CA RID: 22474 RVA: 0x0022AE3F File Offset: 0x0022903F
		public static void CommandWindow()
		{
		}

		// Token: 0x060057CB RID: 22475 RVA: 0x0022AE41 File Offset: 0x00229041
		public static void ExecuteSQL()
		{
			O0_0_O__.o_0O_0oo.oo0.();
		}

		// Token: 0x060057CC RID: 22476 RVA: 0x0022AE4C File Offset: 0x0022904C
		[o_00__("1486")]
		public static void FunctionManager()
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
				O0_0_O__.o_0O_0oo.oo0.();
				IL_0F:
				goto IL_6E;
				IL_11:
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

		// Token: 0x060057CD RID: 22477 RVA: 0x0022AEE0 File Offset: 0x002290E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Refresh()
		{
			Project.Load();
		}

		// Token: 0x060057CE RID: 22478 RVA: 0x0022AEE8 File Offset: 0x002290E8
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

		// Token: 0x060057CF RID: 22479 RVA: 0x0022B084 File Offset: 0x00229284
		[o_00__("0657")]
		public static void EditMyTimers()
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
				O0_0_O__.o_0O_0oo.oo0.();
				IL_0F:
				goto IL_6E;
				IL_11:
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

		// Token: 0x060057D0 RID: 22480 RVA: 0x0022B118 File Offset: 0x00229318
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

		// Token: 0x060057D1 RID: 22481 RVA: 0x0022B183 File Offset: 0x00229383
		[o_00__("0698")]
		public static void FormDesigner()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.MainTable.DataTable.AddByCode)
			{
				MessageBox.Show("不能在临时表中设计窗口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x060057D2 RID: 22482 RVA: 0x0022B1B0 File Offset: 0x002293B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void MainFormDesigner()
		{
			Project.FormDesigner();
		}

		// Token: 0x060057D3 RID: 22483 RVA: 0x0022B1B8 File Offset: 0x002293B8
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

		// Token: 0x060057D4 RID: 22484 RVA: 0x0022B9C4 File Offset: 0x00229BC4
		public static void ShowTableCaption()
		{
			Main.O0.oOO00..oO00_.O.().Padding = new System.Drawing.Point(6, 3);
		}

		// Token: 0x060057D5 RID: 22485 RVA: 0x0022B9DC File Offset: 0x00229BDC
		public static void HideTableCaption()
		{
			Main.O0.oOO00..oO00_.O.().Padding = new System.Drawing.Point(-5000, -100);
		}

		// Token: 0x060057D6 RID: 22486 RVA: 0x0022B9F9 File Offset: 0x00229BF9
		[o_00__("2297")]
		public static void ToAccess()
		{
			new oO\u3002\u3000\u3002\u3002\u3002\u3000\u3002\u3000().ShowDialog();
		}

		// Token: 0x060057D7 RID: 22487 RVA: 0x0022BA06 File Offset: 0x00229C06
		[o_00__("2297")]
		public static void Redirect()
		{
		}

		// Token: 0x060057D8 RID: 22488 RVA: 0x0022BA08 File Offset: 0x00229C08
		public static void StopRedraw()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
		}

		// Token: 0x060057D9 RID: 22489 RVA: 0x0022BA1A File Offset: 0x00229C1A
		public static void ResumeRedraw()
		{
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		// Token: 0x060057DA RID: 22490 RVA: 0x0022BA27 File Offset: 0x00229C27
		[o_00__("1540")]
		public static void PublishProject()
		{
			MessageBox.Show("您正在使用的版本不具备发布功能！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x060057DB RID: 22491 RVA: 0x0022BA3C File Offset: 0x00229C3C
		private static void <<EMPTY_NAME>>()
		{
			o_0_oOO__.o0.0oO0.(2);
		}

		// Token: 0x060057DC RID: 22492 RVA: 0x0022BA45 File Offset: 0x00229C45
		[o_00__("0325")]
		public static void Variable()
		{
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x0022BA47 File Offset: 0x00229C47
		[o_00__("")]
		public static void VBCode()
		{
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x0022BA49 File Offset: 0x00229C49
		[o_00__("1936")]
		public static void Refrence()
		{
		}

		// Token: 0x060057DF RID: 22495 RVA: 0x0022BA4B File Offset: 0x00229C4B
		[o_00__("1953")]
		public static void ExcelVBCode()
		{
			O0_0_O__.o_0O_0oo.oo0.();
		}

		// Token: 0x060057E0 RID: 22496 RVA: 0x0022BA53 File Offset: 0x00229C53
		[o_00__("1963")]
		public static void SetFileWatcher()
		{
			O0_0_O__.o_0O_0oo.oo0.();
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x0022BA5B File Offset: 0x00229C5B
		public static void SetDeviceWatcher()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				MessageBox.Show("你正在使用的版本不具备设备监视功能！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x060057E2 RID: 22498 RVA: 0x0022BA77 File Offset: 0x00229C77
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetPortWatcher()
		{
			Project.SetDeviceWatcher();
		}

		// Token: 0x060057E3 RID: 22499 RVA: 0x0022BA7E File Offset: 0x00229C7E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetSMSWatcher()
		{
			Project.SetDeviceWatcher();
		}

		// Token: 0x060057E4 RID: 22500 RVA: 0x0022BA88 File Offset: 0x00229C88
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

		// Token: 0x060057E5 RID: 22501 RVA: 0x0022BAEE File Offset: 0x00229CEE
		[o_00__("1987")]
		public static void ViewCode()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				OO_00oOO.o__.OO0o.(OO_00oOO.OOO0O__OOO.O_O0O._0o_O., "");
			}
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x0022BB02 File Offset: 0x00229D02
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

		// Token: 0x060057E7 RID: 22503 RVA: 0x0022BB37 File Offset: 0x00229D37
		[o_00__("2024")]
		public static void EditTree()
		{
			new o\u3002\u30020\u3002\u3000\u3000\u3000().ShowDialog(Main.O0.oOO00.);
		}

		// Token: 0x060057E8 RID: 22504 RVA: 0x0022BB49 File Offset: 0x00229D49
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void QRCode()
		{
		}

		// Token: 0x060057E9 RID: 22505 RVA: 0x0022BB4B File Offset: 0x00229D4B
		public static void BarCode()
		{
			new o\u3002\u3000().ShowDialog();
		}

		// Token: 0x060057EA RID: 22506 RVA: 0x0022BB58 File Offset: 0x00229D58
		[o_00__("2245")]
		public static void Update()
		{
			Project.Update(true, true);
		}

		// Token: 0x060057EB RID: 22507 RVA: 0x0022BB62 File Offset: 0x00229D62
		public static bool Update(bool Prom1, bool Prom2)
		{
			return Project.Update(Prom1, Prom2, true);
		}

		// Token: 0x060057EC RID: 22508 RVA: 0x0022BB6C File Offset: 0x00229D6C
		public static bool Update(bool Prom1, bool Prom2, bool ShowUI)
		{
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
					}) + "/update1.zip";
					string text4 = O00O0_oo_.O__o00o0.Ooo..UpdatePath.TrimEnd(new char[]
					{
						'/',
						'\\'
					}) + "/update2.zip";
					string text5 = OO_00oOO.ProjectPath + o00O_O.oo0.0o0_0.(6) + ".zip";
					System.Windows.Forms.TextBox textBox = new System.Windows.Forms.TextBox();
					if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
					{
						text = text + "?rndkey=" + o00O_O.oo0.0o0_0.(6);
						text3 = text3 + "?rndkey=" + o00O_O.oo0.0o0_0.(6);
						text4 = text4 + "?rndkey=" + o00O_O.oo0.0o0_0.(6);
					}
					if (!O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) & !O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						text = text.Replace("/", "\\");
						text2 = text;
						text3 = text3.Replace("/", "\\");
						text4 = text4.Replace("/", "\\");
						text5 = text3;
					}
					else
					{
						ShareLibriay.Network.DownloadFile(text, text2);
					}
					textBox.Text = OO_00oOO.FileSys.ReadAllText(text2);
					DateTime dateTime;
					bool flag;
					bool flag2;
					if (textBox.Lines[0].IndexOf("|") > 0)
					{
						string s = textBox.Lines[0].Substring(0, textBox.Lines[0].IndexOf("|"));
						string s2 = textBox.Lines[0].Substring(textBox.Lines[0].IndexOf("|") + 1);
						DateTime t;
						if (!DateTime.TryParse(s, out dateTime) || !DateTime.TryParse(s2, out t))
						{
							flag = false;
						}
						else
						{
							dateTime = dateTime.Date.AddHours((double)dateTime.Hour).AddMinutes((double)dateTime.Minute);
							if (DateTime.Compare(t, Conversions.ToDate(OO_00oOO.ApplicationVertion())) != 0)
							{
								flag2 = true;
								if (!O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) & !O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
								{
									text5 = text4;
								}
							}
						}
					}
					else
					{
						flag = false;
					}
					if (flag)
					{
						if (Prom1)
						{
							MessageBox.Show("版本信息的日期格式错误，请检查update.txt文件的内容!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
							O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
						}
						return false;
					}
					if (DateTime.Compare(dateTime, O00O0_oo_.O__o00o0.Ooo..PublishDate) <= 0)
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
					if (Prom2 && MessageBox.Show("检测到的最新版本为:" + Conversions.ToString(dateTime) + "，是否现在升级？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification) == DialogResult.No)
					{
						if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
						{
							OO_00oOO.FileSys.DeleteFile(text2);
						}
						O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
						return false;
					}
					if (flag2)
					{
						if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
						{
							if (text4.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
							{
								if (!Project.Ooo_.o_0.(text4, text5, ShowUI))
								{
									MessageBox.Show("远程升级包下载失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
									O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
									return false;
								}
							}
							else
							{
								ShareLibriay.Network.DownloadFile(text4, text5, "", "", ShowUI, 300000, true);
							}
						}
					}
					else if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						if (text4.StartsWith("ftp://", StringComparison.OrdinalIgnoreCase))
						{
							if (!Project.Ooo_.o_0.(text3, text5, ShowUI))
							{
								MessageBox.Show("远程升级包下载失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
								return false;
							}
						}
						else
						{
							ShareLibriay.Network.DownloadFile(text3, text5, "", "", ShowUI, 300000, true);
						}
					}
					ZipFile zipFile = new ZipFile();
					zipFile.Open(text5);
					if (flag2)
					{
						zipFile.ExtractAll(OO_00oOO.ApplicationPath + "\\update_Fox_Path");
						DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
						{
							"PublishProperty",
							oooOo.O00oO0O.0O.
						});
						if (dataRow != null && !dataRow.IsNull("Config"))
						{
							ComplieProperty complieProperty = new ComplieProperty();
							string a_ = dataRow["Config"].ToString();
							O__OO0__O.oO_OO0.OOoOO.(complieProperty, a_, '\v');
							if (OO_00oOO.FileSys.FileExists(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\" + complieProperty.FileName + ".exe"))
							{
								OO_00oOO.FileSys.CopyFile(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\" + complieProperty.FileName + ".exe", OO_00oOO.ApplicationPath + complieProperty.FileName + ".exe", true);
								OO_00oOO.FileSys.DeleteFile(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\" + complieProperty.FileName + ".exe");
							}
							if (OO_00oOO.FileSys.FileExists(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\Copyfile.exe"))
							{
								OO_00oOO.FileSys.CopyFile(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\Copyfile.exe", OO_00oOO.ApplicationPath + "Copyfile.exe", true);
								OO_00oOO.FileSys.DeleteFile(OO_00oOO.ApplicationPath + "\\update_Fox_Path\\Copyfile.exe");
							}
						}
					}
					else
					{
						zipFile.ExtractAll(OO_00oOO.ProjectPath);
					}
					zipFile.Close();
					if (O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("http", StringComparison.CurrentCultureIgnoreCase) || O00O0_oo_.O__o00o0.Ooo..UpdatePath.StartsWith("ftp", StringComparison.CurrentCultureIgnoreCase))
					{
						OO_00oOO.FileSys.DeleteFile(text2);
						OO_00oOO.FileSys.DeleteFile(text5);
					}
					if (c.O000OO.O0___.().CommandLineArgs.Count == 1 && Operators.CompareString(c.O000OO.O0___.().CommandLineArgs[0], "fox", true) == 0)
					{
						MessageBox.Show("在线升级结束，请重新启动程序！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
					}
					OO_00oOO.SystemReady = false;
					Project.Exit(false);
					return true;
				}
				catch (Exception a_2)
				{
					O0_0_O__.o0OOo__._o.(a_2, "在线升级失败！");
					O0_0_O__.SetForegroundWindow(Main.O0.oOO00..Handle);
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060057ED RID: 22509 RVA: 0x0022C3B0 File Offset: 0x0022A5B0
		[o_00__("1466")]
		public static void OpenUserMenu()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
			Main.O0.oOO00..o0_O._oO00_0O.(false);
			Main.O0.oOO00..O00O.O.();
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x0022C3E3 File Offset: 0x0022A5E3
		[o_00__("1466")]
		public static void OpenSystemMenu()
		{
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
			Main.O0.oOO00..o0_O._oO00_0O.(true);
			Main.O0.oOO00..O00O.O.();
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		// Token: 0x060057EF RID: 22511 RVA: 0x0022C416 File Offset: 0x0022A616
		public static void Version()
		{
			new O\u30020\u3002\u3000\u3002\u3000().ShowDialog();
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x0022C423 File Offset: 0x0022A623
		public static void UpdateFoxTable()
		{
			o_0_oOO__.o0.0oO0.(1);
		}

		// Token: 0x060057F1 RID: 22513 RVA: 0x0022C42C File Offset: 0x0022A62C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void SetUKey()
		{
		}

		// Token: 0x060057F2 RID: 22514 RVA: 0x0022C430 File Offset: 0x0022A630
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

		// Token: 0x060057F3 RID: 22515 RVA: 0x0022C4B0 File Offset: 0x0022A6B0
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

		// Token: 0x060057F4 RID: 22516 RVA: 0x0022C588 File Offset: 0x0022A788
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

		// Token: 0x060057F5 RID: 22517 RVA: 0x0022C648 File Offset: 0x0022A848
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

		// Token: 0x060057F6 RID: 22518 RVA: 0x0022C720 File Offset: 0x0022A920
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

		// Token: 0x060057F7 RID: 22519 RVA: 0x0022C7E0 File Offset: 0x0022A9E0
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

		// Token: 0x060057F8 RID: 22520 RVA: 0x0022C8D8 File Offset: 0x0022AAD8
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

		// Token: 0x060057F9 RID: 22521 RVA: 0x0022C950 File Offset: 0x0022AB50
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

		// Token: 0x060057FA RID: 22522 RVA: 0x0022C9F0 File Offset: 0x0022ABF0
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

		// Token: 0x060057FB RID: 22523 RVA: 0x0022CA58 File Offset: 0x0022AC58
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

		// Token: 0x060057FC RID: 22524 RVA: 0x0022CC6C File Offset: 0x0022AE6C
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

		// Token: 0x060057FD RID: 22525 RVA: 0x0022CD9A File Offset: 0x0022AF9A
		[o_00__("3307")]
		public static void Options()
		{
			new O\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3000\u3002
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x04002250 RID: 8784
		private static string <<EMPTY_NAME>>;

		// Token: 0x04002251 RID: 8785
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002252 RID: 8786
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002253 RID: 8787
		private static bool <<EMPTY_NAME>>;

		// Token: 0x04002254 RID: 8788
		private static bool <<EMPTY_NAME>>;
	}
}
