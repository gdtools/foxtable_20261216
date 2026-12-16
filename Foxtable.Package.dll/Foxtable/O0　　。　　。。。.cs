using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000359 RID: 857
	[DesignerGenerated]
	internal partial class O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000 : Form
	{
		// Token: 0x060034A8 RID: 13480 RVA: 0x0015D324 File Offset: 0x0015B524
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO_0_O.O0Oo. != null)
				{
					this.OO_0_O.O0Oo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x0015D364 File Offset: 0x0015B564
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o.0Oo.(new Label());
			this.Oo._o0Oo_O0Ooo.(new C1TextBox());
			this.oOO.ooO00_o0.(new Label());
			this.Oo._o0Oo_O0Ooo.(new C1ComboBox());
			this.oO_ooOOo.Oo.(new C1Button());
			this.oOO.ooO00_o0.(new C1Button());
			this.Oo._o0Oo_O0Ooo.(new Label());
			this.oO_ooOOo.Oo.(new C1FlexGrid());
			((ISupportInitialize)this.oo.O0oO_.()).BeginInit();
			base.SuspendLayout();
			this.OO0._o.().AutoSize = true;
			this.OO0._o.().BackColor = Color.Transparent;
			this.OO0._o.().Location = new Point(13, 11);
			this.OO0._o.().Name = "Label1";
			this.OO0._o.().Size = new Size(47, 12);
			this.OO0._o.().TabIndex = 0;
			this.OO0._o.().Text = "用户名:";
			this.oO_ooOOo.Oo.().Location = new Point(13, 76);
			this.oO_ooOOo.Oo.().Name = "txtPassWord";
			this.oO_ooOOo.Oo.().PasswordChar = '*';
			this.oO_ooOOo.Oo.().Size = new Size(241, 21);
			this.oO_ooOOo.Oo.().TabIndex = 1;
			this.oo0oO_0.oO.().AutoSize = true;
			this.oo0oO_0.oO.().BackColor = Color.Transparent;
			this.oo0oO_0.oO.().Location = new Point(13, 57);
			this.oo0oO_0.oO.().Name = "Label2";
			this.oo0oO_0.oO.().Size = new Size(35, 12);
			this.oo0oO_0.oO.().TabIndex = 2;
			this.oo0oO_0.oO.().Text = "密码:";
			this.oO_ooOOo.Oo.().AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			this.oO_ooOOo.Oo.().AutoCompleteSource = AutoCompleteSource.ListItems;
			this.oO_ooOOo.Oo.().Location = new Point(13, 30);
			this.oO_ooOOo.Oo.().Name = "lstUsers";
			this.oO_ooOOo.Oo.().Size = new Size(241, 20);
			this.oO_ooOOo.Oo.().TabIndex = 0;
			this.oo.O0oO_.().ImageAlign = ContentAlignment.MiddleLeft;
			this.oo.O0oO_.().Location = new Point(56, 231);
			this.oo.O0oO_.().Name = "btnOK";
			this.oo.O0oO_.().Size = new Size(75, 23);
			this.oo.O0oO_.().TabIndex = 3;
			this.oo.O0oO_.().Text = "确定";
			this.oo.O0oO_.().UseVisualStyleBackColor = true;
			this.OO0._o.().DialogResult = DialogResult.Cancel;
			this.OO0._o.().ImageAlign = ContentAlignment.MiddleLeft;
			this.OO0._o.().Location = new Point(137, 231);
			this.OO0._o.().Name = "btnCancel";
			this.OO0._o.().Size = new Size(75, 23);
			this.OO0._o.().TabIndex = 4;
			this.OO0._o.().Text = "取消";
			this.OO0._o.().UseVisualStyleBackColor = true;
			this.oo.O0oO_.().AutoSize = true;
			this.oo.O0oO_.().BackColor = Color.Transparent;
			this.oo.O0oO_.().Location = new Point(13, 104);
			this.oo.O0oO_.().Name = "logtip";
			this.oo.O0oO_.().Size = new Size(0, 12);
			this.oo.O0oO_.().TabIndex = 2;
			this.oo.O0oO_.().AllowSorting = AllowSortingEnum.None;
			this.oo.O0oO_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.oo.O0oO_.().ColumnInfo = "2,0,0,40,0,0,Columns:0{Width:75;Caption:\"属性\";Style:\"TextAlign:LeftCenter;\";StyleFixed:\"TextAlign:CenterCenter;\";}\t1{Caption:\"值\";Style:\"TextAlign:LeftCenter;\";StyleFixed:\"TextAlign:CenterCenter;\";}\t";
			this.oo.O0oO_.().ExtendLastCol = true;
			this.oo.O0oO_.().Location = new Point(15, 130);
			this.oo.O0oO_.().Name = "C1FlexGrid1";
			this.oo.O0oO_.().Rows.Count = 1;
			this.oo.O0oO_.().Rows.DefaultSize = 20;
			this.oo.O0oO_.().Size = new Size(240, 93);
			this.oo.O0oO_.().TabIndex = 5;
			this.oo.O0oO_.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			base.AcceptButton = this.oo.O0oO_.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.OO0._o.();
			base.ClientSize = new Size(269, 262);
			base.Controls.Add(this.oo.O0oO_.());
			base.Controls.Add(this.oo.O0oO_.());
			base.Controls.Add(this.OO0._o.());
			base.Controls.Add(this.oo.O0oO_.());
			base.Controls.Add(this.oO_ooOOo.Oo.());
			base.Controls.Add(this.oo0oO_0.oO.());
			base.Controls.Add(this.oO_ooOOo.Oo.());
			base.Controls.Add(this.OO0._o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO......";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "用户登录";
			base.TopMost = true;
			((ISupportInitialize)this.oo.O0oO_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x0015D895 File Offset: 0x0015BA95
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo._o0Oo_O0Ooo.;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x0015D89D File Offset: 0x0015BA9D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo._o0Oo_O0Ooo. = A_0;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x0015D8A6 File Offset: 0x0015BAA6
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO_0_O.O0Oo.;
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x0015D8AE File Offset: 0x0015BAAE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO_0_O.O0Oo. = A_0;
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x0015D8B7 File Offset: 0x0015BAB7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_O__0.o0O.;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x0015D8BF File Offset: 0x0015BABF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_O__0.o0O. = A_0;
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x0015D8C8 File Offset: 0x0015BAC8
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.Oo._o0Oo_O0Ooo.;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x0015D8D0 File Offset: 0x0015BAD0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.Oo._o0Oo_O0Ooo. = A_0;
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x0015D8D9 File Offset: 0x0015BAD9
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo._o0Oo_O0Ooo.;
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x0015D8E4 File Offset: 0x0015BAE4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_.0oooooO0O0_.);
			C1Button oo._o0Oo_O0Ooo. = this.Oo._o0Oo_O0Ooo.;
			if (oo._o0Oo_O0Ooo. != null)
			{
				oo._o0Oo_O0Ooo..Click -= value;
			}
			this.Oo._o0Oo_O0Ooo. = A_0;
			oo._o0Oo_O0Ooo. = this.Oo._o0Oo_O0Ooo.;
			if (oo._o0Oo_O0Ooo. != null)
			{
				oo._o0Oo_O0Ooo..Click += value;
			}
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x0015D927 File Offset: 0x0015BB27
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O__0.o0O.;
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x0015D92F File Offset: 0x0015BB2F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_O__0.o0O. = A_0;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x0015D938 File Offset: 0x0015BB38
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOoo.O0000o.;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x0015D940 File Offset: 0x0015BB40
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOoo.O0000o. = A_0;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x0015D949 File Offset: 0x0015BB49
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.Oo._o0Oo_O0Ooo.;
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x0015D954 File Offset: 0x0015BB54
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.OOO0o._0_.);
			RangeEventHandler value2 = new RangeEventHandler(this.o_.0oooooO0O0_.);
			OwnerDrawCellEventHandler value3 = new OwnerDrawCellEventHandler(this.oo.O0oO_.);
			RowColEventHandler value4 = new RowColEventHandler(this.oo.O0oO_.);
			C1FlexGrid oo._o0Oo_O0Ooo. = this.Oo._o0Oo_O0Ooo.;
			if (oo._o0Oo_O0Ooo. != null)
			{
				oo._o0Oo_O0Ooo..AfterEdit -= value;
				oo._o0Oo_O0Ooo..AfterSelChange -= value2;
				oo._o0Oo_O0Ooo..OwnerDrawCell -= value3;
				oo._o0Oo_O0Ooo..SetupEditor -= value4;
			}
			this.Oo._o0Oo_O0Ooo. = A_0;
			oo._o0Oo_O0Ooo. = this.Oo._o0Oo_O0Ooo.;
			if (oo._o0Oo_O0Ooo. != null)
			{
				oo._o0Oo_O0Ooo..AfterEdit += value;
				oo._o0Oo_O0Ooo..AfterSelChange += value2;
				oo._o0Oo_O0Ooo..OwnerDrawCell += value3;
				oo._o0Oo_O0Ooo..SetupEditor += value4;
			}
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x0015D9F4 File Offset: 0x0015BBF4
		private void <<EMPTY_NAME>>()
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
				base.Icon = a.OOOo00.0_O___.();
				IL_14:
				num2 = 3;
				if (!this.Oo.0OOoOOoO_OO.)
				{
					goto IL_5A;
				}
				IL_1E:
				num2 = 4;
				this.oO_ooOOo.Oo.().ItemsDataSource = new DataView(this.oO0O0O._OooO_., "[Type] <= " + Conversions.ToString(4) + " And [Name] Is Not Null And [Type] Is Not Null And [Type] <> " + Conversions.ToString(0), "[Type]", DataViewRowState.CurrentRows);
				goto IL_8E;
				IL_5A:
				num2 = 6;
				this.oO_ooOOo.Oo.().ItemsDataSource = new DataView(this.oO0O0O._OooO_., "[Type] <= " + Conversions.ToString(4) + " And [Name] Is Not Null And [Type] Is Not Null", "[Type]", DataViewRowState.CurrentRows);
				IL_8E:
				num2 = 7;
				this.oO_ooOOo.Oo.().ItemsDisplayMember = "Name";
				IL_A0:
				num2 = 8;
				this.oO_ooOOo.Oo.().ItemsValueMember = "Name";
				IL_B2:
				num2 = 9;
				this.oO0O0O._OooO_..DefaultView.Sort = "[Type]";
				IL_CA:
				num2 = 10;
				this.OO_0_O.O0Oo. = Main.O0.oOO00.;
				IL_D8:
				num2 = 11;
				Main.O0.oOO00. = SplashFormStateEnum.Hide;
				IL_E1:
				num2 = 12;
				DataRow dataRow = this.Oo.o00O_O..Rows.Find(new object[]
				{
					"LastLogonUser",
					oooOo.Ooo0Oo.0.
				});
				IL_10D:
				num2 = 13;
				if (dataRow == null)
				{
					goto IL_131;
				}
				IL_113:
				num2 = 14;
				this.oO_ooOOo.Oo.().Value = dataRow["Config"].ToString();
				IL_131:
				num2 = 15;
				if (!OO_00oOO.FileSys.FileExists(this.OO_0_O.O0Oo. + "\\logform.txt"))
				{
					goto IL_80D;
				}
				IL_153:
				num2 = 16;
				string text = OO_00oOO.FileSys.ReadAllText(this.OO_0_O.O0Oo. + "\\logform.txt", Encoding.Default);
				IL_177:
				num2 = 17;
				string[] array = text.Replace("\r", "").Split(new char[]
				{
					'\n'
				});
				IL_19D:
				num2 = 18;
				foreach (string text2 in array)
				{
					IL_1B3:
					num2 = 19;
					string[] array3 = text2.Split(new char[]
					{
						'@'
					});
					IL_1CA:
					num2 = 20;
					if (array3.Length > 1)
					{
						IL_1D7:
						num2 = 21;
						string left = array3[0];
						IL_1E0:
						num2 = 23;
						if (Operators.CompareString(left, "form", true) == 0)
						{
							IL_1F2:
							num2 = 24;
							if (array3.Length == 3)
							{
								IL_1FF:
								num2 = 25;
								int width;
								int height;
								if (int.TryParse(array3[1], out width) && int.TryParse(array3[2], out height))
								{
									IL_222:
									num2 = 26;
									base.Size = new Size(width, height);
								}
							}
						}
						else
						{
							IL_239:
							num2 = 28;
							if (Operators.CompareString(left, "Label1", true) == 0)
							{
								IL_24B:
								num2 = 29;
								if (array3.Length == 4)
								{
									IL_258:
									num2 = 30;
									int x;
									int y;
									if (int.TryParse(array3[2], out x) && int.TryParse(array3[3], out y))
									{
										IL_27B:
										num2 = 31;
										this.OO0._o.().Location = new Point(x, y);
										IL_292:
										num2 = 32;
										this.OO0._o.().Text = array3[1];
									}
								}
							}
							else
							{
								IL_2A9:
								num2 = 34;
								if (Operators.CompareString(left, "Label2", true) == 0)
								{
									IL_2BB:
									num2 = 35;
									if (array3.Length == 4)
									{
										IL_2C8:
										num2 = 36;
										int x2;
										int y2;
										if (int.TryParse(array3[2], out x2) && int.TryParse(array3[3], out y2))
										{
											IL_2EB:
											num2 = 37;
											this.oo0oO_0.oO.().Location = new Point(x2, y2);
											IL_302:
											num2 = 38;
											this.oo0oO_0.oO.().Text = array3[1];
										}
									}
								}
								else
								{
									IL_319:
									num2 = 40;
									if (Operators.CompareString(left, "Label3", true) == 0)
									{
										IL_32E:
										num2 = 41;
										if (array3.Length == 4)
										{
											IL_33B:
											num2 = 42;
											int x3;
											int y3;
											if (int.TryParse(array3[2], out x3) && int.TryParse(array3[3], out y3))
											{
												IL_35E:
												num2 = 43;
												this.oo.O0oO_.().Location = new Point(x3, y3);
												IL_375:
												num2 = 44;
												if (Operators.CompareString(array3[1], "", true) > 0)
												{
													IL_38D:
													num2 = 45;
													this.oo.O0oO_.().Text = array3[1];
													IL_39F:
													num2 = 46;
													this.oo.O0oO_.().Tag = "has";
												}
											}
										}
									}
									else
									{
										IL_3B7:
										num2 = 48;
										if (Operators.CompareString(left, "TextBox1", true) == 0)
										{
											IL_3C9:
											num2 = 49;
											if (array3.Length == 4)
											{
												IL_3D6:
												num2 = 50;
												int x4;
												int y4;
												int width2;
												if (int.TryParse(array3[1], out x4) && int.TryParse(array3[2], out y4) && int.TryParse(array3[3], out width2))
												{
													IL_409:
													num2 = 51;
													this.oO_ooOOo.Oo.().Location = new Point(x4, y4);
													IL_420:
													num2 = 52;
													this.oO_ooOOo.Oo.().Width = width2;
												}
											}
										}
										else
										{
											IL_435:
											num2 = 54;
											if (Operators.CompareString(left, "TextBox2", true) == 0)
											{
												IL_447:
												num2 = 55;
												if (array3.Length == 4)
												{
													IL_454:
													num2 = 56;
													int x5;
													int y5;
													int width3;
													if (int.TryParse(array3[1], out x5) && int.TryParse(array3[2], out y5) && int.TryParse(array3[3], out width3))
													{
														IL_487:
														num2 = 57;
														this.oO_ooOOo.Oo.().Location = new Point(x5, y5);
														IL_49E:
														num2 = 58;
														this.oO_ooOOo.Oo.().Width = width3;
													}
												}
											}
											else
											{
												IL_4B3:
												num2 = 60;
												if (Operators.CompareString(left, "button1", true) == 0)
												{
													IL_4C5:
													num2 = 61;
													if (array3.Length == 6)
													{
														IL_4D2:
														num2 = 62;
														int x6;
														int y6;
														int width4;
														int height2;
														if (int.TryParse(array3[2], out x6) && int.TryParse(array3[3], out y6) && int.TryParse(array3[4], out width4) && int.TryParse(array3[5], out height2))
														{
															IL_515:
															num2 = 63;
															this.oo.O0oO_.().SetBounds(x6, y6, width4, height2);
															IL_52B:
															num2 = 64;
															this.oo.O0oO_.().Text = array3[1];
														}
													}
												}
												else
												{
													IL_542:
													num2 = 66;
													if (Operators.CompareString(left, "button2", true) == 0)
													{
														IL_554:
														num2 = 67;
														if (array3.Length == 6)
														{
															IL_561:
															num2 = 68;
															int x7;
															int y7;
															int width5;
															int height3;
															if (int.TryParse(array3[2], out x7) && int.TryParse(array3[3], out y7) && int.TryParse(array3[4], out width5) && int.TryParse(array3[5], out height3))
															{
																IL_5A4:
																num2 = 69;
																this.OO0._o.().SetBounds(x7, y7, width5, height3);
																IL_5BA:
																num2 = 70;
																this.OO0._o.().Text = array3[1];
															}
														}
													}
													else
													{
														IL_5D1:
														num2 = 72;
														if (Operators.CompareString(left, "FormBorder", true) == 0)
														{
															IL_5E3:
															num2 = 73;
															if (array3.Length == 2 && Operators.CompareString(array3[1], "False", true) == 0)
															{
																IL_604:
																num2 = 74;
																base.FormBorderStyle = FormBorderStyle.None;
															}
														}
														else
														{
															IL_613:
															num2 = 76;
															if (Operators.CompareString(left, "grid", true) == 0)
															{
																IL_625:
																num2 = 77;
																if (array3.Length == 5)
																{
																	IL_632:
																	num2 = 78;
																	int x8;
																	int y8;
																	int width6;
																	int height4;
																	if (int.TryParse(array3[1], out x8) && int.TryParse(array3[2], out y8) && int.TryParse(array3[3], out width6) && int.TryParse(array3[4], out height4))
																	{
																		IL_675:
																		num2 = 79;
																		this.oo.O0oO_.().SetBounds(x8, y8, width6, height4);
																	}
																}
															}
															else
															{
																IL_690:
																num2 = 81;
																if (Operators.CompareString(left, "image1", true) == 0 || Operators.CompareString(left, "image2", true) == 0 || Operators.CompareString(left, "image3", true) == 0)
																{
																	IL_6C3:
																	num2 = 82;
																	if (array3.Length == 2 && Operators.CompareString(array3[1], "", true) > 0)
																	{
																		IL_6E5:
																		num2 = 83;
																		string text3 = this.OO_0_O.O0Oo. + "\\" + array3[1];
																		IL_6FE:
																		num2 = 84;
																		if (OO_00oOO.FileSys.FileExists(text3))
																		{
																			IL_712:
																			num2 = 85;
																			Image image = OO_00oOO.GetImage(text3);
																			IL_71E:
																			num2 = 86;
																			if (image != null)
																			{
																				IL_728:
																				num2 = 87;
																				string left2 = array3[0];
																				IL_731:
																				num2 = 89;
																				if (Operators.CompareString(left2, "image1", true) == 0)
																				{
																					IL_743:
																					num2 = 90;
																					this.oo.O0oO_.().Image = image;
																					IL_753:
																					num2 = 91;
																					if (Operators.CompareString(this.oo.O0oO_.().Text, "", true) == 0)
																					{
																						IL_771:
																						num2 = 92;
																						this.oo.O0oO_.().ImageAlign = ContentAlignment.MiddleCenter;
																					}
																				}
																				else
																				{
																					IL_783:
																					num2 = 94;
																					if (Operators.CompareString(left2, "image2", true) == 0)
																					{
																						IL_795:
																						num2 = 95;
																						this.OO0._o.().Image = image;
																						IL_7A5:
																						num2 = 96;
																						if (Operators.CompareString(this.OO0._o.().Text, "", true) == 0)
																						{
																							IL_7C0:
																							num2 = 97;
																							this.OO0._o.().ImageAlign = ContentAlignment.MiddleCenter;
																						}
																					}
																					else
																					{
																						IL_7D2:
																						num2 = 99;
																						if (Operators.CompareString(left2, "image3", true) == 0)
																						{
																							IL_7E4:
																							num2 = 100;
																							this.BackgroundImage = image;
																							IL_7EF:
																							num2 = 101;
																							this.BackgroundImageLayout = ImageLayout.None;
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					IL_7F9:
					num2 = 102;
				}
				IL_80D:
				num2 = 103;
				base.CenterToScreen();
				IL_816:
				goto IL_A08;
				IL_81B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_9C9:
				goto IL_9FD;
				IL_9CB:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_9DB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_9CB;
			}
			IL_9FD:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_A08:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x0015E430 File Offset: 0x0015C630
		public O0\u3000\u3000\u3002\u3000\u3000\u3002\u3002\u3002\u3000(DataTable A_0, DataTable A_1, string A_2, bool A_3)
		{
			base.FormClosed += this.oo.O0oO_.;
			int num2;
			int num5;
			object obj2;
			try
			{
				IL_18:
				int num = 1;
				this.o.0Oo.();
				IL_20:
				num = 2;
				if (OO_00oOO.ProjectFile != null)
				{
					goto IL_42;
				}
				IL_29:
				num = 3;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, O00O0_oo_.O00._.);
				goto IL_59;
				IL_42:
				num = 5;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_59:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_60:
				num = 7;
				this.oO0O0O._OooO_. = A_0;
				IL_69:
				num = 8;
				this.Oo.o00O_O. = A_1;
				IL_72:
				num = 9;
				this.OO_0_O.O0Oo. = A_2;
				IL_7C:
				num = 10;
				this.Oo.0OOoOOoO_OO. = A_3;
				IL_87:
				num = 11;
				A_0.DefaultView.RowFilter = "";
				IL_9A:
				num = 12;
				this.oO_ooOOo.Oo.().TrimEnd = false;
				IL_A9:
				num = 13;
				this.oO_ooOOo.Oo.().TrimStart = false;
				IL_B8:
				num = 14;
				this.oo.O0oO_.().Cols[0].AllowEditing = false;
				IL_D2:
				num = 15;
				this.oo.O0oO_.().SelectionMode = SelectionModeEnum.Row;
				IL_E1:
				num = 16;
				this.oo.O0oO_.().HighLight = HighLightEnum.WithFocus;
				IL_F0:
				num = 17;
				this.oo.O0oO_.().DrawMode = DrawModeEnum.OwnerDraw;
				IL_FF:
				num = 18;
				DataRow dataRow = null;
				IL_104:
				num = 19;
				IEnumerator enumerator = A_0.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow2 = (DataRow)obj;
					IL_124:
					num = 20;
					if (!dataRow2.IsNull("Type") && Conversions.ToInteger(dataRow2["Type"]) == 7)
					{
						IL_149:
						num = 21;
						dataRow = dataRow2;
						break;
					}
					IL_151:
					num = 23;
				}
				IL_15D:
				num = 24;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_175:
				num = 25;
				if (dataRow != null && !dataRow.IsNull("Config") && Operators.CompareString(dataRow["Config"].ToString(), "", true) != 0)
				{
					goto IL_24D;
				}
				IL_1A8:
				num = 26;
				this.oo.O0oO_.().Visible = false;
				IL_1B7:
				num = 27;
				this.oo.O0oO_.().Location = new Point(this.oo.O0oO_.().Location.X, this.oo.O0oO_.().Location.Y);
				IL_1F2:
				num = 28;
				this.OO0._o.().Location = new Point(this.OO0._o.().Location.X, this.oo.O0oO_.().Location.Y);
				IL_22D:
				num = 29;
				base.Height -= this.oo.O0oO_.().Height;
				goto IL_641;
				IL_24D:
				num = 31;
				if (dataRow == null && dataRow.IsNull("Config") && Operators.CompareString(dataRow["Config"].ToString(), "", true) <= 0)
				{
					goto IL_641;
				}
				IL_281:
				num = 32;
				string text = dataRow["Config"].ToString();
				IL_296:
				num = 33;
				bool flag = true;
				IL_29C:
				num = 34;
				if (!(text.StartsWith("{") & text.EndsWith("}")))
				{
					goto IL_2DC;
				}
				IL_2BA:
				num = 35;
				flag = false;
				IL_2C0:
				num = 36;
				text = text.Trim(new char[]
				{
					'{',
					'}'
				});
				IL_2DC:
				num = 37;
				this.OO_0_O.O0Oo. = text.Split(new char[]
				{
					'\r'
				});
				IL_2F7:
				num = 38;
				foreach (string text2 in this.OO_0_O.O0Oo.)
				{
					IL_311:
					num = 39;
					string[] array = text2.Split(new char[]
					{
						'\t'
					});
					IL_328:
					num = 40;
					if (Operators.CompareString(array[0], "", true) != 0)
					{
						IL_33F:
						num = 42;
						C1FlexGrid c1FlexGrid = this.oo.O0oO_.();
						IL_34A:
						num = 43;
						c1FlexGrid.Rows.Count = c1FlexGrid.Rows.Count + 1;
						IL_367:
						num = 44;
						c1FlexGrid[c1FlexGrid.Rows.Count - 1, 0] = array[0];
						IL_384:
						num = 45;
						CellRange cellRange = this.oo.O0oO_.().GetCellRange(c1FlexGrid.Rows.Count - 1, 1);
						IL_3A3:
						num = 46;
						if (Operators.CompareString(array[2], "", true) > 0)
						{
							IL_3B8:
							num = 47;
							cellRange.StyleNew.ComboList = array[2];
						}
						IL_3CB:
						num = 48;
						if (Operators.CompareString(array[1], "0", true) == 0)
						{
							IL_3DF:
							num = 49;
							cellRange.StyleNew.DataType = typeof(string);
							IL_3F8:
							num = 50;
							if (array.Length == 4)
							{
								IL_405:
								num = 51;
								c1FlexGrid[c1FlexGrid.Rows.Count - 1, 1] = array[3];
							}
						}
						else
						{
							IL_427:
							num = 53;
							if (Operators.CompareString(array[1], "1", true) == 0)
							{
								IL_43B:
								num = 54;
								cellRange.StyleNew.DataType = typeof(double);
								IL_454:
								num = 55;
								if (array.Length == 4)
								{
									IL_461:
									num = 56;
									double num3;
									if (double.TryParse(array[3], out num3))
									{
										IL_474:
										num = 57;
										c1FlexGrid[c1FlexGrid.Rows.Count - 1, 1] = num3;
									}
								}
							}
							else
							{
								IL_499:
								num = 59;
								if (Operators.CompareString(array[1], "2", true) == 0)
								{
									IL_4B0:
									num = 60;
									cellRange.StyleNew.DataType = typeof(DateTime);
									IL_4C9:
									num = 61;
									cellRange.StyleNew.Format = "yyyy-MM-dd";
									IL_4DD:
									num = 62;
									cellRange.StyleNew.Editor = O00O0_oo_.oO_0_O.0OoOo.();
									IL_4F1:
									num = 63;
									if (array.Length == 4)
									{
										IL_4FE:
										num = 64;
										DateTime dateTime;
										if (DateTime.TryParse(array[3], out dateTime))
										{
											IL_511:
											num = 65;
											c1FlexGrid[c1FlexGrid.Rows.Count - 1, 1] = dateTime;
										}
									}
								}
								else
								{
									IL_536:
									num = 67;
									if (Operators.CompareString(array[1], "3", true) == 0)
									{
										IL_54A:
										num = 68;
										cellRange.StyleNew.DataType = typeof(bool);
										IL_563:
										num = 69;
										if (array.Length == 4)
										{
											IL_570:
											num = 70;
											bool flag2;
											if (bool.TryParse(array[3], out flag2))
											{
												IL_583:
												num = 71;
												c1FlexGrid[c1FlexGrid.Rows.Count - 1, 1] = flag2;
											}
										}
									}
									else
									{
										IL_5A8:
										num = 73;
										if (Operators.CompareString(array[1], "4", true) == 0)
										{
											IL_5BC:
											num = 74;
											cellRange.StyleNew.DataType = typeof(string);
											IL_5D5:
											num = 75;
											c1FlexGrid.Rows[c1FlexGrid.Rows.Count - 1].UserData = "pwd";
											IL_5FC:
											num = 76;
											if (flag)
											{
												IL_603:
												num = 77;
												if (array.Length == 4)
												{
													IL_60D:
													num = 78;
													c1FlexGrid[c1FlexGrid.Rows.Count - 1, 1] = array[3];
												}
											}
										}
									}
								}
							}
						}
						IL_62A:
						c1FlexGrid = null;
					}
					IL_62D:
					num = 80;
				}
				IL_641:
				num = 81;
				this.oOO.ooO00_o0.();
				IL_64A:
				goto IL_7E4;
				IL_64F:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_7A5:
				goto IL_7D9;
				IL_7A7:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_7B7:;
			}
			catch when (endfilter(obj2 is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_7A7;
			}
			IL_7D9:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_7E4:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x0015EC48 File Offset: 0x0015CE48
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				DataRow[] array = this.oO0O0O._OooO_..Select("[Name] = '" + this.oO_ooOOo.Oo.().Text + "'");
				IL_2F:
				num2 = 3;
				if (array.Length != 0)
				{
					goto IL_5F;
				}
				IL_36:
				num2 = 4;
				MessageBox.Show(o__Oo__OOO0_.DecryptText("6++xAA66aLSS/2MaXdl/ajlP96cX+UbwP9X5hk+Opk8=", "datatable", "datarow"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_512;
				IL_5F:
				num2 = 6;
				DataRow dataRow = array[0];
				IL_66:
				num2 = 7;
				UserProperty userProperty = new UserProperty();
				IL_6F:
				num2 = 8;
				string text = O00O0_oo_.oO_0_O.0OoOo.(this.Oo.o00O_O..DataSet);
				IL_83:
				num2 = 9;
				O__OO0__O.oO_OO0.OOoOO.(userProperty, Conversions.ToString(dataRow["Config"]), '\v');
				IL_A0:
				num2 = 10;
				if (Operators.CompareString(userProperty.PassWord, o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(this.oO_ooOOo.Oo.().Text, text.Substring(0, 8), text.Substring(text.Length - 8))), true) != 0 && (userProperty.Type == UserTypeEnum.Administrator || userProperty.Type == UserTypeEnum.Developer || Operators.CompareString(userProperty.PassWord, o__Oo__OOO0_.MD5Encrypt(this.oO_ooOOo.Oo.().Text), true) != 0))
				{
					goto IL_4ED;
				}
				IL_11B:
				num2 = 11;
				this.OO_0_O.O0Oo. = new UserInfo();
				IL_129:
				num2 = 12;
				this.OO_0_O.O0Oo..Name = Conversions.ToString(dataRow["Name"]);
				IL_148:
				num2 = 13;
				this.OO_0_O.O0Oo..Group = userProperty.Group;
				IL_15D:
				num2 = 14;
				this.OO_0_O.O0Oo..Roles = userProperty.Role;
				IL_172:
				num2 = 15;
				this.OO_0_O.O0Oo..Tag = userProperty.Tag;
				IL_187:
				num2 = 16;
				this.OO_0_O.O0Oo..Password = userProperty.PassWord;
				IL_19C:
				num2 = 17;
				if (Operators.CompareString(this.OO_0_O.O0Oo..Tag, "", true) <= 0)
				{
					goto IL_26D;
				}
				IL_1BB:
				num2 = 18;
				string[] array2 = this.OO_0_O.O0Oo..Tag.Split(new char[]
				{
					'|'
				});
				IL_1DB:
				num2 = 19;
				foreach (string text2 in array2)
				{
					IL_1EE:
					num2 = 20;
					if (text2.StartsWith("**"))
					{
						IL_1FF:
						num2 = 21;
						text2 = text2.Trim(new char[]
						{
							'*'
						});
						IL_216:
						num2 = 22;
						if (!UKey.Start() || Operators.CompareString(text2, UKey.UID, true) != 0)
						{
							IL_22F:
							num2 = 23;
							MessageBox.Show(o__Oo__OOO0_.DecryptText("ldiL5ZtPgp1Ocj6c/7/37b1s//rHYAK/7zh1Ma1hHts=", "datatable", "datarow"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							goto IL_512;
						}
					}
					IL_259:
					num2 = 25;
				}
				IL_26D:
				num2 = 26;
				if (userProperty.Type == UserTypeEnum.None)
				{
					goto IL_291;
				}
				IL_27A:
				num2 = 27;
				this.OO_0_O.O0Oo..Type = userProperty.Type;
				goto IL_2B0;
				IL_291:
				num2 = 29;
				this.OO_0_O.O0Oo..Type = (UserTypeEnum)Conversions.ToInteger(dataRow["Type"]);
				IL_2B0:
				num2 = 30;
				if (this.OO_0_O.O0Oo..Type == UserTypeEnum.Developer && this.Oo.0OOoOOoO_OO.)
				{
					goto IL_512;
				}
				IL_2CB:
				num2 = 32;
				if (this.OO_0_O.O0Oo..Type != UserTypeEnum.Administrator && this.OO_0_O.O0Oo..Type != UserTypeEnum.Developer)
				{
					goto IL_3A2;
				}
				IL_2EC:
				num2 = 33;
				if (this.OO_0_O.O0Oo..Type != UserTypeEnum.Administrator)
				{
					goto IL_305;
				}
				IL_2FD:
				num2 = 34;
				oooOo oooOo = oooOo.oOo.00.;
				goto IL_30B;
				IL_305:
				num2 = 36;
				oooOo = oooOo.Oo0O.Oo.;
				IL_30B:
				num2 = 37;
				DataTable dataTable = this.Oo.o00O_O.;
				IL_316:
				num2 = 38;
				DataRow dataRow2 = dataTable.Rows.Find(new object[]
				{
					"Config",
					oooOo
				});
				IL_33F:
				num2 = 39;
				if (dataRow2 == null)
				{
					goto IL_39F;
				}
				IL_346:
				num2 = 40;
				if (Operators.CompareString(Conversions.ToString(dataRow2["Config"]), o__Oo__OOO0_.MD5Encrypt(userProperty.PassWord).Substring(0, 8), true) == 0)
				{
					goto IL_39F;
				}
				IL_375:
				num2 = 41;
				MessageBox.Show(o__Oo__OOO0_.DecryptText("h6WeLTVRHfSD/3gFdjBy9A==", "datatable", "datarow"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				goto IL_512;
				IL_39F:
				dataTable = null;
				IL_3A2:
				num2 = 44;
				if (this.OO_0_O.O0Oo..Type != UserTypeEnum.Default)
				{
					goto IL_3D1;
				}
				IL_3B3:
				num2 = 45;
				this.OO_0_O.O0Oo..Type = UserTypeEnum.User;
				IL_3C2:
				num2 = 46;
				this.OO_0_O.O0Oo..Default = true;
				IL_3D1:
				num2 = 47;
				DataRow dataRow3 = this.Oo.o00O_O..Rows.Find(new object[]
				{
					"LastLogonUser",
					oooOo.Ooo0Oo.0.
				});
				IL_3FE:
				num2 = 48;
				if (dataRow3 != null)
				{
					goto IL_454;
				}
				IL_405:
				num2 = 49;
				dataRow3 = this.Oo.o00O_O..NewRow();
				IL_415:
				num2 = 50;
				dataRow3["Name"] = "LastLogonUser";
				IL_429:
				num2 = 51;
				dataRow3["Type"] = oooOo.Ooo0Oo.0.;
				IL_43F:
				num2 = 52;
				this.Oo.o00O_O..Rows.Add(dataRow3);
				IL_454:
				num2 = 53;
				if (Operators.CompareString(dataRow3["Config"].ToString(), this.OO_0_O.O0Oo..Name, true) == 0)
				{
					goto IL_495;
				}
				IL_47B:
				num2 = 54;
				dataRow3["Config"] = this.OO_0_O.O0Oo..Name;
				IL_495:
				num2 = 55;
				this.oO_ooOOo.Oo.();
				IL_49E:
				num2 = 56;
				base.DialogResult = DialogResult.OK;
				IL_4A8:
				num2 = 57;
				if (this.OO_0_O.O0Oo. != SplashFormStateEnum.Normal || this.Oo.o00O_O.)
				{
					goto IL_512;
				}
				IL_4BB:
				num2 = 58;
				Main.ProcessForm.Show();
				IL_4C8:
				num2 = 59;
				Main.ProcessForm.Activate();
				IL_4D5:
				num2 = 60;
				Main.ProcessForm.Focus();
				IL_4E3:
				num2 = 61;
				Application.DoEvents();
				goto IL_512;
				IL_4ED:
				num2 = 63;
				MessageBox.Show(o__Oo__OOO0_.DecryptText("orJKZaEkG7xneDQ8hKZC2w==", "datatable", "datarow"), "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				IL_512:
				goto IL_664;
				IL_517:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_625:
				goto IL_659;
				IL_627:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_637:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_627;
			}
			IL_659:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_664:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x0015F2E0 File Offset: 0x0015D4E0
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.OO_0_O.O0Oo..ExtendedValues.Clear();
				IL_19:
				num2 = 3;
				if (!this.oo.O0oO_.().Visible)
				{
					goto IL_247;
				}
				IL_2B:
				num2 = 5;
				int num3 = this.oo.O0oO_.().Rows.Count - this.oo.O0oO_.().Rows.Fixed - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_5A:
					num2 = 6;
					C1FlexGrid c1FlexGrid = this.oo.O0oO_.();
					IL_64:
					num2 = 7;
					this.OO_0_O.O0Oo..ExtendedValues.Add(c1FlexGrid.GetData(i + 1, 0).ToString(), RuntimeHelpers.GetObjectValue(c1FlexGrid.GetData(i + 1, 1)));
					IL_98:
					num2 = 8;
					if (c1FlexGrid.GetData(i + 1, 1) != null)
					{
						IL_AB:
						num2 = 9;
						string[] array = this.OO_0_O.O0Oo.[i].Split(new char[]
						{
							'\t'
						});
						IL_C9:
						num2 = 10;
						if (array.Length == 4)
						{
							IL_D3:
							num2 = 11;
							array[3] = c1FlexGrid.GetData(i + 1, 1).ToString();
							IL_EB:
							num2 = 12;
							this.OO_0_O.O0Oo.[i] = string.Join("\t", array);
						}
						else
						{
							IL_105:
							num2 = 14;
							this.OO_0_O.O0Oo.[i] = this.OO_0_O.O0Oo.[i] + "\t" + c1FlexGrid.GetData(i + 1, 1).ToString();
						}
					}
					IL_135:
					c1FlexGrid = null;
					IL_138:
					num2 = 16;
				}
				IL_14A:
				num2 = 17;
				DataRow dataRow = null;
				IL_14F:
				num2 = 18;
				IEnumerator enumerator = this.oO0O0O._OooO_..Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow2 = (DataRow)obj;
					IL_174:
					num2 = 19;
					if (Conversions.ToInteger(dataRow2["Type"]) == 7)
					{
						IL_18B:
						num2 = 20;
						dataRow = dataRow2;
						break;
					}
					IL_193:
					num2 = 22;
				}
				IL_19F:
				num2 = 23;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1B7:
				num2 = 24;
				string text = dataRow["Config"].ToString();
				IL_1CC:
				num2 = 25;
				if (!text.StartsWith("{") || !text.EndsWith("}"))
				{
					goto IL_21A;
				}
				IL_1EB:
				num2 = 26;
				dataRow["Config"] = "{" + string.Join("\r", this.OO_0_O.O0Oo.) + "}";
				goto IL_238;
				IL_21A:
				num2 = 28;
				dataRow["Config"] = string.Join("\r", this.OO_0_O.O0Oo.);
				IL_238:
				num2 = 29;
				OooOOoOOo.OoO_0_OoO_._.(this.oO0O0O._OooO_., true);
				IL_247:
				goto IL_311;
				IL_24C:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_2D2:
				goto IL_306;
				IL_2D4:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2E4:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_2D4;
			}
			IL_306:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_311:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x0015F624 File Offset: 0x0015D824
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			this.OO_0_O.O0Oo. = true;
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x0015F630 File Offset: 0x0015D830
		private void <<EMPTY_NAME>>(object A_0, RangeEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.oo.O0oO_.();
			if (c1FlexGrid.Col == 0)
			{
				c1FlexGrid.Col = 1;
			}
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x0015F658 File Offset: 0x0015D858
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (this.oo.O0oO_.().Rows[A_1.Row].UserData != null && A_1.Col == 1 && Operators.CompareString(A_1.Text, "", true) > 0)
			{
				A_1.Text = new string('*', A_1.Text.Length);
			}
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x0015F6BC File Offset: 0x0015D8BC
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.oo.O0oO_.();
			if (c1FlexGrid.Editor is TextBox)
			{
				if (c1FlexGrid.Rows[A_1.Row].UserData != null)
				{
					((TextBox)c1FlexGrid.Editor).PasswordChar = '*';
				}
				else
				{
					((TextBox)c1FlexGrid.Editor).PasswordChar = '\0';
				}
			}
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x0015F71C File Offset: 0x0015D91C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400157C RID: 5500
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400157D RID: 5501
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400157E RID: 5502
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400157F RID: 5503
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001580 RID: 5504
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001581 RID: 5505
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001582 RID: 5506
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001583 RID: 5507
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001584 RID: 5508
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001585 RID: 5509
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001586 RID: 5510
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001587 RID: 5511
		private SplashFormStateEnum <<EMPTY_NAME>>;

		// Token: 0x04001588 RID: 5512
		internal UserInfo <<EMPTY_NAME>>;

		// Token: 0x04001589 RID: 5513
		private string[] <<EMPTY_NAME>>;

		// Token: 0x0400158A RID: 5514
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400158B RID: 5515
		private string <<EMPTY_NAME>>;

		// Token: 0x0400158C RID: 5516
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400158D RID: 5517
		private bool <<EMPTY_NAME>>;
	}
}
