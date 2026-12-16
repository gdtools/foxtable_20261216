using System;
using System.ComponentModel;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D5 RID: 981
	internal class CustomPictureBox : System.Windows.Forms.Panel, O_00
	{
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x001B1712 File Offset: 0x001AF912
		// (set) Token: 0x06003EA4 RID: 16036 RVA: 0x001B171C File Offset: 0x001AF91C
		internal virtual C1PictureBox PictureBox1
		{
			[CompilerGenerated]
			get
			{
				return this.oo0.o_Ooooo.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				AsyncCompletedEventHandler value2 = new AsyncCompletedEventHandler(this.O._00.);
				MouseEventHandler value3 = new MouseEventHandler(this.o0o.OO.);
				MouseEventHandler value4 = new MouseEventHandler(this.ooo.0o_o.);
				MouseEventHandler value5 = new MouseEventHandler(this.O.0oOO0_OoO000.);
				MouseEventHandler value6 = new MouseEventHandler(this.Oo0.o.);
				C1PictureBox c1PictureBox = this.oo0.o_Ooooo.;
				if (c1PictureBox != null)
				{
					c1PictureBox.LoadCompleted -= value2;
					c1PictureBox.MouseDoubleClick -= value3;
					c1PictureBox.MouseDown -= value4;
					c1PictureBox.MouseMove -= value5;
					c1PictureBox.MouseUp -= value6;
				}
				this.oo0.o_Ooooo. = value;
				c1PictureBox = this.oo0.o_Ooooo.;
				if (c1PictureBox != null)
				{
					c1PictureBox.LoadCompleted += value2;
					c1PictureBox.MouseDoubleClick += value3;
					c1PictureBox.MouseDown += value4;
					c1PictureBox.MouseMove += value5;
					c1PictureBox.MouseUp += value6;
				}
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x001B17DC File Offset: 0x001AF9DC
		// (set) Token: 0x06003EA6 RID: 16038 RVA: 0x001B17E4 File Offset: 0x001AF9E4
		private virtual oo__ httpDown
		{
			[CompilerGenerated]
			get
			{
				return this.oOoO__._O0OO0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				oo__.ooOo000 a_ = new oo__.ooOo000(this.O._00.);
				oo__ oo__ = this.oOoO__._O0OO0.;
				if (oo__ != null)
				{
					oo__.oOO.oOo0.(a_);
				}
				this.oOoO__._O0OO0. = value;
				oo__ = this.oOoO__._O0OO0.;
				if (oo__ != null)
				{
					oo__.O.o0o00_o__0.(a_);
				}
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x001B1827 File Offset: 0x001AFA27
		// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x001B1830 File Offset: 0x001AFA30
		private virtual FTPClient _FTPClient
		{
			[CompilerGenerated]
			get
			{
				return this.oOoO__._O0OO0.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				FTPClient.o00o_O a_ = new FTPClient.o00o_O(this.O__O.OO__0O0O_.);
				FTPClient.o_O000O_0oo0 a_2 = new FTPClient.o_O000O_0oo0(this.O__O.OO__0O0O_.);
				FTPClient.oOOooO__0_00 a_3 = new FTPClient.oOOooO__0_00(this.Oo0.o.);
				FTPClient ftpclient = this.oOoO__._O0OO0.;
				if (ftpclient != null)
				{
					ftpclient.DownloadCompleted -= a_;
					ftpclient.DownloadError -= a_2;
					ftpclient.FileCompared -= a_3;
				}
				this.oOoO__._O0OO0. = value;
				ftpclient = this.oOoO__._O0OO0.;
				if (ftpclient != null)
				{
					ftpclient.DownloadCompleted += a_;
					ftpclient.DownloadError += a_2;
					ftpclient.FileCompared += a_3;
				}
			}
		}

		// Token: 0x06003EA9 RID: 16041 RVA: 0x001B18AC File Offset: 0x001AFAAC
		public CustomPictureBox(Foxtable.WinForm.Form A_0)
		{
			base.ParentChanged += this.Oo0.o.;
			this.PictureBox1 = new C1PictureBox();
			this.O00.0o. = true;
			this.o00__oOo_oo0.o. = "";
			this.PictureBox1.Dock = DockStyle.Fill;
			base.Controls.Add(this.PictureBox1);
			this.PictureBox1.InitialImage = O00O0_oo_.oO_0_O.0OoOo.();
			this.BackColor = Color.White;
			this.oo.oOo00ooO.();
			this.oOoO__._O0OO0. = A_0;
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003EAA RID: 16042 RVA: 0x001B1933 File Offset: 0x001AFB33
		// (set) Token: 0x06003EAB RID: 16043 RVA: 0x001B193B File Offset: 0x001AFB3B
		internal bool AutoUpdate
		{
			get
			{
				return this.O00.0o.;
			}
			set
			{
				this.O00.0o. = value;
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003EAC RID: 16044 RVA: 0x001B1944 File Offset: 0x001AFB44
		// (set) Token: 0x06003EAD RID: 16045 RVA: 0x001B1954 File Offset: 0x001AFB54
		public Image Image
		{
			get
			{
				return this.PictureBox1.Image;
			}
			set
			{
				Image image = this.PictureBox1.Image;
				if (image != null)
				{
					image.Dispose();
				}
				this.PictureBox1.Image = value;
				this.oo.oOo00ooO.();
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x001B198A File Offset: 0x001AFB8A
		// (set) Token: 0x06003EAF RID: 16047 RVA: 0x001B1992 File Offset: 0x001AFB92
		public ImageSizeMode SizeMode
		{
			get
			{
				return this.oo0.o_Ooooo.;
			}
			set
			{
				this.oo0.o_Ooooo. = value;
				this.oo.oOo00ooO.();
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x001B19A1 File Offset: 0x001AFBA1
		// (set) Token: 0x06003EB1 RID: 16049 RVA: 0x001B19AC File Offset: 0x001AFBAC
		public string ImageFile
		{
			get
			{
				return this.oo0.o_Ooooo.;
			}
			set
			{
				string text = value;
				if (this.oOoO__._O0OO0. != null)
				{
					BeforeGetImageEventArgs beforeGetImageEventArgs = new BeforeGetImageEventArgs(this, this.oOoO__._O0OO0., value);
					string a_ = "BeforeGetImage_" + Conversions.ToString(base.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.oOoO__._O0OO0..O0_o_O.oOo., a_, new object[]
					{
						beforeGetImageEventArgs
					}, false, this.oOoO__._O0OO0..mmname + "," + base.Name, false);
					text = beforeGetImageEventArgs.File;
				}
				if (Operators.CompareString(this.oo0.o_Ooooo., value, true) != 0)
				{
					this.oo0.o_Ooooo. = value;
					this.oo_0_O_oo.o0. = "";
					this.oo_0_O_oo.o0. = true;
					this.o.0o__. = false;
					C1PictureBox c1PictureBox = this.PictureBox1;
					if (c1PictureBox.Image != null && c1PictureBox.Image != O00O0_oo_.oO_0_O.0OoOo.() && c1PictureBox.Image != c1PictureBox.ErrorImage)
					{
						c1PictureBox.Image.Dispose();
					}
					c1PictureBox.Image = null;
					c1PictureBox.Dock = DockStyle.Fill;
					if (this.FTPClient != null && this.FTPClient.AsyncState == o__o0_O0.Oo.00_.)
					{
						this.FTPClient.oO_o_ooo.__0O.();
					}
					if (this.OO__O0.O.)
					{
						this.PictureBox1.CancelAsync();
					}
					this.o00__oOo_oo0.o. = text;
					if (Operators.CompareString(text, "", true) != 0)
					{
						if (text.StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
						{
							if (this.httpDown == null)
							{
								this.httpDown = new oo__();
							}
							this.httpDown.Oo.0_o0.();
							this.oo_0_O_oo.o0. = text;
							string text2 = OO_00oOO.ProjectPath + "RemoteFiles\\" + this.oo.oOo00ooO.(OO_00oOO.FileSys.GetName(this.oo_0_O_oo.o0.));
							if (OO_00oOO.FileSys.FileExists(text2))
							{
								this.OO__O0.O. = true;
								this.PictureBox1.LoadAsync(text2);
								return;
							}
						}
						else if (this.FTPClient == null)
						{
							if ((text.Length < 2 || Operators.CompareString(text.Substring(1, 1), ":", true) != 0) && !text.StartsWith("\\\\"))
							{
								if (base.DataBindings.Count > 0)
								{
									BindingMemberInfo bindingMemberInfo = base.DataBindings[0].BindingMemberInfo;
									if (base.DataBindings[0].DataSource is OOOoO__0_o0)
									{
										string text3 = ((OOOoO__0_o0)base.DataBindings[0].DataSource).oo0O.oo_O0__O.();
										if (OO_00oOO.Tables.get_Contains(text3) && OO_00oOO.Tables[text3].Cols.Contains(bindingMemberInfo.BindingField))
										{
											DataCol dataCol = OO_00oOO.Tables[text3].Cols[bindingMemberInfo.BindingField].DataCol;
											if (Operators.CompareString(dataCol.DefaultFolder, "", true) > 0)
											{
												text = dataCol.DefaultFolder.TrimEnd(new char[]
												{
													'\\'
												}) + "\\" + text;
											}
										}
									}
									bindingMemberInfo = default(BindingMemberInfo);
								}
								text = O0_0_O__.oo_0._0.(text);
							}
							if (OO_00oOO.FileSys.FileExists(text))
							{
								this.OO__O0.O. = true;
								this.PictureBox1.LoadAsync(text);
								return;
							}
							this.oo0.o_Ooooo. = "";
							return;
						}
						else
						{
							this.O00.0o. = "";
							this.oo.0ooO. = "";
							string text4 = text;
							string text5 = OO_00oOO.ProjectPath + "RemoteFiles\\" + text4.Replace("/", "\\").Trim(new char[]
							{
								'\\'
							});
							if (OO_00oOO.FileSys.FileExists(text5))
							{
								this.OO__O0.O. = true;
								this.PictureBox1.LoadAsync(text5);
								if (this.AutoUpdate)
								{
									this.oo.0ooO. = text;
									this.o0._o_oO00_. = DateTime.Now;
									return;
								}
							}
							else
							{
								this.PictureBox1.Image = null;
								this.O00.0o. = text;
							}
						}
					}
				}
			}
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x001B1D62 File Offset: 0x001AFF62
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x001B1D6C File Offset: 0x001AFF6C
		internal FTPClient FTPClient
		{
			get
			{
				return this._FTPClient;
			}
			set
			{
				if (value != null)
				{
					this._FTPClient = new FTPClient();
					this._FTPClient.Host = value.Host;
					this._FTPClient.Account = value.Account;
					this._FTPClient.Password = value.Password;
					this._FTPClient.Port = value.Port;
					this._FTPClient.UTF8 = value.UTF8;
					if (!this.O_.00o00.)
					{
						this.O_.00o00. = true;
						NetworkChange.NetworkAvailabilityChanged += this.O._00.;
						NetworkChange.NetworkAddressChanged += this.O_oO00OOoO_.0o.;
						return;
					}
				}
				else
				{
					this._FTPClient = null;
				}
			}
		}

		// Token: 0x06003EB4 RID: 16052 RVA: 0x001B1E18 File Offset: 0x001B0018
		private void <<EMPTY_NAME>>()
		{
			if (this.SizeMode == ImageSizeMode.Normal & this.PictureBox1.Image != null)
			{
				int width = Math.Max(base.ClientRectangle.Width, this.PictureBox1.Image.Size.Width);
				int height = Math.Max(base.ClientRectangle.Height, this.PictureBox1.Image.Size.Height);
				this.PictureBox1.Dock = DockStyle.None;
				this.PictureBox1.SetBounds(0, 0, width, height);
			}
			else
			{
				this.PictureBox1.Dock = DockStyle.Fill;
			}
			switch (this.SizeMode)
			{
			case ImageSizeMode.Normal:
				this.PictureBox1.SizeMode = PictureBoxSizeMode.Normal;
				return;
			case ImageSizeMode.CenterImage:
				this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
				return;
			case ImageSizeMode.StretchImage:
				this.PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
				return;
			case ImageSizeMode.Zoom:
				this.PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
				return;
			default:
				return;
			}
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x001B1F14 File Offset: 0x001B0114
		private void <<EMPTY_NAME>>(object A_0, AsyncCompletedEventArgs A_1)
		{
			this.OO__O0.O. = false;
			if (base.FindForm() != null && (this.FTPClient == null || !this.FTPClient.oO0O._0OOO0_O.) && !base.IsDisposed)
			{
				if (A_1.Error == null && !A_1.Cancelled)
				{
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(new CustomPictureBox.Ooo__o00Ooo(this.oo.oOo00ooO.), new object[]
						{
							true
						});
						return;
					}
				}
				else if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
				{
					OO_00oOO.BaseMainForm.Invoke(new CustomPictureBox.Ooo__o00Ooo(this.oo.oOo00ooO.), new object[]
					{
						false
					});
				}
			}
		}

		// Token: 0x06003EB6 RID: 16054 RVA: 0x001B1FDC File Offset: 0x001B01DC
		private void <<EMPTY_NAME>>(bool A_0)
		{
			if (!A_0)
			{
				if (Operators.CompareString(this.oo0.o_Ooooo., "", true) > 0)
				{
					this.PictureBox1.Image = this.PictureBox1.ErrorImage;
				}
				else
				{
					this.PictureBox1.Image = null;
				}
				this.PictureBox1.Dock = DockStyle.Fill;
				this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
				return;
			}
			this.oo.oOo00ooO.();
		}

		// Token: 0x06003EB7 RID: 16055 RVA: 0x001B2044 File Offset: 0x001B0244
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (!(base.Parent is ControlHolder) && Operators.CompareString(this.ImageFile, "", true) > 0 && Operators.CompareString(this.o00__oOo_oo0.o., "", true) > 0 && Operators.CompareString(this.O00.0o., "", true) == 0 && Operators.CompareString(this.oo_0_O_oo.o0., "", true) == 0)
			{
				if (this.o00__oOo_oo0.o..StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
				{
					this.oo_0_O_oo.o0. = this.o00__oOo_oo0.o.;
					this.o.0o__. = true;
					return;
				}
				if ((this.FTPClient != null & Operators.CompareString(this.O00.0o., "", true) == 0) && this.FTPClient.AsyncState == o__o0_O0.O0oo.0. && !O00O0_oo_.o0_.0..Contains(this.ImageFile.ToLower()))
				{
					this.O00.0o. = this.o00__oOo_oo0.o.;
					this.o.0o__. = true;
				}
			}
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x001B2138 File Offset: 0x001B0338
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (!(base.Parent is ControlHolder) && A_1.Button == MouseButtons.Left)
			{
				this.o0._o_oO00_. = A_1.X;
				this.OO__O_o.oO. = A_1.Y;
				this.oo0.o_Ooooo. = true;
				this.PictureBox1.Cursor = Cursors.Hand;
			}
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x001B2190 File Offset: 0x001B0390
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (!(base.Parent is ControlHolder))
			{
				int num = base.HorizontalScroll.Value - (A_1.X - this.o0._o_oO00_.);
				int num2 = base.VerticalScroll.Value - (A_1.Y - this.OO__O_o.oO.);
				if (this.oo0.o_Ooooo.)
				{
					if (!(num >= 0 & num <= base.HorizontalScroll.Maximum))
					{
						num = base.HorizontalScroll.Value;
					}
					if (!(num2 >= 0 & num2 <= base.VerticalScroll.Maximum))
					{
						num2 = base.VerticalScroll.Value;
					}
					base.AutoScrollPosition = new Point(num, num2);
				}
			}
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x001B2244 File Offset: 0x001B0444
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (!(base.Parent is ControlHolder))
			{
				this.oo0.o_Ooooo. = false;
				this.PictureBox1.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x001B226C File Offset: 0x001B046C
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (O00O0_oo_.o0_.0..Contains(A_0.ToLower()))
			{
				O00O0_oo_.o0_.0..Remove(A_0.ToLower());
			}
			if (Operators.CompareString(A_0, this.ImageFile, true) == 0)
			{
				string text = OO_00oOO.ProjectPath + "RemoteFiles\\" + A_0.Replace("/", "\\").Trim(new char[]
				{
					'\\'
				});
				if (OO_00oOO.FileSys.FileExists(text))
				{
					this.OO__O0.O. = true;
					this.PictureBox1.LoadAsync(text);
				}
			}
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x001B22FC File Offset: 0x001B04FC
		private void <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			if (O00O0_oo_.o0_.0..Contains(A_0.ToLower()))
			{
				O00O0_oo_.o0_.0..Remove(A_0.ToLower());
			}
			if (Operators.CompareString(A_0, this.ImageFile, true) == 0)
			{
				this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
				this.PictureBox1.Image = this.PictureBox1.ErrorImage;
			}
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x001B235D File Offset: 0x001B055D
		private void <<EMPTY_NAME>>(object A_0, NetworkAvailabilityEventArgs A_1)
		{
			if (this.FTPClient != null)
			{
				this.FTPClient.Connected = false;
			}
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x001B2373 File Offset: 0x001B0573
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.FTPClient != null)
			{
				this.FTPClient.Connected = false;
			}
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x001B238C File Offset: 0x001B058C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() == null || (this.FTPClient != null && this.FTPClient.oO0O._0OOO0_O.))
			{
				Application.Idle -= this.O.0oOO0_OoO000.;
				NetworkChange.NetworkAvailabilityChanged -= this.O._00.;
				NetworkChange.NetworkAddressChanged -= this.O_oO00OOoO_.0o.;
				if (this.FTPClient != null)
				{
					this.FTPClient.Connected = false;
					this.FTPClient = null;
					return;
				}
			}
			else if (this.FTPClient != null && this.FTPClient.AsyncState == o__o0_O0.O0oo.0.)
			{
				if (Operators.CompareString(this.O00.0o., "", true) > 0)
				{
					string o00.0o. = this.O00.0o.;
					if (o00.0o..IndexOf('\n') < 0 && o00.0o..IndexOf('\r') < 0)
					{
						string text = OO_00oOO.ProjectPath + "RemoteFiles\\" + o00.0o..Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
						if (O00O0_oo_.o0_.0..Contains(o00.0o..ToLower()))
						{
							this.oo_0_O_oo.o0. = false;
							return;
						}
						this.O00.0o. = "";
						string parentPath = OO_00oOO.FileSys.GetParentPath(text);
						if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
						{
							OO_00oOO.FileSys.CreateDirectory(parentPath);
						}
						if (OO_00oOO.FileSys.FileExists(text) && !this.o.0o__.)
						{
							this.OO__O0.O. = true;
							this.PictureBox1.LoadAsync(text);
							return;
						}
						this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
						this.PictureBox1.Image = O00O0_oo_.oO_0_O.0OoOo.();
						O00O0_oo_.o0_.0..Add(o00.0o..ToLower());
						this.FTPClient.O0o._0.(o00.0o., text, false);
						return;
					}
				}
				else if (Operators.CompareString(this.oo.0ooO., "", true) > 0 && (DateTime.Now - this.o0._o_oO00_.).TotalSeconds > 2.0)
				{
					string text2 = this.oo.0ooO.;
					this.oo.0ooO. = "";
					string a_ = OO_00oOO.ProjectPath + "RemoteFiles\\" + text2.Replace("/", "\\").Trim(new char[]
					{
						'\\'
					});
					this.FTPClient.o_O0oo.O___0.(text2, a_);
					return;
				}
			}
			else if (Operators.CompareString(this.oo_0_O_oo.o0., "", true) > 0 && this.httpDown.oOO.oOo0.())
			{
				string text3 = this.oo_0_O_oo.o0.;
				string text4 = OO_00oOO.ProjectPath + "RemoteFiles\\" + this.oo.oOo00ooO.(OO_00oOO.FileSys.GetName(text3));
				if (O00O0_oo_.o0_.0..Contains(this.oo_0_O_oo.o0..ToLower()))
				{
					this.oo_0_O_oo.o0. = false;
					this.o.0o__. = false;
					return;
				}
				if (OO_00oOO.FileSys.FileExists(text4) && !this.oo_0_O_oo.o0. && !this.o.0o__.)
				{
					this.oo_0_O_oo.o0. = "";
					this.OO__O0.O. = true;
					this.PictureBox1.LoadAsync(text4);
					return;
				}
				this.oo_0_O_oo.o0. = "";
				O00O0_oo_.o0_.0..Add(text3.ToLower());
				if (OO_00oOO.FileSys.FileExists(text4) && this.o.0o__.)
				{
					this.httpDown.Oo.0_o0.(text3, text4, false);
				}
				else
				{
					this.httpDown.Oo.0_o0.(text3, text4, true);
				}
				if (!OO_00oOO.FileSys.FileExists(text4) || this.o.0o__.)
				{
					this.PictureBox1.Dock = DockStyle.Fill;
					this.PictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
					this.PictureBox1.Image = O00O0_oo_.oO_0_O.0OoOo.();
				}
			}
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x001B2714 File Offset: 0x001B0914
		private string <<EMPTY_NAME>>(string A_0)
		{
			foreach (char value in "<>*?/\\|:\"")
			{
				A_0 = A_0.Replace(Conversions.ToString(value), "");
			}
			return A_0;
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x001B2754 File Offset: 0x001B0954
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.Parent != null)
			{
				Application.Idle += this.O.0oOO0_OoO000.;
				return;
			}
			Application.Idle -= this.O.0oOO0_OoO000.;
			if (this.O_.00o00.)
			{
				NetworkChange.NetworkAvailabilityChanged -= this.O._00.;
				NetworkChange.NetworkAddressChanged -= this.O_oO00OOoO_.0o.;
			}
			if (this.FTPClient != null)
			{
				if (this.FTPClient.Connected)
				{
					this.FTPClient.Close();
				}
				this.FTPClient = null;
				if (Operators.CompareString(this.oo0.o_Ooooo., "", true) > 0 && O00O0_oo_.o0_.0..Contains(this.oo0.o_Ooooo..ToLower()))
				{
					O00O0_oo_.o0_.0..Remove(this.oo0.o_Ooooo..ToLower());
				}
			}
			if (this.httpDown != null)
			{
				this.httpDown.Oo.0_o0.();
			}
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x001B2831 File Offset: 0x001B0A31
		private void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2)
		{
			if (Operators.CompareString(A_0, this.ImageFile, true) == 0)
			{
				this.oo_0_O_oo.o0. = false;
				if (!A_2)
				{
					this.o.0o__. = true;
					this.O00.0o. = A_0;
				}
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x001B285A File Offset: 0x001B0A5A
		// (set) Token: 0x06003EC4 RID: 16068 RVA: 0x001B2862 File Offset: 0x001B0A62
		public int CurrentTabOrder
		{
			get
			{
				return this.oo_0_O_oo.o0.;
			}
			set
			{
				this.oo_0_O_oo.o0. = value;
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003EC5 RID: 16069 RVA: 0x001B286B File Offset: 0x001B0A6B
		// (set) Token: 0x06003EC6 RID: 16070 RVA: 0x001B2873 File Offset: 0x001B0A73
		public int MaxTabOrder
		{
			get
			{
				return this.oO0o.0_o_0O.;
			}
			set
			{
				this.oO0o.0_o_0O. = value;
			}
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x001B287C File Offset: 0x001B0A7C
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, this.PictureBox1.Controls);
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x001B288F File Offset: 0x001B0A8F
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(this.PictureBox1.Controls);
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x001B28A4 File Offset: 0x001B0AA4
		private void <<EMPTY_NAME>>(bool A_0, string A_1, string A_2, bool A_3)
		{
			if (A_0 && !A_3)
			{
				if (O00O0_oo_.o0_.0..Contains(A_1.ToLower()))
				{
					O00O0_oo_.o0_.0..Remove(A_1.ToLower());
				}
				if (Operators.CompareString(A_1, this.o00__oOo_oo0.o., true) == 0 && OO_00oOO.FileSys.FileExists(A_2))
				{
					this.OO__O0.O. = true;
					this.PictureBox1.LoadAsync(A_2);
				}
			}
			if (!A_0 && Operators.CompareString(A_1, this.o00__oOo_oo0.o., true) == 0 && this.PictureBox1.Image == O00O0_oo_.oO_0_O.0OoOo.())
			{
				this.PictureBox1.Image = this.PictureBox1.ErrorImage;
			}
		}

		// Token: 0x0400196B RID: 6507
		[AccessedThroughProperty("PictureBox1")]
		[CompilerGenerated]
		private C1PictureBox <<EMPTY_NAME>>;

		// Token: 0x0400196C RID: 6508
		[AccessedThroughProperty("httpDown")]
		[CompilerGenerated]
		private oo__ <<EMPTY_NAME>>;

		// Token: 0x0400196D RID: 6509
		private ImageSizeMode <<EMPTY_NAME>>;

		// Token: 0x0400196E RID: 6510
		private string <<EMPTY_NAME>>;

		// Token: 0x0400196F RID: 6511
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001970 RID: 6512
		private int <<EMPTY_NAME>>;

		// Token: 0x04001971 RID: 6513
		private int <<EMPTY_NAME>>;

		// Token: 0x04001972 RID: 6514
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001973 RID: 6515
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001974 RID: 6516
		[AccessedThroughProperty("_FTPClient")]
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001975 RID: 6517
		private string <<EMPTY_NAME>>;

		// Token: 0x04001976 RID: 6518
		private string <<EMPTY_NAME>>;

		// Token: 0x04001977 RID: 6519
		private string <<EMPTY_NAME>>;

		// Token: 0x04001978 RID: 6520
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001979 RID: 6521
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400197A RID: 6522
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400197B RID: 6523
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x0400197C RID: 6524
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400197D RID: 6525
		private string <<EMPTY_NAME>>;

		// Token: 0x0400197E RID: 6526
		private int <<EMPTY_NAME>>;

		// Token: 0x0400197F RID: 6527
		private int <<EMPTY_NAME>>;

		// Token: 0x020003D6 RID: 982
		// (Invoke) Token: 0x06003ECD RID: 16077
		private delegate void Ooo__o00Ooo(bool A_0);
	}
}
