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
	// Token: 0x020003E5 RID: 997
	internal class CustomPictureBox : System.Windows.Forms.Panel, O_00
	{
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x06004110 RID: 16656 RVA: 0x001D6C9E File Offset: 0x001D4E9E
		// (set) Token: 0x06004111 RID: 16657 RVA: 0x001D6CA8 File Offset: 0x001D4EA8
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

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x06004112 RID: 16658 RVA: 0x001D6D68 File Offset: 0x001D4F68
		// (set) Token: 0x06004113 RID: 16659 RVA: 0x001D6D70 File Offset: 0x001D4F70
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

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06004114 RID: 16660 RVA: 0x001D6DB3 File Offset: 0x001D4FB3
		// (set) Token: 0x06004115 RID: 16661 RVA: 0x001D6DBC File Offset: 0x001D4FBC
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

		// Token: 0x06004116 RID: 16662 RVA: 0x001D6E38 File Offset: 0x001D5038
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

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06004117 RID: 16663 RVA: 0x001D6EBF File Offset: 0x001D50BF
		// (set) Token: 0x06004118 RID: 16664 RVA: 0x001D6EC7 File Offset: 0x001D50C7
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

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06004119 RID: 16665 RVA: 0x001D6ED0 File Offset: 0x001D50D0
		// (set) Token: 0x0600411A RID: 16666 RVA: 0x001D6EE0 File Offset: 0x001D50E0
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

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x0600411B RID: 16667 RVA: 0x001D6F16 File Offset: 0x001D5116
		// (set) Token: 0x0600411C RID: 16668 RVA: 0x001D6F1E File Offset: 0x001D511E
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

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x0600411D RID: 16669 RVA: 0x001D6F2D File Offset: 0x001D512D
		// (set) Token: 0x0600411E RID: 16670 RVA: 0x001D6F38 File Offset: 0x001D5138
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

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x001D72EE File Offset: 0x001D54EE
		// (set) Token: 0x06004120 RID: 16672 RVA: 0x001D72F8 File Offset: 0x001D54F8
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

		// Token: 0x06004121 RID: 16673 RVA: 0x001D73A4 File Offset: 0x001D55A4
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

		// Token: 0x06004122 RID: 16674 RVA: 0x001D74A0 File Offset: 0x001D56A0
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

		// Token: 0x06004123 RID: 16675 RVA: 0x001D7568 File Offset: 0x001D5768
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

		// Token: 0x06004124 RID: 16676 RVA: 0x001D75D0 File Offset: 0x001D57D0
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

		// Token: 0x06004125 RID: 16677 RVA: 0x001D76C4 File Offset: 0x001D58C4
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

		// Token: 0x06004126 RID: 16678 RVA: 0x001D771C File Offset: 0x001D591C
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

		// Token: 0x06004127 RID: 16679 RVA: 0x001D77D0 File Offset: 0x001D59D0
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (!(base.Parent is ControlHolder))
			{
				this.oo0.o_Ooooo. = false;
				this.PictureBox1.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06004128 RID: 16680 RVA: 0x001D77F8 File Offset: 0x001D59F8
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

		// Token: 0x06004129 RID: 16681 RVA: 0x001D7888 File Offset: 0x001D5A88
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

		// Token: 0x0600412A RID: 16682 RVA: 0x001D78E9 File Offset: 0x001D5AE9
		private void <<EMPTY_NAME>>(object A_0, NetworkAvailabilityEventArgs A_1)
		{
			if (this.FTPClient != null)
			{
				this.FTPClient.Connected = false;
			}
		}

		// Token: 0x0600412B RID: 16683 RVA: 0x001D78FF File Offset: 0x001D5AFF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.FTPClient != null)
			{
				this.FTPClient.Connected = false;
			}
		}

		// Token: 0x0600412C RID: 16684 RVA: 0x001D7918 File Offset: 0x001D5B18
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

		// Token: 0x0600412D RID: 16685 RVA: 0x001D7CA0 File Offset: 0x001D5EA0
		private string <<EMPTY_NAME>>(string A_0)
		{
			foreach (char value in "<>*?/\\|:\"")
			{
				A_0 = A_0.Replace(Conversions.ToString(value), "");
			}
			return A_0;
		}

		// Token: 0x0600412E RID: 16686 RVA: 0x001D7CE0 File Offset: 0x001D5EE0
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

		// Token: 0x0600412F RID: 16687 RVA: 0x001D7DBD File Offset: 0x001D5FBD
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

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06004130 RID: 16688 RVA: 0x001D7DE6 File Offset: 0x001D5FE6
		// (set) Token: 0x06004131 RID: 16689 RVA: 0x001D7DEE File Offset: 0x001D5FEE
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

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06004132 RID: 16690 RVA: 0x001D7DF7 File Offset: 0x001D5FF7
		// (set) Token: 0x06004133 RID: 16691 RVA: 0x001D7DFF File Offset: 0x001D5FFF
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

		// Token: 0x06004134 RID: 16692 RVA: 0x001D7E08 File Offset: 0x001D6008
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, this.PictureBox1.Controls);
		}

		// Token: 0x06004135 RID: 16693 RVA: 0x001D7E1B File Offset: 0x001D601B
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(this.PictureBox1.Controls);
		}

		// Token: 0x06004136 RID: 16694 RVA: 0x001D7E30 File Offset: 0x001D6030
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

		// Token: 0x04001A3B RID: 6715
		[CompilerGenerated]
		[AccessedThroughProperty("PictureBox1")]
		private C1PictureBox <<EMPTY_NAME>>;

		// Token: 0x04001A3C RID: 6716
		[CompilerGenerated]
		[AccessedThroughProperty("httpDown")]
		private oo__ <<EMPTY_NAME>>;

		// Token: 0x04001A3D RID: 6717
		private ImageSizeMode <<EMPTY_NAME>>;

		// Token: 0x04001A3E RID: 6718
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A3F RID: 6719
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A40 RID: 6720
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A41 RID: 6721
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A42 RID: 6722
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001A43 RID: 6723
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A44 RID: 6724
		[CompilerGenerated]
		[AccessedThroughProperty("_FTPClient")]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001A45 RID: 6725
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A46 RID: 6726
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A47 RID: 6727
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A48 RID: 6728
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A49 RID: 6729
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A4A RID: 6730
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A4B RID: 6731
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04001A4C RID: 6732
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A4D RID: 6733
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A4E RID: 6734
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A4F RID: 6735
		private int <<EMPTY_NAME>>;

		// Token: 0x020003E6 RID: 998
		// (Invoke) Token: 0x0600413A RID: 16698
		private delegate void Ooo__o00Ooo(bool A_0);
	}
}
