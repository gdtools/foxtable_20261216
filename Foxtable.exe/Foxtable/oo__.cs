using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002D9 RID: 729
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oo__
	{
		// Token: 0x06002839 RID: 10297 RVA: 0x00122BDD File Offset: 0x00120DDD
		public oo__()
		{
			this.oOO.oOo0. = new List<string>();
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x00122BF0 File Offset: 0x00120DF0
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo__.ooOo000 A_0)
		{
			oo__.ooOo000 ooOo = this.O_0O.O0_.;
			oo__.ooOo000 ooOo2;
			do
			{
				ooOo2 = ooOo;
				oo__.ooOo000 value = (oo__.ooOo000)Delegate.Combine(ooOo2, A_0);
				ooOo = Interlocked.CompareExchange<oo__.ooOo000>(ref this.O_0O.O0_., value, ooOo2);
			}
			while (ooOo != ooOo2);
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x00122C28 File Offset: 0x00120E28
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(oo__.ooOo000 A_0)
		{
			oo__.ooOo000 ooOo = this.O_0O.O0_.;
			oo__.ooOo000 ooOo2;
			do
			{
				ooOo2 = ooOo;
				oo__.ooOo000 value = (oo__.ooOo000)Delegate.Remove(ooOo2, A_0);
				ooOo = Interlocked.CompareExchange<oo__.ooOo000>(ref this.O_0O.O0_., value, ooOo2);
			}
			while (ooOo != ooOo2);
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x00122C5D File Offset: 0x00120E5D
		public void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			this.O_0O.O0_. = A_0;
			this.OOO0_oooo.Oo0. = A_1;
			this.O_0O0O._00_O_0. = A_2;
			this.oOO.oOo0. = new Thread(new ThreadStart(this.O.o0o00_o__0.));
			this.oOO.oOo0..Start();
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x00122C98 File Offset: 0x00120E98
		public bool <<EMPTY_NAME>>()
		{
			return this.oOO.oOo0. == null;
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x00122CB4 File Offset: 0x00120EB4
		public void <<EMPTY_NAME>>()
		{
			this.oOO.oOo0. = true;
		}

		// Token: 0x0600283F RID: 10303 RVA: 0x00122CC0 File Offset: 0x00120EC0
		public void <<EMPTY_NAME>>()
		{
			HttpWebResponse httpWebResponse = null;
			FileStream fileStream = null;
			Stream stream = null;
			try
			{
				string text = this.OOO0_oooo.Oo0. + ".fxdlif";
				byte[] array = new byte[1025];
				if (this.oOO.oOo0. == null)
				{
					Interlocked.CompareExchange<StaticLocalInitFlag>(ref this.oOO.oOo0., new StaticLocalInitFlag(), null);
				}
				bool flag = false;
				try
				{
					Monitor.Enter(this.oOO.oOo0., ref flag);
					if (this.oOO.oOo0..State == 0)
					{
						this.oOO.oOo0..State = 2;
						this.oOO.oOo0. = null;
					}
					else if (this.oOO.oOo0..State == 2)
					{
						throw new IncompleteInitialization();
					}
				}
				finally
				{
					this.oOO.oOo0..State = 1;
					if (flag)
					{
						Monitor.Exit(this.oOO.oOo0.);
					}
				}
				this.oOO.oOo0. = false;
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(this.O_0O.O0_.);
				httpWebRequest.Timeout = 8000;
				httpWebRequest.ReadWriteTimeout = 8000;
				if (OO_00oOO.FileSys.FileExists(text))
				{
					if (this.oOO.oOo0..Contains(this.O_0O.O0_..ToLower()))
					{
						fileStream = File.Open(text, FileMode.Append);
						httpWebRequest.AddRange((int)fileStream.Length);
					}
					else
					{
						OO_00oOO.FileSys.DeleteFile(text);
						fileStream = File.Create(text);
					}
				}
				else
				{
					string parentPath = OO_00oOO.FileSys.GetParentPath(text);
					if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
					{
						OO_00oOO.FileSys.CreateDirectory(parentPath);
					}
					fileStream = File.Create(text);
				}
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				if (OO_00oOO.FileSys.FileExists(this.OOO0_oooo.Oo0.) && this.O_0O0O._00_O_0.)
				{
					if (Operators.CompareString(this.O_o_o.O0., OO_00oOO.ProjectFile, true) != 0 || this.oOO.oOo0. == null)
					{
						this.O_o_o.O0. = OO_00oOO.ProjectFile;
						string text2 = OO_00oOO.ProjectPath + "RemoteFiles\\_foxdownloadinfo.mdb";
						if (OO_00oOO.FileSys.FileExists(text2))
						{
							this.oOO.oOo0. = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text2));
							this.oOO.oOo0. = new OleDbDataAdapter("", this.oOO.oOo0.);
						}
						else
						{
							this.oOO.oOo0. = null;
							this.oOO.oOo0. = null;
						}
					}
					if (this.oOO.oOo0. != null)
					{
						DataTable dataTable = new DataTable();
						this.oOO.oOo0..SelectCommand.CommandText = "Select * From [Files] Where [remfile] = '" + this.O_0O.O0_. + "'";
						this.oOO.oOo0..Fill(dataTable);
						if (dataTable.Rows.Count > 0)
						{
							DataRow dataRow = dataTable.Rows[0];
							FileInfo fileInfo = new FileInfo(this.OOO0_oooo.Oo0.);
							if (Operators.CompareString(dataRow["remtime"].ToString(), httpWebResponse.LastModified.Ticks.ToString(), true) == 0 && Operators.CompareString(dataRow["remsize"].ToString(), httpWebResponse.ContentLength.ToString(), true) == 0 && fileInfo.Length == httpWebResponse.ContentLength && Operators.CompareString(dataRow["loctime"].ToString(), fileInfo.LastWriteTime.Ticks.ToString(), true) == 0)
							{
								httpWebResponse.Close();
								fileStream.Close();
								oo__.ooOo000 o_0O.O0_. = this.O_0O.O0_.;
								if (o_0O.O0_. != null)
								{
									o_0O.O0_.(true, this.O_0O.O0_., this.OOO0_oooo.Oo0., true);
								}
								if (OO_00oOO.FileSys.FileExists(text))
								{
									OO_00oOO.FileSys.DeleteFile(text);
								}
								return;
							}
						}
					}
				}
				stream = httpWebResponse.GetResponseStream();
				if (this.oOO.oOo0..Contains(this.O_0O.O0_..ToLower()))
				{
					this.oOO.oOo0..Remove(this.O_0O.O0_..ToLower());
				}
				int i = stream.Read(array, 0, array.Length);
				while (i > 0)
				{
					fileStream.Write(array, 0, i);
					if (this.oOO.oOo0.)
					{
						oo__.ooOo000 o_0O.O0_.2 = this.O_0O.O0_.;
						if (o_0O.O0_.2 != null)
						{
							o_0O.O0_.2(false, this.O_0O.O0_., this.OOO0_oooo.Oo0., false);
						}
						if (!this.oOO.oOo0..Contains(this.O_0O.O0_..ToLower()))
						{
							this.oOO.oOo0..Add(this.O_0O.O0_..ToLower());
							break;
						}
						break;
					}
					else
					{
						i = stream.Read(array, 0, array.Length);
					}
				}
				stream.Close();
				fileStream.Close();
				httpWebResponse.Close();
				if (OO_00oOO.FileSys.FileExists(this.OOO0_oooo.Oo0.))
				{
					OO_00oOO.FileSys.DeleteFile(this.OOO0_oooo.Oo0.);
				}
				if (!this.oOO.oOo0.)
				{
					OO_00oOO.FileSys.RenameFile(text, OO_00oOO.FileSys.GetName(this.OOO0_oooo.Oo0.));
					FileInfo fileInfo2 = new FileInfo(this.OOO0_oooo.Oo0.);
					OooOOoOOo.o__o0__O_0O.0_.(this.O_0O.O0_., httpWebResponse.LastModified.Ticks.ToString(), fileInfo2.Length.ToString(), fileInfo2.LastWriteTime.Ticks.ToString());
					oo__.ooOo000 o_0O.O0_.3 = this.O_0O.O0_.;
					if (o_0O.O0_.3 != null)
					{
						o_0O.O0_.3(true, this.O_0O.O0_., this.OOO0_oooo.Oo0., false);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("\"" + this.O_0O.O0_. + "\"下载失败：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				if (fileStream != null)
				{
					fileStream.Close();
				}
				if (stream != null)
				{
					stream.Close();
				}
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
				oo__.ooOo000 o_0O.O0_.4 = this.O_0O.O0_.;
				if (o_0O.O0_.4 != null)
				{
					o_0O.O0_.4(false, this.O_0O.O0_., this.OOO0_oooo.Oo0., false);
				}
			}
			finally
			{
				this.oOO.oOo0. = null;
				if (O00O0_oo_.o0_.0..Contains(this.O_0O.O0_..ToLower()))
				{
					O00O0_oo_.o0_.0..Remove(this.O_0O.O0_..ToLower());
				}
			}
		}

		// Token: 0x0400109B RID: 4251
		[CompilerGenerated]
		private oo__.ooOo000 <<EMPTY_NAME>>;

		// Token: 0x0400109C RID: 4252
		private string <<EMPTY_NAME>>;

		// Token: 0x0400109D RID: 4253
		private string <<EMPTY_NAME>>;

		// Token: 0x0400109E RID: 4254
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400109F RID: 4255
		private Thread <<EMPTY_NAME>>;

		// Token: 0x040010A0 RID: 4256
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010A1 RID: 4257
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x040010A2 RID: 4258
		private string <<EMPTY_NAME>>;

		// Token: 0x040010A3 RID: 4259
		private OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x040010A4 RID: 4260
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x040010A5 RID: 4261
		private StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x020002DA RID: 730
		// (Invoke) Token: 0x06002843 RID: 10307
		public delegate void ooOo000(bool A_0, string A_1, string A_2, bool A_3);
	}
}
